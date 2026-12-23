using SqlSugar;
using System;
using System.Collections.Concurrent;
using System.Collections.Generic;
using System.Diagnostics;
using System.IO;
using System.IO.Compression;
using System.Linq;
using System.Text;
using System.Text.Encodings.Web;
using System.Text.Json;
using System.Text.Json.Serialization;
using System.Threading;
using System.Threading.Tasks;

namespace Infrastructure.Helpers
{
    /// <summary>
    /// 
    /// </summary>

    public class BatchOfficeConverter
    {
        private readonly string _libreOfficePath;
        private readonly string _rootPath;
        protected ISqlSugarClient _sugarClient;

        // 内存中保存批量任务进度（生产环境也可存入 Redis 或数据库）
        private static readonly ConcurrentDictionary<string, BatchConvertTaskStatus> _tasks = new();

        // 限制同时最多 2 个批量进程，避免多目录并发时磁盘 I/O 堵死
        private static readonly SemaphoreSlim _batchSemaphore = new(2, 2);

        private static readonly JsonSerializerOptions _jsonOptions = new()
        {
            PropertyNameCaseInsensitive = true,
            Encoder = JavaScriptEncoder.UnsafeRelaxedJsonEscaping
        };

        public BatchOfficeConverter(ISqlSugarClient sugarClient) // IWebHostEnvironment env
        {
            _sugarClient = sugarClient;
            //Debug

            // Release 
            _rootPath = @"D:\2025\Q4\10\1015\OpenAuth.Net-main\OpenAuth.WebApi\bin\Debug\net6.0"; // env.ContentRootPath; // 若在 wwwroot 下请改为 env.WebRootPath
            _libreOfficePath = @"C:\Program Files\LibreOffice\program\soffice.exe";  //configuration["LibreOfficePath"] ?? @"D:\LibreOffice\program\soffice.exe";
        }

        /// <summary>
        /// 【推荐】启动后台批量转换任务（毫秒级返回 TaskId，不阻塞 HTTP 请求）
        /// </summary>
        public string StartBackgroundBatch(string jsonArrayString)
        {
            var plm_Db = _sugarClient.AsTenant().GetConnection("PLM");
            var ex_Sql = "   SELECT DISTINCT t.FilePath\r\nFROM taskdetails t\r\nJOIN JSON_TABLE(\r\n    t.FilePath,\r\n    '$[*]' COLUMNS (\r\n        fileName VARCHAR(1000) PATH '$.fileName'\r\n    )\r\n) jt ON jt.fileName LIKE '%.xls'\r\nWHERE JSON_VALID(t.FilePath) = 1  and DataFrom = 0\r\n\r\nand `CreateTime` >= '2026-11-17 01:04:40'\r\n";
            var ge_Result = plm_Db.Ado.SqlQuery<string>(ex_Sql);

            if (ge_Result == null || ge_Result.Count ==0 )
            {
                //获取数据为空
            }


            var allTargetFiles = new List<OfficeFileItem>();
            foreach (var rowJsons in ge_Result)
            {
                if (string.IsNullOrWhiteSpace(rowJsons))
                {
                    continue;
                }

                try
                {
                    var item = JsonSerializer.Deserialize<List<OfficeFileItem>>(rowJsons, _jsonOptions);
                    if (item != null)
                    {
                        // 二次精确过滤

                        allTargetFiles.AddRange(item);
                    }
                }
                catch (Exception ex)
                {
                    // 若某条脏数据
                    continue;
                }

            }

            var distinctFiles = allTargetFiles.GroupBy(x => x.FilePath, StringComparer.OrdinalIgnoreCase).Select(g=>g.First()).ToList();

            if (distinctFiles.Count == 0)
            {

            }

            var items = distinctFiles;
            //var items = JsonSerializer.Deserialize<List<OfficeFileItem>>(jsonArrayString, _jsonOptions)
            //            ?? new List<OfficeFileItem>();

            string taskId = Guid.NewGuid().ToString("N");
            var status = new BatchConvertTaskStatus
            {
                TaskId = taskId,
                TotalCount = items.Count
            };
            _tasks[taskId] = status;

            // 放入后台线程池异步执行，脱离 HTTP 请求生命周期
            _ = Task.Run(async () =>
            {
                try
                {
                    await ExecuteOptimizedBatchAsync(items, status);
                    status.Status = "Completed";
                }
                catch (Exception)
                {
                    status.Status = "Failed";
                }
            });

            return taskId;
        }

        /// <summary>
        /// 查询任务实时进度与最终 JSON 结果
        /// </summary>
        public BatchConvertTaskStatus? GetTaskStatus(string taskId)
        {
            _tasks.TryGetValue(taskId, out var status);
            return status;
        }

        /// <summary>
        /// 核心优化：按【同目录 + 同目标格式】分组，每批最多 30 个文件合并为一次进程调用
        /// </summary>
        private async Task ExecuteOptimizedBatchAsync(List<OfficeFileItem> items, BatchConvertTaskStatus status)
        {
            var validWorkItems = new List<(OfficeFileItem Raw, string FullInput, string CurrentDir, string TargetExt, string ExpectedFullOut, string NewRelPath)>();

            // 1. 预处理与前置校验
            foreach (var item in items)
            {
                var res = new OfficeConvertResultItem { FileName = item.FileName, FilePath = item.FilePath };
                try
                {
                    string normRel = item.FilePath.TrimStart('\\', '/').Replace('/', Path.DirectorySeparatorChar).Replace('\\', Path.DirectorySeparatorChar);
                    string fullIn = Path.GetFullPath(Path.Combine(_rootPath, normRel));

                    if (!fullIn.StartsWith(Path.GetFullPath(_rootPath), StringComparison.OrdinalIgnoreCase))
                        throw new UnauthorizedAccessException("非法路径");

                    if (!File.Exists(fullIn))
                        throw new FileNotFoundException($"文件不存在: {item.FilePath}");

                    string ext = Path.GetExtension(fullIn).ToLower();
                    string targetExt = ext switch
                    {
                        ".doc" => "docx",
                        ".xls" => "xlsx",
                        ".ppt" => "pptx",
                        ".docx" or ".xlsx" or ".pptx" => "",
                        _ => throw new NotSupportedException($"不支持的格式: {ext}")
                    };

                    if (string.IsNullOrEmpty(targetExt))
                    {
                        res.Success = true;
                        res.NewFilePath = item.FilePath;
                        RecordResult(status, res);
                        continue;
                    }

                    string dir = Path.GetDirectoryName(fullIn)!;
                    string nameNoExt = Path.GetFileNameWithoutExtension(fullIn);
                    string fullOut = Path.Combine(dir, $"{nameNoExt}.{targetExt}");
                    string relDir = Path.GetDirectoryName(normRel) ?? "";
                    string newRel = string.IsNullOrEmpty(relDir) ? $"{nameNoExt}.{targetExt}" : $"{relDir}\\{nameNoExt}.{targetExt}";

                    validWorkItems.Add((item, fullIn, dir, targetExt, fullOut, newRel));
                }
                catch (Exception ex)
                {
                    res.Success = false;
                    res.ErrorMessage = ex.Message;
                    RecordResult(status, res);
                }
            }

            // 2. 按【所在文件夹 + 目标格式】分组，大幅减少 LibreOffice 启动次数
            var groups = validWorkItems.GroupBy(x => new { x.CurrentDir, x.TargetExt });

            foreach (var group in groups)
            {
                // 每组按 30 个文件切分一次命令行（防止 Windows 命令行参数超过 32767 字符上限）
                foreach (var chunk in group.Chunk(30))
                {
                    await ProcessChunkInOneProcessAsync(chunk.ToList(), group.Key.CurrentDir, group.Key.TargetExt, status);
                }
            }
        }

        private async Task ProcessChunkInOneProcessAsync(
            List<(OfficeFileItem Raw, string FullInput, string CurrentDir, string TargetExt, string ExpectedFullOut, string NewRelPath)> chunk,
            string currentDir,
            string targetExt,
            BatchConvertTaskStatus status)
        {
            await _batchSemaphore.WaitAsync();
            string tempProfile = Path.Combine(Path.GetTempPath(), $"LO_Batch_{Guid.NewGuid():N}");
            string profileUri = new Uri(tempProfile).AbsoluteUri;

            try
            {
                // 清理已存在的同名旧产物
                foreach (var item in chunk)
                {
                    if (File.Exists(item.ExpectedFullOut)) File.Delete(item.ExpectedFullOut);
                }

                // 将最多 30 个文件路径拼成一行参数，一次性传给 LibreOffice！
                string filesArg = string.Join(" ", chunk.Select(c => $"\"{c.FullInput}\""));

                var startInfo = new ProcessStartInfo
                {
                    FileName = _libreOfficePath,
                    Arguments = $"--headless -env:UserInstallation={profileUri} --convert-to {targetExt} {filesArg} --outdir \"{currentDir}\"",
                    RedirectStandardOutput = true,
                    RedirectStandardError = true,
                    UseShellExecute = false,
                    CreateNoWindow = true
                };

                using var process = Process.Start(startInfo) ?? throw new Exception("无法启动 LibreOffice");
                var stdErrTask = process.StandardError.ReadToEndAsync();

                // 整批给 180 秒超时
                using var cts = new CancellationTokenSource(TimeSpan.FromSeconds(180));
                try
                {
                    await process.WaitForExitAsync(cts.Token);
                }
                catch (OperationCanceledException)
                {
                    try { process.Kill(true); } catch { }
                }

                // 逐个校验该批次中每个文件的生成结果与 OpenXML 完整性
                foreach (var item in chunk)
                {
                    var res = new OfficeConvertResultItem
                    {
                        FileName = item.Raw.FileName,
                        FilePath = item.Raw.FilePath
                    };

                    try
                    {
                        var fi = new FileInfo(item.ExpectedFullOut);
                        if (!fi.Exists || fi.Length == 0)
                            throw new Exception("转换失败：未生成新文件（可能源文件已损坏或加密）。");

                        ValidateOpenXmlFile(item.ExpectedFullOut, targetExt);

                        res.Success = true;
                        res.NewFilePath = item.NewRelPath;
                    }
                    catch (Exception ex)
                    {
                        res.Success = false;
                        res.ErrorMessage = ex.Message;
                    }

                    RecordResult(status, res);
                }
            }
            finally
            {
                _batchSemaphore.Release();
                if (Directory.Exists(tempProfile))
                {
                    try { Directory.Delete(tempProfile, true); } catch { }
                }
            }
        }

        private static void RecordResult(BatchConvertTaskStatus status, OfficeConvertResultItem res)
        {
            lock (status)
            {
                status.Results.Add(res);
                status.ProcessedCount++;
                if (res.Success) status.SuccessCount++;
                else status.FailCount++;
            }
        }

        private static void ValidateOpenXmlFile(string filePath, string expectedExt)
        {
            try
            {
                using var archive = ZipFile.OpenRead(filePath);
                if (!archive.Entries.Any(e => e.FullName.Equals("[Content_Types].xml", StringComparison.OrdinalIgnoreCase)))
                    throw new InvalidDataException("缺少 [Content_Types].xml");

                string requiredFolder = expectedExt switch { "docx" => "word/", "xlsx" => "xl/", "pptx" => "ppt/", _ => "" };
                if (!string.IsNullOrEmpty(requiredFolder) && !archive.Entries.Any(e => e.FullName.StartsWith(requiredFolder, StringComparison.OrdinalIgnoreCase)))
                    throw new InvalidDataException($"缺少核心目录 {requiredFolder}");
            }
            catch (Exception ex)
            {
                if (File.Exists(filePath)) File.Delete(filePath);
                throw new Exception($"文件结构损坏: {ex.Message}");
            }
        }
    }




    // 任务进度跟踪模型
    public class BatchConvertTaskStatus
    {
        public string TaskId { get; set; } = string.Empty;
        public string Status { get; set; } = "Running"; // Running, Completed, Failed
        public int TotalCount { get; set; }
        public int ProcessedCount { get; set; }
        public int SuccessCount { get; set; }
        public int FailCount { get; set; }
        public List<OfficeConvertResultItem> Results { get; set; } = new();
    }

    public class OfficeFileItem
    {
        [JsonPropertyName("fileName")]
        public string FileName { get; set; }= string.Empty;


        [JsonPropertyName("filePath")]
        public string FilePath { get; set; } = string.Empty;
    }

    public class OfficeConvertResultItem : OfficeFileItem
    {
        public bool Success { get; set; }

        public string NewFilePath { get; set; }

        public string ErrorMessage { get; set; }
    }

}
