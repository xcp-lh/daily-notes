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
    [Table("TopProject")]
    [SugarTable("TopProject")]
    [Tenant("PLM")]
    public class TopProject : StringEntity
    {
        /// <summary>
        /// 
        /// </summary>
        public string ProjectId { get; set; }

        /// <summary>
        /// 
        /// </summary>
        public DateTime CreateTime { get; set; }

        /// <summary>
        /// 
        /// </summary>
        public string CreateUser { get; set; }

        /// <summary>
        /// 生产周期
        /// </summary>
        public int productionCycle { get; set; }

        
        /// <summary>
        /// 
        /// </summary>

        public string ProjectGoal { get; set; }

        /// <summary>
        /// 
        /// </summary>
        public DateTime SampleTime { get; set; }

        /// <summary>
        /// 
        /// </summary>
        public DateTime MassProductionTime { get; set; }

        /// <summary>
        /// 
        /// </summary>
        public string IsAutomotiveStandard { get; set; }
    }
}
