using Newtonsoft.Json.Linq;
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
    public class TeamDto
    {
        /// <summary>
        /// 团队ID
        /// </summary>
        public string Id { get; set; }

        /// <summary>
        /// 团队名称
        /// </summary>
        public string  team_name { get; set; }

        /// <summary>
        /// 
        /// </summary>
        public string status { get; set; }

        /// <summary>
        /// 备注
        /// </summary>
        public string remark { get; set; }

        /// <summary>
        /// 关联用户数
        /// </summary>
        public int relation_user_count { get; set; } = 0;

        /// <summary>
        /// 关联部门数 （是否有必要？ luo :这更好）
        /// </summary>
        public int relation_dept_count { get; set; } = 0;

        /// <summary>
        /// 
        /// </summary>
        public List<TeamUserDto>   listUser   { get; set; } 
    }

    public class TeamUserDto
    {
        public string Id { get; set; }

        public string Account { get; set; }

        public string Name { get; set; }
    }
}
