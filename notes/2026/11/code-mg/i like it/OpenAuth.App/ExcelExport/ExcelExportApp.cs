using Infrastructure;
using Infrastructure.Extensions;
using Microsoft.AspNetCore.Mvc;
using Newtonsoft.Json;
using OpenAuth.App.Interface;
using OpenAuth.App.Request;
using OpenAuth.Repository.Domain;
using Quartz.Util;
using SqlSugar;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Diagnostics.Contracts;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace OpenAuth.App.ExcelExport
{
    public class ExcelExportApp
    {
        private readonly ISqlSugarClient _db;
        private readonly IAuth _auth;
        public ExcelExportApp(ISqlSugarClient db, IAuth auth)

        {
            _db = db;
            _auth = auth;
        }



        public async Task<int> ExImportSheetsAsync(ImportProjectDto request)
        {
            var loginContext = _auth.GetCurrentUser();
            if (loginContext == null)
                throw new CommonException("登录已过期", Define.INVALID_TOKEN);

            var list = request.Items;
            if (list == null || list.Count == 0)
            {
                throw new CommonException("导入EXCEL DATA IS EMPTY", Define.INVALID_TOKEN);
            }

            var returnIndex = 0;
            var pro__Obj = list.Where(e => e.parentId == "0").FirstOrDefault();

            if (pro__Obj == null)
            {
                throw new CommonException(" EXCEL DATA中 无根节点数据 ", Define.INVALID_TOKEN);
            }
            var project_id = pro__Obj.id;
            var insert_list = new List<TaskMain>();

            var tktr_User = await _db.AsTenant().QueryableWithAttr<User>().Where(e => e.Name == pro__Obj.owner).FirstAsync();
            if (tktr_User == null)
            {
                throw new CommonException(" OA 无此负责人用户 ", Define.INVALID_TOKEN);
            }

            foreach (var item in list)
            {
                //var itemSORT = !string.IsNullOrWhiteSpace(item.sort) ? Convert.ToInt32(item.sort) : 0;

                var mainItem = new TaskMain()
                {
                    Id = item.id,
                    StartTime = Convert.ToDateTime(item.startDate),
                    EndTime = Convert.ToDateTime(item.endDate),
                    PlanEndTime = Convert.ToDateTime(item.endDate),
                    PlanStartTime = Convert.ToDateTime(item.startDate),
                    IsDelete = false,
                    OrgId =  request.OrgId, //"LYTK",
                    ProjectId = project_id,
                    CreateUser = loginContext.User.Id,
                    CreateTime = DateTime.Now,
                    OwnerList = tktr_User.Id,
                    OwnerNames = item.owner, //
                    TaskLabel = item.taskLabel,
                    TaskContent = item.content,
                    AssistantNames = item.assistant,
                    //AssistantList = 
                    ParentId = item.parentId,
                    GanttType = item.ganttType,
                    TaskStatus = item.status,
                    CompletionStandard = item.standard,
                    Remark = item.progress.Trim('%'),
                    Progress = Convert.ToDecimal(item.progress.Trim('%')),
                    Sort = Convert.ToInt32(item.level),
                    TaskName = item.taskName
                };

                if (string.IsNullOrWhiteSpace(item.parentId))
                {
                    mainItem.ParentId = project_id;
                }
                insert_list.Add(mainItem);
            }

            if (insert_list.Count > 0)
            {
                returnIndex = await _db.Insertable<TaskMain>(insert_list).ExecuteCommandAsync();
            }

            return returnIndex;
        }

        /// <summary>
        /// 获取所有导出的Sheet数据（每个根项目一个Sheet，含层级序号）
        /// </summary>
        public async Task<List<TaskExportSheet>> GetExportSheetsAsync( ExportProjectDto dto)
        {
            List<TaskMain> all = await _db.Queryable<TaskMain>()
                  //.Where(e => e.TaskLabel == "二极管研发项目" || e.TaskLabel == "MOS研发项目")
                  .Where(e=>e.IsDelete ==false && e.OrgId == dto.OrgId)
                  //.WhereIF(dto.OrgId == "XRX", e => e.OrgId == dto.OrgId)

                .OrderBy(e => e.Id).ToListAsync();

            List<TaskMain> roots = all
                //.Where(e=> e.OrgId == dto.OrgId)
                 //.Where(e => )
                 .Where(e => e.ParentId == "0"  && e.IsDelete ==false)
                 .WhereIF(dto.OrgId =="XRX" , e=>e.OrgId == dto.OrgId)
                 .WhereIF(dto.OrgId == "LYTK" && dto.TaskLabel == "工艺", e => e.TaskLabel.Contains(dto.TaskLabel))
                .WhereIF(dto.OrgId == "LYTK" && dto.TaskLabel !="工艺" , e => e.TaskLabel == "二极管研发项目" || e.TaskLabel == "MOS研发项目")
                 .OrderByDescending(e=>e.CreateTime).ToList();

            if (roots.Count > 500)
            {
                throw new Exception("无法导出500个sheetName ");
            }

            List<TaskExportSheet> sheets = new();
            int rootIndex = 0;   // 根项目序号，从1开始
            var taskApprovalTask = await _db.AsTenant()
                    .QueryableWithAttr<TaskLog>().Where(e => e.LogType == "审批")
                    .Where(e => e.LogContent.Contains("结果为通过"))
                     .Where(e => e.ProjectId  !="")
                    .WhereIF(false, e => e.Id == "1")
                    //.OrderByDescending(e => e.CreateTime)
                    .Select(e => new TaskLog() { 
                    
                    Id = e.Id,
                    LogContent =e.LogContent,
                    ProjectId  = e.ProjectId,
                    TaskId  = e.TaskId,
                    CreateUser = e.CreateUser,
                    CreateTime = e.CreateTime,
                    LogType = e.LogType
                    })

                    .ToListAsync();

            foreach (var root in roots)
            {
                rootIndex++;

                var this_name = string.Empty;
                if (!string.IsNullOrWhiteSpace(root.ProjectInfo))
                {
                    ProjectInfoJson iOne = JsonConvert.DeserializeObject<ProjectInfoJson>(root.ProjectInfo);

                    this_name = iOne.ProjectSubName; //项目检测
                    //if (!listOne.Contains(iOne.ProjectNo) && !string.IsNullOrWhiteSpace(iOne.ProjectNo))
                    //{
                    //    listOne.Add(iOne.ProjectNo);
                    //}

                    //if (!listTwo.Contains(iOne.ProjectSubName) && !string.IsNullOrWhiteSpace(iOne.ProjectSubName))
                    //{
                    //    listTwo.Add(iOne.ProjectSubName);
                    //}
                    //listTwo.Add(iOne.ProjectSubName);
                }


                List<TaskExportRow> rows = new();
                // 根节点自身，层级序号 1
                rows.Add(ToRow(root, "1"));

                // 递归子节点
                BuildChildren(root.Id.ToString(), "1", all, rows, taskApprovalTask);

                // sheet名称带根项目序号
                sheets.Add(new TaskExportSheet
                {
                    SheetName = !string.IsNullOrWhiteSpace(this_name) ? $"{rootIndex}.{this_name}" : $"{rootIndex}.{root.TaskName}",
                    Rows = rows
                });
            }

            return sheets;
        }

        /// <summary>
        /// 递归构建子节点，parentId 为父节点Id的字符串
        /// </summary>
        private static void BuildChildren(string parentId, string parentSerial, List<TaskMain> all, List<TaskExportRow> rows,List<TaskLog> listLogs)
        {
            List<TaskMain> children = all
                .Where(x => x.ParentId == parentId)
                .OrderBy(x => x.Sort)
                .ToList();

            int idx = 1;
            foreach (var child in children)
            {
                string serial = $"{parentSerial}.{idx}";

                var log_USER =  listLogs.Where(e => e.TaskId == child.Id).OrderByDescending(e=>e.CreateTime).FirstOrDefault();

                if (log_USER != null)
                {
                    child.CreateTime = log_USER.CreateTime; // 临时用
                    child.ProjectName = log_USER.CreateUser; // 临时用，本身projectName就是没用的
                }

                rows.Add(ToRow(child, serial));

                BuildChildren(child.Id.ToString(), serial, all, rows, listLogs);
                idx++;
            }
        }

        private static TaskExportRow ToRow(TaskMain m, string serial)
        {
            DateTime? startDate = m.PlanStartTime; // 从数据库获取的开始时间
            DateTime? endDate = m.PlanEndTime;   // 从数据库获取的结束时间

            var now = DateTime.Now;

            // 检查两个时间是否都有值
            int? days = null;
            var ex_days = 0;
            if (startDate.HasValue && endDate.HasValue)
            {
                // 相减得到 TimeSpan，再取 Days 属性
                days = (endDate.Value - startDate.Value).Days;
                ex_days = (endDate.Value - now).Days;

            }

            // 或者使用三元运算符简化
            int? totalDays = (startDate.HasValue && endDate.HasValue)
                ? (int?)(endDate.Value - startDate.Value).Days
                : null;

            if (ex_days > 0)
            {
                ex_days = 0;
            }

            return new TaskExportRow
            {
                SerialNo = serial,
                Id = m.Id,
                TaskName = m.TaskName,
                Content = m.TaskContent,
                Assistant = m.AssistantNames,
                Progress = m.Progress.ToString(),
                StartDate = m.PlanStartTime,//开始日期
                PlanEndDate = m.PlanEndTime,//计划结束日期
                Period = (totalDays+1).ToString(),
                SubTime = m.SubTime,
                ExpectedDays = m.Progress >99 ? 0: ex_days,  //逾期天数
                Reviewer = m.ProjectName,
                ReviewTime = m.CreateTime,
                CompletionStandard = m.CompletionStandard,
                //PendingReviewer = m.PendingReviewer
            };
        }
    }


    public class TaskExportRow
    {
        public string SerialNo { get; set; } = string.Empty;   // 1 / 1.1 / 1.1.1
        public string Id { get; set; }
        public string TaskName { get; set; } = string.Empty;
        public string Content { get; set; } = string.Empty;
        public string Assistant { get; set; } = string.Empty;
        public string Progress { get; set; } = string.Empty;
        public DateTime? StartDate { get; set; }
        public DateTime? PlanEndDate { get; set; }
        public string Period { get; set; } = string.Empty;
        public DateTime? SubTime { get; set; }
        public int? ExpectedDays { get; set; }
        public string Reviewer { get; set; } = string.Empty;
        public DateTime? ReviewTime { get; set; }
        public string CompletionStandard { get; set; } = string.Empty;
        public string PendingReviewer { get; set; } = string.Empty;
    }


    /// <summary>
    /// 导出一个Sheet（一个根项目）
    /// </summary>
    public class TaskExportSheet
    {
        public string SheetName { get; set; } = string.Empty;  // 根节点taskName
        public List<TaskExportRow> Rows { get; set; } = new();
    }
}
