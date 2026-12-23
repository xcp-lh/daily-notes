using Newtonsoft.Json;
using OpenAuth.App.Request;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace OpenAuth.App.Request
{
    /// <summary>
    /// 专门用于更新项目 or 或者 
    /// </summary>
    public class UpdateProjectReq : PageReq
    {
        /// <summary>
        /// 
        /// </summary>
        public string non_productNames { get; set; }
        /// <summary>
        ///   2025年9月9日19:03:55  这里前端又传的是 逗号分割的字符串
        /// </summary>
        [JsonConverter(typeof(FlexibleStringListConverter))]
        public List<string> ownerNames { get; set; } = new List<string>(); //2025年9月10日09:27:08  有变成数组了

        [JsonConverter(typeof(FlexibleStringListConverter))]
        public List<string> ManagerNames { get; set; } = new List<string>();



        /// <summary>
        /// 流片负责人
        /// </summary>
        [JsonConverter(typeof(FlexibleStringListConverter))]
        public List<string> ChipMakingNames { get; set; } = new List<string>();

        //public string ownerNames { get; set; }

        [JsonConverter(typeof(FlexibleStringListConverter))]
        public List<string> ProductNos { get; set; }

        [JsonConverter(typeof(FlexibleStringListConverter))]
        public List<string> ProductNames { get; set; }

        /// <summary>
        ///负责人id
        /// </summary>
        public string OwnerList { get; set; }

        /// <summary>
        /// 负责人姓名S
        /// </summary>
        public string OwnerName { get; set; }
        /// <summary>
        ///开始时间
        /// </summary>
        public DateTime? StartTime { get; set; }

        /// <summary>
        ///主键
        /// </summary>
        public string Id { get; set; }

        /// <summary>
        ///备注信息
        /// </summary>
        public string Remark { get; set; }

        /// <summary>
        ///父节点
        /// </summary>
        public string ParentId { get; set; }

        /// <summary>
        ///结束时间
        /// </summary>
        public DateTime? EndTime { get; set; }

        /// <summary>
        ///颜色
        /// </summary>
        public string Color { get; set; }

        /// <summary>
        ///创建人
        /// </summary>
        public string CreateUser { get; set; }

        /// <summary>
        ///任务内容 || 项目内容
        /// </summary>
        public string TaskContent { get; set; }

        /// <summary>
        ///项目名称
        /// </summary>
        //public string ProjectName { get; set; }

        /// <summary>
        ///任务名称
        /// </summary>
        public string TaskName { get; set; }

        /// <summary>
        ///进度
        /// </summary>
        public decimal? Progress { get; set; }



        /// <summary>
        ///排序
        /// </summary>
        public int? Sort { get; set; }

        /// <summary>
        ///任务编号1.2.4
        /// </summary>
        public decimal? TaskLevel { get; set; }

        /// <summary>
        ///任务状态
        /// </summary>
        public string TaskStatus { get; set; }

        /// <summary>
        ///任务标签
        /// </summary>
        public string TaskLabel { get; set; }

        /// <summary>
        ///创建时间
        /// </summary>
        public DateTime? CreateTime { get; set; }

        /// <summary>
        ///计划结束时间
        /// </summary>
        public DateTime? PlanEndTime { get; set; }

        /// <summary>
        ///项目ID
        /// </summary>
        public string ProjectId { get; set; }

        /// <summary>
        ///计划开始时间
        /// </summary>
        public DateTime? PlanStartTime { get; set; }

        /// <summary>
        ///任务类型：Project、Task、Milestone
        /// </summary>
        public string GanttType { get; set; }
        /// <summary>
        /// 工作内容
        /// </summary>
        public string JobContent { get; set; }

        /// <summary>
        /// 项目信息
        /// </summary>
        public string ProjectInfo { get; set; }

        /// <summary>
        /// 附件
        /// </summary> 
        public string FilePath { get; set; }

        /// <summary>
        /// 备份字段1-5
        /// </summary>
        public string Bak1 { get; set; }
        public string Bak2 { get; set; }
        public string Bak3 { get; set; }
        public string Bak4 { get; set; }

        /// <summary>
        /// 电压等级
        /// </summary>
        public string voltage_level { get; set; }

        /// <summary>
        /// 电流等级
        /// </summary>
        public string current_level { get; set; }

        /// <summary>
        /// 产品类型
        /// </summary>
        public string product_type { get; set; }
    }
}
