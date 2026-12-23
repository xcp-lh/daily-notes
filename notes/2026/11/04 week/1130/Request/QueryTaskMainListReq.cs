using OpenAuth.Repository.Domain;
using System;
using System.Collections.Generic;
using System.Reflection.Metadata.Ecma335;
using System.Text.Json.Serialization;

namespace OpenAuth.App.Request
{
    public class QueryProjectListReq : PageReq
    {

        /// <summary>
        ///  AllDataFlag 5 (update) 6逾期的项目 7 被驳回待重新上传的项目 8.个人进行中的项目  10.取消多余返回字段（加快查询时间）
        /// </summary>
        public string AllDataFlag { get; set; } = string.Empty;

        public int TaskLevel { get; set; }

        public string productNames { get; set; }

        /// <summary>
        /// 
        /// </summary>
        public string DirectSuperior { get; set; }

        public string ParentId { get; set; }
        /// <summary>
        /// Id
        /// </summary>
        public string Id { get; set; }

        /// <summary>
        /// OrgId
        /// </summary>
        public string OrgId { get; set; }
        /// <summary>
        /// 项目全称
        /// </summary>
        public string TaskName { get; set; }

        /// <summary>
        /// 任务类型
        /// </summary>
        public string TaskLabel { get; set; }

        /// <summary>
        /// 负责人
        /// </summary>
        public string Owner { get; set; }


        public string ManagerNames { get; set; }
        #region 用着两个  2025年10月30日08:54:02 
        ///// <summary>
        ///// 管理负责人   2025年10月29日18:57:16
        ///// </summary
        //[JsonConverter(typeof(FlexibleStringListConverter))]
        //public List<string> ManagerNames { get; set; } = new List<string>();




        //[JsonConverter(typeof(FlexibleStringListConverter))] 
        //public List<string> ownerNames { get; set; } = new List<string>();
        #endregion
   

        /// <summary>
        /// 项目简称
        /// </summary>
        public string ProjectSubName { get; set; }

        /// <summary>
        /// 项目编号
        /// </summary>
        public string ProjectNo { get; set; }

        /// <summary>
        /// 细分类型
        /// </summary>
        public string TypeDetail { get; set; }

        /// <summary>
        /// 任务内容
        /// </summary>
        public string TaskContent { get; set; }

        /// <summary>
        /// 计划开始时间
        /// </summary>
        public DateTime? PlanStartTimeStart { get; set; }

        /// <summary>
        /// 计划开始时间
        /// </summary>
        public DateTime? PlanStartTimeEnd { get; set; }

        /// <summary>
        /// 计划结束时间
        /// </summary>
        public DateTime? PlanEndTimeStart { get; set; }

        /// <summary>
        /// 计划结束时间
        /// </summary>
        public DateTime? PlanEndTimeEnd { get; set; }

        /// <summary>
        ///创建时间
        /// </summary>
        public DateTime? CreateTimeStart { get; set; }

        /// <summary>
        ///创建时间
        /// </summary>
        public DateTime? CreateTimeEnd { get; set; }

        /// <summary>
        /// 进度
        /// </summary>
        public decimal? ProgressMin { get; set; }

        /// <summary>
        /// 进度
        /// </summary>
        public decimal? ProgressMax { get; set; }

        public string ProjectId { get; set; }
        public string ProjectName { get; set; }
        public string TaskStatus { get; set; }



        /// <summary>
        /// 计划开始时间
        /// </summary>
        public DateTime? PlanStartTime { get; set; }

        /// <summary>
        /// 计划结束时间
        /// </summary>
        public DateTime? PlanEndTime { get; set; }
        


        ///// <summary>
        ///// 项目简称  ==>在ProjectInfo (json)字段中
        ///// </summary>
        public string ProjectInfo { get; set; }


        public int TotalCount { get; set; }

    }

    public class ProjectWithTasks
    {
        public TaskMain Project { get; set; }
        public List<TaskMain> Tasks { get; set; }
    }

    public class QueryTaskMainListReq : PageReq
    {
        public string Id { get; set; }

        public string OrgId { get; set; }

        public string Search { get; set; }

        public string logContent { get; set; }

        /// <summary>
        /// 管理负责人
        /// </summary>
        public string managerNames { get; set; }

        public string ownerNames { get; set; }


        

        public string directSuperior { get; set; }

        public string approvalName { get; set; }
        public string IsDetailDate { get; set; }

        public string project_name { get; set; }

        public string task_name { get; set; }
        /// <summary>
        /// 项目ID  根节点ID 
        /// </summary>
        public string projectId { get; set; }


        //public string[] productNos { get; set; } = new string[] { };

        /// <summary>
        /// 前端传 用逗号 字符串
        /// </summary>
        public string productNos { get; set; }

        public DateTime? planStartTime { get; set; }

        public DateTime? planEndTime { get; set; }
    }


    public class QueryTaskLogListReq : PageReq
    {

        /// <summary>
        /// 开始日期
        /// </summary>
        public DateTime? StartDate { get; set; }

        /// <summary>
        /// 结束日期
        /// </summary>
        public DateTime? EndDate { get; set; }



        public string OrgId { get; set; }

        /// <summary>
        /// 0工艺 1-研发（R&D)  2-研发细分 ！
        /// </summary>
        public int DepartmentType { get; set; } = 0;

        public bool isOld { get; set; } = false;

        /// <summary>
        /// 1 其他部门报告总数 2.研发部门报告总数 3.个人撰写报告总数  4.异常单报告数量
        /// </summary>
        public int ReportType { get; set; }
        public string JobNo { get; set; }

        /// <summary>
        /// MES 批号
        /// </summary>
        public string lotNo { get; set; }

        /// <summary>
        /// 项目类型 
        /// </summary>
        public string TaskLabel { get; set; }


        public string TaskId { get; set; }
        public string ProjectId { get; set; }

        public string Owner { get; set; }

        public string ManagerNames { get; set; }

        public int Year { get; set; }

        /// <summary>
        /// 
        /// </summary>
        public int NewMonth { get; set; }

        public DateTime? StartTime { get; set; }
        public DateTime? EndTime { get; set; }
    }


    public class ResultItem
    {
        /// <summary>
        /// 
        /// </summary>
        public string opno { get; set; }
        /// <summary>
        /// 范军亮
        /// </summary>
        public string opname { get; set; }
        /// <summary>
        /// 光刻
        /// </summary>
        public string optype { get; set; }
        /// <summary>
        /// 工艺部
        /// </summary>
        public string departmentname { get; set; }
    }

    public class RootItem
    {
        /// <summary>
        /// 
        /// </summary>
        public List<ResultItem> result { get; set; }
    }

    //分派任务
    public class QueryAssignTaskReq
    {
        public string TaskId { get; set; }
        public string ProjectId { get; set; }
        public string OwnerList { get; set; }
    }


    public class UpdateErfNoUpdateItem
    {
        public string erfNo { get; set; }

        /// <summary>
        ///  前端传2时 表示审批通过
        /// </summary>
        public string plmStatus { get; set; }


        public string plmFile { get; set; }
    }

    public class CommonFileItem
    {
        public string fileName { get; set; }

        public string filePath { get; set; }
    }
    /// <summary>
    /// 单个批号的更新参数
    /// </summary>
    public class LotUpdateItem
    {
        public string BaseLotNo { get; set; } // 批号（唯一标识)

        public string PlmPurpose { get; set; } // 批号用途

        public string PlmRemark { get; set; } //  批号对应的备注

        public string StayReason { get; set; } // 该批号对应的滞留原因
    }

    public class BatchLotUpdateDto
    {
        public List<LotUpdateItem> UpdateItems { get; set; } //  多个批号的更新数据

    }

    /// <summary>
    /// 工作汇报
    /// </summary>
    public class QueryReportTaskReq
    {
        public string TaskId { get; set; }

        public string ProjectId { get; set; }

        /// <summary>
        /// 进度 ||  进展  
        /// </summary>
        public decimal Progress { get; set; }

        /// <summary>
        /// 2025年10月13日17:13:54   
        /// </summary>
        public int IsTaskList { get; set; } = 0;


        /// <summary>
        /// 工作汇报需要用到的 MES系统的基本信息
        /// </summary>

        public string MesInfomationList { get; set; } = string.Empty;

        /// <summary>
        /// 汇报内容 （不要了 0908 ）
        /// </summary>
        public string TaskContent { get; set; }

        /// <summary>
        ///  附件  || 工作附件 
        /// </summary>
        public string FilePath { get; set; }


        /// <summary>
        /// 
        /// </summary>
        public string OtherDeptReportFile { get; set; }

        /// <summary>
        /// 
        /// </summary>
        public string ReDeptReportFile { get; set; }  

        /// <summary>
        /// 
        /// </summary>
        public string PersonReportFile { get; set; }

        /// <summary>
        /// 今日工时
        /// </summary>
        public decimal WorkingHoursOfToday { get; set; } = 0;

        /// <summary>
        /// 制品流动状态
        /// </summary>
        public string ProductFlowState { get; set; }

        /// <summary>
        /// 需解决问题和计划
        /// </summary>
        public string ProblemsAndPlansToBeMade { get; set; }


        /// <summary>
        /// 当日工作内容小结
        /// </summary>
        public string TodaySummary { get; set; }

        public DateTime CreateTime { get; set; } = DateTime.Now;
        
    }
    //审批任务 
    public class QueryApproveTaskReq
    {
        public string TaskId { get; set; }

        /// <summary>
        /// LYTK  || XRX  
        /// </summary>
        public string OrgId { get; set; }
        public string ProjectId { get; set; }
        /// <summary>
        /// 工作汇报ID
        /// </summary>
        public string WorkReportId { get; set; }
        public int ApproveStatus { get; set; }  //1:通过 0:不通过
        public string ApproveContent { get; set; }

        public string taskStatus { get; set; } = string.Empty;

        public string[] ids { get; set; }  // 属性;财产。
    }

    public class TaskMainGroupByStatusResponse
    {
        /// <summary>
        /// 任务状态
        /// </summary>
        public string TaskStatus { get; set; }

        /// <summary>
        /// 数量
        /// </summary>
        public int Count { get; set; }
    }
    //任务类型
    public struct GanttType
    {
        public const string 项目 = "Project";
        public const string 任务 = "Task";
        public const string 阶段 = "Stage";
        public const string 里程碑 = "Milestone";
    }
    public class ProjectInfoJson
    {
        /// <summary>
        /// 项目简称
        /// </summary>
        public string ProjectSubName { get; set; }

        /// <summary>
        /// 项目编号
        /// </summary>
        public string ProjectNo { get; set; }

        /// <summary>
        /// 细分类型
        /// </summary>
        public string TypeDetail { get; set; }

        public string projectRemark { get; set; }
    }
    //任务状态
    public struct ProjectStatus
    {
        public const string 未开始 = "未开始";
        public const string 进行中 = "进行中";
        public const string 已完成 = "已完成";
        public const string 已完成待部门领导审核 = "已完成(待部门领导审核)";
        //public const string 已完成待部门领导审核 = "已完成(待部门领导审核)";
        public const string 已审核 = "已审核";

        public const string 未知 = "未知";
    }

    //任务日志类型
    public struct TaskLogType
    {
        public const string 创建 = "创建";
        public const string 修改 = "修改";
        public const string 删除 = "删除";
        public const string 完成 = "完成";
        public const string 分派 = "分派";
        public const string 汇报 = "汇报";
        public const string 驳回 = "驳回";
        public const string 审批 = "审批";
    }

    /// <summary>
    /// 工时统计响应
    /// </summary>
    public class WorkingHoursSummaryResp
    {
        public string ProjectNo { get; set; }
        public string ProjectId { get; set; }

        
        public string ProjectName { get; set; }
        public string CreateUser { get; set; }
        public string UserName { get; set; }

        /// <summary>
        /// DataFrom
        /// </summary>
        public string DataFrom { get; set; }
        public decimal TotalWorkingHours { get; set; }
    }


    /// <summary>
    /// 
    /// </summary>
    public class UserWorkingHoursChartResp
    {

        public string ProjectNo { get; set; }

        public string Date { get; set; }           // yyyy-MM-dd
        public string ProjectId { get; set; }
        public string ProjectName { get; set; }

        public string DataFrom { get; set; }
        public decimal TotalWorkingHours { get; set; }
    }

    public class NewPersonOne
    {
        /// <summary>
        /// 
        /// </summary>
        public string memberId { get; set; }

        /// <summary>
        /// 
        /// </summary>
        public string memberName { get; set; }

        /// <summary>
        /// 
        /// </summary>
        public string groupName { get; set; }
    }

    public class MockWorkHourRecord
    {
        public string memberId { get; set; }

        public string statDate { get; set; }
        public decimal? totalWorkingHours { get; set; }

        public string dataFrom { get; set; }
    }

    public class NewWorkHourRes
    {
        public List<NewPersonOne> listPerson { get; set; }

        public List<MockWorkHourRecord> listHours { get; set; }
    }
    public class TodayWorkDto
    {
        /// <summary>
        /// 记录ID（主键，用于编辑和删除）
        /// </summary>
        public string Id { get; set; }

        /// <summary>
        /// 项目ID（用于编辑时回填项目选择）
        /// </summary>
        public string ProjectId { get; set; }

        /// <summary>
        /// 附件路径JSON（用于编辑时回填文件列表）
        /// </summary>
        public string FilePath { get; set; }

        /// <summary>
        /// 汇报日期
        /// </summary>
        public DateTime? CreateTime { get; set; }

        /// <summary>
        /// 项目名称（来自TaskMains关联）
        /// </summary>
        public string TaskName { get; set; }

        /// <summary>
        /// 工时
        /// </summary>
        public decimal? WorkingHoursOfToday { get; set; }

        /// <summary>
        /// 工作内容
        /// </summary>
        public string TodaySummary { get; set; }

        /// <summary>
        /// 责任人姓名
        /// </summary>
        public string OwnerNames { get; set; }

        /// <summary>
        /// 0为taskdetails_oa,1为taskdetails
        /// </summary>
        public int DataFrom { get; set; }
    }
    public class TblopbasisDto
    {
        public string DESCRIPTION { get; set; }
        public string OPTYPE { get; set; }

        public string OPNAME { get; set; }

        public string OPNO { get; set; }

        public string product_type { get; set; }

        public string current_level { get; set; }
        public string voltage_level { get; set; }

        public int TaskCountForUser { get; set; } = 0;
    }
    public class TaskReportResp
    {
        public string Id { get; set; }

        public int ReportType { get; set; }
        public string topTaskName { get; set; }
        
        /// <summary>
        /// 
        /// </summary>
        public string OtherDeptReportFile { get; set; }

        /// <summary>
        /// 
        /// </summary>
        public string ReDeptReportFile { get; set; }  

        /// <summary>
        /// 
        /// </summary>
        public string PersonReportFile { get; set; }
        public string TaskId { get; set; }
        public DateTime CreateTime { get; set; }
        public string TaskName { get; set; }

        public string CreateUser { get; set; }
    }


    /// <summary>
    /// 批次-产品编号-作业站
    /// </summary>
    public class LotNoListResp
    {
        /// <summary>
        /// 批号
        /// </summary>
        public string lotno { get; set; }

        /// <summary>
        /// 
        /// </summary>
        public string productname { get; set; }

        public string opname { get; set; }

        /// <summary>
        /// 工程
        /// </summary>
        public string bigshortname { get; set; }

        /// <summary>
        /// 片数
        /// </summary>
        public string inputqty { get; set; }


        /// <summary>
        /// 流片负责人
        /// </summary>
        public string username { get; set; }

        /// <summary>
        /// 开批时间
        /// </summary>
        public string createdate { get; set; }


        /// <summary>
        /// 目前状态
        /// </summary>
        public string status_desc { get; set; }

        /// <summary>
        /// 已使用天数
        /// </summary>
        public string used_days { get; set; }

        /// <summary>
        /// 剩余天数
        /// </summary>
        public string remaining_days { get; set; }
    }
    /// <summary>
    /// 作业明细
    /// </summary>
    public class OPDetailResp
    {
        /// <summary>
        /// 批号
        /// </summary>
        public string lotno { get; set; }

        /// <summary>
        /// 作业站名称
        /// </summary>
        public string opname { get; set; }


        /// <summary>
        /// 片数
        /// </summary>
        public string inputqty { get; set; }
        /// <summary>
        /// 开始时间
        /// </summary>

        public string starttime { get; set; }

        /// <summary>
        /// 结束时间
        /// </summary>
        public string endtime { get; set; }

        /// <summary>
        /// 使用的设备
        /// </summary>
        public string equipmentno { get; set; }
        
    }

    public class DashProResp
    {
        public string id { get; set; }
        public string projectName { get; set; }

        public string parentId { get; set; }
        public bool isToday { get; set; } = false;
        public int reportCount { get; set; }
        public string desc { get; set; }
    }

}
