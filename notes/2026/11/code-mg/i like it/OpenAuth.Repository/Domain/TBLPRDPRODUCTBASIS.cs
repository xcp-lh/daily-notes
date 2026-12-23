using SqlSugar;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace OpenAuth.Repository.Domain
{
    /// <summary>
    /// MES 产品基本资料表
    /// </summary>
    [SugarTable("MESPROD.TBLPRDPRODUCTBASIS")]
    [Tenant("MES")]
    public class TBLPRDPRODUCTBASIS
    {
        /// <summary>
        /// 
        /// </summary>
        public string PRODUCTNO { get; set; }

        /// <summary>
        /// 
        /// </summary>
        public string PRODUCTNAME { get; set; }


        public string PRODUCTVERSION { get; set; }

    }
}
