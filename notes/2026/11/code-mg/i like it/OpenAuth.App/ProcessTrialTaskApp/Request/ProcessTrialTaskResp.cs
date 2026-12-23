using OpenAuth.Repository.Domain;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace OpenAuth.App.ProcessTrialTaskApp.Request
{
    public class ProcessTrialTaskResp : ProcessTrialTask
    {
        /// <summary>
        /// 是否完成
        /// </summary>
        public int isFinish { get; set; } = 0;

        public string ActivityName { get; set; }

        /// <summary>
        /// 前一个节点ID
        /// </summary>

        public string PreviousId { get; set; }

        public FlowInstance flowInstance { get; set; }
    }

    public class MesStagnationResp
    {
        public string waitStay_Reason { get; set; }

        public string waitStay_Time { get; set; }
        

        public string lotNo { get; set; }

        /// <summary>
        /// 片数
        /// </summary>
        public string curqty { get; set; }

        /// <summary>
        /// 批次负责人
        /// </summary>
        public string batchManager { get; set; }

        /// <summary>
        /// 作业站编号
        /// </summary>
        public string opNo { get; set; }

        /// <summary>
        /// 计算停滞时间（天数）
        /// </summary>
        public double StagnationDays { get; set; }

        /// <summary>
        /// 小时
        /// </summary>
        public double StagnationHours { get; set; }

        /// <summary>
        /// 分钟
        /// </summary>
        public string Stagnation_Time { get; set; }
    }
}
