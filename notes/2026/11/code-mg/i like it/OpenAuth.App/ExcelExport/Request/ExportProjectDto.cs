using OpenAuth.Repository.Domain;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace OpenAuth.App.Request
{
    public class ExportProjectDto
    {
        public long? RootProjectId { get; set; }
        public string TaskLabel { get; set; }


        public string OrgId { get; set; }
    }

    public class ImportProjectDto //: TaskMain
    {
        public List<FakeItem> Items { get; set; } = new List<FakeItem>();

        public string OrgId { get; set; }
    }

    public class FakeItem
    {
        public string id { get; set; } = "";
        public string parentId { get; set; } = ""; //根节点前端传 "0"
        public string level { get; set; } = "0";
        public string taskName { get; set; } = "";
        public string startDate { get; set; } = "";
        public string endDate { get; set; } = "";
        public string progress { get; set; } = "";
        public string owner { get; set; } = "";
        public string status { get; set; } = "";
        public string sort { get; set; } = "";
        public string assistant { get; set; } = "";
        public string content { get; set; } = "";
        public string standard { get; set; } = "";

        // ✅新增两个字段
        public string taskLabel { get; set; } = "";
        public string ganttType { get; set; } = "";
        //public GanttType ganttType { get; set; }
    }
}
