using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Text.Json.Serialization;
using System.Threading.Tasks;

namespace OpenAuth.App.Request
{
    /// <summary>
    /// 2025年10月30日09:21:51  新增 为了解耦
    /// </summary>
    public class CopyProjectReq : PageReq
    {
        //前端在复制项目这里 managerList ， ownerList 这两个参数完全没用


        /// <summary>
        /// 流片负责人  || 2026年2月4日15:37:52  这里在复制时报错 ！ 流片负责人问题
        /// </summary>
        [JsonConverter(typeof(FlexibleStringListConverter))]
        public List<string> ChipMakingNames { get; set; } = new List<string>();

        /// <summary>
        /// 项目全称
        /// </summary>
        public string TaskName { get; set; }

        /// <summary>
        /// 任务类型
        /// </summary>
        public string TaskLabel { get; set; }

        ///// <summary>
        ///// 负责人
        ///// </summary>
        //public string Owner { get; set; }

        #region 用着两个  2025年10月30日08:54:02 
        /// <summary>
        /// 管理负责人   2025年10月29日18:57:16
        /// </summary
        [JsonConverter(typeof(FlexibleStringListConverter))]
        public List<string> ManagerNames { get; set; } = new List<string>();



        /// <summary>
        /// 负责人
        /// </summary>
        [JsonConverter(typeof(FlexibleStringListConverter))]
        public List<string> ownerNames { get; set; } = new List<string>();
        #endregion



        //public List<string> ManagerNames { get; set; } = new List<string>();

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
}
