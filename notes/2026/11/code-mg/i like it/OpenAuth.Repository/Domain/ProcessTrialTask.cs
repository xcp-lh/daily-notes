using OpenAuth.Repository.Core;
using SqlSugar;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;
using System.Text.Json.Serialization;

namespace OpenAuth.Repository.Domain
{
    /// <summary>
    /// 工艺试验任务书实体类（字段使用下划线命名）  || 工艺开发项目书
    /// </summary>
    [Table("process_trial_task")]
    [SugarTable("process_trial_task")]
    public class ProcessTrialTask : StringEntity
    {
        public ProcessTrialTask()
        {
            this.record_code = "";
            this.version = "";
            this.project_name = "";
            this.project_type = 1; //默认单选
            this.application_code = "";
            this.responsible_dept = "";
            this.leader = "";
            this.pre_product_name = "";
            this.pre_product_model = "";
            this.required_quantity = string.Empty;
            this.budget = "";
            this.test_purpose = "";
            this.main_tasks_division = "";
            this.current_conditions_measures = "";
            this.expected_benefits = "";

            this.prepared_by = "";
            this.review = "";

        }

        /// <summary>
        /// 项目ID
        /// </summary>
        public string project_id { get; set; }

        /// <summary>
        /// 腹肌ID
        /// </summary>
        public string parent_id { get; set; }
        /// <summary>
        /// 记录编号
        /// </summary>
        public string record_code { get; set; }

        /// <summary>
        /// 部门ID
        /// </summary>
        public string org_id { get; set; }

        /// <summary>
        /// 用户账号 ||工号
        /// </summary>
        public string user_account { get; set; }
        /// <summary>
        /// 版本号
        /// </summary>
        public string version { get; set; }

        /// <summary>
        /// 项目名称
        /// </summary>
        public string project_name { get; set; }

        /// <summary>
        /// 项目类型
        /// </summary>
        public int project_type { get; set; }

        /// <summary>
        /// 申请单编号
        /// </summary>
        public string application_code { get; set; }

        /// <summary>
        /// 责任部门
        /// </summary>
        public string responsible_dept { get; set; }


        /// <summary>
        /// 协助部门
        /// </summary>
        [NotMapped]
        [SugarColumn(IsIgnore = true)]
        public string[] dept_countersign { get; set; }

        /// <summary>
        /// 
        /// </summary>

        public string dept_countersign_str { get; set; }

        /// <summary>
        /// 负责人
        /// </summary>
        public string leader { get; set; }

        /// <summary>
        /// 申请时间
        /// </summary>
        public DateTime? application_date { get; set; }

        /// <summary>
        /// 预用产品名称
        /// </summary>
        public string pre_product_name { get; set; }

        /// <summary>
        /// 预用产品型号
        /// </summary>
        public string pre_product_model { get; set; }

        /// <summary>
        /// 需求片数
        /// </summary>
        public string required_quantity { get; set; }

        /// <summary>
        /// 经费概算  :罗工建议目纯文本
        /// </summary>
        public string budget { get; set; }

        /// <summary>
        /// 审核
        /// </summary>
        public string review { get; set; }

        /// <summary>
        /// 批准
        /// </summary>
        public string approve { get; set; }

        /// <summary>
        /// 试验目的
        /// </summary>
        public string test_purpose { get; set; }

        /// <summary>
        /// 试验主要任务及分工
        /// </summary>
        public string main_tasks_division { get; set; }

        /// <summary>
        /// 现有条件和将要采取的措施
        /// </summary>
        public string current_conditions_measures { get; set; }

        /// <summary>
        /// 预期的技术和经济效益
        /// </summary>
        public string expected_benefits { get; set; }

        /// <summary>
        /// 要求日期
        /// </summary>
        public DateTime? required_date { get; set; }

        /// <summary>
        /// 完成日期
        /// </summary>
        public DateTime? completed_date { get; set; }

        /// <summary>
        /// 编制
        /// </summary>
        public string prepared_by { get; set; }

        /// <summary>
        /// 创建时间
        /// </summary>
        public DateTime created_time { get; set; }

        /// <summary>
        /// 
        /// </summary>
        public string create_id { get; set; }
        /// <summary>
        /// 更新时间
        /// </summary>
        public DateTime updated_time { get; set; }

        /// <summary>
        /// 是否删除
        /// </summary>
        public int is_delete { get; set; } = 0;


        /// <summary>
        /// 流程实例ID
        /// </summary>
        public string flowInstance_id { get; set; }
        #region 协助部门会签后 ，各部门选择的责任人( 甩锅的传统)
        [NotMapped]
        [SugarColumn(IsIgnore = true)]
        public string[] researchAndDev_person { get; set; }
        [NotMapped]
        [SugarColumn(IsIgnore = true)]
        public string[] purchase_person { get; set; }
        [NotMapped]
        [SugarColumn(IsIgnore = true)]
        public string[] production_person { get; set; }
        [NotMapped]
        [SugarColumn(IsIgnore = true)]
        public string[] quality_person { get; set; }
        [NotMapped]
        [SugarColumn(IsIgnore = true)]
        public string[] finance_person { get; set; }
        [NotMapped]
        [SugarColumn(IsIgnore = true)]
        public string[] process_person { get; set; }
        [NotMapped]
        [SugarColumn(IsIgnore = true)]
        public string[] process_integration_person { get; set; }
        #endregion


        /// <summary>
        /// 任务分工 ，2025年11月25日09:55:35 
        /// </summary>

        public string task_division { get; set; }

        public string textarea_a11 { get; set; }

        public string textarea_a12 { get; set; }

        public string textarea_a13 { get; set; }

        public string textarea_a21 { get; set; }
        public string textarea_a22 { get; set; }
        public string textarea_a23 { get; set; }

        public string textarea_a31 { get; set; }

        public string textarea_a32 { get; set; }
        public string textarea_a33 { get; set; }


        /// <summary>
        /// 
        /// </summary>
        public string project_data_analysis { get; set; }


        /// <summary>
        /// 
        /// </summary>
        public string optimization_items { get; set; }

        /// <summary>
        ///  暂时注释
        ///// </summary>
        [NotMapped]
        //[SugarColumn(IsIgnore = true)]
        //[JsonIgnore] //可以试试这个
        public string file_upload { get; set; }
    }
}
