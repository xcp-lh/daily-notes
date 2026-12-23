using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace OpenAuth.App.Mes.Response
{
    public class ProductReportResp
    {
        /// <summary>
        /// 芯片投入数量
        /// </summary>
        public int ChipInputQuantity { get; set; }

        /// <summary>
        /// 芯片产出数量
        /// </summary>
        public int ChipOutputQuantity { get; set; }


        /// <summary>
        /// 平均良率
        /// </summary>
        public decimal AvgYieldRate { get; set; }


        /// <summary>
        /// 产出数量
        /// </summary>
        public int ProductQuantity { get; set; }

        /// <summary>
        /// 流程总步数
        /// </summary>
        public int TotalProcessSteps { get; set; }

        /// <summary>
        /// 周均步数要求
        /// </summary>
        public int WeeklyStepTarget { get; set; }

        /// <summary>
        /// 总流片步数
        /// </summary>
        public int TotalTapeoutSteps { get; set; }


        /// <summary>
        /// 平均批次有效步数
        /// </summary>
        public int AvgValidLotSteps { get; set; }

        /// <summary>
        /// 生产周期要求
        /// </summary>
        public string cycleTimeRequirement { get; set; }


        /// <summary>
        /// 日均步数要求
        /// </summary>
        public int DailyStepTarget { get; set; }

        /// <summary>
        /// 异常单数
        /// </summary>
        public int AbnomalSingular { get; set; }

        /// <summary>
        /// 
        /// </summary>
        public double FiveCount { get; set; }

        /// <summary>
        /// 返工步数/总步数：
        /// </summary>
        public decimal ReworkSteps { get; set; }


        public List<YieldReportDto> ListYieldReport { get; set; } = new List<YieldReportDto>();
    }

    public class YieldReportDto
    {
        public string No { get; set; }


        /// <summary>
        /// 良率 保留小数点后两位
        /// </summary>
        public string Yield { get; set; }
    }
}
