using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Infrastructure;
using Infrastructure.Helpers;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using Microsoft.VisualStudio.TestPlatform.CommunicationUtilities;
using OpenAuth.App.Interface;
using OpenAuth.App.Message;
using OpenAuth.App.Request;
using OpenAuth.App.Response;
using OpenAuth.Repository;
using OpenAuth.Repository.Domain;
using OpenAuth.Repository.Interface;
using SqlSugar;


namespace OpenAuth.App
{
    public class SysMessageApp : BaseStringApp<SysMessage, OpenAuthDBContext>
    {
        private RevelanceManagerApp _revelanceApp;
        private readonly ILogger<SysMessageApp> _logger;
        protected ISqlSugarClient _sugarClient;

        public SysMessageApp(
      IUnitWork<OpenAuthDBContext> unitWork,
      ISqlSugarClient sugarClient,
      IRepository<SysMessage, OpenAuthDBContext> repository,
      RevelanceManagerApp app,
      IAuth auth,
      ILogger<SysMessageApp> logger) : base(unitWork, repository, auth)
        {
            _revelanceApp = app;
            _logger = logger;
            _sugarClient = sugarClient;
        }
        /// <summary>
        /// 加载列表
        /// </summary>
        public async Task<TableData> Load(QuerySysMessageListReq request)
        {
            var loginContext = _auth.GetCurrentUser();
            if (loginContext == null)
            {
                throw new CommonException("登录已过期", Define.INVALID_TOKEN);
            }

            var result = new TableData();
            var objs = UnitWork.Find<SysMessage>(u => u.ToId == loginContext.User.Id && u.ToStatus != -1);

            if (!string.IsNullOrEmpty(request.key))
            {
                objs = objs.Where(u => u.Title.Contains(request.key) || u.Id.Contains(request.key));
            }

            //过滤消息状态
            if (request.Status != 999)
            {
                objs = objs.Where(u => u.ToStatus == request.Status);
            }

            result.data = await objs.OrderByDescending(u => u.CreateTime)
                .Skip((request.page - 1) * request.limit)
                .Take(request.limit).ToListAsync();
            result.count = await objs.CountAsync();
            return result;
        }

        public void Add(SysMessage obj)
        {
            Repository.Add(obj);
        }

        /// <summary>
        /// 发送指定消息给用户
        /// </summary>
        /// <param name="user"></param>
        /// <param name="message"></param>
        public void SendMsgTo(string userId, string message, string href = "", object userMsg = null)
        {
            if (userId.Contains(",") || userId.Contains(";"))
            {
                var userIds = userId.Split(new[] { ',', ';' }, StringSplitOptions.RemoveEmptyEntries);
                foreach (var item in userIds)
                {
                    SendMsgTo(item, message, href, userMsg);
                }
                return;
            }
            User user = null;
            if (userId == Guid.Empty.ToString())
            {
                user = new User
                {
                    Name = Define.SYSTEM_USERNAME,
                    Id = userId
                };
            }
            else
            {
                //user = UnitWork.FirstOrDefault<User>(u => u.Id == userId);
                user = _sugarClient.AsTenant().QueryableWithAttr<User>().Where(e => e.Id == userId).First();
                
            }
            if (user == null)
            {
                _logger.LogError($"未能找到用户{userId},不能给该用户发送消息");
                return;
            }
            var CurrentUser = _auth.GetCurrentUser()?.User ?? user;
            //Repository.Add(new SysMessage
            //{
            //    ToId = user.Id,
            //    ToName = user.Name,
            //    TypeName = "系统通知",
            //    TypeId = "SYS_MSG",
            //    FromId = CurrentUser.Id,
            //    FromName = CurrentUser.Name,
            //    Content = message,
            //    CreateTime = DateTime.Now,
            //    Href = href
            //});
            //通过FastMsg接口发送消息
            if (href != "")
            {
                var configuration = ConfigHelper.GetConfigRoot();
              //  message = "系统通知：" + message + DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss") + " 【详情】：" + configuration["AppSetting:HrefUrl"] + "%23" + href;
                message = "系统通知：" + message + DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss") + " 【详情】";
            }
            _ = SendFastMsgAsync(user.JobNo, message, userMsg);
        }

        /// <summary>
        /// 通过FastMsg接口发送消息
        /// </summary>
        /// <param name="jobno"></param>
        /// <param name="message"></param>
        public async Task SendFastMsgAsync(string jobno, string message, object userMsg = null)
        {
            try
            {
                var configuration = ConfigHelper.GetConfigRoot();
                HttpHelper httpHelper = new HttpHelper(configuration["AppSetting:FastMsgIp"]);
                var messageHost = configuration["AppSetting:FastMsgHost"];
                FastMsg fastMsg = new FastMsg
                {
                    username = jobno,
                    msgtype = 0,
                    content = message
                };
                var result = "";
                if (userMsg == null)
                {
                    userMsg = new
                    {
                        token = "",
                        username = configuration["AppSetting:FastPLMMsgUser"],
                        password = configuration["AppSetting:FastMsgPwd"]
                    };
                    result = await httpHelper.CopyPostAsync(userMsg, messageHost + "/user/auth?" + $"username='{configuration["AppSetting:FastPLMMsgUser"]}'" + "&" + $"password='{configuration["AppSetting:FastMsgPwd"]}'");
                }
                else
                {
                    var aa = messageHost + "/user/auth?" + $"username='{((dynamic)userMsg).username}'" + "&" + $"password='{((dynamic)userMsg).password}'";
                    result = await httpHelper.CopyPostAsync(userMsg, messageHost + "/user/auth?" + $"username='{((dynamic)userMsg).username}'" + "&" + $"password='{((dynamic)userMsg).password}'");
                }
                var sessionId = "";
                try
                {
                    var res = JsonHelper.Instance.Deserialize<FastMsgRes>(result);
                    sessionId = res.sessionid;
                }
                catch (Exception e)
                {
                    _logger.LogError(e, "未能获取sessionId，原始返回：{Result}", result);
                }
                await httpHelper.FastMsgPost(fastMsg, messageHost + "/message/new?" + $"username='{jobno}'" + "&" + $"content={message}", sessionId);
            }
            catch (Exception e)
            {
                //_logger.LogError(e, "未能发送消息, 发送人：{JobNo}, 消息：{Message}, 错误：{ErrorMessage}", jobno, message, e.Message);
            }
        }

        public async Task SendFastPLMMsgAsync(string jobno, string message, object userMsg = null)
        {
            try
            {
                var configuration = ConfigHelper.GetConfigRoot();
                HttpHelper httpHelper = new HttpHelper(configuration["AppSetting:FastMsgIp"]);
                var messageHost = configuration["AppSetting:FastMsgHost"];
                FastMsg fastMsg = new FastMsg
                {
                    username = jobno,
                    msgtype = 0,
                    content = message
                };
                var result = "";
                if (userMsg == null)
                {
                    userMsg = new
                    {
                        token = "", // There are differences here.
                        username = configuration["AppSetting:FastPLMMsgUser"], // There are differences here . 
                        password = configuration["AppSetting:FastMsgPwd"]
                    };

                    var exUrl = messageHost + "/user/auth?" + $"username='{configuration["AppSetting:FastPLMMsgUser"]}'" + "&" + $"password='{configuration["AppSetting:FastMsgPwd"]}'";
                    result = await httpHelper.CopyPostAsync(userMsg, exUrl);
                }
                else
                {
                    var aa = messageHost + "/user/auth?" + $"username='{((dynamic)userMsg).username}'" + "&" + $"password='{((dynamic)userMsg).password}'";
                    result = await httpHelper.CopyPostAsync(userMsg, messageHost + "/user/auth?" + $"username='{((dynamic)userMsg).username}'" + "&" + $"password='{((dynamic)userMsg).password}'");
                }
                var sessionId = "";
                try
                {
                    var res = JsonHelper.Instance.Deserialize<FastMsgRes>(result);
                    sessionId = res.sessionid;
                }
                catch (Exception e)
                {
                    _logger.LogError(e, "未能获取sessionId，原始返回：{Result}", result);
                }
                await httpHelper.FastMsgPost(fastMsg, messageHost + "/message/new?" + $"username='{jobno}'" + "&" + $"content={message}", sessionId);
            }
            catch (Exception e)
            {
                //_logger.LogError(e, "未能发送消息, 发送人：{JobNo}, 消息：{Message}, 错误：{ErrorMessage}", jobno, message, e.Message);
            }
        }
        /// <summary>
        /// 获取刷卡数据
        /// </summary> 
        //public async Task<TableData> GetClockin(QueryClockInDataReq obj)
        //{
        //    var result = new TableData();
        //    try
        //    {
        //        var configuration = ConfigHelper.GetConfigRoot();
        //        HttpHelper httpHelper = new HttpHelper(configuration["AppSetting:WardIp"]);
        //        var messageHost = configuration["AppSetting:WardCheckUrl"];
        //        Dictionary<string, string> dic = new Dictionary<string, string>();
        //        dic["personPin"] = obj.personPin;
        //        dic["pageNo"] = obj.page.ToString();
        //        dic["pageSize"] = obj.limit.ToString();
        //        dic["startDate"] = obj.startDate?.ToString("yyyy-MM-dd HH:mm:ss");
        //        dic["endDate"] = obj.endDate?.ToString("yyyy-MM-dd HH:mm:ss");
        //        dic["access_token"] = configuration["AppSetting:WardToken"];
        //        var httpresult = await httpHelper.GetAsync(dic, messageHost);
        //        try
        //        {
        //            var res = JsonHelper.Instance.Deserialize<ClockInData>(httpresult);
        //            result.data = res.data;
        //            result.count = res.data.Count;

        //        }
        //        catch (Exception e)
        //        {
        //            _logger.LogError($"未能获取sessionId,错误信息：{e.Message}");
        //        }
        //    }
        //    catch { }
        //    return result;
        //}
        /// <summary>
        /// 获取门禁数据
        /// </summary> 
        //public async Task<TableData> GetAccess(QueryAccessDataReq obj)
        //{
        //    var result = new TableData();
        //    try
        //    {
        //        var configuration = ConfigHelper.GetConfigRoot();
        //        HttpHelper httpHelper = new HttpHelper(configuration["AppSetting:WardIp"]);
        //        var messageHost = configuration["AppSetting:WardAccessUrl"];
        //        Dictionary<string, string> dic = new Dictionary<string, string>();
        //        messageHost += "/" + obj.personPin;
        //        dic["pageNo"] = obj.page.ToString();
        //        dic["pageSize"] = obj.limit.ToString();
        //        dic["startDate"] = obj.startDate?.ToString("yyyy-MM-dd HH:mm:ss");
        //        dic["endDate"] = obj.endDate?.ToString("yyyy-MM-dd HH:mm:ss");
        //        dic["access_token"] = configuration["AppSetting:WardToken"];
        //        var httpresult = await httpHelper.GetAsync(dic, messageHost);
        //        try
        //        {
        //            var res = JsonHelper.Instance.Deserialize<AccessData>(httpresult);
        //            result.data = res.data;
        //            result.count = res.data.Count;
        //        }
        //        catch (Exception e)
        //        {
        //            _logger.LogError($"未能获取sessionId,错误信息：{e.Message}");
        //        }
        //    }
        //    catch { }
        //    return result;
        //}


        /// <summary>
        /// 消息变为已读
        /// </summary>
        /// <param name="msgid"></param>
        public void Read(ReadMsgReq req)
        {
            UnitWork.Update<SysMessage>(u => u.Id == req.Id, u => new SysMessage
            {
                ToStatus = 1
            });
        }
        /// <summary>
        /// 消息采用逻辑删除
        /// </summary>
        /// <param name="ids"></param>
        public void Del(string[] ids)
        {
            UnitWork.Update<SysMessage>(u => ids.Contains(u.Id), u => new SysMessage
            {
                ToStatus = -1 //逻辑删除
            });

        }

  
        /// <summary>
        /// 
        /// </summary>
        /// <param name="req"></param>

        public void SendMessage(FastMsg req)
        {
            SendMsgTo(req.userid, req.content, "/flowinstances/detail/" + req.flowInstanceId + "/11");
        }
    }
}