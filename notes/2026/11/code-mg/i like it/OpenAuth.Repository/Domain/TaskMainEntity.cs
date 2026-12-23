using SqlSugar;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace OpenAuth.Repository.Domain
{
    /// <summary>
    /// 2025年10月30日19:18:31  自定义增加
    /// </summary>
    [Table("taskmain")]
    [SugarTable("taskmain")]
    [Tenant("PLM")]
    public class TaskMainEntity
    {
        public TaskMainEntity()
        {
            this.ParentId = "";
            this.ProjectId = "";
            this.ProjectName = "";

            this.TaskName = "";
            this.TaskContent = "";
            this.Progress = 0;
            //this.StartTime = DateTime.Now;
            //this.EndTime = DateTime.Now;
            //this.PlanEndTime = DateTime.Now;
            //this.PlanStartTime = DateTime.Now;

            this.GanttType = "";
            this.OwnerList = "";
            this.Color = "";
            this.TaskLevel = 0;
            this.TaskStatus = "";
            this.TaskLabel = "";
            this.Sort = 0;

            this.Remark = "";
            this.CreateTime = DateTime.Now;
            this.CreateUser = "";
            this.ProjectInfo = "";
        }

        [SugarColumn(IsPrimaryKey = true, IsTreeKey = true)]
        public string Id { get; set; }


        /// <summary>
        ///父节点
        /// </summary>
 
        [SugarColumn( IsTreeKey = true)]
        public string ParentId { get; set; }
        /// <summary>
        ///开始时间
        /// </summary>
        [Description("开始时间")]
        public DateTime? StartTime { get; set; }

        /// <summary>
        ///备注信息
        /// </summary>
        [Description("备注信息")]
        public string Remark { get; set; }



        /// <summary>
        ///结束时间
        /// </summary>
        [Description("结束时间")]
        public DateTime? EndTime { get; set; }

        /// <summary>
        ///颜色
        /// </summary>
        [Description("颜色")]
        public string Color { get; set; }

        /// <summary>
        ///创建人
        /// </summary>
        [Description("创建人")]
        public string CreateUser { get; set; }

        /// <summary>
        ///任务内容
        /// </summary>
        [Description("任务内容")]
        public string TaskContent { get; set; }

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


        /// <summary>
        ///负责人
        /// </summary>
        [Description("负责人ID")]
        public string ManagerList { get; set; }

        /// <summary>
        /// 负责人名称
        /// </summary>
        [Description("管理负责人名称")]
        public string ManagerNames { get; set; }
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

        /// <summary>
        ///计划开始时间
        /// </summary>
        [Description("计划开始时间")]
        public DateTime? PlanStartTime { get; set; }

        /// <summary>
        ///任务类型：Project、Task、Milestone
        /// </summary>
        [Description("任务类型：Project、Task、Milestone")]
        public string GanttType { get; set; }

        /// <summary>
        /// 文件路径
        /// </summary>
        [Description("文件路径")]
        public string FilePath { get; set; }

        /// <summary>
        /// 备份字段1-5
        /// </summary>
        public string Bak1 { get; set; }
        public string Bak2 { get; set; }
        public string Bak3 { get; set; }
        public string Bak4 { get; set; }
        public string Bak5 { get; set; }

        public bool IsDelete { get; set; }
        /// <summary>
        /// 项目信息
        /// </summary>
        [Description("项目信息")]
        public string ProjectInfo { get; set; }

        [Description("产品编号")]
        public string ProductNos { get; set; }

        [Description("产品名称")]
        public string ProductNames { get; set; }

        /// <summary>
        /// 时间进度
        /// </summary>
        [NotMapped]
        [SugarColumn(IsIgnore = true)]
        public decimal TimeProgress { get; set; }


        [NotMapped]
        [SugarColumn(IsIgnore = true)]
        public List<TaskMainEntity> Children { get; set; } = new();
    }
}
