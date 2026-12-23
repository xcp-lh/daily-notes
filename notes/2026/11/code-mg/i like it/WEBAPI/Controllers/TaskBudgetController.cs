
using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using Infrastructure;
using Microsoft.AspNetCore.Mvc;
using OpenAuth.App;
using OpenAuth.App.Request;
using OpenAuth.App.Response;
using OpenAuth.Repository.Domain;

namespace OpenAuth.WebApi.Controllers
{
    /// <summary>
    /// 预算接口
    /// </summary>
    [Route("api/[controller]/[action]")]
    [ApiController]
    [ApiExplorerSettings(GroupName = "预算接口_TaskBudget")]
    public class TaskBudgetController : ControllerBase
    {
        private readonly TaskMainApp _app;
        public TaskBudgetController(TaskMainApp app)
        {
            _app = app;
        }


      
    }
}
