using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using OpenAuth.App;
using OpenAuth.App.Mes;
using OpenAuth.App.Mes.Request;
using OpenAuth.App.Request;
using OpenAuth.App.Response;
using System.Threading.Tasks;

namespace OpenAuth.WebApi.Controllers
{
    /// <summary>
    /// 
    /// </summary>
    [Route("api/[controller]/[action]")]
    [ApiController]
    [ApiExplorerSettings(GroupName = "ProductRepor接口_")]
    public class ProductReportController : ControllerBase
    {

        private readonly ProductReportApp _app;

        public ProductReportController(ProductReportApp app )
        {
            _app = app;
        }

        [HttpGet]
        public async Task<TableData> GetPersonHome([FromQuery] ProductReportReq request)
        {
            return await _app.GetHomeDashboard(request);
        }
    }
}
