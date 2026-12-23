using OpenAuth.Repository.Domain;
using SqlSugar;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace OpenAuth.App.Response //OpenAuth.App.TaskMainApp.Response
{
    public class TaskMainResp 
    {

        public string Id { get; set; } //2026年3月4日09:26:06  新增 （任务清单里面的待办数据）
        /// <summary>
        /// 节点层级
        /// </summary>
        public int Level { get; set; }

        /// <summary>
        /// 顶级节点名称 （任务）
        /// </summary>

        public string TopTaskName { get; set; }

        public DateTime? StartTime { get; set; }

        /// <summary>
        ///备注信息
        /// </summary>
        [Description("备注信息")]
        public string Remark { get; set; }

        /// <summary>
        ///父节点
        /// </summary>
        [Description("父节点")]
        public string ParentId { get; set; }

        /// <summary>
        ///结束时间
        /// </summary>
        [Description("结束时间")]
        public DateTime? EndTime { get; set; }

        ///// <summary>
        /////颜色
        ///// </summary>
        //[Description("颜色")]
        //public string Color { get; set; }

        /// <summary>
        ///创建人
        /// </summary>
        [Description("创建人")]
        public string CreateUser { get; set; }

        ///// <summary>
        /////任务内容
        ///// </summary>
        //[Description("任务内容")]
        //public string TaskContent { get; set; }

        /// <summary>
        ///项目名称
        /// </summary>
        [Description("项目名称")]
        public string ProjectName { get; set; }

        /// <summary>
        ///任务名称
        /// </summary>
        [Description("任务名称")]
        public string TaskName { get; set; }

        /// <summary>
        ///进度
        /// </summary>
        [Description("进度")]
        public decimal? Progress { get; set; }

        /// <summary>
        ///负责人
        /// </summary>
        [Description("负责人ID")]
        public string OwnerList { get; set; }

        /// <summary>
        /// 负责人名称
        /// </summary>
        [Description("负责人名称")]
        public string OwnerNames { get; set; }


        ///// <summary>
        /////负责人
        ///// </summary>
        //public string ManagerList { get; set; }

        ///// <summary>
        ///// 负责人名称
        ///// </summary>
        //public string ManagerNames { get; set; }
        /// <summary>
        ///排序
        /// </summary>
        [Description("排序")]
        public int? Sort { get; set; }

        /// <summary>
        ///任务编号1.2.4
        /// </summary>
        [Description("任务编号1.2.4")]
        public decimal? TaskLevel { get; set; }

        /// <summary>
        ///任务状态
        /// </summary>
        [Description("任务状态")]
        public string TaskStatus { get; set; }

        /// <summary>
        ///任务标签
        /// </summary>
        [Description("任务标签")]
        public string TaskLabel { get; set; }

        /// <summary>
        ///创建时间
        /// </summary>
        [Description("创建时间")]
        public DateTime? CreateTime { get; set; }

        /// <summary>
        ///计划结束时间
        /// </summary>
        [Description("计划结束时间")]
        public DateTime? PlanEndTime { get; set; }

        /// <summary>
        ///项目ID
        /// </summary>
        [Description("项目ID")]
        public string ProjectId { get; set; }










        public string ProjectInfo { get; set; }

  
        public string ProductNos { get; set; }

        //public string ProductNames { get; set; }

        ///// <summary>
        ///// 时间进度
        ///// </summary>
        //[NotMapped]
        //[SugarColumn(IsIgnore = true)]
        //public decimal TimeProgress { get; set; }


        //[NotMapped]
        //[SugarColumn(IsIgnore = true)]
        //public List<TaskMain> Children { get; set; } = new();
    }

    // [{"content":"","files":[],"fileList":[]}]

    public class TaskLogHistoryResp
    {
        public string Action { get; set; }
        public string Operator { get; set; }

        public string Remark { get; set; }
        public string Id { get; set; }
        
        public DateTime? Time { get; set; }
    }



    public class TaskDetailResp : TaskDetails
    {
        public string TaskName { get; set; }


        public string ProductNos { get; set; } = string.Empty;

        /// <summary>
        /// 顶级节点名称 （任务）
        /// </summary>

        public string  TopTaskName{ get; set; }


        /// <summary>
        /// 1表示当前日期有明细数据  0表示没有
        /// </summary>
        public int TeStatus { get; set; }= 0;

        /// <summary>
        /// 
        /// </summary>
        public int MesStatus { get; set; } = 0;
        /// <summary>
        ///  按照每个月的 日期来
        /// </summary>
        public string WorkDate { get; set; }

        public int DayIndex { get; set; }


        public string OwnerNames { get; set; }

        /// <summary>
        /// 流片负责人
        /// </summary>
        public string ChipMakingNames { get; set; }

        /// <summary>
        /// 项目状态
        /// </summary>
        public string taskStatus { get; set; }

        /// <summary>
        ///计划结束时间
        /// </summary>

        public DateTime? PlanEndTime { get; set; }


        /// <summary>
        ///计划开始时间
        /// </summary>
        public DateTime? PlanStartTime { get; set; }

        public int? Sort { get; set; }

    }
}
