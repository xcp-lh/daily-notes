using Infrastructure;
using Infrastructure.Extensions;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using OpenAuth.App;
using OpenAuth.App.ProcessTrialTaskApp;
using OpenAuth.App.ProcessTrialTaskApp.Request;
using OpenAuth.App.Request;
using OpenAuth.App.Response;
using OpenAuth.Repository.Domain;
using System;
using System.Linq;
using System.Threading.Tasks;

namespace OpenAuth.WebApi.Controllers
{
    [Route("api/[controller]/[action]")]
    [ApiController]
    [ApiExplorerSettings(GroupName = "工艺试验任务书接口_ProcessTrialTask")]
    public class ProcessTrialTaskController : ControllerBase
    {

        private readonly ProcessTrialTaskApp _app;

        /// <summary>
        /// 
        /// </summary>
        /// <param name="app"></param>
        public ProcessTrialTaskController(ProcessTrialTaskApp app)
        {
            _app = app;
        }

        /// <summary>
        /// 获取详情
        /// </summary>
        /// <param name="id"></param>
        /// <returns></returns>
        [HttpGet]
        public Response<ProcessTrialTask> Get(string id)
        {
            var result = new Response<ProcessTrialTask>();
            try
            {
                result.Result = _app.Get(id);
            }
            catch (Exception ex)
            {
                result.Code = 500;
                result.Message = ex.InnerException?.Message ?? ex.Message;
            }

            return result;
        }

        /// <summary>
        /// 前端调用此接口获取自动生成的编号
        /// </summary>
        /// <returns></returns>
        [HttpGet]
        [AllowAnonymous]
        public async Task<Response<string>> GenerateTaskNo()
        {
            var result = new Response<string>();
            try
            {

                result.Result = await _app.GenerateTaskNoAsync();
                result.Code = 200;

            }
            catch (Exception ex)
            {
                result.Code = 500;
                result.Message = ex.InnerException?.Message ?? ex.Message;
            }

            return result;
        }

        /// <summary>
        /// 停滞批次列表
        /// </summary>
        /// <returns></returns>
        [HttpGet]
        public async Task<Response<TableData>> GetWaitStayList([FromQuery] GetWaitStayListResp input)
        {
            var result = new Response<TableData>();
            try
            {
                result.Result = await _app.GetWaitStayListAsync(input);

            }
            catch (Exception ex)
            {
                result.Code = 500;
                result.Message = ex.InnerException?.Message ?? ex.Message;
            }

            return result;
        }

        /// <summary>
        /// 根据批号修改停滞原因
        /// </summary>
        /// <param name="updateWaitByLotNo"></param>
        /// <returns></returns>
        [HttpPost]
        public async Task<Response<bool>> UpdateWaitByLotNo(UpdateWaitByLotNo updateWaitByLotNo)
        {
            var result = new Response<bool>();
            try
            {
                result.Result = await _app.UpdateWaitByLotNo(updateWaitByLotNo);

            }
            catch (Exception ex)
            {
                result.Code = 500;
                result.Message = ex.InnerException?.Message ?? ex.Message;
            }

            return result;
        }


        

        /// <summary>
        /// 添加
        /// </summary>
        /// <param name="obj"></param>
        /// <returns></returns>
        [HttpPost]
        public async Task<Response> AddCore([FromBody] AddFlowInstanceReq obj)
        {
            var result = new Response();
            try
            {
                if (string.IsNullOrWhiteSpace(obj.FrmData))
                {
                    result.Code = 500;
                    result.Message = "业务表单数据为空";
                    return result;
                }
                // 获取 Authorization Header
                var authHeader = Request.Headers["Authorization"].FirstOrDefault();

                // 解析 Bearer Token
                if (!string.IsNullOrEmpty(authHeader) && authHeader.StartsWith("Bearer "))
                {
                    var token = authHeader.Substring("Bearer ".Length).Trim();
                    
                    //Console.WriteLine( $"{DateTime.Now}===>我拿到access_token了吗  ：：{token}");
                    // 可以在此使用 token 做鉴权、日志记录等操作

                    var isResponse = await _app.Add(obj , token);
                    if (!isResponse)
                    {
                        result.Code = 500;
                        result.Message = "服务器内部错误";
                    }
                }
                else
                {
                    result.Code = 500;
                    result.Message = "accesstoken 为空";
                    return result;
                }

            }
            catch (Exception ex)
            {
                result.Code = 500;
                result.Message = ex.InnerException?.Message ?? ex.Message;
            }

            return result;
        }


        /// <summary>
        /// 修改
        /// </summary>
        /// <param name="obj"></param>
        /// <returns></returns>
        [HttpPost]
        public async Task<Response> UpdateCore([FromBody] AddFlowInstanceReq obj)
        {
            var result = new Response();
            try
            {
                await _app.UpdateCore(obj);

            }
            catch (Exception ex)
            {
                result.Code = 500;
                result.Message = ex.InnerException?.Message ?? ex.Message;
            }

            return result;
        }

        /// <summary>
        /// 修改
        /// </summary>
        /// <param name="obj"></param>
        /// <returns></returns>
        [HttpPost]
        public Response Update(AddOrUpdateProcessTrialTaskReq obj)
        {
            var result = new Response();
            try
            {
                _app.Update(obj);

            }
            catch (Exception ex)
            {
                result.Code = 500;
                result.Message = ex.InnerException?.Message ?? ex.Message;
            }

            return result;
        }

        /// <summary>
        /// 加载列表
        /// </summary>
        [HttpGet]
        public async Task<TableData> Load([FromQuery] QueryTaskMainListReq request)
        {

            return await _app.Load(request);
        }

        /// <summary>
        ///   新的 包含表格
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        [HttpGet]
        public async Task<TableData> LoadByMe([FromQuery] QueryTaskMainListReq request)
        {

            return await _app.LoadByMe(request);
        }


        /// <summary>
        ///   旧的
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        [HttpGet]
        public async Task<TableData> LoadByMe2([FromQuery] QueryTaskMainListReq request)
        {

            return await _app.LoadByMe2(request);
        }


        /// <summary>
        /// 批量删除
        /// </summary>
        [HttpPost]
        public async Task<Response> DeleteCore([FromBody] string[] ids)
        {
            var result = new Response();
            try
            {
                await _app.DeleteAll(ids);

            }
            catch (Exception ex)
            {
                result.Code = 500;
                result.Message = ex.InnerException?.Message ?? ex.Message;
            }

            return result;
        }

    }
}
