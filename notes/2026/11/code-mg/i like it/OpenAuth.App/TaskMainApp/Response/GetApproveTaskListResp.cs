using OpenAuth.Repository.Domain;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace OpenAuth.App.Response
{

    /// <summary>
    /// 
    /// </summary>
    public class GetApproveTaskListResp :TaskMain
    {
        /// <summary>
        /// 
        /// </summary>
        public string TopTaskName { get; set; }

        /// <summary>
        /// 审批人
        /// </summary>
        public string ApprovalName { get; set; }

    }

    public class GetAllProcessedTaskResp : TaskLog
    {
        /// <summary>
        /// 
        /// </summary>
        public string TopTaskName { get; set; }

        /// <summary>
        /// 
        /// </summary>
        public string TaskName { get; set; }

        /// <summary>
        /// 
        /// </summary>
        public string ownerNames{ get; set; }

        /// <summary>
        /// 
        /// </summary>
        public string managerNames { get; set; }

        /// <summary>
        /// 
        /// </summary>
        public DateTime? StartTime { get; set; }

        /// <summary>
        /// 接收时间
        /// </summary>
        public DateTime? subTime { get; set; }

        
        /// <summary>
        /// 结束时间
        /// </summary>
        public DateTime? EndTime { get; set; }

        /// <summary>
        /// 
        /// </summary>
        public string bak3 { get; set; }
        /// <summary>
        /// 审批人
        /// </summary>
        public string ApprovalName { get; set; }
    }


    /// <summary>
    /// 返回前端需要 小写开头 
    /// </summary>
    public class MesInfomationResp
    {
        /// <summary>
        /// 批号
        /// </summary>
        public string baseLotNo { get; set; }

        #region 1127新增字段
        /// <summary>
        /// 批次用途
        /// </summary>
        public string batchUse { get; set; } = string.Empty;

        /// <summary>
        /// 滞留原因
        /// </summary>
        public string stayReason { get; set; } = string.Empty;

        /// <summary>
        /// PLM备注
        /// </summary>
        public string remark { get; set; } = string.Empty;

        /// <summary>
        /// 工单号
        /// </summary>
        public string moNo { get; set; }

        /// <summary>
        /// 流片负责人
        /// </summary>
        public string chipMakingName { get; set; }

        /// <summary>
        /// 状态
        /// </summary>
        public int status { get; set; }


        public string statusText { get; set; }

        /// <summary>
        /// 当前工艺
        /// </summary>
        public string currentProcess { get; set; }

        /// <summary>
        /// 当前工艺
        /// </summary>
        public string currentNode { get; set; }

        /// <summary>
        /// 最后操作时间
        /// </summary>
        public string lastestOperateTime { get; set; }

        /// <summary>
        /// 批次建立时间
        /// </summary>
        public string batchCreateTime { get; set; }



        #endregion


        /// <summary>
        /// 过站数 || 今日过战数
        /// </summary>
        public decimal countToday { get; set; }

        /// <summary>
        ///  过站总时长  || 今日过站总时长
        /// </summary>
        public decimal totalMinutes { get; set; }


        /// <summary>
        /// 最老记录创建者
        /// </summary>
        public string oldestRecordHolder { get; set; }
    }


    /// <summary>
    ///  生产异常描述  2025年12月10日10:29:53 
    /// </summary>
    public class MesHoldDescriptionResp
    {
        /// <summary>
        /// 批号
        /// </summary>
        public string lotNo { get; set; }

        /// <summary>
        /// 顶级项目ID  
        /// </summary>
        public string projectId { get; set; }

        /// <summary>
        /// 作业站编号
        /// </summary>
        public string opNo { get; set; }

        /// <summary>
        /// 异常单号
        /// </summary>
        public string erfNo { get; set; }


        public string plmStatus { get; set; }

        /// <summary>
        /// 
        /// </summary>
        public string plmFile { get; set; }

        /// <summary>
        /// 主分类
        /// </summary>

        public string MCLASSNO { get; set; }

        /// <summary>
        /// 作业站名称
        /// </summary>
        public string opName { get; set; }


        /// <summary>
        /// 生产异常描述
        /// </summary>
        public string HOLDDESCRIPTION { get; set; }

        
        /// <summary>
        /// 工艺调查原因
        /// </summary>
        public string processInvestigationReasons { get; set; }

        /// <summary>
        /// 处置说明
        /// </summary>
        public string DISPDESCRIPTION { get; set; }


        /// <summary>
        /// 流片负责人
        /// </summary>
        public string CREATOR { get; set; }


        /// <summary>
        /// 用于在前端显示 免除上传按钮逻辑
        /// </summary>
        public bool isRedHideNeedButton { get; set; } = false;
        /// <summary>
        /// 创建时间 ==》对应甘特图的日历单元格标识
        /// </summary>
        public DateTime CREATEDATE { get; set; }
        /// <summary>
        /// 处置备注列表
        /// </summary>
        public string disRemarkList { get; set; }  // MyProperty
    }



    public class MesGanttExceptionResp
    {
        /// <summary>
        /// 名称
        /// </summary>
        public string Name { get; set; }

        /// <summary>
        /// 数量
        /// </summary>
        public int Value { get; set; }

        /// <summary>
        /// 
        /// </summary>
        public string Key { get; set; }

        /// <summary>
        /// 
        /// </summary>
        public string Color { get; set; }
    }

    public class MesJobsResp
    {
        /// <summary>
        /// 批号
        /// </summary>
        public string lotNo { get; set; }

        /// <summary>
        /// 
        /// </summary>
        public string opNo { get; set; }


        /// <summary>
        /// 
        /// </summary>
        public string opName { get; set; }


        /// <summary>
        /// 流程编号
        /// </summary>
        public string processNo { get; set; }


        /// <summary>
        /// 产品编号
        /// </summary>
        //public string productNo { get; set; }

        /// <summary>
        /// 设备编号
        /// </summary>
        public string lg_equipmentNo { get; set; }

        /// <summary>
        /// 设备开始时间
        /// </summary>

        public string startTime { get; set; }


        /// <summary>
        /// 设备结束时间
        /// </summary>

        public string endTime { get; set; }

        /// <summary>
        ///  设备结束时间 -  设备开始时间
        /// </summary>
        public string minusTime { get; set; }

        /// <summary>
        /// 作业人员
        /// </summary>
        public string lg_userNo { get; set; }

        /// <summary>
        /// 作业阶段
        /// </summary>
        public string lg_brNo { get; set; }

        /// <summary>
        /// 物料编号
        /// </summary>
        public string lg_MATERIALNO { get; set; }

        /// <summary>
        /// 物料名称
        /// </summary>
        public string lg_materialName { get; set; }
    }
}
