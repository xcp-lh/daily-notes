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
    /// <summary>
    /// 
    /// </summary>
    [Table("SysUserSession")]
    [SugarTable("SysUserSession")]
    [Tenant("OA")]
    public class SysUserSession : StringEntity
    {

        //public SysUserSession() { } 


        /// <summary>
        /// 
        /// </summary>
        public string Token { get; set; }

        /// <summary>
        /// 
        /// </summary>
        public string SessionData { get; set; }

        /// <summary>
        /// 
        /// </summary>
        public DateTime ExpireTime { get; set; }

        /// <summary>
        /// 
        /// </summary>
        public DateTime CreateTime { get; set; }


        public string CreateId { get; set; }
    }
}
