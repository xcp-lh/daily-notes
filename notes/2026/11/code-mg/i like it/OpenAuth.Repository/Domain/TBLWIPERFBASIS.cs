using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using SqlSugar;

namespace OpenAuth.Repository.Domain
{
    /// <summary>
    ///  MES 异常单表
    /// </summary>
    [SugarTable("MESPROD.TBLWIPERFBASIS")]
    [Tenant("MES")]
    public class TBLWIPERFBASIS
    {
        /// <summary>
        /// 异常单号
        /// </summary>

        [SugarColumn(IsPrimaryKey =true)]
        public string ERFNO { get; set; }

        /// <summary>
        /// 
        /// </summary>
        public string LOTSERIAL { get; set; }

        /// <summary>
        /// 批号
        /// </summary>
        public string LOTNO { get; set; }

        
        /// <summary>
        /// PLM中异常单的上传的报告附件
        /// </summary>
        public string PLMFILE { get; set; }


        /// <summary>
        /// 附件状态
        /// </summary>
        public string PLMSTATUS { get; set; }
    }
}
