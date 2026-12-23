using OpenAuth.Repository.Domain;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace OpenAuth.App.Request
{
    public class GetOptimizationTreeResp
    {

        public string Id { get; set; }

        public string ParentId { get; set; }

        public int? Sort { get; set; }

        public DateTime? StartTime { get; set; }

        /// <summary>
        /// 完成标准
        /// </summary>
        public string CompletionStandard { get; set; }


        public string AssistantNames { get; set; }
        public int TaskLevel { get; set; }

        public string GanttType { get; set; }

        public DateTime? CreateTime { get; set; }

        public DateTime? EndTime { get; set; }
        public DateTime? PlanStartTime { get; set; }

        public DateTime? PlanEndTime { get; set; }

        public string ProjectId { get; set; }
        public string TaskName { get; set; }

        public string TaskStatus { get; set; }

        public string OwnerNames { get; set; }
        public string OwnerList { get; set; }

        public decimal? Progress { get; set; }
      
        public bool HasChildren { get; set; } = false;


        /// <summary>
        /// 这是VXE-TABLE的写法？
        /// </summary>
        public bool hasChild { get; set; } = false;
    }


    /// <summary>
    /// 
    /// </summary>
    public class OptimizationTreeResp
    {

        public string Id { get; set; }

        public string ParentId { get; set; }

        public string TaskLabel { get; set; }
        public string TaskContent { get; set; }

        public int? Sort { get; set; }

        public DateTime? StartTime { get; set; }


        public int TaskLevel { get; set; }



        public DateTime? CreateTime { get; set; }

        public DateTime? EndTime { get; set; }
        public DateTime? PlanStartTime { get; set; }

        public DateTime? PlanEndTime { get; set; }

        public string CreateUser { get; set; }
        public string ProjectId { get; set; }
        public string TaskName { get; set; }

        public string TaskStatus { get; set; }
        public List<OptimizationTreeResp> Children { get; set; } = new();
        public string OwnerNames { get; set; }

        public string OwnerList { get; set; }
        public decimal? Progress { get; set; }

        //public bool HasChildren { get; set; } = false;
    }


    /// <summary>
    /// 任务编辑列表 2025年11月18日16:57:01  改用VXE-TABLE (性能远比EL-TABLE强大) 
    /// </summary>
    public class GetTaskEditorListResp
    {

        public string Id { get; set; }

        public string ParentId { get; set; }

        public string OrgId { get; set; }

        /// <summary>
        /// 完成标准
        /// </summary>
        public string CompletionStandard { get; set; }


        public string AssistantNames { get; set; }
        public int? Sort { get; set; }

        public DateTime? StartTime { get; set; }


        public int TaskLevel { get; set; }


        /// <summary>
        /// 
        /// </summary>
        public int ApprovalStatus { get; set; }
        public DateTime? CreateTime { get; set; }

        /// <summary>
        /// 实际完成时间
        /// </summary>
        public DateTime? EndTime { get; set; }
        public DateTime? PlanStartTime { get; set; }

        public DateTime? PlanEndTime { get; set; }

        public string ProjectId { get; set; }
        public string TaskName { get; set; }


        public string GanttType { get; set; }
        
        public string TaskStatus { get; set; }

        public bool  IsDelete { get; set; }
        public string OwnerNames { get; set; }

        public string OwnerList { get; set; }
        public decimal? Progress { get; set; }


        /// <summary>
        /// 老的
        /// </summary>
        public bool HasChildren { get; set; } = false;

        /// <summary>
        ///  vxe-Table 
        /// </summary>
        public bool HasChild { get; set; } = false;
    }
}
