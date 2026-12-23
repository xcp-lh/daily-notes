namespace OpenAuth.App.Request
{
    public class QueryUserListReq : PageReq
    {
        public string orgId { get; set; }

        public string depId { get; set; }

        /// <summary>
        /// 返回已选择用户   LY000826,LY000364,LY000009
        /// </summary>
        public string isSelectSort { get; set; }
    }
}
