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
    public class TeamSearchReq
    {

        public string team_name { get; set; } = string.Empty;

        public string Id { get; set; }

        //public int MyProperty { get; set; }

        public string OrgId { get; set; }
    }
}
