using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Logging;
using System;
using System.Diagnostics;
using System.Text;
using System.Text.RegularExpressions;
using System.Threading;
using System.Threading.Tasks;

namespace OpenAuth.WebApi.Controllers
{
    //[Authorize(Policy = "WindowsOnly")]
    [Route("api/[controller]")]
    [ApiController]
    public class TestController : ControllerBase
    {
        private ILogger _logger;
        public TestController(ILogger<CheckController> logger)
        {
            _logger = logger;

        }

        // 正则表达式：匹配 "win10账号:XXX--win10设备:XXX" 格式，提取两个值
        private static readonly Regex _deviceInfoRegex = new Regex(
            @"win10账号:(?<UserName>[^--]+)--win10设备:(?<MachineName>.+)",
            RegexOptions.Compiled | RegexOptions.IgnoreCase
        );

        [HttpPost("get-win-info")]
        [AllowAnonymous]
        public async Task<IActionResult> GetWinInfo([FromForm] string exePath)
        {
            // 这是浏览器访问文件的格式
            //file://192.168.2.169/%E6%B5%8F%E9%98%B3%E6%B3%B0%E7%A7%91/GetWinUserProject.exe

            // 1. 基础校验
            //if (!System.IO.File.Exists(exePath) || !exePath.EndsWith(".exe", StringComparison.OrdinalIgnoreCase))
            //{
            //    return BadRequest("EXE文件不存在或路径非法");
            //}

            exePath = @"\\192.168.2.169\i\GetWinUserProject.exe";

            Process process = null;
            CancellationTokenSource cts = null;
            try
            {
                // 2. 配置进程参数（核心：开启输出重定向）
                var psi = new ProcessStartInfo
                {
                    FileName = exePath,
                    UseShellExecute = false,
                    CreateNoWindow = true,
                    RedirectStandardOutput = true,
                    RedirectStandardError = true,
                    // key :读取编码匹配EXE的输出编码（GBK）
                    StandardOutputEncoding = Encoding.UTF8, // 避免中文用户名乱码
                    StandardErrorEncoding = Encoding.UTF8
                    //StandardOutputEncoding = Encoding.GetEncoding("GBK"), //Encoding.UTF8, // 避免中文用户名乱码
                    //StandardErrorEncoding = Encoding.GetEncoding("GBK") //Encoding.UTF8
                };

                // 3. 启动并捕获输出
                process = new Process { StartInfo = psi };
                process.Start();

                // 异步读取输出（短耗时EXE，读取极快）
                var outputTask = process.StandardOutput.ReadToEndAsync();
                var errorTask = process.StandardError.ReadToEndAsync();

                // 等待进程退出（超时1秒，足够覆盖500ms的EXE）
                //var ss = TimeSpan.FromSeconds(1);

                //
                #region 关键修正点说明
                // 1. 创建令牌源，设置1秒超时 （超时后自动触发)
                 cts = new CancellationTokenSource(TimeSpan.FromSeconds(1));
                #endregion

                //process.WaitForExitAsync
                //  var isExited =       await process.WaitForExitAsync(cts.Token);
                // 2. 传递令牌到
                try
                {
                    await process.WaitForExitAsync(cts.Token);
                }
                catch (OperationCanceledException)
                {
                    process.Kill();//杀死超时的进程，释放字眼
                    var exeErrors = await errorTask;
                    return StatusCode(500, new { Message = "EXE执行超时", Error = exeErrors });
                }

                var exeOutput = await outputTask;
                var exeError = await errorTask;

                //// 4. 校验执行状态
                //if (!isExited)
                //{
                //    return StatusCode(500, new { Message = "EXE执行超时", Error = exeError });
                //}
                if (process.ExitCode != 0)
                {
                    return StatusCode(500, new { Message = "EXE执行失败", ExitCode = process.ExitCode, Error = exeError });
                }
                if (string.IsNullOrWhiteSpace(exeOutput))
                {
                    return StatusCode(500, new { Message = "EXE无标准输出", Error = exeError });
                }

                // 5. 解析输出，提取账号/设备名
                var match = _deviceInfoRegex.Match(exeOutput);
                if (!match.Success)
                {
                    return StatusCode(500, new
                    {
                        Message = "EXE输出格式异常，无法解析",
                        RawOutput = exeOutput
                    });
                }

                // 6. 提取目标值并返回结构化结果
                var result = new
                {
                    Success = true,
                    UserName = match.Groups["UserName"].Value.Trim(), // Windows账号
                    MachineName = match.Groups["MachineName"].Value.Trim(), // 设备名
                    RawOutput = exeOutput // 可选：返回原始输出，便于排查
                };

                return Ok(result);
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { Message = "执行异常", Error = ex.Message });
            }
        }

        //    [Authorize(Policy = "WindowsOnly")]
        //    [HttpGet("GetWinUser")]
        //    public IActionResult GetWinUser()
        //    {
        //        var str = User.Identity?.Name;
        //        var type = User.Identity?.AuthenticationType;
        //        _logger.LogInformation($"{DateTime.Now}=>>>TestCA===>{str}--{type}");


        //        //var winStr = Environment.UserName;
        //        return Ok(User.Identity.Name);
        //    }
    }

}
