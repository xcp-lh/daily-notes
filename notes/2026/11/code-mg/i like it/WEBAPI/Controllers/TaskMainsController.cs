using Infrastructure;
using Infrastructure.Helpers;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using OpenAuth.App;
using OpenAuth.App.Request;
using OpenAuth.App.Response;
using OpenAuth.Repository.Domain;
using System;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace OpenAuth.WebApi.Controllers
{
    /// <summary>
    /// 任务主表接口
    /// </summary>
    [Route("api/[controller]/[action]")]
    [ApiController]
    [ApiExplorerSettings(GroupName = "任务主表接口_TaskMains")]
    public class TaskMainsController : ControllerBase
    {
        private readonly TaskMainApp _app;

        private readonly BatchOfficeConverter _converter;

        /// <summary>
        /// 
        /// </summary>
        /// <param name="app"></param>
        /// <param name="converter"></param>
        public TaskMainsController(TaskMainApp app, BatchOfficeConverter converter)
        {
            _app = app;
            _converter = converter;
        }

        // 1. 传入 900 条数据的 JSON，立刻返回 taskId（耗时 < 10ms，绝不超时）
        //[HttpPost]
        //public IActionResult StartBatchConvert([FromBody] string jsonFiles)
        //{
        //     jsonFiles = "[{\"fileName\":\"GPTLY-QR-C01-50-测量系统分析计划.xls\",\"filePath\":\"2026\\\\11\\\\17\\\\2026111717135729860241.xls\"}]\r\n[{\"fileName\":\"07-产品试制-GJM011120NMZ.xls\",\"filePath\":\"2026\\\\11\\\\17\\\\2026111716104712570096.xls\"}]\r\n[{\"fileName\":\"07-产品试制-GJM013120NZ_LGM20260107.xls\",\"filePath\":\"2026\\\\11\\\\17\\\\2026111716091454660153.xls\"}]\r\n[{\"fileName\":\"GPTLY-QR-C01-32-PFMEA检查清单-A1.xls\",\"filePath\":\"2026\\\\11\\\\17\\\\2026111711132929000184.xls\"}]\r\n[{\"fileName\":\"GPTLY-QR-C01-32-PFMEA检查清单-A1.xls\",\"filePath\":\"2026\\\\11\\\\17\\\\2026111711035039690110.xls\"}]\r\n[{\"fileName\":\"26407019CNG5_P2.xls\",\"filePath\":\"2026\\\\11\\\\17\\\\2026111710451026750030.xls\"},{\"fileName\":\"73123322CNB5_P1.xls\",\"filePath\":\"2026\\\\11\\\\17\\\\2026111710451027740026.xls\"}]\r\n[{\"fileName\":\"GJM085075NZGPTLY-QR-C01-31-PFMEA-A1.xls\",\"filePath\":\"2026\\\\11\\\\17\\\\2026111710063131820141.xls\"}]";
        //    string taskId = _converter.StartBackgroundBatch(jsonFiles);
        //    return Ok(new { taskId, message = "批量转换任务已在后台启动" });
        //}

        ////// 2. 前端或定时任务轮询此接口，查看当前转换了多少条（如 450/900），完成后拿到完整新路径 JSON
        //[HttpGet("batch-status/{taskId}")]
        //public IActionResult GetBatchStatus(string taskId)
        //{
        //    var status = _converter.GetTaskStatus(taskId);
        //    if (status == null) return NotFound("任务不存在");
        //    return Ok(status);
        //}

        #region 任务信息
        /// <summary>
        //获取详情
        /// </summary>
        /// <param name="id"></param>
        /// <returns></returns>
        [HttpGet]
        public async Task<Response<TaskMain>> Get(string id)
        {
            var result = new Response<TaskMain>();
            try
            {
                //result.Result = _app.Get(id);
                //var input = "D:\\download\\2026111009395392430094.xls";
                //var output = "D:\\download\\2026111009395392430094.xlsx";  //这样传参调试没问题。 

                //var input = "D:\\download\\2026111316313624380067.doc";
                //var output = "D:\\download\\2026111316313624380067.docx";  //这样传参调试没问题。 


                //var input = "D:\\download\\2026091411080430420247.ppt";
                //var output = "D:\\download\\2026091411080430420247.pptx";  //这样传参调试没问题。 
                //await SafeOfficeConverter.ConvertAndVerifyAsync(input, output);
                #region 调试 2026年11月25日17:19:25 

                //var jsonFiles = "[{\"fileName\":\"GPTLY-QR-C01-50-测量系统分析计划.xls\",\"filePath\":\"2026\\\\11\\\\17\\\\2026111717135729860241.xls\"}]";
                //// 单个的可以 ，看看多条数据如何传入参数并
                //string taskId = _converter.StartBackgroundBatch(jsonFiles); 
                #endregion

                result.Result = await _app.GetTaskDetailAsync(id);
            }
            catch (Exception ex)
            {
                result.Code = 500;
                result.Message = ex.InnerException?.Message ?? ex.Message;
            }

            return result;
        }

        /// <summary>
        /// 添加任务
        /// </summary>
        /// <param name="obj"></param>
        /// <returns></returns>
        [HttpPost]
        public Response AddTask(AddOrUpdateTaskMainReq obj)
        {
            var result = new Response();
            try
            {
                _app.AddTask(obj);

            }
            catch (Exception ex)
            {
                result.Code = 500;
                result.Message = ex.InnerException?.Message ?? ex.Message;
            }

            return result;
        }

        /// <summary>
        /// 产品统计- simple save 
        /// </summary>
        /// <param name="obj"></param>
        /// <returns></returns>
        [HttpPost]
        public async Task<Response> SaveProductReport(SaveProductReportReq obj)
        {
            var result = new Response();
            try
            {
                await _app.SaveProductReport(obj);

            }
            catch (Exception ex)
            {
                result.Code = 500;
                result.Message = ex.InnerException?.Message ?? ex.Message;
            }

            return result;
        }

        [HttpGet]
        public async Task<TableData> GetProductReportById([FromQuery] SaveProductReportReq request)
        {
            //return await _app.GetMesBaseLotNoList(request);
            return await _app.GetProductReportById(request);
        }


        /// <summary>
        /// 用于提供给OA流程结束(准确来讲是 流程审批通过后 调用
        /// </summary>
        /// <param name="obj"></param>
        /// <returns></returns>
        [HttpPost]
        [AllowAnonymous]
        public Response AddTaskCore(AddOrUpdateTaskMainReq obj)  // AddTaskCoreReq obj
        {
            var result = new Response();
            try
            {
                #region debug ===测试一下 ,2025年11月21日16:45:50  
                //var jsonStr = "{\"project_name\":\"极光下自己测试\",\"project_type\":2,\"responsible_dept\":\"3\",
                //\"pre_product_name\":\"3\",\"budget\":\"3\",\"application_code\":\"RWS-2511004\",\"application_date\":\"2025-11-22T00:00:00\",
                //\"leader\":\"2\",\"pre_product_model\":\"2\",\"required_quantity\":\"2\",\"main_tasks_division\":\"2\",\"test_purpose\":\"5\",
                //\"current_conditions_measures\":\"5\",\"expected_benefits\":\"5\",\"Id\":\"1763716841820A\",
                //\"org_id\":\"c36e43df-3a99-45da-80d9-3ac5d24f4014\",\"required_date\":\"2025-11-21T00:00:00\",
                //\"completed_date\":\"2025-12-13\",\"dept_countersign\":[\"7bafaa58-3e1a-47f1-9b59-1c5b772a87fb\",
                //\"d032887f-b1a4-44a4-a3ae-2dc3720c4066\",\"9cd918bf-28bc-44de-8e07-23cacbb67f42\",
                //\"50a980f0-ff32-454c-a0ec-1f0e9ae8b0bf\",\"c26f1415-1c5b-493a-bdf5-216971708cd2\",
                //\"60c8de63-0433-4d6b-9f9a-f4344bbd680d\",\"e243bce3-3d8e-4331-b5cf-52508b96b8b2\"],
                //\"researchAndDev_person\":[\"LY001012\"],\"production_person\":[\"LY001081\"],
                //\"finance_person\":[\"LY001073\"],\"process_integration_person\":[\"LY001098\"],
                //\"purchase_person\":[\"LY001042\",\"LY000358\"],\"quality_person\":[\"LY000946\"],
                //\"process_person\":[\"LY000903\",\"LY000948\"],\"prepared_by\":\"彭杏灿\",
                //\"approve\":\"陈总\",\"project_id\":\"5ba8db7f-269f-4890-8848-30aec2e0e1fd\",\"parent_id\":\"5ba8db7f-269f-4890-8848-30aec2e0e1fd\",\"create_id\":\"LY001102\",\"review\":\"LY000166,LY000181,BJ000031,LY000291,BJ000028,BJ000006,LY000148,LY000150,LY000260,LY000259\"}\r\n";

                //obj.FrmData = jsonStr;
                #endregion
                _app.AddTaskCore(obj);
                result.Message = "OK "; //OK  No Problem

            }
            catch (Exception ex)
            //由于在协助部门会签这里  各部门领导会选择 责任人会签 ，业务他们要求多选：
            {
                result.Code = 500;

                result.Message = ex.InnerException?.Message ?? ex.Message;
            }

            return result;
        }


        /// <summary>
        /// 修改任务
        /// </summary>
        /// <param name="obj"></param>
        /// <returns></returns>
        [HttpPost]
        public Response UpdateTask(AddOrUpdateTaskMainReq obj)
        {
            var result = new Response();
            try
            {
                _app.UpdateTask(obj);
            }
            catch (Exception ex)
            {
                result.Code = 500;
                result.Message = ex.InnerException?.Message ?? ex.Message;
            }
            return result;
        }

        /// <summary>
        /// 任务分配--编辑项目
        /// </summary>
        /// <param name="obj"></param>
        /// <returns></returns>

        [HttpPost]
        public Response MainUpdateTask(MainUpdateTaskReq obj)
        {
            var result = new Response();
            try
            {
                _app.MainUpdateTask(obj);
            }
            catch (Exception ex)
            {
                result.Code = 500;
                result.Message = ex.InnerException?.Message ?? ex.Message;
            }
            return result;
        }

        /// <summary>
        /// 删除任务
        /// </summary>
        /// <param name="ids"></param>
        /// <returns></returns>
        [HttpPost]
        public Response DeleteTask([FromBody] string[] ids)
        {
            var result = new Response();
            try
            {
                _app.DeleteTask(ids);
            }
            catch (Exception ex)
            {
                result.Code = 500;
                result.Message = ex.InnerException?.Message ?? ex.Message;
            }
            return result;
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="ids"></param>
        /// <returns></returns>
        [HttpPost]
        public Response DeleteGreenTask([FromBody] string[] ids)
        {
            var result = new Response();
            try
            {
                _app.DeleteGreenTask(ids);
            }
            catch (Exception ex)
            {
                result.Code = 500;
                result.Message = ex.InnerException?.Message ?? ex.Message;
            }
            return result;
        }

        /// <summary>
        ///  获取MES的批号 、 今日过站数 、今日过站总时长 2025年10月11日14:52:02
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        [HttpGet]
        public async Task<TableData> GetMesBaseLotNoList([FromQuery] QueryTaskMainListReq request)
        {
            //return await _app.GetMesBaseLotNoList(request);

            return await _app.NewGetMesBaseLotNoList(request);
            
        }


        /// <summary>
        /// 根据批号获取作业站数据
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        [HttpGet]
        public async Task<TableData> GetMesJobByLotNo([FromQuery] GetMesJobByLotNoReq request)
        {
            return await _app.GetMesJobByLotNo(request);

        }



        [HttpGet]
        public async Task<TableData> GetOrgUserById([FromQuery] AddOrUpdateTaskMainReq obj)
        {
               return await _app.GetOrgUserById(obj);

        }
        /// <summary>
        /// 获取MES产品基本 资料 2025年9月29日09:33:34 
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        [HttpGet]
        public async Task<TableData> GetMesProductBasisList([FromQuery] QueryTaskMainListReq request)
        {
            return await _app.GetMesProductBasisList(request);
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
        /// 批量删除
        /// </summary>
        [HttpPost]
        public Response Delete([FromBody] string[] ids)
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


        [HttpPost]
        public async Task<Response> RecursionApproval([FromBody] QueryApproveTaskReq input)
        //  public async Task<Response> RecursionApproval([FromBody] string[] ids)
        {
            var result = new Response();

            try
            {
                 await _app.RecursionApproval(input);

            }
            catch (Exception ex)
            {
                result.Code = 500;
                result.Message = ex.InnerException?.Message ?? ex.Message;

               
            }
              return result;
        }
        #endregion

        #region  统计分析 
        /// <summary>
        /// 获取任务主表状态分组统计
        /// </summary>
        /// <returns></returns>
        [HttpGet]
        public async Task<Response<List<TaskMainGroupByStatusResponse>>> GetTaskMainGroupByTaskStatusAsync()
        {
            var result = new Response<List<TaskMainGroupByStatusResponse>>();
            try
            {
                result.Result = await _app.GetTaskMainGroupByTaskStatusAsync();
            }
            catch (Exception ex)
            {
                result.Code = 500;
                result.Message = ex.InnerException?.Message ?? ex.Message;
            }
            return result;
        }

        #endregion

        #region 任务分派、工作汇报、个人任务清单、任务审批、任务日志、任务提交记录
        /// <summary>
        /// 分派任务
        /// </summary>
        /// <param name="obj"></param>
        /// <returns></returns>
        [HttpPost]
        public Response AssignTask(QueryAssignTaskReq obj)
        {
            var result = new Response();
            try
            {
                _app.AssignTask(obj);
            }
            catch (Exception ex)
            {
                result.Code = 500;
                result.Message = ex.InnerException?.Message ?? ex.Message;
            }
            return result;
        }

        /// <summary>
        /// 工作汇报
        /// </summary>
        /// <param name="obj"></param>
        /// <returns></returns>
        [HttpPost]
        public Response WorkReport(QueryReportTaskReq obj)
        {
            var result = new Response();
            try
            {
                _app.WorkReport(obj);
            }
            catch (Exception ex)
            {
                result.Code = 500;
                result.Message = ex.InnerException?.Message ?? ex.Message;
            }
            return result;
        }
        
        /// <summary>
        /// 个人任务清单
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        [HttpGet]
        public async Task<TableData> PersonalTaskList([FromQuery] QueryTaskMainListReq request)
        {
            return await _app.PersonalTaskList(request);
        }
       
        /// <summary>
        /// 获取任务日志
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        [HttpGet]
        public async Task<TableData> GetTaskLog([FromQuery] QueryTaskLogListReq request)
        {
            return await _app.GetTaskLog(request);
        }
       
        /// <summary>
        /// 获取任务提交记录  || 获取工作汇报提交记录 
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        [HttpGet]
        public async Task<TableData> GetTaskSubmitLog([FromQuery] QueryTaskLogListReq request)
        {
            return await _app.GetTaskSubmitLog(request);
        }

        [HttpGet]
        public async Task<TableData> GetTaskLogById([FromQuery] QueryTaskLogListReq request)
        {
            return await _app.GetTaskLogByTaskId(request);
        }

        #endregion

        #region 任务审批
        /// <summary>
        /// 任务审批（ApproveStatus 1:通过 0:不通过）
        /// </summary>
        /// <param name="obj"></param>
        /// <returns></returns>
        [HttpPost]
        public async Task<Response> ApproveTask(QueryApproveTaskReq obj)
        {
            var result = new Response();
            try
            {
                await _app.ApproveTask(obj);
            }
            catch (Exception ex)
            {
                result.Code = 500;
                result.Message = ex.InnerException?.Message ?? ex.Message;
            }
            return result;
        }


        /// <summary>
        /// 获取待审批任务 2026年2月27日09:47:49  改成和项目审批的逻辑一样
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        [HttpGet]
        public async Task<TableData> GetApproveTaskList([FromQuery] QueryTaskMainListReq request)
        {
            return await _app.GetApproveTaskList(request);
        }


        /// <summary>
        /// 获取所有待审核任务 2026年7月21日11:22:08
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        [HttpGet]
        public async Task<TableData> GetAllApproveTask([FromQuery] QueryTaskMainListReq request)
        {
            return await _app.GetAllApproveTask(request);
        }

        /// <summary>
        /// 获取所有已处理的任务 2026年7月21日17:37:14 
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        [HttpGet]
        public async Task<TableData> GetAllProcessedTask([FromQuery] QueryTaskMainListReq request)
        {
            return await _app.GetAllProcessedTask(request);
        }


        /// <summary>
        ///    This is perfect for me 
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        [HttpGet]
        public async Task<TableData> GetPerfectProcessedTask([FromQuery] QueryTaskMainListReq request)
        {
            return await _app.GetPerfectProcessedTask(request);
        }

        #endregion


        /// <summary>
        /// 统计工时
        /// </summary>
        /// <returns></returns>
        [HttpGet]
        public async Task<Response<List<WorkingHoursSummaryResp>>> GetWorkingHoursSummaryAsync([FromQuery] QueryTaskLogListReq request)
        {
            var result = new Response<List<WorkingHoursSummaryResp>>();
            try
            {
                result.Result = await _app.GetWorkingHoursSummaryAsync(request);
            }
            catch (Exception ex)
            {
                result.Code = 500;
                result.Message = ex.InnerException?.Message ?? ex.Message;
            }
            return result;
        }


        [HttpGet]
        public async Task<Response<List<UserWorkingHoursChartResp>>> GetCurrentUserWorkingHours([FromQuery] QueryTaskLogListReq request)
        {
            var result = new Response<List<UserWorkingHoursChartResp>>();
            try
            {
                result.Result = await _app.GetCurrentUserWorkingHours(request);
            }
            catch (Exception ex)
            {
                result.Code = 500;
                result.Message = ex.InnerException?.Message ?? ex.Message;
            }
            return result;
        }


        /// <summary>
        /// MES获取全部设备数据
        /// </summary>
        /// <param name="queryTaskLogListReq"></param>
        /// <returns></returns>
        [HttpGet]
        public async Task<Response<List<TblopbasisDto>>> LoadEquipmentOwnerList([FromQuery] QueryTaskLogListReq queryTaskLogListReq)
        {
            var result = new Response<List<TblopbasisDto>>();
            try
            {
                result.Result = await _app.LoadEquipmentOwnerList(queryTaskLogListReq);
            }
            catch (Exception ex)
            {
                result.Code = 500;
                result.Message = ex.InnerException?.Message ?? ex.Message;
            }
            return result;
        }

        [HttpGet]
        public async Task<Response<List<LotNoListResp>>> GetUserOpNameList([FromQuery] QueryTaskLogListReq queryTaskLogListReq)
        {
            var result = new Response<List<LotNoListResp>>();
            try
            {
                result.Result = await _app.GetUserOpNameList(queryTaskLogListReq);
            }
            catch (Exception ex)
            {
                result.Code = 500;
                result.Message = ex.InnerException?.Message ?? ex.Message;
            }
            return result;
        }

        /// <summary>
        /// 根据批号查询作业明细
        /// </summary>
        /// <param name="queryTaskLogListReq"></param>
        /// <returns></returns>
        [HttpGet]
        public async Task<Response<List<OPDetailResp>>> GetUserOpDetailList([FromQuery] QueryTaskLogListReq queryTaskLogListReq)
        {
            var result = new Response<List<OPDetailResp>>();
            try
            {
                result.Result = await _app.GetUserOpDetailList(queryTaskLogListReq);
            }
            catch (Exception ex)
            {
                result.Code = 500;
                result.Message = ex.InnerException?.Message ?? ex.Message;
            }
            return result;
        }


        [HttpGet]
        public async Task<Response<List<string>>> GetCurrentLevel([FromQuery] QueryTaskLogListReq queryTaskLogListReq)
        {
            var result = new Response<List<string>>();
            try
            {
                result.Result = await _app.GetCurrentLevel(queryTaskLogListReq);
            }
            catch (Exception ex)
            {
                result.Code = 500;
                result.Message = ex.InnerException?.Message ?? ex.Message;
            }
            return result;
        }

        [HttpGet]
        public async Task<Response<List<string>>> GetDiodeCurrentLevel([FromQuery] QueryTaskLogListReq queryTaskLogListReq)
        {
            var result = new Response<List<string>>();
            try
            {
                result.Result = await _app.GetDiodeCurrentLevel(queryTaskLogListReq);
            }
            catch (Exception ex)
            {
                result.Code = 500;
                result.Message = ex.InnerException?.Message ?? ex.Message;
            }
            return result;
        }


        /// <summary>
        /// 项目销售信息
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        [HttpGet]
        public async Task<TableData> GetProjectSalesInfoList([FromQuery] QueryProjectListReq request)
        {
            return await _app.GetProjectSalesInfoList(request);
        }

        /// <summary>
        /// 根据项目编号查询ERP项目销售明细
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        [HttpGet]
        public async Task<TableData> GetProjectSalesDetail([FromQuery] QueryProjectListReq request)
        {
            return await _app.GetProjectSalesDetail(request);
        }
        
    }
}
