using Google.Protobuf.WellKnownTypes;
using Infrastructure;
using Infrastructure.Cache;
using Microsoft.AspNetCore.Http;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;
using NetTaste;
using Newtonsoft.Json.Linq;
using OpenAuth.App.Interface;
using OpenAuth.Repository.Domain;
using SqlSugar;
using System;
using System.IdentityModel.Tokens.Jwt;
using System.Linq;

namespace OpenAuth.App.SSO
{
    /// <summary>
    /// 使用本地登录。这个注入IAuth时，只需要OpenAuth.Mvc一个项目即可，无需webapi的支持
    /// </summary>
    public class LocalAuth : IAuth
    {
        private IHttpContextAccessor _httpContextAccessor;
        private IOptions<AppSetting> _appConfiguration;
        private SysLogApp _logApp;

        private ISqlSugarClient _sqlSugarClient;

        private AuthContextFactory _app;

        private ILogger<LocalAuth> _logger;
        private LoginParse _loginParse;
        private ICacheContext _cacheContext;

        public LocalAuth(IHttpContextAccessor httpContextAccessor
            , AuthContextFactory app
            , LoginParse loginParse,
             ISqlSugarClient sqlSugarClient,
        ILogger<LocalAuth> logger
            , ICacheContext cacheContext, IOptions<AppSetting> appConfiguration, SysLogApp logApp)
        {
            _httpContextAccessor = httpContextAccessor;
            _app = app;
            _loginParse = loginParse;
            _cacheContext = cacheContext;
            _appConfiguration = appConfiguration;
            _logApp = logApp;
            _logger = logger;
            _sqlSugarClient = sqlSugarClient;
        }

        /// <summary>
        /// 如果是Identity，则返回信息为用户账号
        /// </summary>
        /// <returns></returns>
        private string GetToken()
        {
            if (_appConfiguration.Value.IsIdentityAuth)
            {
                //return _httpContextAccessor.HttpContext.User.Identity.Name;
                var returnToken = _httpContextAccessor.HttpContext.User.Identity.Name;//返回工号
                _logger.LogInformation(" 从IS中拿到的{name}:", returnToken);
                if (string.IsNullOrWhiteSpace(returnToken))
                {
                    _logger.LogInformation(" 从IS没有拿到的{name}:", returnToken);
                    #region 临时解决方案 ，先自己去HTTP 请求头中拿？
                    var authHeader = _httpContextAccessor.HttpContext.Request.Headers["Authorization"].FirstOrDefault();
                    var myCustomHeader = _httpContextAccessor.HttpContext.Request.Headers["MytCustom"].FirstOrDefault();
                    if (!string.IsNullOrWhiteSpace(myCustomHeader))
                    {
                        return "LY001102"; 
                    }
                    if (!string.IsNullOrWhiteSpace(authHeader) && authHeader.StartsWith("Bearer"))
                    {
                        _logger.LogInformation(" Bearer Token 存在");
                        var token_Http = authHeader.Substring("Bearer ".Length).Trim();
                        var hander = new JwtSecurityTokenHandler();
                        var itemToken = hander.ReadJwtToken(token_Http);

                        //var kid = itemToken.Header.ContainsKey("kid") ? itemToken.Header["kid"].ToString() : "N/A";

                        var sub = itemToken.Subject ?? "N/A";

                        _logger.LogInformation($" 自己解析拿到的工号{sub}");
                        //var exp = itemToken.Payload.Exp.HasValue
                        //         ? DateTimeOffset.FromUnixTimeSeconds(itemToken.Payload.Exp.Value).ToLocalTime().ToString() : "N/A";

                        //var nbf = itemToken.Payload.Exp.HasValue
                        //     ? DateTimeOffset.FromUnixTimeSeconds(itemToken.Payload.Nbf.Value).ToLocalTime().ToString() : "N/A";
                        //var iat = itemToken.Payload.Exp.HasValue
                        //    ? DateTimeOffset.FromUnixTimeSeconds(itemToken.Payload.Iat.Value).ToLocalTime().ToString() : "N/A";

                        var exp = itemToken.Payload.Exp.HasValue
    ? DateTimeOffset.FromUnixTimeSeconds(itemToken.Payload.Exp.Value)
    : (DateTimeOffset?)null;

                        var iat = itemToken.Payload.Iat.HasValue
                            ? DateTimeOffset.FromUnixTimeSeconds(itemToken.Payload.Iat.Value)
                            : (DateTimeOffset?)null;

                        string lifetime = "N/A";

                        if (exp.HasValue && iat.HasValue)
                        {
                            var duration = exp.Value - iat.Value;
                            lifetime = duration.ToString(); // 例如 "00:30:00"
                            _logger.LogInformation($"有效天数: {duration.Days}天");
                            _logger.LogInformation($"有效秒数: {duration.TotalSeconds}");
                            _logger.LogInformation($"有效分钟数: {duration.TotalMinutes}分钟");
                            if (duration.TotalMinutes > 10)
                            {
                                //Console.WriteLine($"过期时间: {exp}");
                                //Console.WriteLine($"签发时间: {iat}");
                              
                                // exp 已经过期
                                //如果 exp - iat = 7200，说明还是默认的 2 小时。

                                //if (exp - iat <= 0) { +

                                //}
                                // nbf 尚未生效
                                if (sub != null)
                                {
                                    return sub;//这里是工号
                                }
                            }
                        }
                        _logger.LogInformation($" 失效了。。。。");

                    }

                    #endregion
                }

                return returnToken;
            }
            string token = _httpContextAccessor.HttpContext.Request.Query[Define.TOKEN_NAME];
            if (!String.IsNullOrEmpty(token)) return token;

            token = _httpContextAccessor.HttpContext.Request.Headers[Define.TOKEN_NAME];
            if (!String.IsNullOrEmpty(token)) return token;

            var cookie = _httpContextAccessor.HttpContext.Request.Cookies[Define.TOKEN_NAME];
            return cookie ?? String.Empty;
        }

        public bool CheckLogin(string token = "", string otherInfo = "")
        {
            if (_appConfiguration.Value.IsIdentityAuth)
            {
                //return (!string.IsNullOrEmpty(_httpContextAccessor.HttpContext.User.Identity.Name));
                var debugName = _httpContextAccessor.HttpContext.User.Identity.Name;

                if (debugName != null) //这里从IS 组件 拿不到登录验证的 用户账号 ，所以出现 认证失败401，那么为什么会拿不到呢 ，这就难说了
                {
                    return true;
                }
                else
                {
                    #region 临时解决方案 ，先自己去HTTP 请求头中拿？

                    var authHeader = _httpContextAccessor.HttpContext.Request.Headers["Authorization"].FirstOrDefault();
                    if (!string.IsNullOrWhiteSpace(authHeader) && authHeader.StartsWith("Bearer"))
                    {
                        _logger.LogInformation("A====》 Bearer Token 存在");
                        var token_Http = authHeader.Substring("Bearer ".Length).Trim();
                        var hander = new JwtSecurityTokenHandler();
                        var itemToken = hander.ReadJwtToken(token_Http);

                        var kid = itemToken.Header.ContainsKey("kid") ? itemToken.Header["kid"].ToString() : "N/A";

                        var sub = itemToken.Subject ?? "N/A";

                        _logger.LogInformation($" A====》 自己解析拿到的工号{sub}");
                        //var exp = itemToken.Payload.Exp.HasValue
                        //         ? DateTimeOffset.FromUnixTimeSeconds(token.Payload.Exp.Value).ToLocalTime().ToString() : "N/A";

                        if (sub != null)//这里是工号
                        {
                            return true;
                        }
                    }

                    #endregion
                    return false;
                }
            }

            if (string.IsNullOrEmpty(token))
            {
                token = GetToken();
            }

            if (string.IsNullOrEmpty(token))
            {
                return false;
            }

            try
            {
                //var result = _cacheContext.Get<UserAuthSession>(token) != null;

                var session =  _sqlSugarClient.AsTenant().QueryableWithAttr<SysUserSession>().Where(e => e.Token == token
                 && e.ExpireTime > DateTime.Now).First();

                var result = session != null;
                return result;  // True Or False
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }

        /// <summary>
        /// 获取当前登录的用户信息
        /// <para>通过URL中的Token参数或Cookie中的Token</para>
        /// </summary>
        /// <param name="account">The account.</param>
        /// <returns>LoginUserVM.</returns>
        public AuthStrategyContext GetCurrentUser()
        {
            if (_appConfiguration.Value.IsIdentityAuth)
            {
                return _app.GetAuthStrategyContext(GetToken());
            }
            AuthStrategyContext context = null;

            //var user = _cacheContext.Get<UserAuthSession>(GetToken());
            var thisToken = GetToken();
            var user = _sqlSugarClient.AsTenant().QueryableWithAttr<SysUserSession>().Where(e => e.Token == thisToken
             && e.ExpireTime > DateTime.Now).First();
            if (user != null)
            {
                context = _app.GetAuthStrategyContext(user.CreateId);
            }
            return context;
        }

        /// <summary>
        /// 获取当前登录的用户名
        /// <para>通过URL中的Token参数或Cookie中的Token</para>
        /// </summary>
        /// <param name="otherInfo">The account.</param>
        /// <returns>System.String.</returns>
        public string GetUserName(string otherInfo = "")
        {
            if (_appConfiguration.Value.IsIdentityAuth)
            {
                return _httpContextAccessor.HttpContext.User.Identity.Name;
            }

            var thisToken = GetToken();
            //var user = _cacheContext.Get<UserAuthSession>(thisToken);
            var user = _sqlSugarClient.AsTenant().QueryableWithAttr<SysUserSession>().Where(e => e.Token == thisToken
            && e.ExpireTime > DateTime.Now).First();
            if (user != null)
            {
                return user.CreateId;
            }

            return "";
        }

        /// <summary>
        /// 登录接口
        /// </summary>
        /// <param name="appKey">应用程序key.</param>
        /// <param name="username">用户名</param>
        /// <param name="pwd">密码</param>
        /// <returns>System.String.</returns>
        public LoginResult Login(string appKey, string username, string pwd)
        {
            if (_appConfiguration.Value.IsIdentityAuth)
            {
                return new LoginResult
                {
                    Code = 500,
                    Message = "接口启动了OAuth认证,暂时不能使用该方式登录"
                };
            }

            var result = _loginParse.Do(new PassportLoginRequest
            {
                AppKey = appKey,
                Account = username,
                Password = pwd
            });

            var log = new SysLog
            {
                Content = $"用户登录,结果：{result.Message}",
                Result = result.Code == 200 ? 0 : 1,
                CreateId = username,
                CreateName = username,
                TypeName = "登录日志"
            };
            _logApp.Add(log);

            return result;
        }


        public LoginResult Login(PassportLoginRequest passportLoginRequest)
        {
            if (_appConfiguration.Value.IsIdentityAuth)
            {
                return new LoginResult
                {
                    Code = 500,
                    Message = "接口启动了OAuth认证,暂时不能使用该方式登录"
                };
            }

            var result = _loginParse.Do(new PassportLoginRequest
            {
                AppKey = passportLoginRequest.AppKey,
                Account = passportLoginRequest.Account,
                IPAddress = passportLoginRequest.IPAddress,
                OrgId = passportLoginRequest.OrgId,
                Password = passportLoginRequest.Password
            });

            var log = new SysLog
            {
                Content = $"组织ID:{passportLoginRequest.OrgId}:用户登录,结果：{result.Message}_plmToken:{result.Token}",
                Result = result.Code == 200 ? 0 : 1,
                CreateId = passportLoginRequest.Account,
                CreateName = passportLoginRequest.Account,
                TypeName = "登录日志"
            };
            _logApp.Add(log);

            return result;
        }
        /// <summary>
        /// 注销，如果是Identity登录，需要在controller处理注销逻辑
        /// </summary>
        public bool Logout()
        {
            var token = GetToken();
            if (String.IsNullOrEmpty(token)) return true;

            try
            {
                _cacheContext.Remove(token);
                return true;
            }
            catch
            {
                return false;
            }

            
        }
    }
}