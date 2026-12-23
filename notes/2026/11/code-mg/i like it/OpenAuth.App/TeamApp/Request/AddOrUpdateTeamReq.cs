using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace OpenAuth.App.Request
{
    public class AddOrUpdateTeamReq
    {
        public string id { get; set; }



        public string orgId { get; set; }

        /// <summary>
        /// 
        /// </summary>
        public string team_name { get; set; }


        public List<CustomUserDto> userList { get; set; }


        /// <summary>
        /// 
        /// </summary>
        public string remark { get; set; }

        /// <summary>
        ///   ACTIVE OR INACTIVE 
        /// </summary>
        public string status { get; set; } = string.Empty;
    }

    public class QueryTeamInput
    {

        public string userAccount { get; set; }
        public string ParentId { get; set; }
        public string OrgId { get; set; }

        public int TaskLevel { get; set; }

        public int IsSkip { get; set; } = 1;
    }

    public class AddTaskTeamInput
    {

        /// <summary>
        /// 这里是指taskId
        /// </summary>
        public string Id { get; set; }

        public List<string> teamIds { get; set; } = new List<string>();
    }

    public class CustomUserDto
    {
        public string Id { get; set; }

        public string Name { get; set; }
    }
}
