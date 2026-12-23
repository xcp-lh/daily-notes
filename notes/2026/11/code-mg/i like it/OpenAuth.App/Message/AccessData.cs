using OpenAuth.App.Request;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace OpenAuth.App.Message
{
    public class AccessData
    {
        public string code { get; set; }
        public string message { get; set; }
        public List<AccessDataRes> data { get; set; }
    }
    public class AccessDataRes
    {
		public string id { get; set; }
        public DateTime eventTime { get; set; }
        public string pin { get; set; }
        public string name { get; set; }
        public string lastName { get; set; }
        public string deptName { get; set; }
        public string areaName { get; set; }
        public string cardNo { get; set; }
        public string devSn { get; set; }
        public string verifyModeName { get; set; }
        public string eventName { get; set; }
        public string eventPointName { get; set; }
        public string readerName { get; set; }
        public string accZone { get; set; }
        public string devName { get; set; }
        public int logId { get; set; }
        public int eventNo { get; set; }
        public int eventLevel { get; set; }
        public string doorName { get; set; }
    }
    public class QueryAccessDataReq : PageReq
    {
        public string personPin { get; set; }
        public DateTime? startDate { get; set; } = DateTime.Now;
        public DateTime? endDate { get; set; } = DateTime.Now;
    }
}
