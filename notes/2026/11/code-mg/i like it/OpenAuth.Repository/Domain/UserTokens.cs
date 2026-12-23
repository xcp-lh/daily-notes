using OpenAuth.Repository.Core;
using SqlSugar;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace OpenAuth.Repository.Domain
{
    [Table("UserTokens")]
    //实体配置是哪个库
    [Tenant("OA")] //实体标为A表示是A库
    [SugarTable("UserTokens")]
    public partial class UserTokens : StringEntity
    {

        /// <summary>
        ///  用户账号
        /// </summary>
        public string UserAccount { get; set; }


        /// <summary>
        /// 
        /// </summary>
        public string LoginProvider { get; set; }

        /// <summary>
        ///  用户名
        /// </summary>
        public string Name { get; set; }


        /// <summary>
        ///  token值
        /// </summary>
        public string Value { get; set; }

        /// <summary>
        ///  创建时间
        /// </summary>
        public DateTime CreateTime { get; set; }

        /// <summary>
        ///  备注
        /// </summary>
        public string Remark { get; set; }

        /// <summary>
        /// 
        /// </summary>
        public string RemoteIp { get; set; }

        /// <summary>
        ///  客户端ID
        /// </summary>
        public string ClientId { get; set; }
    }
}
