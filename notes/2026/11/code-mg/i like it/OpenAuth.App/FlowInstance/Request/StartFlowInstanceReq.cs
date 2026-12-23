namespace OpenAuth.App.Request
{
    /// <summary>
    /// 启动流程
    /// </summary>
    public class StartFlowInstanceReq : NodeDesignateReq
    {
        /// <summary>
        /// 启动流程的实例Id
        /// </summary>
        public string FlowInstanceId { get; set; }

        /// <summary>
        /// 部门名称
        /// </summary>
        public string OrgName { get; set; }

    }
}
