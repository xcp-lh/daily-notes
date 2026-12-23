using SqlSugar;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace OpenAuth.Repository.Domain
{

    [SugarTable("MESPROD.TBLOPBASIS")]
    [Tenant("MES")]
    public class TBLOPBASIS
    {
        public string opno { get; set; }
    }
}
