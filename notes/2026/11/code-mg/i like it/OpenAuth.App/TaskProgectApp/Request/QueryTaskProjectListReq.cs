using OpenAuth.Repository.Domain;
using System.Collections.Generic;
using System;

namespace OpenAuth.App.Request
{

    public class ProjectDetailResponse
    {
        public TaskMain Project { get; set; }
        public List<BurnDownData> BurnDownData { get; set; }
        public List<TaskMain> ParentTasks { get; set; }
        public List<TaskStatusData> TaskStatus { get; set; }
    }

    public class BurnDownData
    {
        public DateTime Date { get; set; }
        public int UnfinishedTaskCount { get; set; }
    }

    public class TaskStatusData
    {
        public string TaskStatus { get; set; }
        public int Count { get; set; }
    }
}
