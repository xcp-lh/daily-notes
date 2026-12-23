using System;
using System.Collections.Generic;

namespace OpenAuth.App.Request
{
    public class QueryFlowInstanceListReq : PageReq
    {
        public string type { get; set; }
        public string worktype { get; set; }
        //开始时间
        public DateTime? StartDate { get; set; }
        //结束时间
        public DateTime? EndDate { get; set; }
        //流程状态
        public int? Status { get; set; }

    }

    public class FlowInstanceStatistics
    {
        /// <summary>
        /// 待办数量
        /// </summary>
        public int FormFinishNum { get; set; }
        /// <summary>
        /// 产品异常通知表单
        /// </summary>
        public int FormProductTestError { get; set; }
        /// <summary>
        /// 对策单
        /// </summary>
        public int FormCountermeasures { get; set; }
        /// <summary>
        /// 纠正流转表
        /// </summary>
        public int FormCorreflow { get; set; }
        /// <summary>
        /// 封装品异常单
        /// </summary>
        public int FormPkquality { get; set; }

        /// <summary>
        /// 供方来料异常单
        /// </summary>
        public int FormImprove { get; set; }

        /// <summary>
        /// 被驳回的单据列表
        /// </summary>
        public List<FlowInstanceSimpleDto> FormRejectList { get; set; }
        /// <summary>
        /// 不通过的单据列表
        /// </summary>
        public List<FlowInstanceSimpleDto> FormDisagreeList { get; set; }

    }
    public class FlowInstanceSimpleDto
    {
        public string CustomName { get; set; }
        public DateTime? CreateDate { get; set; }
    }

    public static class FlowInstanceDbNames
    {
        /// <summary>
        /// 可编辑的表单 DbName 集合（只读）
        /// </summary>
        public static readonly IReadOnlyList<string> CustomFormDbNames = new[]
        {
            "FormItOpen",
            "FormSupplier",
            "FormSupport",
            "FormImprove",
            "FormStain",
            "FormExaminesGyzl",
            "FormExaminesGybq",
            "FormReport",
            "FormBorrow",
            "FormBorrowBusinessLicenses",
            "FormProjectChange",
        };
        /// <summary>
        /// 绩效考核表单集合
        /// </summary>
        public static readonly IReadOnlyList<string> ExaminesFormDbNames = new[]
        {
            "FormExaminesGyzl",
            "FormExaminesGybq",
        };
    }

    public class FormExamines
    {
        public string id { get; set; }
        public string userName { get; set; }
        public string jobNo { get; set; }
        public string orgId { get; set; }
        public string orgName { get; set; }
        public string examineName { get; set; }
        public string examineType { get; set; }
        public DateTime examineDate { get; set; }
        public double fullNum { get; set; } = 0;
        public double selfNum { get; set; } = 0;
        public double managerNum { get; set; } = 0;
        public double finalNum { get; set; } = 0;
        public string remark { get; set; }
        public string managerId { get; set; }
        public string managerName { get; set; }
        public string assessmentItems { get; set; } // 考核项目列表，JSON字符串格式

    }
}
