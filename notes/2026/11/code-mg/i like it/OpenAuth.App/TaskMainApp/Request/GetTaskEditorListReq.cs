using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace OpenAuth.App.Request
{
    public class GetTaskEditorListReq
    {

        public string ParentId { get; set; }

        public string OrgId { get; set; }


        public int TaskLevel { get; set; }
    }
}
