// ***********************************************************************
// Assembly         : OpenAuth.WebApi
// Author           : yubaolee
// Created          : 07-11-2016
//
// Last Modified By : yubaolee
// Last Modified On : 07-11-2016
// Contact :
// File: CheckController.cs
// 登录相关的操作
// ***********************************************************************

using IdentityModel.Client;
using Infrastructure;
using Infrastructure.Helpers;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.CodeAnalysis.Editing;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Logging;
using NetTaste;
using Newtonsoft.Json;
using NUnit.Framework;
using OpenAuth.App;
using OpenAuth.App.Interface;
using OpenAuth.App.Response;
using OpenAuth.App.SSO;
using OpenAuth.App.UserManager;
using OpenAuth.Repository.Domain;
using StackExchange.Profiling;
//using StackExchange.Redis;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Net.Http;
using System.Security.Claims;
using System.Security.Principal;
using System.Threading.Tasks;

namespace OpenAuth.WebApi.Controllers
{


    /// <inheritdoc />
    /// <summary>
    /// 登录及与登录信息获取相关的接口
    /// </summary>
    //[Authorize(Policy = "WindowsOnly")]
    [Route("api/[controller]/[action]")]
    [ApiController]
    [ApiExplorerSettings(GroupName = "登录验证_Check")]
    public class CheckController : ControllerBase
    {
        private readonly IAuth _authUtil;
        private readonly HttpHelper _httpHelper;
        private ILogger _logger;
        private AuthStrategyContext _authStrategyContext;
        private readonly IConfiguration _configuration;
        private readonly RevelanceManagerApp _revelanceApp;
        private readonly UserTokenManagerApp _userTokenManagerApp;
        private readonly IHttpClientFactory _httpClientFactory; //new 2025年08月06日15:54:45

        public CheckController(
            IAuth authUtil, 
            ILogger<CheckController> logger,
            IConfiguration configuration,
            HttpHelper httpHelper,
            RevelanceManagerApp revelanceApp,
            IHttpClientFactory httpClientFactory,
            UserTokenManagerApp userTokenManagerApp
            )
        {
            _authUtil = authUtil;
            _httpHelper= httpHelper;
            _logger = logger;
            _authStrategyContext = _authUtil.GetCurrentUser();
            _configuration = configuration;
            _httpClientFactory = httpClientFactory;
            _revelanceApp = revelanceApp;
            _userTokenManagerApp = userTokenManagerApp;
        }
        
        /// <summary>
        /// 获取登录用户资料
        /// </summary>
        /// <returns></returns>
        [HttpGet]
        public Response<UserView> GetUserProfile()
        {
            var resp = new Response<UserView>();
            try
            {
                // =>AuthenticationTypes.Federation)
                //Console.WriteLine($"{DateTime.Now}===2025年12月22日 ==》测试能否获取win10系统的登录用户名：{User.Identity ?.Name}" +
                //    $"" +
                //    $"==>{User.Identity?.AuthenticationType}");
                //_logger.LogInformation($"{DateTime.Now}===FFFFFFF-2025年12月22日 ==》测试能否获取win10系统的登录用户名：{User.Identity?.Name}" +
                //    $"" +
                //    $"==>{User.Identity?.AuthenticationType})");
                resp.Result = _authStrategyContext.User.MapTo<UserView>();
            }
            catch (Exception e)
            {
                resp.Code = 500;
                resp.Message = e.Message;
            }

            return resp;
        }

        /// <summary>
        /// 检验token是否有效
        /// </summary>
        /// <param name="token">The token.</param>
        /// <param name="requestid">备用参数.</param>
        [HttpGet]
       
        public Response<bool> GetStatus()
        {
            var result = new Response<bool>();
            try
            {
                result.Result = _authUtil.CheckLogin();
            }
            catch (Exception ex)
            {
                result.Code = Define.INVALID_TOKEN;
                result.Message = ex.Message;
            }

            return result;
        }
        /// <summary>
        /// 获取登录用户的所有可访问的角色
        /// </summary>
        [HttpGet]
        public Response<List<Role>> GetRoles()
        {
            var result = new Response<List<Role>>();
            try
            {
                result.Result = _authStrategyContext.Roles;
            }
            catch (CommonException ex)
            {
                if (ex.Code == Define.INVALID_TOKEN)
                {
                    result.Code = ex.Code;
                    result.Message = ex.Message;
                }
                else
                {
                    result.Code = 500;
                    result.Message = ex.InnerException != null
                        ? "OpenAuth.WebAPI数据库访问失败:" + ex.InnerException.Message
                        : "OpenAuth.WebAPI数据库访问失败:" + ex.Message;
                }

            }

            return result;
        }

        /// <summary>
        /// 获取当前登录用户可访问的字段
        /// </summary>
        /// <param name="moduleCode">模块的Code，如Category</param>
        /// <returns></returns>
        [HttpGet]
        public Response<List<BuilderTableColumn>> GetProperties(string moduleCode)
        {
            var result = new Response<List<BuilderTableColumn>>();
            try
            {
                result.Result = _authStrategyContext.GetTableColumns(moduleCode);
            }
            catch (Exception ex)
            {
                result.Code = 500;
                result.Message = ex.InnerException?.Message ?? ex.Message;
            }

            return result;
        }
        /// <summary>
        /// 获取登录用户的所有可访问的组织信息
        /// </summary>
        [HttpGet]
        public Response<List<OrgView>> GetOrgs()
        {
            var result = new Response<List<OrgView>>();
            try
            {
                //2026年6月11日10:49:39  要从这个拿到用户的组织 LYTK ,XRX !
                result.Result = _authStrategyContext.Orgs;
            }
            catch (CommonException ex)
            {
                if (ex.Code == Define.INVALID_TOKEN)
                {
                    result.Code = ex.Code;
                    result.Message = ex.Message;
                }
                else
                {
                    result.Code = 500;
                    result.Message = ex.InnerException != null
                        ? "OpenAuth.WebAPI数据库访问失败:" + ex.InnerException.Message
                        : "OpenAuth.WebAPI数据库访问失败:" + ex.Message;
                }

            }

            return result;
        }


        [HttpGet]
        public async Task<Response<List<SysOrg>>> GetOrgsByPermissionDenied()
        {
            var result = new Response<List<SysOrg>>();
            try
            {
                result.Result = await _revelanceApp.GetOrgsByPermissionDenied(); //_authStrategyContext.Orgs;
            }
            catch (CommonException ex)
            {
                if (ex.Code == Define.INVALID_TOKEN)
                {
                    result.Code = ex.Code;
                    result.Message = ex.Message;
                }
                else
                {
                    result.Code = 500;
                    result.Message = ex.InnerException != null
                        ? "OpenAuth.WebAPI数据库访问失败:" + ex.InnerException.Message
                        : "OpenAuth.WebAPI数据库访问失败:" + ex.Message;
                }

            }

            return result;
        }

        /// <summary>
        /// 加载机构的全部下级机构
        /// </summary>
        /// <param name="orgId">机构ID</param>
        /// <returns></returns>
        [HttpGet]
        public TableData GetSubOrgs(string orgId)
        {
            string cascadeId = ".0.";
            if (!string.IsNullOrEmpty(orgId))
            {
                var org = _authStrategyContext.Orgs.SingleOrDefault(u => u.Id == orgId);
                if (org == null)
                {
                    return new TableData
                    {
                        msg = "未找到指定的节点",
                        code = 500,
                    };
                }
                cascadeId = org.CascadeId;
            }

            var query = _authStrategyContext.Orgs
                .Where(u => u.CascadeId.Contains(cascadeId))
                .OrderBy(u =>u.CascadeId);

            return new TableData
            {
                data = query.ToList(),
                count = query.Count(),
            };
        }

        /// <summary>
        /// 获取登录用户的所有可访问的模块及菜单，以列表形式返回结果
        /// </summary>
        [HttpGet]
        public Response<List<ModuleView>> GetModules()
        {
            var result = new Response<List<ModuleView>>();
            try
            {
                result.Result = _authStrategyContext.Modules;
            }
            catch (CommonException ex)
            {
                if (ex.Code == Define.INVALID_TOKEN)
                {
                    result.Code = ex.Code;
                    result.Message = ex.Message;
                }
                else
                {
                    result.Code = 500;
                    result.Message = ex.InnerException != null
                        ? "OpenAuth.WebAPI数据库访问失败:" + ex.InnerException.Message
                        : "OpenAuth.WebAPI数据库访问失败:" + ex.Message;
                }

            }

            return result;
        }

        /// <summary>
        /// 获取登录用户的所有可访问的模块及菜单，以树状结构返回
        /// </summary>
        [HttpGet]
        public Response<IEnumerable<TreeItem<ModuleView>>> GetModulesTree( string OrgId) //这里是否要加个OrgId ?
        {
            var result = new Response<IEnumerable<TreeItem<ModuleView>>>();
            try
            {
                //var one = Environment.UserName; //win 10
                //var windowsUserAccount  = WindowsIdentity.GetCurrent().Name;// DESKTOP-AE786SV\win10
                //_logger.LogInformation($" 测试win10用户名:{windowsUserAccount}");
                //_logger.LogInformation($"{DateTime.Now}===FFFFFFF的-2025年12月22日 ==》测试能否获取win10系统的登录用户名：{User.Identity?.Name}" +
                // $"" +
                // $"==>{User.Identity?.AuthenticationType})");
                var test_ID = OrgId;

                var user = _authUtil.GetUserName();
                if (user == "System" || user =="LY000006")
                {
                    result.Result = _authStrategyContext.Modules.GenerateTree(u => u.Id, u => u.ParentId);
                }
                else
                {
                   
                    result.Result = _authStrategyContext.Modules.Where(e => e.OrgName == test_ID || string.IsNullOrWhiteSpace(e.OrgName)).GenerateTree(u => u.Id, u => u.ParentId);
                }
       
            }
            catch (CommonException ex)
            {
                if (ex.Code == Define.INVALID_TOKEN)
                {
                    result.Code = ex.Code;
                    result.Message = ex.Message;
                }
                else
                {
                    result.Code = 500;
                    result.Message = ex.InnerException != null
                        ? "OpenAuth.WebAPI数据库访问失败:" + ex.InnerException.Message
                        : "OpenAuth.WebAPI数据库访问失败:" + ex.Message;
                }

            }

            return result;
        }

        /// <summary>
        /// 获取登录用户的所有可访问的资源
        /// </summary>
        [HttpGet]
        public Response<List<Resource>> GetResources()
        {
            var result = new Response<List<Resource>>();
            try
            {
                result.Result = _authStrategyContext.Resources;
            }
            catch (CommonException ex)
            {
                if (ex.Code == Define.INVALID_TOKEN)
                {
                    result.Code = ex.Code;
                    result.Message = ex.Message;
                }
                else
                {
                    result.Code = 500;
                    result.Message = ex.InnerException != null
                        ? "OpenAuth.WebAPI数据库访问失败:" + ex.InnerException.Message
                        : "OpenAuth.WebAPI数据库访问失败:" + ex.Message;
                }
               
            }

            return result;
        }

        /// <summary>
        /// 根据token获取用户名称
        /// </summary>
        [HttpGet]
        public Response<string> GetUserName()
        {
            var result = new Response<string>();
            try
            {
              
                result.Result = _authStrategyContext.User.Account;
            }
            catch (CommonException ex)
            {
                if (ex.Code == Define.INVALID_TOKEN)
                {
                    result.Code = ex.Code;
                    result.Message = ex.Message;
                }
                else
                {
                    result.Code = 500;
                    result.Message = ex.InnerException != null
                        ?  ex.InnerException.Message :  ex.Message;
                }

            }

            return result;
        }
        
        /// <summary>
        /// 登录接口
        /// </summary>
        /// <param name="request">登录参数</param>
        /// <returns></returns>
        [HttpPost]
        [AllowAnonymous]
        public async Task<LoginResult> Login(PassportLoginRequest request)
        {
            var result = new LoginResult();
            try
            {
                //var clientIp  获取客户端内网IP  (IIS会自动填充客户端的真是IP)
                request.IPAddress = HttpContext.Connection.RemoteIpAddress?.ToString();
                if (request.IPAddress == "::1")// 处理特殊情况，如果是本机调试IP
                {
                    request.IPAddress = "127.0.0.1";
                }

                //result = _authUtil.Login(request.AppKey, request.Account, request.Password);
                result = _authUtil.Login(request);//

                await _revelanceApp.AddDefaultRevelanceUserRole(request.Account);

                var getR_data = await _revelanceApp.GetUserRolesByAccount(request.Account);
                #region 用于解决在OA添加了某个用户管理员或者其他角色的时候 ==》往PLM

                #endregion
                if (getR_data.Count == 1)
                {
                    //request.OrgId = getR_data[0];
                    result.LoginOrgId = getR_data[0];
                }
              
            }
            catch (Exception ex)
            {
                result.Code = 500;
                result.Message = ex.Message;
            }

            return result;
        }

        [HttpPost]
        [AllowAnonymous]
        public async Task<Response<List<string>>> GetUserRolesByAccount([FromBody] PassportLoginRequest request)
        {
            var result = new Response<List<string>>();
            try
            {
                #region 2026年1月20日10:32:27  增加登录前处理，根据用户的账号 来判断它是否属于LYTK 或者 XRX的角色
                // 还是单独写个接口验证？
                result.Result = await _revelanceApp.GetUserRolesByAccount(request.Account);
          
                #endregion
            }
            catch (Exception ex)
            {
                result.Code = 500;
                result.Message = ex.Message;
            }
            return result;
        }


        [HttpPost]
        public async Task<LoginResult> LoginToOA(PassportLoginRequest request)
        {
            var result = new LoginResult();
            try
            {

                #region 调用OA接口  2025年12月19日11:16:57 

                var url = _configuration.GetSection("AppSetting:OAApiUrl").Value + "/api/Check/Login";

                var getResponse = await _httpHelper.PostAsync(url, request, "");
                Console.WriteLine($"{DateTime.Now}===>这个http请求返回的是啥:{getResponse}");
                Infrastructure.SpecialResponse<string> str = JsonConvert.DeserializeObject<Infrastructure.SpecialResponse<string>>(getResponse);

                if (str == null)
                {
                    result.Code= 500;
                    result.Message = "OA接口调用失败";
                    return result;
                }
                else
                {
                    if (str.Code == 200)
                    {

                        var getData = str.Token; 
                        //var executeIndex = await Repository.AddAsync(addObj); //OA接口成功了 这里反而失败了
                        result.Code = 200;
                        result.Result = getData;
                        return result;
                    }

                    throw new Exception("未知异常");//throw new Exception(str.Message+"AAAAAA");

                }

                #endregion
            }
            catch (Exception ex)
            {
                result.Code = 500;
                result.Message = ex.Message;
            }

            return result;
        }

        /// <summary>
        /// 注销登录
        /// </summary>
        /// <param name="token"></param>
        /// <param name="requestid">备用参数.</param>
        [HttpPost]
        public Response<bool> Logout()
        {
            var resp = new Response<bool>();
            try
            {
                resp.Result = _authUtil.Logout();
            }
            catch (Exception e)
            {
                resp.Result = false;
                resp.Message = e.Message;
            }

            return resp;
        }


        const string PLM_ClientId = "plm.internal";
        const string PLMClientSecret = "secret";

        #region 资源所有者模式 
        [HttpPost]
        [AllowAnonymous]
        public async Task<LoginResult> LoginStart([FromBody] PassportLoginRequest request)
        {


            var result = new LoginResult();
            var client = new HttpClient();

            var IdentityServerUrl = _configuration.GetSection("AppSetting:IdentityServerUrl").Value;
            var tokenResponse = await client.RequestPasswordTokenAsync(new PasswordTokenRequest
            {
                Address = $"{IdentityServerUrl}/connect/token",  //这个connect/token 会请求到哪里去呢 能否调试源码呢 
                ClientId = PLM_ClientId,
                GrantType = "password",
                ClientSecret = PLMClientSecret,// 一定要密钥吗？
                UserName = request.Account,
                Password = request.Password,
                Scope = "openid profile api1" // 请求的权限范围
            });

            if (tokenResponse.IsError) //invalid_username_or_password
            {
                result.Code = 500;
                result.Message = tokenResponse.ErrorDescription;

                //return Unauthorized(tokenResponse.ErrorDescription);
                return result;
            }

            var objUser = new UserTokens()
            {
                CreateTime = DateTime.Now,
                ClientId = PLM_ClientId,
                Remark = "登录",
                Name = request.Account,
                UserAccount = request.Account,
                //RemoteIp = CommonHelper.GetLocalIp(), //这种方式获取不到真实的用户IPV4  
                Value = tokenResponse.AccessToken
            };

            #region 判断当前用户是否登录过 plm
            //INSERT INTO `plm`.`relevance` (`Id`, `Description`, `Key`, `Status`, `OperateTime`, `OperatorId`, `FirstId`, `SecondId`, 
            //`ThirdId`, `ExtendInfo`, `roleId`) VALUES('26e46c41-d0ba-43db-ba0c-a952a39edba8', '',
            //    'UserRole', 0, '2025-08-21 10:47:26', '', 'LY001076', 'cc73b033-d7e8-4eb8-b43b-99ff91db41b7', '', '', NULL);

            // 判断这个关系表 是否存在当前用户数据，如果有  则不操作，如果没有则新增
            // 可能的问题：查询不够及时？ 

            await _revelanceApp.AddDefaultRevelanceUserRole(request.Account);

            var getR_data = await _revelanceApp.GetUserRolesByAccount(request.Account);
            if (getR_data.Count == 1)
            {
                request.OrgId = getR_data[0];
            }
            #endregion
            await _userTokenManagerApp.InsertAsync(objUser); //往usertokens记录信息

            var getImportantData = new
            {
                access_token = tokenResponse.AccessToken,
                expires_in = tokenResponse.ExpiresIn,
                //refresh_token = tokenResponse.RefreshToken
            };
            result.Code = 200;
            //result.OrgId = request.OrgId;
            result.Token = tokenResponse.AccessToken;
            result.Result = request.OrgId; //tokenResponse.ExpiresIn.ToString();
            return result;
        }




        [HttpPost]
        [Authorize] // 需要认证用户才能退出
        public async Task<Response<bool>> LogoutFinish()
        {
            var resp = new Response<bool>();
            try
            {

                var access_token = await HttpContext.GetTokenAsync("access_token");
                // 获取当前用户ID
                var userId = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;

                if (string.IsNullOrEmpty(userId))
                {
                    resp.Code = 500;
                    resp.Result = false;
                    resp.Message = "无法识别用户：" + userId;
                    return resp; //return BadRequest("无法识别用户");
                }

                if (string.IsNullOrWhiteSpace(access_token))
                {
                    resp.Code = 500;
                    resp.Result = false;
                    resp.Message = "access_token 为空：" + access_token;
                    //return BadRequest("access_token 为空");
                    return resp;
                }

                var outObj = new UserTokens()
                {
                    CreateTime = DateTime.Now,
                    ClientId = PLM_ClientId,
                    Name = userId,
                    UserAccount = userId,
                    Remark = "退出登录",
                    //RemoteIp = CommonHelper.GetLocalIp(),
                    Value = "",
                };

                await _userTokenManagerApp.InsertAsync(outObj);

                // 1. 撤销所有令牌
                await RevokeAllTokens(userId, access_token);


                // 2. 通知其他系统退出
                //await NotifyOtherSystems(userId);

                // 记录退出日志
                _logger.LogInformation($"用户 {userId} 已退出系统");
                resp.Result = true;
                //return Ok(new { message = "退出成功" });
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "退出过程中发生错误");
                resp.Code = 500;
                resp.Result = false;
                resp.Message = ex.Message;

                //return StatusCode(500, new { error = "退出失败，请重试" });
            }
            return resp;
        }

        private async Task<bool> RevokeAllTokens(string userId, string access_token)
        {
            using var client = _httpClientFactory.CreateClient();
            var IdentityServerUrl = _configuration.GetSection("AppSetting:IdentityServerUrl").Value;
            // 获取IdentityServer的令牌撤销端点
            var revocationEndpoint = $"{IdentityServerUrl}/connect/revocation";//_configuration["IdentityServer:RevocationEndpoint"];


            var result = await client.RevokeTokenAsync(new TokenRevocationRequest
            {
                Address = revocationEndpoint, // "https://demo.duendesoftware.com/connect/revocation",
                ClientId = PLM_ClientId,
                ClientSecret = PLMClientSecret,
                TokenTypeHint = "access_token",   // access_token or refresh_token
                Token = access_token
            });

            if (!result.HttpResponse.IsSuccessStatusCode)
            {
                var debugRes = result.Error;
                //var ss = result.ErrorMessage;
                return false;
            }

            return true;
            // 获取用户的所有活动令牌
            //var activeTokens = await _ssoService.GetActiveTokens(userId);

            //foreach (var token in activeTokens)
            //{
            //var requestData = new Dictionary<string, string>
            //    {
            //        {"token", ""},  //token 值 ，这个token
            //        {"token_type_hint", "access_token"},  //    public string TokenType { get; set; } // "access_token" or "refresh_token"
            //        {"client_id", OA_ClientId},
            //        {"client_secret", ClientSecret}
            //    };

            //    var response = await client.PostAsync(
            //        revocationEndpoint,
            //        new FormUrlEncodedContent(requestData));

            //    if (!response.IsSuccessStatusCode)
            //    {
            //        //_logger.LogWarning($"令牌撤销失败: {token.TokenType}-{token.TokenId}");
            //    }
            //}
        }


        #endregion
    }
}