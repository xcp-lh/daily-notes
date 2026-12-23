using OpenAuth.Repository.Domain;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace OpenAuth.App.Response
{
    public class TaskMainSimpleResp
    {

        public string Id { get; set; }

        public string ParentId { get; set; }

        
        public string TaskName { get; set; }
    }

    public class TopProjectResp :TaskMain
    {
        /// <summary>
        /// 直属上级
        /// </summary>
        public string  DirectSuperior { get; set; }

        public string non_productNames { get; set; }
    }
}
