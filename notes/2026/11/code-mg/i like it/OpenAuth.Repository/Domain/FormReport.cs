using OpenAuth.Repository.Core;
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
    ///
    /// </summary>
    [Table("formReport")]
    [Tenant("OA")]
    public class FormReport : StringEntity
    {
        public FormReport()
        {
            this.ReporType = "";
            this.Evaluate = "";
            this.ReporDesc = "";
            this.Remark = "";
            this.FilePath = "";
            this.CreateTime = DateTime.Now;
            this.FileId = "";
            this.ReporVersion = "";
            this.FileName = "";
            this.ReporLable = "";
            this.ReporNo = "";
            this.CreateTd = "";
            this.Status = "";
            this.CreateUserName = "";
            this.ReporName = "";
            this.DeleteMark = 0;
        }
        /// <summary>
        ///编号类型
        /// </summary>
        [Description("编号类型")]
        public string ReporType { get; set; }

        /// <summary>
        ///评价
        /// </summary>
        [Description("评价")]
        public string Evaluate { get; set; }

        /// <summary>
        ///报告概要
        /// </summary>
        [Description("报告概要")]
        public string ReporDesc { get; set; }

        /// <summary>
        ///备注
        /// </summary>
        [Description("备注")]
        public string Remark { get; set; }

        /// <summary>
        ///文件路径
        /// </summary>
        [Description("文件路径")]
        public string FilePath { get; set; }

        /// <summary>
        ///创建时间
        /// </summary>
        [Description("创建时间")]
        public DateTime? CreateTime { get; set; }

        /// <summary>
        ///附件表中的ID
        /// </summary>
        [Description("附件表中的ID")]
        public string FileId { get; set; }

        /// <summary>
        ///版本号
        /// </summary>
        [Description("版本号")]
        public string ReporVersion { get; set; }

        /// <summary>
        ///文件名称
        /// </summary>
        [Description("文件名称")]
        public string FileName { get; set; }

        /// <summary>
        ///报告标签
        /// </summary>
        [Description("报告标签")]
        public string ReporLable { get; set; }

        /// <summary>
        ///报告编号
        /// </summary>
        [Description("报告编号")]
        public string ReporNo { get; set; }

        /// <summary>
        ///创建人
        /// </summary>
        [Description("创建人")]
        public string CreateTd { get; set; }

        /// <summary>
        /// 创建人名称
        /// </summary>
        [Description("创建人名称")]
        public string CreateUserName { get; set; }

        /// <summary>
        ///状态
        /// </summary>
        [Description("状态")]
        public string Status { get; set; }

        /// <summary>
        /// 报告名称
        /// </summary>
        [Description("报告名称")]
        public string ReporName { get; set; }

        /// <summary>
        ///删除标记
        /// </summary>
        [Description("删除标记")]
        public int? DeleteMark { get; set; }

        /// <summary>
        /// 密保等级
        /// </summary>
        [Description("密保等级")]
        public string ConfLevel { get; set; }

        /// <summary>
        /// 可见部门ID
        /// </summary>
        [Description("可见部门ID")]
        public string VisibleDeptId { get; set; }

        /// <summary>
        ///所属流程id
        /// </summary>
        [Description("所属流程id")]
        public string FlowInstanceId { get; set; }

        /// <summary>
        /// PLM项目ID
        /// </summary>
        public string ProjectId { get; set; }

        /// <summary>
        /// PLM报告分类
        /// </summary>
        public string CategoryName { get; set; }

        /// <summary>
        /// 审核数据
        /// </summary>
        [NotMapped]
        public FlowInstance flowInstance { get; set; }

        /// <summary>
        /// 附件数据
        /// </summary>
        [NotMapped]
        public UploadFile uploadFile { get; set; }
    }
}
