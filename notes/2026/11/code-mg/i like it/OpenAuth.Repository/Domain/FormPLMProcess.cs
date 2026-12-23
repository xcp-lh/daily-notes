using OpenAuth.Repository.Core;
using SqlSugar;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace OpenAuth.Repository.Domain
{
    /// <summary>
    ///  工艺开发项目书
    /// </summary>
    [Table("FormPLMProcess")]
    [SugarTable("FormPLMProcess")]
    [Tenant("OA")]
    public class FormPLMProcess : StringEntity
    {
        public FormPLMProcess() 
        {
            
        }


        /// <summary>
        ///         
        /// </summary>
            
        public string project_name { get; set; }


        /// <summary>
        /// Gets or sets the application code associated with the current instance.
        /// </summary>

        public string application_code { get; set; }


        public string leader { get; set; }
        public string pre_product_name { get; set; }
        public string pre_product_model { get; set; }

        /// <summary>
        /// 需求片数
        /// </summary>
        public string required_quantity { get; set; }

        /// <summary>
        /// 经费概算
        /// </summary>
        public string budget { get; set; }

        /// <summary>
        /// 
        /// </summary>
        public string test_purpose { get; set; }

        

        public DateTime? application_date { get; set; }
        public string responsible_dept { get; set; }
        public string review { get; set; }

        public string approve { get; set; }

        public string prepared_by { get; set; }

        public string dept_countersign_str { get; set; }


        /// <summary>
        /// 父级ID  
        /// </summary>
        public string parent_id { get; set; }

        /// <summary>
        /// 
        /// </summary>
        public string project_id { get; set; }

        /// <summary>
        /// 研发负责人
        /// </summary>
        public string researchAndDev_person { get; set; }


        public string process_person { get; set; }

        public string process_integration_person { get; set; }



        /// <summary>
        /// 
        /// </summary>
        public int? DeleteMark { get; set; }

        public string purchase_person { get; set; }

        public string production_person { get; set; }

        public string finance_person { get; set; }
        public string quality_person { get; set; }

        
        /// <summary>
        /// 流程ID
        /// </summary>
        public string flowInstance_id { get; set; }
        public string create_id { get; set; }
        public DateTime created_time { get; set; }

        public DateTime? updated_time { get; set; }
        
        public DateTime? required_date { get; set; }

        public DateTime? completed_date { get; set; }

        /// <summary>
        /// 审核数据
        /// </summary>
        [NotMapped]
        [SugarColumn(IsIgnore = true)]
        public FlowInstance flowInstance { get; set; }

    }
}
