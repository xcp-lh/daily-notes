using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using SqlSugar;
using System;
using System.Collections.Generic;
using System.Security.Claims;
using System.Threading.Tasks;

namespace OpenAuth.WebApi.Handlers
{

    public class JwtHandler
    {

    }
    //public class JwtHandler : AppAuthorizeHandler
    //{
    //    // 验证授权时触发
    //    public override async Task<bool> PipelineAsync(AuthorizationHandlerContext context, DefaultHttpContext httpContext)
    //    {
    //        // 这里可以自定义校验逻辑，比如角色、权限等
    //        return await Task.FromResult(true);
    //    }

    //    // 登录时生成 Token
    //    public static string CreateToken(string userId, string userName)
    //    {
    //        //var str = new Claim[]
    //        //        {
    //        //            new Claim(ClaimTypes.NameIdentifier, userId),
    //        //            new Claim(ClaimTypes.Name, userName)
    //        //        };                // 构建 payload
    //        var payload = new Dictionary<string, object>()
    //            {
    //                { "UserId", "LY001102" },
    //                { "UserName", "彭杏灿" },
    //                { "Role", "" }
    //            };
    //        return JWTEncryption.Encrypt(payload, 8640); // days
    //    }
    //}
}
