using Infrastructure;
using Microsoft.Extensions.Logging;
using OpenAuth.App.Interface;
using OpenAuth.App.Request;
using OpenAuth.Repository;
using OpenAuth.Repository.Domain;
using OpenAuth.Repository.Interface;
using SqlSugar;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace OpenAuth.App
{
    public class RevelanceManagerApp : BaseStringApp<Relevance, OpenAuthDBContext>
    {
        private readonly ILogger<RevelanceManagerApp> _logger;
        protected ISqlSugarClient _sugarClient;

        public RevelanceManagerApp(
            IUnitWork<OpenAuthDBContext> unitWork,
            ISqlSugarClient sugarClient,
            IRepository<Relevance, OpenAuthDBContext> repository,
            IAuth auth, ILogger<RevelanceManagerApp> logger) : base(unitWork,
            repository, auth)
        {
            _logger = logger;
            _sugarClient = sugarClient;
        }

        public async Task<List<SysOrg>> GetOrgsByPermissionDenied()
        {
            var result = await _sugarClient.AsTenant().QueryableWithAttr<SysOrg>()
                //.Where()
                //.Select(new SysOrg() ) 
                .ToListAsync();

            return result;
        }
        /// <summary>
        /// 根据账号判断当前员工是否有LYTK 或者XRX角色
        /// </summary>
        /// <param name="userAccount"></param>
        /// <returns></returns>
        public async Task<List<string>> GetUserRolesByAccount(string userAccount)
        {

            #region 增加直属上级逻辑

            #endregion


            var returnList = new List<string>();
            var isExistsRoles = await _sugarClient.AsTenant().QueryableWithAttr<OARelevance>()
                            .Where(e => e.Key == "UserRole" && e.FirstId == userAccount)
                            .Where(e => e.SecondId == "664a945e-3bb6-49c9-8139-0949e713d7ef" || e.SecondId == "ceb2dbac-e6ea-4797-9487-ab640bd6524f")
                            .ToListAsync();

            if (isExistsRoles.Count <= 0 )
            {
                return returnList;
            }
            else if(isExistsRoles.Count == 1)
            {
                if (isExistsRoles[0].SecondId == "664a945e-3bb6-49c9-8139-0949e713d7ef")
                {
                    returnList.Add("LYTK");
                }
                else
                {

                    returnList.Add("XRX");
                }

                return returnList;
            }
            else  //表示二者都有
            {
                returnList.Add("LYTK");
                returnList.Add("XRX");
                return returnList;
            }
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="userId"></param>
        /// <returns></returns>
        public async Task AddDefaultRevelanceUserRole(string userId)
        {
            var roleId = "cc73b033-d7e8-4eb8-b43b-99ff91db41b7";//OA的默认员工角色
            var isExists = await _sugarClient.AsTenant().QueryableWithAttr<Relevance>().Where(e => e.FirstId == userId && e.Key == "UserRole").CountAsync();
            if (isExists <= 0)
            {
                var addObj = new Relevance()
                {
                    Description = "新入职员工登录时自动设置默认员工角色",
                    OperateTime = DateTime.Now,
                    Status = 0,
                    Key = "UserRole",
                    FirstId = userId,
                    SecondId = roleId,
                    ThirdId = "",
                    ExtendInfo = "",
                    roleId = ""
                };

                await _sugarClient.AsTenant().InsertableWithAttr<Relevance>(addObj).ExecuteCommandAsync();
            }



        }

        /// <summary>
        /// 添加关联
        /// <para>比如给用户分配资源，那么firstId就是用户ID，secIds就是资源ID列表</para>
        /// </summary>
        /// <param name="type">关联的类型，如Define.USERRESOURCE</param>
        public void Assign(AssignReq request)
        {
            Assign(request.type, request.secIds.ToLookup(u => request.firstId), request.roleId);
        }


        //ps:页面上有很多地方掉这个方法 ，改这里可能会变成修水管
        public void Assignnew(AssignReq request)
        {
            var sql = $"delete from `relevance` where `Key`='{request.type}'  and firstId='{request.firstId}' ";
            UnitWork.ExecuteSql(sql);

            //var deleteResult = _sugarClient.AsTenant().DeleteableWithAttr<OARelevance>().Where(e =>e.Key ==request.type && e.FirstId == request.firstId)
            //    .ExecuteCommand();

            Assign(request.type, request.secIds.ToLookup(u => request.firstId), request.roleId);
        }


        /// <summary>
        /// 添加关联，需要人工删除以前的关联
        /// </summary>
        /// <param name="key"></param>
        /// <param name="idMaps"></param>
        public void Assign(string key, ILookup<string, string> idMaps, string roleId)
        {
            UnitWork.BatchAdd((from sameVals in idMaps
                               from value in sameVals
                               select new Relevance
                               {
                                   Key = key,
                                   FirstId = sameVals.Key,
                                   SecondId = value,
                                   OperateTime = DateTime.Now,
                                   roleId = roleId
                               }).ToArray());

            //var listOA_Relevance = new List<OARelevance>(); //2025年12月19日17:47:19  这里可能有问题
            //foreach (var idMap in idMaps)
            //{
            //    var inObj = new OARelevance()
            //    {
            //        Id = Guid.NewGuid().ToString(),
            //        Key =key,
            //        SecondId =idMap.Key,
            //        OperateTime =DateTime.Now,
            //        roleId=roleId
            //    };
            //    listOA_Relevance.Add(inObj);
            //}

            //_sugarClient.AsTenant().InsertableWithAttr<OARelevance>(listOA_Relevance).ExecuteCommand();
            UnitWork.Save();
        }

        /// <summary>
        /// 取消关联
        /// </summary>
        /// <param name="type">关联的类型，如Define.USERRESOURCE</param>
        /// <param name="firstId">The first identifier.</param>
        /// <param name="secIds">The sec ids.</param>
        public void UnAssign(AssignReq req)
        {
            if (req.secIds == null || req.secIds.Length == 0)
            {
                DeleteBy(req.type, req.firstId);
            }
            else
            {
                DeleteBy(req.type, req.secIds.ToLookup(u => req.firstId));
            }
        }

        /// <summary>
        /// 删除关联
        /// </summary>
        /// <param name="key">关联标识</param>
        /// <param name="idMaps">关联的&lt;firstId, secondId&gt;数组</param>
        private void DeleteBy(string key, ILookup<string, string> idMaps)
        {
            foreach (var sameVals in idMaps)
            {
                foreach (var value in sameVals)
                {
                    _logger.LogInformation($"start=> delete {key} {sameVals.Key} {value}");
                    try
                    {
                        UnitWork.Delete<Relevance>(u => u.Key == key && u.FirstId == sameVals.Key && u.SecondId == value);
                    }
                    catch (Exception e)
                    {
                        _logger.LogError(e, e.Message);
                    }
                    _logger.LogInformation($"end=> {key} {sameVals.Key} {value}");
                }
            }
        }

        public void DeleteBy(string key, params string[] firstIds)
        {
            UnitWork.Delete<Relevance>(u => firstIds.Contains(u.FirstId) && u.Key == key);
        }


        /// <summary>
        /// 根据关联表的一个键获取另外键的值
        /// </summary>
        /// <param name="key">映射标识</param>
        /// <param name="returnSecondIds">返回的是否为映射表的第二列，如果不是则返回第一列</param>
        /// <param name="ids">已知的ID列表</param>
        /// <returns>List&lt;System.String&gt;.</returns>
        public List<string> Get(string key, bool returnSecondIds, params string[] ids)
        {
            if (returnSecondIds)
            {
                return Repository.Find(u => u.Key == key
                                            && ids.Contains(u.FirstId)).Select(u => u.SecondId).ToList();
            }
            else
            {
                return Repository.Find(u => u.Key == key
                                            && ids.Contains(u.SecondId)).Select(u => u.FirstId).ToList();
            }
        }

        /// <summary>
        /// 根据key ,firstId,secondId获取thirdId
        /// </summary>
        /// <param name="key"></param>
        /// <param name="firstId"></param>
        /// <param name="secondId"></param>
        /// <returns></returns>
        public List<string> Get(string key, string firstId, string secondId)
        {
            return Repository.Find(u => u.Key == key && u.FirstId == firstId && u.SecondId == secondId)
                .Select(u => u.ThirdId).ToList();
        }

        /// <summary>
        /// 分配数据字段权限
        /// </summary>
        /// <param name="request"></param>
        public void AssignData(AssignDataReq request)
        {
            if (!request.Properties.Any())
            {
                return;
            }

            var relevances = new List<Relevance>();
            foreach (var requestProperty in request.Properties)
            {
                relevances.Add(new Relevance
                {
                    Key = Define.ROLEDATAPROPERTY,
                    FirstId = request.RoleId,
                    SecondId = request.ModuleCode,
                    ThirdId = requestProperty,
                    OperateTime = DateTime.Now,
                    roleId = request.RoleId,
                });
            }

            UnitWork.BatchAdd(relevances.ToArray());
            UnitWork.Save();
        }

        /// <summary>
        /// 取消数据字段分配
        /// </summary>
        /// <param name="request"></param>
        public void UnAssignData(AssignDataReq request)
        {
            if (request.Properties == null || request.Properties.Length == 0)
            {
                if (string.IsNullOrEmpty(request.ModuleCode)) //模块为空，直接把角色的所有授权删除
                {
                    DeleteBy(Define.ROLEDATAPROPERTY, request.RoleId);
                }
                else //把角色的某一个模块权限全部删除
                {
                    DeleteBy(Define.ROLEDATAPROPERTY, new[] { request.ModuleCode }.ToLookup(u => request.RoleId));
                }
            }
            else //按具体的id删除
            {
                foreach (var property in request.Properties)
                {
                    UnitWork.Delete<Relevance>(u => u.Key == Define.ROLEDATAPROPERTY
                                                    && u.FirstId == request.RoleId
                                                    && u.SecondId == request.ModuleCode
                                                    && u.ThirdId == property);
                }
            }
        }

        /// <summary>
        /// 为角色分配用户，需要统一提交，会删除以前该角色的所有用户
        /// </summary>
        /// <param name="request"></param>
        public void AssignRoleUsers(AssignRoleUsers request)
        {
            UnitWork.ExecuteWithTransaction(() =>
            {
                //var toDeleteCount = UnitWork.Find<Relevance>(
                //    u => u.SecondId == request.RoleId && u.Key == Define.USERROLE
                //).Count();
                //删除以前的所有用户
                UnitWork.Delete<Relevance>(u => u.SecondId == request.RoleId && u.Key == Define.USERROLE);
                //批量分配用户角色
                UnitWork.BatchAdd((from firstId in request.UserIds
                                   select new Relevance
                                   {
                                       Key = Define.USERROLE,
                                       FirstId = firstId,
                                       SecondId = request.RoleId,
                                       OperateTime = DateTime.Now
                                   }).ToArray());
                UnitWork.Save();
            });
        }

        /// <summary>
        /// 为部门分配用户，需要统一提交，会删除以前该部门的所有用户
        /// </summary>
        /// <param name="request"></param>
        public void AssignOrgUsers(AssignOrgUsers request)
        {
            UnitWork.ExecuteWithTransaction(() =>
            {
                //删除以前的所有用户
                UnitWork.Delete<Relevance>(u => u.SecondId == request.OrgId && u.Key == Define.USERORG);
                //批量分配用户角色
                UnitWork.BatchAdd((from firstId in request.UserIds
                                   select new Relevance
                                   {
                                       Key = Define.USERORG,
                                       FirstId = firstId,
                                       SecondId = request.OrgId,
                                       OperateTime = DateTime.Now
                                   }).ToArray());
                UnitWork.Save();
            });
        }
    }
}