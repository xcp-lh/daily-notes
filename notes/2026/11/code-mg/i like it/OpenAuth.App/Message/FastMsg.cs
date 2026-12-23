using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace OpenAuth.App.Message
{
    public class FastMsg
    {
        /// <summary>
        /// 用户ID
        /// </summary>
        public string userid {  get; set; }
        /// <summary>
        /// 用户名 JobNo
        /// </summary>
        public string username { get; set; }
        /// <summary>
        /// 消息类型
        /// </summary>
        public int msgtype { get; set; }
        /// <summary>
        /// 消息内容
        /// </summary>
        public string content { get; set; }
        /// <summary>
        /// 流程ID
        /// </summary>
        public string flowInstanceId { get; set; }

    }

    public class FastMsgRes
    {
        public string errorcode { get; set; }
        public string sessionid { get; set; }
        public string username { get; set; }
        public string nickname { get; set; }
    }
}
