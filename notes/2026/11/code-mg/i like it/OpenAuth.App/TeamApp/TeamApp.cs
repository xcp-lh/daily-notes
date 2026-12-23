using Infrastructure.Extensions;
using OpenAuth.App.Interface;
using OpenAuth.App.Request;
using OpenAuth.App.Response;
using OpenAuth.Repository;
using OpenAuth.Repository.Domain;
using Quartz.Util;
using SqlSugar;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace OpenAuth.App
{
    public class TeamApp
    {
        protected ISqlSugarClient _sugarClient;
        protected IAuth _auth;
        public TeamApp(
                ISqlSugarClient sugarClient,
                IAuth auth
                ) 
        {
            _sugarClient = sugarClient;
            _auth = auth;
        }



        public async Task AddTeam(AddOrUpdateTeamReq input)
        {
            if (string.IsNullOrWhiteSpace(input.team_name))
            {
                throw new Exception("团队名称不能为空");
            }

            var user = _auth.GetCurrentUser().User;
            var newObj = new TeamMaintenacne()
            {
                team_name = input.team_name,
                remark = input.remark,
                OrgId = input.orgId,
                create_time = DateTime.Now,
                create_id = user.Id,
            };

            try
            {
                await _sugarClient.Ado.BeginTranAsync();

                if (!string.IsNullOrWhiteSpace(input.id)) //修改时逻辑
                {
                    newObj = await _sugarClient.AsTenant().QueryableWithAttr<TeamMaintenacne>()
                        .Where(e => e.Id == input.id)
                        .FirstAsync();

                    newObj.team_name = input.team_name;
                    newObj.remark = input.remark;
                    newObj.status = input.status;

                    await _sugarClient.AsTenant().UpdateableWithAttr(newObj).ExecuteCommandAsync();

                    if (input.userList.Count > 0)
                    {
                        var deData = await _sugarClient.AsTenant().QueryableWithAttr<TeamUserRelation>()
                            .Where(e => e.team_id == input.id).ToListAsync();
                       var deIndex =  await _sugarClient.AsTenant().DeleteableWithAttr<TeamUserRelation>()
                      .Where(deData).ExecuteCommandAsync();

                        var listInsert = new List<TeamUserRelation>();
                        foreach (var item in input.userList)
                        {
                            if (!listInsert.Select(e => e.user_id).Contains(item.Id))
                            {
                                var insertObj = new TeamUserRelation()
                                {
                                    create_id = user.Id,
                                    create_time = DateTime.Now,
                                    user_id = item.Id,
                                    team_id = newObj.Id,
                                };
                                listInsert.Add(insertObj);
                            }
       
                        }

                        await _sugarClient.AsTenant().InsertableWithAttr(listInsert).ExecuteCommandAsync();
                    }
                  
                        
                    //删除现有的逻辑 再insert

                }
                else
                {

                    var isRepeatFlag = await _sugarClient.AsTenant().QueryableWithAttr<TeamMaintenacne>()
                        .Where(e => e.team_name == input.team_name).CountAsync();

                    if (isRepeatFlag > 0)
                    {
                        throw new Exception("团队名称重复");
                    }


                    newObj.Id = Guid.NewGuid().ToString();
                    newObj.status = input.status;
                    var listInsert = new List<TeamUserRelation>();
                    foreach (var item in input.userList)
                    {


                        if (!listInsert.Select(e=>e.user_id).Contains(item.Id))
                        {
                            var insertObj = new TeamUserRelation()
                            {
                                create_id = user.Id,
                                create_time = DateTime.Now,
                                user_id = item.Id,
                                team_id = newObj.Id,
                            };
                            listInsert.Add(insertObj);
                        }
                   
                    }
                    await _sugarClient.AsTenant().InsertableWithAttr(newObj).ExecuteCommandAsync();

                    await _sugarClient.AsTenant().InsertableWithAttr(listInsert).ExecuteCommandAsync();

                }

                await _sugarClient.Ado.CommitTranAsync();
            }
            catch (Exception ex)
            {
                await _sugarClient.Ado.RollbackTranAsync();
                throw new Exception("执行异常：" + ex.Message);
               
            }
        }


        public async Task EditTeam(AddOrUpdateTeamReq input)
        {
            await AddTeam(input);
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="input"></param>
        /// <returns></returns>
        public async Task GetTeamDetail(AddOrUpdateTeamReq input)
        {
            //var result = await _sugarClient.AsTenant().QueryableWithAttr<TeamMaintenacne>()
        }


        /// <summary>
        /// 将项目和团队关联起来
        /// </summary>
        /// <param name="input"></param>
        /// <returns></returns>
        public async Task AddTeamRelationProject(AddTaskTeamInput input)
        {
            // 把项目和团队关联
            // 工作汇报的时候 直接查当前用户 属于哪个团队。 
            // 1.列出所有团队项目 显示顶级节点   1.当前用户无团队则空
            // 2.有团队关系，则进一步获取团队所关联的项目  比如  task_team_relation  ，顶级项目ID 对 团队数据 ，一个项目可绑定多个团队，那么
            if (string.IsNullOrWhiteSpace(input.Id))
            {
                throw new Exception("项目ID不能为空");
            }

            if (input.teamIds.Count == 0)
            {
                throw new Exception("必须关联团队");
            }

            var queryResult = await _sugarClient.AsTenant().QueryableWithAttr<TaskTeamRelation>()
                            .Where(e => e.task_id == input.Id)
                            .ToListAsync();

            if (queryResult.Count> 0)
            {
                await _sugarClient.AsTenant().DeleteableWithAttr<TaskTeamRelation>(queryResult).ExecuteCommandAsync();
            }

            // 2026年1月28日09:02:11  
            var batchInsertObj = new List<TaskTeamRelation>();

            foreach (var item in input.teamIds)
            {
                var itemObj = new TaskTeamRelation()
                {
                    is_deleted = false,
                    create_time = DateTime.Now,
                    team_id = item,
                    task_id = input.Id,
                };
                batchInsertObj.Add(itemObj);
            }

            if (batchInsertObj.Count > 0)
            {
                await _sugarClient.AsTenant().InsertableWithAttr<TaskTeamRelation>(batchInsertObj).ExecuteCommandAsync();
            }
        }

        /// <summary>
        /// 
        /// </summary>
        /// <returns></returns>
        public async Task<TableData> LoadAll(TeamSearchReq input)
        {
            var ta = new TableData();
            var result = await _sugarClient.AsTenant().QueryableWithAttr<TeamMaintenacne>()
                .WhereIF(!string.IsNullOrWhiteSpace(input.Id) , e=>e.Id == input.Id)
                .WhereIF(!string.IsNullOrWhiteSpace(input.OrgId) , e=>e.OrgId == input.OrgId)
                .Select(e => new TeamDto()
                {
                    Id = e.Id,
                    status = e.status,
                    team_name = e.team_name,
                    remark = e.remark
                })
                .Mapper((item ,cache) => 
                {
                    var re_UserData = cache.Get(list =>
                    {
                        var ids = list.Select(e => e.Id).ToList();
                        return _sugarClient.AsTenant().QueryableWithAttr<TeamUserRelation>()
                          .Where(x =>  ids.Contains(x.team_id))
                          .Select(x => new TeamUserRelation()
                          { 
                            Id = x.Id,
                            team_id  = x.team_id,
                            user_id = x.user_id
                          })
                          //.Mapper((itemN , cacheN) =>
                          //{

                              //var noeData = cacheN.Get(list =>
                              //{
                              //    var ids = list.Select(e => e.user_id).Distinct().ToList();
                              //    return _sugarClient.AsTenant().QueryableWithAttr<User>()
                              //      .Where(x => ids.Contains(x.Id))
                              //      .Select(x => new TeamUserDto()
                              //      {
                              //          Id = x.Id,
                              //          Name = x.Name
                              //      })
                              //      .ToList();
                              //});
                          //})
                         .ToList();

                    });

                    List<TeamUserDto> oaUser = cache.Get(list =>
                    {
                        return _sugarClient.AsTenant().QueryableWithAttr<User>()
                                    //.Where(x => ids.Contains(x.Id))
                                    .Select(x => new TeamUserDto()
                                    {
                                        Id = x.Id,
                                        Name = x.Name
                                    })
                                    .ToList();
                    });



                    //item.listUser = new List<TeamUserDto>();
                    //var itemUserIds = oaUser.Where(f => f.Id.Contains())
                    item.listUser  = re_UserData.Where(e => e.team_id == item.Id).
                    Select(e => new TeamUserDto()
                    {
                        Id = e.user_id,
                        Account = e.user_id,
                        Name = oaUser.Where(f=>f.Id == e.user_id).FirstOrDefault()?.Name
                    }).ToList();
                    item.relation_user_count = re_UserData.Where(e => e.team_id == item.Id).Count();

                     //可能存在的部门关系。
                
                })
                .ToListAsync();

            ta.data = result.OrderByDescending(e=>e.relation_user_count).ToList();

            return ta;
        }

    }
}
