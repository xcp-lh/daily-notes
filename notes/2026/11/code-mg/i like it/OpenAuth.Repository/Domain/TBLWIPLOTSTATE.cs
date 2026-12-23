using SqlSugar;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace OpenAuth.Repository.Domain
{
    [SugarTable("MESPROD.TBLWIPLOTSTATE")]
    [Tenant("MES")]
    public class TBLWIPLOTSTATE
    {
        /// <summary>
        /// 批号
        /// </summary>
        public string BASELOTNO { get; set; }


        /// <summary>
        /// 
        /// </summary>
        public string LOTNO { get; set; }


        /// <summary>
        /// 批次用途
        /// </summary>
        public string PLM_PURPOSE { get; set; }

        /// <summary>
        /// 备注
        /// </summary>
        public string PLM_REMARK { get; set; }

        /// <summary>
        /// 滞留原因
        /// </summary>
        public string STAY_REASON { get; set; }
    }
}
