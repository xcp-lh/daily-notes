using System;
using System.Linq;
using System.Threading.Tasks;
using Infrastructure;
using Microsoft.EntityFrameworkCore;
using OpenAuth.App.Interface;
using OpenAuth.App.Request;
using OpenAuth.App.Response;
using OpenAuth.Repository;
using OpenAuth.Repository.Domain;
using OpenAuth.Repository.Interface;
using static NUnit.Framework.Internal.OSPlatform;


namespace OpenAuth.App
{
    public class ProjectProposalApp : BaseStringApp<ProjectProposal,OpenAuthDBContext>
    {

        /// <summary>
        /// 加载列表
        /// </summary>
        public async Task<TableData> Load(QueryProjectProposalListReq request)
        {
            var loginContext = _auth.GetCurrentUser();
            if (loginContext == null)
            {
                throw new CommonException("登录已过期", Define.INVALID_TOKEN);
            }
            var result = new TableData();
            var objs = GetDataPrivilege("u");
            if (!string.IsNullOrEmpty(request.key))
            {
                objs = objs.Where(u => u.ProjectName.Contains(request.key) || u.ProjectNumber.Contains(request.key) || u.ProjectOwner.Contains(request.key));
            }
            result.data = objs.OrderByDescending(u => u.CreateTime)
            .Skip((request.page - 1) * request.limit)
            .Take(request.limit);
            result.count =await objs.CountAsync();
            return result;
        }

        public void Add(AddOrUpdateProjectProposalReq obj)
        {
            //程序类型取入口应用的名称，可以根据自己需要调整
            var addObj = obj.MapTo<ProjectProposal>();
            addObj.CreateTime = DateTime.Now;
            addObj.CreateUser = _auth.GetCurrentUser().User.Name;
            Repository.Add(addObj);
        }
        
        public void Update(AddOrUpdateProjectProposalReq obj)
        {
            UnitWork.Update<ProjectProposal>(u => u.Id == obj.Id, u => new ProjectProposal
            {
                ProjectNumber = obj.ProjectNumber,
                RecordNumber = obj.RecordNumber,
                ProjectType = obj.ProjectType,
                ProjectName = obj.ProjectName,
                CreationDate = obj.CreationDate,
                SuggestedBy = obj.SuggestedBy,
                ProjectOwner = obj.ProjectOwner,
                ProjectBackground = obj.ProjectBackground,
                QualityObjectives = obj.QualityObjectives,
                TimeSchedule = obj.TimeSchedule,
                CostObjectives = obj.CostObjectives,
                DeliveryResults = obj.DeliveryResults,
                ProjectSchedulePlan = obj.ProjectSchedulePlan,
                EvaluationCriteria = obj.EvaluationCriteria,
                PersonnelAllocation = obj.PersonnelAllocation,
                EstimatedCost = obj.EstimatedCost,
                OtherResourceSupport = obj.OtherResourceSupport,
                FilePath = obj.FilePath,
                JsonData = obj.JsonData,
                Bak1 = obj.Bak1,
                Bak2 = obj.Bak2,
                Bak3 = obj.Bak3,
                Bak4 = obj.Bak4,
                Bak5 = obj.Bak5
            });
        }

        public ProjectProposalApp(IUnitWork<OpenAuthDBContext> unitWork, IRepository<ProjectProposal,OpenAuthDBContext> repository, IAuth auth) : base(unitWork, repository, auth)
        {
        }
    }
}