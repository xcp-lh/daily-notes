

using Infrastructure;
using Microsoft.AspNetCore.Mvc;
using OfficeOpenXml;
using OpenAuth.App.ExcelExport;
using OpenAuth.App.Request;
using System;
using System.Collections.Generic;
using System.IO;
using System.Threading.Tasks;

namespace OpenAuth.WebApi.Controllers
{


    [Route("api/[controller]/[action]")]
    [ApiController]
    [ApiExplorerSettings(GroupName = "TEST接口_EXCELEXPORT")]
    //[Route("api/[controller]")]
    //[ApiController]
    public class ExcelExportController : ControllerBase
    {
        private readonly ExcelExportApp _dataService;

        public ExcelExportController(ExcelExportApp dataService)
        {
            _dataService = dataService;
        }

        /// <summary>
        /// 多项目维度导出同一个excel
        /// </summary>
        /// <param name="dto"></param>
        /// <returns></returns>
        [HttpGet("ExportProjectMultiSheet")]
        public async Task<IActionResult> ExportProjectMultiSheet([FromQuery] ExportProjectDto dto)
        {
            // =========随机生成150个根项目，项目名称随机=========
            const int rootCount = 150;
            Random random = new Random();
            string[] nameSuffixes = new string[]
            {
            "研发项目", "测试项目", "改造项目", "升级项目", "验证项目",
            "调试项目", "优化项目", "建设项目", "开发项目", "试制项目",
            "工艺项目", "质量项目", "物流项目", "自动化项目", "数字化项目"
            };

            List<RootProjectItem> rootProjectList = new List<RootProjectItem>();
            for (int i = 0; i < rootCount; i++)
            {
                // 随机取一个后缀 + 随机4位字母，保证名称不重复
                string suffix = nameSuffixes[random.Next(nameSuffixes.Length)];
                string randomCode = Guid.NewGuid().ToString("N").Substring(0, 4).ToUpper();
                rootProjectList.Add(new RootProjectItem
                {
                    Id = i + 1,
                    ProjectName = $"测试根项目_{suffix}_{randomCode}"
                });
            }

            byte[] excelBytes;

            using (var excelPackage = new ExcelPackage())
            {
                // 用 for 循环，拿到 index 序号
                for (int i = 0; i < rootProjectList.Count; i++)
                {
                    var rootProject = rootProjectList[i];

                    //#region sheet名称：序号.项目名称，再过滤非法字符+截断31位
                    // ⭐序号从1开始，格式：1.测试根项目_xxx
                    string sheetName = $"{i + 1}.{rootProject.ProjectName}";

                    char[] invalidChars = new char[] { '\\', '/', ':', '*', '?', '[', ']' };
                    foreach (var c in invalidChars)
                    {
                        sheetName = sheetName.Replace(c.ToString(), "");
                    }
                    if (sheetName.Length > 31)
                        sheetName = sheetName.Substring(0, 31);
                    if (string.IsNullOrWhiteSpace(sheetName))
                        sheetName = $"项目_{rootProject.Id}";
                    //#endregion

                    var worksheet = excelPackage.Workbook.Worksheets.Add(sheetName);

                    //表头
                    worksheet.Cells[1, 1].Value = "ID";
                    worksheet.Cells[1, 2].Value = "任务名称";
                    worksheet.Cells[1, 3].Value = "负责人";
                    worksheet.Cells[1, 4].Value = "开始时间";
                    worksheet.Cells[1, 5].Value = "结束时间";
                    worksheet.Cells[1, 6].Value = "备注";

                    using (var range = worksheet.Cells[1, 1, 1, 6])
                    {
                        range.Style.Font.Bold = true;
                    }

                    //模拟每个根项目下面5条子明细数据
                    List<ProjectDetailItem> detailList = new List<ProjectDetailItem>();
                    for (int j = 0; j < 5; j++)
                    {
                        detailList.Add(new ProjectDetailItem
                        {
                            Id = rootProject.Id * 100 + j + 1,
                            TaskName = $"{rootProject.ProjectName} — 子任务{j + 1}",
                            Owner = $"测试人员{(char)('A' + j)}",
                            StartTime = DateTime.Now.AddDays(-j * 3),
                            EndTime = DateTime.Now.AddDays(j * 2),
                            Remark = $"这是{sheetName}的第{j + 1}条测试记录"
                        });
                    }

                    int rowIndex = 2;
                    foreach (var item in detailList)
                    {
                        worksheet.Cells[rowIndex, 1].Value = item.Id;
                        worksheet.Cells[rowIndex, 2].Value = item.TaskName;
                        worksheet.Cells[rowIndex, 3].Value = item.Owner;
                        worksheet.Cells[rowIndex, 4].Value = item.StartTime;
                        worksheet.Cells[rowIndex, 5].Value = item.EndTime;
                        worksheet.Cells[rowIndex, 6].Value = item.Remark;
                        rowIndex++;
                    }

                    if (worksheet.Dimension != null)
                    {
                        worksheet.Cells[worksheet.Dimension.Address].AutoFitColumns();
                    }
                }

                excelBytes = await excelPackage.GetAsByteArrayAsync();
            }

            var ms = new MemoryStream(excelBytes);
            ms.Position = 0;

            return File(ms,
                contentType: "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet",
                fileDownloadName: $"根项目汇总导出_{DateTime.Now:yyyyMMddHHmmss}.xlsx");
        }



        /// <summary>
        /// 导入一个项目树 
        /// </summary>
        /// <param name="dto"></param>
        /// <returns></returns>
        [HttpPost]
        public async Task<Response> ExImportSheetsAsync( ImportProjectDto input)
        {
            var res = new Response();
             await _dataService.ExImportSheetsAsync(input);
            return res;
        }

        [HttpGet]
        public async Task<IActionResult> ExportProjectMultiSheet2([FromQuery] ExportProjectDto dto)
        {
            List<TaskExportSheet> sheets = await _dataService.GetExportSheetsAsync(dto);

            // 表头14列（sheetData.SheetName已带序号，如"1.测试一项目"）
            string[] headers = new string[]
            {
            "序号", "任务名称", "具体实施内容", "协助人", "进度",
            "开始日期", "计划结束日期", "周期", "上报完成时间", "逾期天数",
            "审核人", "审核时间", "完成标准"
            //, "待审核人"
            };
            int colCount = headers.Length;

            byte[] excelBytes;
            using (var excelPackage = new ExcelPackage())
            {
                foreach (var sheetData in sheets)
                {
                    // sheet名称：过滤非法字符 + 截断31位（序号已含在名称里）
                    string sheetName = sheetData.SheetName;
                    char[] invalidChars = new char[] { '\\', '/', ':', '*', '?', '[', ']' };
                    foreach (var c in invalidChars)
                        sheetName = sheetName.Replace(c.ToString(), "");
                    if (sheetName.Length > 31)
                        sheetName = sheetName.Substring(0, 31);
                    if (string.IsNullOrWhiteSpace(sheetName))
                        sheetName = "未命名项目";

                    var ws = excelPackage.Workbook.Worksheets.Add(sheetName);

                    // 表头
                    for (int c = 0; c < colCount; c++)
                        ws.Cells[1, c + 1].Value = headers[c];

                    using (var range = ws.Cells[1, 1, 1, colCount])
                        range.Style.Font.Bold = true;

                    // 数据行
                    int rowIndex = 2;
                    foreach (var r in sheetData.Rows)
                    {
                        ws.Cells[rowIndex, 1].Value = r.SerialNo;
                        ws.Cells[rowIndex, 2].Value = r.TaskName;
                        ws.Cells[rowIndex, 3].Value = r.Content;
                        ws.Cells[rowIndex, 4].Value = r.Assistant;
                        ws.Cells[rowIndex, 5].Value = r.Progress;

                        if (r.StartDate.HasValue)
                        {
                            ws.Cells[rowIndex, 6].Value = r.StartDate.Value.ToString("yyyy-MM-dd");
                        }
                        else
                        {
                            ws.Cells[rowIndex, 6].Value = "";
                        }

                        if (r.PlanEndDate.HasValue)
                        {
                            ws.Cells[rowIndex, 7].Value = r.PlanEndDate.Value.ToString("yyyy-MM-dd");
                        }
                  
                        ws.Cells[rowIndex, 8].Value = r.Period;

                        if (r.SubTime.HasValue)
                        {
                            ws.Cells[rowIndex, 9].Value = r.SubTime.Value.ToString("yyyy-MM-dd");
                        }
                    
                        ws.Cells[rowIndex, 10].Value = r.ExpectedDays;
                        ws.Cells[rowIndex, 11].Value = string.Empty; //r.Reviewer;

                        if (r.ReviewTime.HasValue)
                        {
                            ws.Cells[rowIndex, 12].Value = string.Empty;//r.ReviewTime.Value.ToString("yyyy-MM-dd");
                        }
                       
                        ws.Cells[rowIndex, 13].Value = r.CompletionStandard;
                        //ws.Cells[rowIndex, 14].Value = r.PendingReviewer;
                        rowIndex++;
                    }

                    if (ws.Dimension != null)
                        ws.Cells[ws.Dimension.Address].AutoFitColumns();
                }

                excelBytes = await excelPackage.GetAsByteArrayAsync();
            }

            var ms = new MemoryStream(excelBytes);
            ms.Position = 0;
            return File(ms,
                contentType: "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet",
                fileDownloadName: $"项目树导出_{DateTime.Now:yyyyMMddHHmmss}.xlsx");
        }
    }


    public class RootProjectItem
    {
        public long Id { get; set; }
        public string ProjectName { get; set; } = string.Empty;
    }

    public class ProjectDetailItem
    {
        public long Id { get; set; }
        public string TaskName { get; set; } = string.Empty;
        public string Owner { get; set; } = string.Empty;
        public DateTime? StartTime { get; set; }
        public DateTime? EndTime { get; set; }
        public string Remark { get; set; } = string.Empty;
    }
}



