using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.IO;
using System.IO.Compression;
using System.Linq;
using System.Text;
using System.Threading;
using System.Threading.Tasks;

namespace Infrastructure.Helpers
{
    public class SafeOfficeConverter
    {
        // C:\Program Files\LibreOffice\program
        private const string LibreOfficePath = @"C:\Program Files\LibreOffice\program\soffice.exe"; // 替换为你的实际路径

        public static async Task<string> ConvertAndVerifyAsync(
            string inputFilePath,
            string outputDirectory,
            int timeoutSeconds = 60)
        {
            if (!File.Exists(LibreOfficePath))
                throw new FileNotFoundException("未找到 LibreOffice 程序", LibreOfficePath);

            if (!File.Exists(inputFilePath))
                throw new FileNotFoundException("源文件不存在", inputFilePath);

            Directory.CreateDirectory(outputDirectory);

            string ext = Path.GetExtension(inputFilePath).ToLower();
            string targetFormat = ext switch
            {
                ".doc" => "docx",
                ".xls" => "xlsx",
                ".ppt" => "pptx",
                _ => throw new NotSupportedException($"不支持的文件格式: {ext}")
            };

            string expectedOutputPath = Path.Combine(
                outputDirectory,
                Path.GetFileNameWithoutExtension(inputFilePath) + "." + targetFormat
            );

            // 如果目标目录已存在同名旧文件，先删除，防止误判旧文件为本次转换成功
            if (File.Exists(expectedOutputPath))
                File.Delete(expectedOutputPath);

            string tempUserProfile = Path.Combine(Path.GetTempPath(), $"LO_Profile_{Guid.NewGuid():N}");
            string profileUri = new Uri(tempUserProfile).AbsoluteUri;

            try
            {
                var startInfo = new ProcessStartInfo
                {
                    FileName = LibreOfficePath,
                    Arguments = $"--headless -env:UserInstallation={profileUri} --convert-to {targetFormat} \"{inputFilePath}\" --outdir \"{outputDirectory}\"",
                    RedirectStandardOutput = true,
                    RedirectStandardError = true,
                    UseShellExecute = false,
                    CreateNoWindow = true
                };

                using var process = Process.Start(startInfo);
                if (process == null)
                    throw new Exception("无法启动 LibreOffice 进程。");

                // 异步读取输出流，防止缓冲区满导致死锁
                var stdOutTask = process.StandardOutput.ReadToEndAsync();
                var stdErrTask = process.StandardError.ReadToEndAsync();

                // 【校验 1：超时熔断】防止遇到加密文档或死循环文档导致进程永远卡死
                using var cts = new CancellationTokenSource(TimeSpan.FromSeconds(timeoutSeconds));
                try
                {
                    await process.WaitForExitAsync(cts.Token);
                }
                catch (OperationCanceledException)
                {
                    try { process.Kill(entireProcessTree: true); } catch { }
                    throw new TimeoutException($"文件转换超时（超过 {timeoutSeconds} 秒），可能是文件过大或已加密。");
                }

                string stdOut = await stdOutTask;
                string stdErr = await stdErrTask;

                // 【校验 2：退出码与错误流检查】
                if (process.ExitCode != 0)
                    throw new Exception($"LibreOffice 进程异常退出 (Code: {process.ExitCode})。详情: {stdErr}");

                // 【校验 3：物理文件存在性与大小校验】
                var fileInfo = new FileInfo(expectedOutputPath);
                if (!fileInfo.Exists || fileInfo.Length == 0)
                    throw new Exception($"转换失败：未生成目标文件或文件为空。LibreOffice 日志: {stdOut} {stdErr}");

                // 【校验 4：OpenXML 结构完整性校验（确保能被 Office 正常打开）】
                ValidateOpenXmlFile(expectedOutputPath, targetFormat);

                return expectedOutputPath;
            }
            finally
            {
                if (Directory.Exists(tempUserProfile))
                {
                    try { Directory.Delete(tempUserProfile, true); } catch { }
                }
            }
        }

        /// <summary>
        /// 验证生成的 docx/xlsx/pptx 是否为合法的 OpenXML 压缩包结构
        /// </summary>
        private static void ValidateOpenXmlFile(string filePath, string expectedExt)
        {
            try
            {
                // 尝试以 ZIP 格式打开，若文件损坏此处会直接抛出 InvalidDataException
                using var archive = ZipFile.OpenRead(filePath);

                // 检查是否包含 OpenXML 必须的核心清单文件
                bool hasContentTypes = archive.Entries.Any(e => e.FullName.Equals("[Content_Types].xml", StringComparison.OrdinalIgnoreCase));
                if (!hasContentTypes)
                    throw new InvalidDataException("缺少 [Content_Types].xml，非标准 Office 文档结构。");

                // 检查对应格式的核心目录是否存在
                string requiredFolder = expectedExt switch
                {
                    "docx" => "word/",
                    "xlsx" => "xl/",
                    "pptx" => "ppt/",
                    _ => ""
                };

                if (!string.IsNullOrEmpty(requiredFolder) &&
                    !archive.Entries.Any(e => e.FullName.StartsWith(requiredFolder, StringComparison.OrdinalIgnoreCase)))
                {
                    throw new InvalidDataException($"缺少核心目录 {requiredFolder}，文档结构不完整。");
                }
            }
            catch (Exception ex)
            {
                // 验证不通过，删除残次品文件
                if (File.Exists(filePath)) File.Delete(filePath);
                throw new Exception($"生成的文件已损坏，无法正常打开: {ex.Message}", ex);
            }
        }
    }
}
