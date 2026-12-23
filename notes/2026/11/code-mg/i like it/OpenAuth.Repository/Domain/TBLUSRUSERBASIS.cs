using SqlSugar;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace OpenAuth.Repository.Domain
{

    [SugarTable("MESPROD.TBLUSRUSERBASIS")]
    [Tenant("MES")]
    public class TBLUSRUSERBASIS
    {
        public string userno { get; set; }
    }
}
