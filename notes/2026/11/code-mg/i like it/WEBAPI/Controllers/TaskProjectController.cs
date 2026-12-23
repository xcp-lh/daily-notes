using Infrastructure;
using Microsoft.AspNetCore.Mvc;
using OpenAuth.App;
using OpenAuth.App.ProcessTrialTaskApp.Request;
using OpenAuth.App.Request;
using OpenAuth.App.Response;
using OpenAuth.Repository.Domain;
using System;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace OpenAuth.WebApi.Controllers
{
    /// <summary>
    /// 项目信息接口
    /// </summary>
    [Route("api/[controller]/[action]")]
    [ApiController]
    [ApiExplorerSettings(GroupName = "项目信息接口_TaskProgect")]
    public class TaskProjectController : ControllerBase
    {
        private readonly TaskProgectApp _app;
        public TaskProjectController(TaskProgectApp app)
        {
            _app = app;
        }
        /// <summary>
        /// 获取所有项目列表
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        [HttpGet]
        public async Task<TableData> GetProjectList([FromQuery] QueryProjectListReq request)
        {
            if (request.AllDataFlag == "10")
            {
                //甘特图界面优化返回字段 【减少用户查询时间 】

            }
            return await _app.GetProjectListAsync(request);
        }


        [HttpGet]
        public async Task<TableData> GetUnApprovedProList([FromQuery] QueryProjectListReq request)
        {
            return await _app.GetUnApprovedProList(request);
        }

        /// <summary>
        ///  获取负责人项目
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        [HttpGet]
        public async Task<TableData> GetMyProjectList([FromQuery] QueryProjectListReq request)
        {
            return await _app.GetMyProjectList(request);
        }


        /// <summary>
        /// 2026年8月23日10:35:46
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        [HttpGet]
        public async Task<TableData> GetIndexProjectList([FromQuery] QueryProjectListReq request)
        {
            return await _app.GetIndexProjectList(request);
        }


        /// <summary>
        /// 上传后被驳回的项目
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        [HttpGet]
        public async Task<TableData> GetMyRejectedList([FromQuery] QueryProjectListReq request)
        {
            return await _app.GetMyRejectedList(request);
        }

        /// <summary>
        ///  工艺执行进度管理-项目管理
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        [HttpGet]
        public async Task<TableData> GetProcessProjectList([FromQuery] QueryProjectListReq request)
        {
            return await _app.GetProcessProjectListAsync(request);
        }

        [HttpGet]
        public async Task<TableData> GetErpProjectList([FromQuery] QueryProjectListReq request)
        {
            return await _app.GetErpProjectListAsync(request);
        }



        /// <summary>
        /// 
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        [HttpGet]
        public async Task<TableData> GetProjectSatistics([FromQuery] QueryProjectListReq request)
        {
            return await _app.GetProjectSatistics(request);
        }


        /// <summary>
        /// 只查工艺的。
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        [HttpGet]
        public async Task<TableData> GetProcessProjectSatistics([FromQuery] QueryProjectListReq request)
        {
            return await _app.GetProcessProjectSatistics(request);
        }
        
        //
        /// <summary>
        /// 用于项目管理页面 New
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        [HttpGet]
        public async Task<TableData> GetProjectListTest([FromQuery] QueryProjectListReq request)
        {
            return await _app.GetProjectListTestAsync(request);
        }

        /// <summary>
        /// 获取指定项目及子任务
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        [HttpGet]
        public async Task<TableData> GetProjectTasks([FromQuery] QueryTaskMainListReq request)
        {
            return await _app.GetProjectTasksAsync(request);
        }

        /// <summary>
        /// 获取责任人为当前用户的项目列表及子任务
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        [HttpGet]
        public async Task<TableData> GetProjectListByUser([FromQuery] QueryProjectListReq request)
        {
            return await _app.GetProjectListByUserAsync(request);
        }



        /// <summary>
        /// 获取所有项目及其子任务
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        [HttpGet]
        public async Task<TableData> GetAllProjectTasks([FromQuery] QueryProjectListReq request)
        {
            return await _app.GetAllProjectTasks(request);
        }

        /// <summary>
        /// 获取责任人为当前用户的项目列表及子任务（去掉分页返回树形结构数据）
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        [HttpGet]
        public async Task<TableData> GetProjectListByUserToTree([FromQuery] QueryProjectListReq request)
        {
            return await _app.GetProjectListByUserToTree(request);
        }


        /// <summary>
        /// 划分阶段也是 || 任务分配接口 -与工作汇报接口 先单独独立出来
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        [HttpGet]
        public async Task<TableData> NewGetProjectListByUserToTree([FromQuery] QueryProjectListReq request)
        {
            return await _app.NewGetProjectListByUserToTree(request);
        }


        /// <summary>
        /// 参考 我写的这个接口 : GetTaskEditorList  (不全部返回根节点数据) ，只返一级一级 然后处理   2026年1月27日10:59:12
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>

        [HttpGet]
        public async Task<TableData> GetWorkReportTaskByTeam([FromQuery] QueryTeamInput request)
        {
            return await _app.GetWorkReportTaskByTeam(request);
        }

        /// <summary>
        /// 新版任务编辑  2025年11月17日09:49:28   管理负责人，需要看到所有的 ，还需要解决树状表格打卡 慢的问题。
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        [HttpGet]
        public async Task<TableData> GetTaskEditorList([FromQuery] GetTaskEditorListReq request)
        {
            return await _app.NewTaskEditorList(request);
        }

        /// <summary>
        /// 新增项目审批列表逻辑 2026年2月5日16:43:16
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        [HttpGet]
        public async Task<TableData> GetTopProjectList([FromQuery] GetTaskEditorListReq request)
        {
            return await _app.GetTopProjectList(request);
        }

        /// <summary>
        ///  用于 VXE-Table的整体测试 
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        [HttpGet]
        public async Task<TableData> GetTaskEditorList2([FromQuery] GetTaskEditorListReq request)
        {
            return await _app.NewTaskEditorList2(request);
        }

        /// <summary>
        /// 划分阶段
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        [HttpGet]
        public async Task<TableData> GetPhaseDivisionList([FromQuery] QueryProjectListReq request)
        {
            //return await _app.GetPhaseDivisionList(request);
            return await _app.GetPhaseDivisionList2(request);
            
        }


        [HttpGet]
        public async Task<TableData> PhaseLoadChildren([FromQuery] QueryProjectListReq request)
        {
            return await _app.LoadChildren(request);
        }

        #region 前端-懒加载

        /// <summary>
        /// 试验任务书===》先加载出一级节点  而后掉 LoadChildren方法  （进行按需懒加载)  2025年11月10日14:28:07 
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        [HttpGet]
        public async Task<TableData> GetOptimizationTree([FromQuery] QueryProjectListReq request)
        {
            return await _app.GetOptimizationTree(request);
        }


        [HttpGet]
        public async Task<TableData> LoadChildren([FromQuery] QueryProjectListReq request)
        {
            return await _app.LoadChildren(request);
        }

        

        #endregion



        /// <summary>
        /// 新增任务 改名 分配任务  接口重写：目的返回树形结构 加分页
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        [HttpGet]
        public async Task<TableData> NewAssignTaskList([FromQuery] QueryProjectListReq request)
        {
            return await _app.NewAssignTaskList(request);
        }

        #region 2026年2月3日11:41:30  改成团队都能看到 


        //[HttpGet]
        //public async Task<TableData> NewAssignTaskList([FromQuery] QueryProjectListReq request)
        //{
        //    return await _app.NewAssignTaskList(request);
        //} 
        #endregion

        /// <summary>
        /// 任务分配 2025年10月20日11:07:22  单独s
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        [HttpGet]
        public async Task<TableData> GetTaskAssignmentList([FromQuery] QueryProjectListReq request)
        {
            return await _app.GetTaskAssignmentList(request);
        }

        /// <summary>
        /// 项目详情及统计信息
        /// </summary>
        [HttpGet]
        public async Task<TableData> GetProjectDetailAsync([FromQuery] QueryTaskMainListReq request)
        {
            return await _app.GetProjectDetailAsync(request);
        }
        /// <summary>
        /// 添加项目
        /// </summary>
        /// <param name="obj"></param>
        /// <returns></returns>
        [HttpPost]
        public Response AddProject(AddOrUpdateTaskMainReq obj)
        {
            var result = new Response();
            try
            {
                _app.AddProject(obj);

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
        /// <param name="obj"></param>
        /// <returns></returns>
        [HttpPost]
        public Response AddGreenProject(AddOrUpdateGreenReq obj)
        {
            var result = new Response();
            try
            {
                _app.AddGreenProject(obj);

            }
            catch (Exception ex)
            {
                result.Code = 500;
                result.Message = ex.InnerException?.Message ?? ex.Message;
            }

            return result;
        }
        /// <summary>
        /// 修改项目
        /// </summary>
        /// <param name="obj"></param>
        /// <returns></returns>
        [HttpPost]
        public Response UpdateProject(UpdateProjectReq obj)
        {
            var result = new Response();
            try
            {
                _app.UpdateProject(obj);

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
        /// <param name="obj"></param>
        /// <returns></returns>
        [HttpPost]
        public Response UpdateGreenProject(UpdateProjectReq obj)
        {
            var result = new Response();
            try
            {
                _app.UpdateGreenProject(obj);

            }
            catch (Exception ex)
            {
                result.Code = 500;
                result.Message = ex.InnerException?.Message ?? ex.Message;
            }

            return result;
        }

        /// <summary>
        /// 项目拆分
        /// </summary>
        /// <param name="obj"></param>
        /// <returns></returns>
        [HttpPost]
        public Response SplitProject(AddOrUpdateTaskMainReq obj)
        {
            var result = new Response();
            try
            {
                _app.SplitProject(obj);
            }
            catch (Exception ex)
            {
                result.Code = 500;
                result.Message = ex.InnerException?.Message ?? ex.Message;
            }
            return result;
        }

        /// <summary>
        /// 项目分解  2025年11月19日19:23:58  新增返回参数 因为VXE-TABLE TREE
        /// </summary>
        /// <param name="obj"></param>
        /// <returns></returns>
        [HttpPost]
        public Response<string> DecompositionProject(AddOrUpdateTaskMainReq obj)
        {
            var result = new Response<string>();
            try
            {
                result.Code = 200;
                result.Result = _app.DecompositionProject(obj);
            }
            catch (Exception ex)
            {
                result.Code = 500;
                result.Message = ex.InnerException?.Message ?? ex.Message;
            }
            return result;
        }

        /// <summary>
        /// 获取指定项目的每日工作进展 (外层日历)
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        [HttpGet]
        public async Task<TableData> GetProjectDailyProgress([FromQuery] QueryTaskLogListReq request)
        {
            //return await _app.GetProjectDailyProgressAsync(request);  旧版 2025年12月10日09:44:32 
            return await _app.NewGetProjectDailyProgressAsync(request);
        }


        /// <summary>
        /// 点击甘特图=日历cell 右半边弹窗列表组件数据
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        [HttpGet]
        public async Task<TableData> GetHoldDescriptionList([FromQuery] QueryTaskLogListReq request)
        {
            return await _app.GetHoldDescriptionList(request);
        }

        /// <summary>
        /// 根据异常单号根据PLM附件
        /// </summary>
        /// <param name="updateErfNoUpdateItem"></param>
        /// <returns></returns>
        [HttpPost]
        public async Task<Response<bool>> UpdatePlmFileByErfNo(UpdateErfNoUpdateItem updateErfNoUpdateItem)
        {
            var result = new Response<bool>();
            try
            {
                result.Result = await _app.UpdatePlmFileByErfNo(updateErfNoUpdateItem);

            }
            catch (Exception ex)
            {
                result.Code = 500;
                result.Message = ex.InnerException?.Message ?? ex.Message;
            }

            return result;
        }

        /// <summary>
        /// 取消免除上传
        /// </summary>
        /// <param name="updateErfNoUpdateItem"></param>
        /// <returns></returns>
        public async Task<Response<bool>> CancelPlmFileByErfNo(UpdateErfNoUpdateItem updateErfNoUpdateItem)
        {
            var result = new Response<bool>();
            try
            {
                result.Result = await _app.CancelPlmFileByErfNo(updateErfNoUpdateItem);

            }
            catch (Exception ex)
            {
                result.Code = 500;
                result.Message = ex.InnerException?.Message ?? ex.Message;
            }

            return result;
        }
        /// <summary>
        /// 甘特图-异常单总数
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        [HttpGet]
        public async Task<TableData> GetAbnoramlOrdersList([FromQuery] QueryTaskLogListReq request)
        {
            return await _app.GetAbnoramlOrdersList(request);
        }


        /// <summary>
        ///  所有项目   == 》日历内层详细数据    -日历外层数据   ，为什么查500要数据 要4.59秒那  
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        [HttpGet]
        public async Task<TableData> GetProjectDailyDetail([FromQuery] QueryTaskLogListReq request)
        {
            //return await _app.GetProjectDailyDetail(request);
            return await _app.Get1021_ProjectDailyDetail(request);
        }

        /// <summary>
        /// APQP 文件 
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        [HttpGet]
        public async Task<TableData> GetProjectAPQPList([FromQuery] QueryTaskLogListReq request)
        {
            return await _app.GetProjectAPQPList(request);
        }

        /// <summary>
        /// 获取剩余工时
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>

        [HttpGet]
        public async Task<TableData> GetRemainingHours([FromQuery] QueryTaskLogListReq request)
        {
            return await _app.GetRemainingHours(request);
        }
        
        /// <summary>
        /// 首次加载所有项目日历数据
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        [HttpGet]
        public async Task<TableData> GetAllCalendarList([FromQuery] QueryTaskLogListReq request)
        {
            return await _app.GetAllCalendarList(request);
        }

        /// <summary> 
        /// 获取报告总数  做的OA跳转没用了，罗工又说不需要走OA的报告上传了
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        [HttpGet]
        public async Task<TableData> GetMesGanttList([FromQuery] QueryTaskLogListReq request)
        {
            return await _app.GetMesGanttList(request);
        }

        /// <summary>
        /// 根据类型获取项目的报告附件
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        [HttpGet]
        public async Task<TableData> GetTaskReportByType([FromQuery] QueryTaskLogListReq request)
        {
            return await _app.GetTaskReportByType(request);
        }


        /// <summary>
        /// 复制项目及子任务
        /// </summary>
        /// <param name="obj"></param>
        /// <returns></returns>
        [HttpPost]
        public Response CopyProject(CopyProjectReq obj)
        {
            var result = new Response();
            try
            {
                _app.CopyProject(obj);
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
