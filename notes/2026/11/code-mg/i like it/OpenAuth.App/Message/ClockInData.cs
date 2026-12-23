using OpenAuth.App.Request;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace OpenAuth.App.Message
{
    public class ClockInData
    {
        public string code { get; set; }
        public string message { get; set; }
        public List<ClockInDataRes> data { get; set; }
    }

    public class ClockInDataRes
    {

        /// <summary>
        /// pin
        /// </summary>
        public string pin { get; set; }
        /// <summary>
        /// 用户名 JobNo
        /// </summary>
        public string name { get; set; }
        /// <summary>
        /// 部门
        /// </summary>
        public string deptName { get; set; }
        public string areaName { get; set; }
        /// <summary>
        /// 打卡时间
        /// </summary>
        public string eventTime { get; set; }
    }

    public class QueryClockInDataReq: PageReq
    {
        public string personPin { get; set; }
        public DateTime? startDate { get; set; } = DateTime.Now;
        public DateTime? endDate { get; set; } = DateTime.Now;
    }
}
