using OpenAuth.App.Request;
using OpenAuth.Repository.Domain;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace OpenAuth.App.ProcessTrialTaskApp.Request
{
    /// <summary>
    /// 
    /// </summary>
    public class AddOrUpdateProcessTrialTaskReq: ProcessTrialTask
    {
        ///// <summary>
        ///// 
        ///// </summary>
        //public string formJson { get; set; }

        ///// <summary>
        ///// 
        ///// </summary>
        //public string formData { get; set; }
    }


    public class UpdateWaitByLotNo
    {
        /// <summary>
        /// 批号
        /// </summary>
        public string LOTNO { get; set; }


        /// <summary>
        ///  [跟OA没关系 ===（从门禁系统触发 （但是我们没有门禁系统的Code.））]
        /// </summary>
        public string WAITSTAY_REASON { get; set; } = string.Empty;

        /// <summary>
        /// 等待预计流动时间
        /// </summary>
        public string WAITSTAY_TIME { get; set; } = string.Empty;

    }

    public class GetWaitStayListResp
    {
        /// <summary>
        /// 
        /// </summary>
        public string batchManagerStr { get; set; } = string.Empty;

        public string lotNoKeyWord { get; set; } = string.Empty;
    }


}
