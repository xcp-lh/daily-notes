namespace OpenAuth.App.Request
{
    public class ChangePasswordReq
    {
        public string Account { get; set; }
        public string Password { get; set; }
    }

    public class ChangeStatusReq
    {
        public string Id { get; set; }
        public int Status { get; set; }
    }
}
