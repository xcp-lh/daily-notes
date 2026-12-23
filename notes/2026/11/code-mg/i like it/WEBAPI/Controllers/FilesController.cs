
using Infrastructure;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using OpenAuth.App;
using OpenAuth.App.Request;
using OpenAuth.App.Response;
using OpenAuth.Repository.Domain;
using System;
using System.Collections.Generic;
using System.IO;
using System.Threading.Tasks;

namespace OpenAuth.WebApi.Controllers
{
    /// <summary>  文件上传</summary>
    /// <remarks>   yubaolee, 2019-03-08. </remarks>

    [Route("api/[controller]/[action]")]
    [ApiController]
    [ApiExplorerSettings(GroupName = "文件管理_Files")]
    public class FilesController :ControllerBase
    {

        private FileApp _app;

        private readonly IWebHostEnvironment _env;
        // 临时分块存储目录
        private readonly string _tempChunkPath;
        // 最终文件存储目录
        private readonly string _uploadPath;

        public FilesController(
            FileApp app,
            IWebHostEnvironment env)
        {
            _app = app;
            _env = env;
            // 临时分块目录：wwwroot/temp/chunks  _env.WebRootPath这个为null  
            //_tempChunkPath = Path.Combine(_env.WebRootPath, "temp", "chunks");
            _tempChunkPath = Path.Combine(_env.ContentRootPath, "temp", "chunks");
            // 最终文件目录：wwwroot/uploads
            _uploadPath = Path.Combine(_env.ContentRootPath, "uploads");

            // 确保目录存在
            if (!Directory.Exists(_tempChunkPath)) Directory.CreateDirectory(_tempChunkPath);
            if (!Directory.Exists(_uploadPath)) Directory.CreateDirectory(_uploadPath);
        }
        
        /// <summary>
        /// 加载附件列表
        /// </summary>
        [HttpGet]
        public async Task<TableData> Load([FromQuery]QueryFileListReq request)
        {
            return await _app.Load(request);
        }
        
        /// <summary>
        /// 删除附件
        /// </summary>
        /// <param name="ids"></param>
        /// <returns></returns>
        [HttpPost]
        public Response Delete([FromBody]string[] ids)
        {
            var result = new Response();
            try
            {
                _app.Delete(ids);

            }
            catch (Exception ex)
            {
                result.Code = 500;
                result.Message = ex.InnerException?.Message ?? ex.Message;
            }

            return result;
        }

        /// <summary>
        ///  批量上传文件接口
        /// <para>客户端文本框需设置name='files'</para>
        /// </summary>
        /// <param name="files">不能读取文件以外的其他form-data参数</param>
        /// <returns>服务器存储的文件信息</returns>
        [HttpPost]
        [RequestSizeLimit(419430400)]
        [RequestFormLimits(MultipartBodyLengthLimit = 419430400)]
        [AllowAnonymous]
        public async Task<Response<IList<UploadFile>>> Upload(IFormFileCollection files)
        {
            var result = new Response<IList<UploadFile>>();
            try
            {
                if (files == null || files.Count == 0)
                {
                    result.Code = 500;
                    result.Message = "未检测到上传的文件";
                    return result;
                }

                // 定义禁止上传的后缀名黑名单（不区分大小写）
                var forbiddenExtensions = new HashSet<string>(StringComparer.OrdinalIgnoreCase)
        {
            ".doc", ".ppt", ".xls"
        };  // , ".xlsx", ".docx", ".pptx"

                foreach (var file in files)
                {
                    // 1. 校验文件后缀名
                    var ext = Path.GetExtension(file.FileName);
                    if (!string.IsNullOrEmpty(ext) && forbiddenExtensions.Contains(ext))
                    {
                        result.Code = 500;
                        result.Message = $"不允许上传 {ext} 格式的文件（禁止上传 Word、Excel、PPT）";
                        return result;
                    }

                    // 2. 校验文件头魔数（防止用户把 .doc 改名为 .pdf 或 .txt 绕过后缀检查）
                    if (IsForbiddenOfficeFileHeader(file))
                    {
                        result.Code = 500;
                        result.Message = $"文件 [{file.FileName}] 内容疑似为禁止上传的 Office 文档格式";
                        return result;
                    }
                }

                // 校验全部通过后，再执行原有的保存逻辑
                result.Result = await _app.Add(files);
            }
            catch (Exception ex)
            {
                result.Code = 500;
                result.Message = ex.Message;
            }

            return result;
        }

        /// <summary>
        /// 检查文件流头部特征，拦截伪装后缀名的旧版 Office 文件 (doc/xls/ppt)
        /// </summary>
        private bool IsForbiddenOfficeFileHeader(IFormFile file)
        {
            if (file.Length < 4) return false;

            using (var stream = file.OpenReadStream())
            {
                byte[] header = new byte[4];
                int bytesRead = stream.Read(header, 0, 4);

                // 重置流位置，避免影响后续 _app.Add(files) 读取文件流
                if (stream.CanSeek)
                {
                    stream.Position = 0;
                }

                if (bytesRead == 4)
                {
                    // 旧版 Office (doc, xls, ppt) 均采用 OLE2 复合文档格式，文件头固定为 D0 CF 11 E0
                    if (header[0] == 0xD0 && header[1] == 0xCF && header[2] == 0x11 && header[3] == 0xE0)
                    {
                        return true;
                    }
                }
            }
            return false;
        }


        [HttpPost]
        [RequestSizeLimit(419430400)]
        [RequestFormLimits(MultipartBodyLengthLimit = 419430400)]
        [AllowAnonymous]
        public async Task<Response<IList<UploadFile>>> UploadVform3(IFormFileCollection file)
        {
            // 使用vform3的动态表单的文件上传控件 在这个IFormFileCollection 
            var result = new Response<IList<UploadFile>>();
            try
            {
                result.Result = await _app.Add(file);
            }
            catch (Exception ex)
            {
                result.Code = 500;
                result.Message = ex.Message;
            }

            return result;
        }

        #region 新版100MB-400MB单文件上传测试 ，如果不行的话就 前后端 统一改为分片上传 ！！！- -、
        /// <summary>
        /// 兼容普通上传和分块上传的统一接口
        /// </summary>
        [HttpPost]
        [RequestSizeLimit(1228800000)] // 1.2G
        [RequestFormLimits(MultipartBodyLengthLimit = 1228800000)]
        [AllowAnonymous]
        public async Task<IActionResult> UploadBigTest(
            [FromForm] IFormFileCollection files,
            [FromForm] bool isChunk = false, // 是否分块上传
            [FromForm] string fileId = "",   // 文件唯一标识（前端生成）
            [FromForm] int chunkIndex = 0,   // 当前分块序号（从0开始）
            [FromForm] int totalChunks = 0 )  // 总分块数
        {
            // 测试本地调试时 是否进入断点  2025年12月17日10:40:08  ，可以 ， 分片上传还是得写
            var result = new Response<IList<UploadFile>>();
            // ********** 普通上传逻辑（原有逻辑）**********
            if (!isChunk)
            {
                if (files == null || files.Count == 0)
                {
                    return BadRequest("未上传文件");
                }

                foreach (var file in files)
                {
                    var fileName = Path.GetFileName(file.FileName);
                    var filePath = Path.Combine(_uploadPath, fileName);
                    using (var stream = new FileStream(filePath, FileMode.Create))
                    {
                        await file.CopyToAsync(stream);
                    }
                }

                return Ok(new { message = "普通上传成功", count = files.Count });
            }

            // ********** 分块上传逻辑（新增）**********
            if (files.Count == 0)
            {
                return BadRequest("分块文件为空");
            }

            var chunkFile = files[0];
            if (string.IsNullOrEmpty(fileId))
            {
                return BadRequest("文件唯一标识不能为空");
            }

            if (totalChunks <= 0)
            {
                return BadRequest("总分块数不能为0");
            }

            // 新增:判断totalChunks 是否为0，
            // 1. 保存当前分块到临时目录（路径：temp/chunks/{fileId}/{chunkIndex}）
            var fileChunkDir = Path.Combine(_tempChunkPath, fileId);
            if (!Directory.Exists(fileChunkDir)) Directory.CreateDirectory(fileChunkDir);

            var chunkPath = Path.Combine(fileChunkDir, chunkIndex.ToString());
            using (var stream = new FileStream(chunkPath, FileMode.Create))
            {
                await chunkFile.CopyToAsync(stream);
            }

            // 2. 检查是否所有分块都上传完成
            var uploadedChunks = Directory.GetFiles(fileChunkDir).Length;
            if (uploadedChunks == totalChunks)
            {
                // 3. 合并所有分块为完整文件
                var fileName = Path.GetFileName(chunkFile.FileName);
                var finalFilePath = Path.Combine(_uploadPath, fileName);

                // 合并分块
                using (var finalStream = new FileStream(finalFilePath, FileMode.Create))
                {
                    for (int i = 0; i < totalChunks; i++)
                    {
                        var currentChunkPath = Path.Combine(fileChunkDir, i.ToString());
                        using (var chunkStream = new FileStream(currentChunkPath, FileMode.Open))
                        {
                            await chunkStream.CopyToAsync(finalStream);
                        }
                        // 删除已合并的分块
                        System.IO.File.Delete(currentChunkPath);
                    }
                }

                // 删除分块目录
                Directory.Delete(fileChunkDir);

                return Ok(new { message = "分块上传并合并成功", filePath = finalFilePath });
            }

            // 分块上传中，返回当前进度
            return Ok(new { message = "分块上传成功", chunkIndex, progress = uploadedChunks * 100 / totalChunks });
        }
        #endregion

        /// <summary>
        ///  以form-data的形式上传文件
        /// <para>通常用于类似vform上传等功能</para>
        /// </summary>
        /// <param name="formdata">客户端可以带其他参数</param>
        /// <returns>服务器存储的文件信息</returns>
        [HttpPost]
        [AllowAnonymous]
        public async Task<Response<IList<UploadFile>>> UploadWithFormData(IFormCollection formdata)
        {
            var result = new Response<IList<UploadFile>>();
            try
            {
                var files = HttpContext.Request.Form.Files;
                result.Result = await _app.Add(files);
            }
            catch (Exception ex)
            {
                result.Code = 500;
                result.Message = ex.Message;
            }

            return result;
        }

    }
}
