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
    [SugarTable("MESPROD.TBLWIPLOTLOG")]
    [Tenant("MES")]
    public class TBLWIPLOTLOG
    {
        /// <summary>
        /// 
        /// </summary>
        public DateTime ENDTIME { get; set; }

        /// <summary>
        /// 
        /// </summary>
        public DateTime STARTTIME { get; set; }


        /// <summary>
        /// 
        /// </summary>
        public string LOTSERIAL { get; set; }

        /// <summary>
        /// 
        /// </summary>
        public string LOTNO { get; set; }
    }
}
