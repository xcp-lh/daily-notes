using SqlSugar;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace OpenAuth.Repository.Domain
{
    /// <summary>
    /// 
    /// </summary>
    [SugarTable("MESPROD.TBLWIPLOTBASIS")]
    [Tenant("MES")]
    public class TBLWIPLOTBASIS
    {
        /// <summary>
        /// 产品编号
        /// </summary>
        public string PRODUCTNO { get; set; }

        /// <summary>
        /// 
        /// </summary>
        public string CREATOR { get; set; }

        
        /// <summary>
        /// 批号
        /// </summary>
        public string BASELOTNO { get; set; }


        /// <summary>
        /// 2026年8月6日14:56:53  
        /// </summary>
        public int STATUS { get; set; }
    }
}
