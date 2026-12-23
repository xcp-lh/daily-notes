using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace OpenAuth.App.Request
{
    /// <summary>
    /// 
    /// </summary>
    public class GetMesJobByLotNoReq
    {
        /// <summary>
        /// 批号
        /// </summary>
        public string LOTNO { get; set; }


        /// <summary>
        /// 要带具体时间查  （后端暂时不管慢不慢，shuai说没办法 业务就是要这样）
        /// </summary>
        public string IsDetailDate { get; set; }
    }
}
