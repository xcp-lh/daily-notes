/*
 * 登录解析
 * 处理登录逻辑，验证客户段提交的账号密码，保存登录信息
 */
using System;
using Infrastructure;
using Infrastructure.Cache;
using Microsoft.AspNetCore.Http;
using Newtonsoft.Json;
using OpenAuth.Repository;
using OpenAuth.Repository.Domain;
using OpenAuth.Repository.Interface;
using SqlSugar;


namespace OpenAuth.App.SSO
{
    public class LoginParse
    {

        //这个地方使用IRepository<User> 而不使用UserManagerApp是防止循环依赖
        public IRepository<User,OpenAuthDBContext> _app;
        private ICacheContext _cacheContext;
        private AppManager _appInfoService;
        private ISqlSugarClient _sqlSugarClient;

        public LoginParse( 
            AppManager infoService,
            ICacheContext cacheContext,
            ISqlSugarClient sqlSugarClient,
            IRepository<User,OpenAuthDBContext> userApp)
        {
            _appInfoService = infoService;
            _cacheContext = cacheContext;
            _app = userApp;
            _sqlSugarClient = sqlSugarClient;
        }

        public  LoginResult Do(PassportLoginRequest model)
        {
            var result = new LoginResult();
            try
            {
                model.Trim();
                //todo:如果需要判定应用，可以取消该注释
                // var appInfo = _appInfoService.GetByAppKey(model.AppKey);
                // if (appInfo == null)
                // {
                //     throw  new Exception("应用不存在");
                // }
                //获取用户信息
                User userInfo = null;
                if (model.Account == Define.SYSTEM_USERNAME)
                {
                    userInfo = new User
                    {
                        Id = Guid.Empty.ToString(), 
                        Account = Define.SYSTEM_USERNAME,
                        Name ="超级管理员",
                        Password = Define.SYSTEM_USERPWD
                    };
                }
                else
                {
                    //userInfo = _app.FirstOrDefault(u =>u.Account == model.Account);
                    userInfo = _sqlSugarClient.AsTenant().QueryableWithAttr<User>().First(e => e.Account == model.Account);
                }
               
                if (userInfo == null)
                {
                    throw new Exception("用户不存在");
                }
                if (userInfo.Password != model.Password)
                {
                    throw new Exception("密码错误");
                }

                if (userInfo.Status != 0)
                {
                    throw new Exception("账号状态异常，可能已停用");
                }

     
                var currentSession = new UserAuthSession
                {
                    Account = model.Account,
                    Name = userInfo.Name,
                    OrgId = model.OrgId,
                    Token = Guid.NewGuid().ToString().GetHashCode().ToString("x"),
                    AppKey = model.AppKey,
                    CreateTime = DateTime.Now
                   , IpAddress = model.IPAddress  //HttpContext.Current.Request.UserHostAddress
                };

                // 创建Session  把这行代码注释掉会报错：401 Unauthorized ! 认证失败 
                //var isCache_Flag = _cacheContext.Set(currentSession.Token, currentSession, DateTime.Now.AddDays(10));

                var sessionEntity = new SysUserSession()
                {
                    SessionData = JsonConvert.SerializeObject(currentSession),
                    Token = currentSession.Token,
                    CreateId = model.Account,
                    CreateTime = DateTime.Now,
                    ExpireTime= DateTime.Now.AddDays(6),
                };

                var exResult =_sqlSugarClient.AsTenant().InsertableWithAttr<SysUserSession>(sessionEntity).ExecuteCommand();
                if (exResult > 0) 
                {
                    Console.WriteLine($"{DateTime.Now}==>执行成功SysUserSession");
                }
                else
                {
                    //ORM INSERT FAIL
                    Console.WriteLine($"{DateTime.Now}==>Execution failed SysUserSession");
                }

                result.Code = 200;
                result.LoginOrgId = model.OrgId;
                result.Token = currentSession.Token;
            }
            catch (Exception ex)
            {
                result.Code = 500;
                result.Message = ex.Message;
            }

            return result;
        }
    }
}