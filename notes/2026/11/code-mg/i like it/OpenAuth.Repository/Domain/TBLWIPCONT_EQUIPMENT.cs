using SqlSugar;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace OpenAuth.Repository.Domain
{

    [SugarTable("MESPROD.TBLWIPCONT_EQUIPMENT")]
    [Tenant("MES")]
    public class TBLWIPCONT_EQUIPMENT
    {
        /// <summary>
        /// 
        /// </summary>
        public string LOTSERIAL { get; set; }
    }
}
