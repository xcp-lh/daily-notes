using Infrastructure;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using OpenAuth.App;
using OpenAuth.App.Request;
using OpenAuth.App.Response;
using System;
using System.Threading.Tasks;

namespace OpenAuth.WebApi.Controllers
{
    /// <summary>
    /// 团队信息接口
    /// </summary>
    [Route("api/[controller]/[action]")]
    [ApiController]
    [ApiExplorerSettings(GroupName = "团队信息接口_Team")]
    public class TeamController : ControllerBase
    {
        private readonly TeamApp _teamApp;
        public TeamController(TeamApp teamApp)
        {
            _teamApp = teamApp;
        }

        [HttpGet]
        public async Task<TableData> LoadAll([FromQuery] TeamSearchReq request)
        {
            return await _teamApp.LoadAll(request);
        }

        [HttpPost]
        public async Task<Response> AddTeam(AddOrUpdateTeamReq input)
        {
            var result = new Response();
            try
            {
                await _teamApp.AddTeam(input);

            }
            catch (Exception ex)
            {
                result.Code = 500;
                result.Message = ex.InnerException?.Message ?? ex.Message;
            }

            return result;
        }

        /// <summary>
        /// 项目-团队维护
        /// </summary>
        /// <param name="input"></param>
        /// <returns></returns>
        [HttpPost]
        public async Task<Response> AddTeamRelationProject(AddTaskTeamInput input)
        {
            var result = new Response();
            try
            {
                await _teamApp.AddTeamRelationProject(input);

            }
            catch (Exception ex)
            {
                result.Code = 500;
                result.Message = ex.InnerException?.Message ?? ex.Message;
            }

            return result;
        }


        

        [HttpPost]
        public async Task<Response> EditTeam(AddOrUpdateTeamReq input)
        {
            var result = new Response();
            try
            {
                await _teamApp.EditTeam(input);

            }
            catch (Exception ex)
            {
                result.Code = 500;
                result.Message = ex.InnerException?.Message ?? ex.Message;
            }

            return result;
        }

    }
}
