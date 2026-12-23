using Infrastructure;
using Infrastructure.Extensions;
using Infrastructure.Helpers;
using Infrastructure.Test;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Microsoft.VisualStudio.TestPlatform.ObjectModel.Engine.TesthostProtocol;
using MySqlX.XDevAPI.Common;
using NetTaste;
using Newtonsoft.Json;
using NUnit.Framework.Interfaces;
using NUnit.Framework.Internal;
using OpenAuth.App.Interface;
using OpenAuth.App.ProcessTrialTaskApp.Request;
using OpenAuth.App.Request;
using OpenAuth.App.Response;
using OpenAuth.App.UserManager;
using OpenAuth.App.UserManager.Response;
using OpenAuth.Repository;
using OpenAuth.Repository.Domain;
using OpenAuth.Repository.Interface;
using Pipelines.Sockets.Unofficial.Arenas;
using Quartz.Util;
using SqlSugar;
using StackExchange.Redis;
using System;
using System.Collections;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using System.Reflection.Metadata;
using System.Reflection.Metadata.Ecma335;
using System.Security.Cryptography;
using System.Text.RegularExpressions;
using System.Threading.Tasks;
using System.Xml.Linq;
using static Microsoft.EntityFrameworkCore.DbLoggerCategory;

namespace OpenAuth.App
{
    public class TaskProgectApp : BaseStringApp<TaskMain, OpenAuthDBContext>
    {

        protected ISqlSugarClient _sugarClient;
        private readonly UserManagerSugarApp _appUserSugar;
        public TaskProgectApp(
            IUnitWork<OpenAuthDBContext> unitWork,
            UserManagerSugarApp appUserSugar,
            ISqlSugarClient sugarClient,
            IRepository<TaskMain, OpenAuthDBContext> repository, 
            IAuth auth) : base(unitWork, repository, auth)
        {
            _sugarClient = sugarClient;
            _appUserSugar = appUserSugar;
        }

        #region 项目信息


        #region 用于项目管理页面-项目编号和项目简称动态下拉
        public async Task<TableData> GetProjectListTestAsync(QueryProjectListReq request)
        {

            var dicTest = new Dictionary<string, List<string>>();
            var listOne = new List<string>();
            var listTwo = new List<string>();
            var testData = await _sugarClient.Queryable<TaskMain>()
                .Where(e =>e.ParentId  =="0") //解决异常报错问题
                .Select(e => e.ProjectInfo)
                 //.Where(e=> e.p)
                 .Mapper((item, cache) =>
                 {
                     if (!string.IsNullOrWhiteSpace(item))
                     {
                         ProjectInfoJson iOne = JsonConvert.DeserializeObject<ProjectInfoJson>(item);
                         if (!listOne.Contains(iOne.ProjectNo) && !string.IsNullOrWhiteSpace(iOne.ProjectNo))
                         {
                             listOne.Add(iOne.ProjectNo);
                         }

                         if (!listTwo.Contains(iOne.ProjectSubName) && !string.IsNullOrWhiteSpace(iOne.ProjectSubName))
                         {
                             listTwo.Add(iOne.ProjectSubName);
                         }
                         //listTwo.Add(iOne.ProjectSubName);
                     }


                 })
                 .ToListAsync();

            dicTest.Add("ProjectNo", listOne);
            dicTest.Add("ProjectSubName", listTwo);



            return new TableData
            {
                data = dicTest,
                count = 0
            };
        }
        #endregion


        /// <summary>
        ///  获取项目  --这是taskMain中的顶级任务的节点（即顶级项目 ） 与 `plm`.`projectproposal`  不同
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public async Task<TableData> GetProjectListAsync(QueryProjectListReq request)
        {
            var listLabel = new List<string>();
            listLabel.Add("二极管研发项目");
            listLabel.Add("封装研发项目");
            listLabel.Add("MOS研发项目");
            listLabel.Add("芯片其他研发项目");
            listLabel.Add("设备导入项目");
            listLabel.Add("电源研发项目");

            if (request.AllDataFlag == "1")
            {
                listLabel.Add("工艺实验项目");
                listLabel.Add("工艺开发项目");
            }

            var user = _auth.GetCurrentUser().User;

            var list_enter_role = new List<string>();
            list_enter_role.Add("09ee2ffa-7463-4938-ae0b-1cb4e80c7c13");
            list_enter_role.Add("1b730da6-3bb9-4f78-9a46-941a3dbd7afb");
            var query = UnitWork.Find<TaskMain>(u => u.ParentId == "0" && listLabel.Contains(u.TaskLabel) && u.IsDelete == false);
            var isEnterUser = await _sugarClient.AsTenant().QueryableWithAttr<OARelevance>()
               .Where(e => e.FirstId == user.Account && e.Key == "UserRole" 
               && list_enter_role.Contains(e.SecondId))
              // PLM中可以查看研发的所有项目，其他人只能查看自己的
              //.WhereIF(string.IsNullOrWhiteSpace(request.OrgId), e => e.Key == "UserRole" && e.SecondId == "1b730da6-3bb9-4f78-9a46-941a3dbd7afb")
              .CountAsync();

            if (isEnterUser == 0)
            {
                query = query.Where(u => u.OwnerNames.Contains(user.Name));
            }
            if (!string.IsNullOrEmpty(request.OrgId))
                query = query.Where(u => u.OrgId == request.OrgId);
            if (!string.IsNullOrEmpty(request.ProjectId))
                query = query.Where(u => u.ProjectId == request.ProjectId);
            if (!string.IsNullOrEmpty(request.ProjectName))
                query = query.Where(u => u.ProjectName.Contains(request.ProjectName));
            if (request.PlanStartTime.HasValue)
                query = query.Where(u => u.PlanStartTime >= request.PlanStartTime);
            if (request.PlanEndTime.HasValue)
                query = query.Where(u => u.PlanEndTime <= request.PlanEndTime);
            if (!string.IsNullOrEmpty(request.TaskStatus))
                query = query.Where(u => u.TaskStatus == request.TaskStatus);

            if (!string.IsNullOrEmpty(request.DirectSuperior))//直属上级 2026年10月21日14:06:25 
                query = query.Where(u => u.Bak3.Contains(request.DirectSuperior));

            if (!string.IsNullOrEmpty(request.TaskName))
                query = query.Where(u => u.TaskName.Contains(request.TaskName));
            if (!string.IsNullOrEmpty(request.TaskLabel))
                query = query.Where(u => u.TaskLabel == request.TaskLabel);
            if (!string.IsNullOrEmpty(request.Owner))
                query = query.Where(u => u.OwnerNames.Contains(request.Owner));
            if (!string.IsNullOrEmpty(request.ManagerNames))//管理负责人  2025年9月29日18:28:11 
                query = query.Where(u => u.ManagerNames.Contains(request.ManagerNames));
            if (!string.IsNullOrEmpty(request.ProjectSubName))
                query = query.Where(u => u.ProjectInfo.Contains(request.ProjectSubName));
            if (!string.IsNullOrEmpty(request.ProjectNo))
                query = query.Where(u => u.ProjectInfo.Contains(request.ProjectNo));
            if (!string.IsNullOrEmpty(request.TypeDetail))
                query = query.Where(u => u.ProjectInfo.Contains(request.TypeDetail));
            if (!string.IsNullOrEmpty(request.TaskContent))
                query = query.Where(u => u.TaskContent.Contains(request.TaskContent));
            if (request.PlanStartTimeStart.HasValue)
                query = query.Where(u => u.PlanStartTime >= request.PlanStartTimeStart);
            if (request.PlanStartTimeEnd.HasValue)
                query = query.Where(u => u.PlanStartTime <= request.PlanStartTimeEnd);
            if (request.PlanEndTimeStart.HasValue)
                query = query.Where(u => u.PlanEndTime >= request.PlanEndTimeStart);
            if (request.PlanEndTimeEnd.HasValue)
                query = query.Where(u => u.PlanEndTime <= request.PlanEndTimeEnd);
            if (request.CreateTimeStart.HasValue)
                query = query.Where(u => u.CreateTime >= request.CreateTimeStart);
            if (request.CreateTimeEnd.HasValue)
                query = query.Where(u => u.CreateTime <= request.CreateTimeEnd);
            if (request.ProgressMin.HasValue)
                query = query.Where(u => u.Progress >= request.ProgressMin);
            if (request.ProgressMax.HasValue)
                query = query.Where(u => u.Progress <= request.ProgressMax);

            // 总数（不分页）
            var totalCount = await query.CountAsync();

            // 排序 + 分页
            var objs = await query
                .OrderByDescending(u => u.CreateTime)
                .Skip((request.page - 1) * request.limit)
                .Take(request.limit)
                .ToListAsync();


            var taskIds = objs.Select(e => e.Id).ToList();
            var teamResult = await _sugarClient.Queryable<TaskTeamRelation>()
                                .ToListAsync();

            // 计算时间进度
            var listNewReturn = new List<TopProjectResp>();
            //var oa_user_DATA = await _sugarClient.AsTenant().QueryableWithAttr<User>()
            //    .Where(e => e.Status == 0)
            //    .Select(e=> new User() 
            //    { 
            //        Name = e.Name,
            //        ParentId = e.ParentId,
            //        JobNo = e.JobNo,
            //        Id = e.Id,
            //    })
            //    .Mapper((item, cache) =>
            //    {
            //        var pa_DATA = cache.Get(list =>
            //        {
            //            var ids_List = list.Select(e => e.ParentId).Distinct().ToList();
            //            var ids = new List<string>();
            //            foreach (var item in ids_List) // 因为parentId 字段时 A,B,C 这样存储的 、
            //            {
            //                if (!string.IsNullOrWhiteSpace(item))
            //                {
            //                    var detailMany = item.Split(',');
            //                    foreach (var item_WLY in detailMany)
            //                    {
            //                        if (!ids.Contains(item_WLY))
            //                        {
            //                            ids.Add(item_WLY);
            //                        }
                              
            //                    }
            //                }
                           
            //            }
            //            return _sugarClient.AsTenant().QueryableWithAttr<User>()
            //              .Where(e => e.Status == 0  && ids.Contains(e.Id))
            //                    .Select(e => new User()
            //                    {
            //                        Name = e.Name,
            //                        Id = e.Id,
            //                    })
            //                .ToList();
            //        });


            //        // 假定为直属上级名称
            //        if (!string.IsNullOrWhiteSpace(item.ParentId)) 
            //        {
                 
            //            var isManyParent = item.ParentId.Split(',');
            //            foreach (var itemParent in isManyParent)//       continue; 好神奇 ，编译器自动把只能在循环中 写continue得逻辑 写死了【好严谨】
            //            {
                      
            //                if (isManyParent.Length == 1)
            //                {
            //                    item.JobNo = pa_DATA.FirstOrDefault(x => x.Id == item.ParentId)?.Name;
            //                }
            //                else
            //                {
            //                    item.JobNo = string.Empty;
            //                    // 多个直属领导时逻辑有问题。  ly001,ly002
            //                    var detailMany = item.ParentId.Split(',');
            //                    foreach (var itemDM in detailMany)
            //                    {
            //                        item.JobNo += pa_DATA.FirstOrDefault(x => x.Id == itemDM)?.Name  +" ";
            //                    }
                             
            //                }

            //            }
            //        }
  
            //    })
            //    .ToListAsync();

            if (request.AllDataFlag =="10")//2026年10月1日14:02:08 
            {
                return new TableData
                {
                    data = objs,
                    count = objs.Count
                };
            }

            foreach (var obj in objs)
            {
                if (obj.PlanStartTime.HasValue && obj.PlanEndTime.HasValue)
                {
                    var totalDays = (obj.PlanEndTime.Value - obj.PlanStartTime.Value).TotalDays;
                    var elapsedDays = (DateTime.Now - obj.PlanStartTime.Value).TotalDays;
                    obj.TimeProgress = totalDays > 0
                        ? Math.Round((decimal)(elapsedDays / totalDays) * 100, 2)
                        : 0;
                }
                else
                {
                    obj.TimeProgress = 0;
                }

                obj.TeamIds = teamResult.Where(e=> e.task_id == obj.Id).Select(e =>e.team_id).Distinct().ToList();
                var addItemObj = obj.MapTo<TopProjectResp>();

                //if (!string.IsNullOrWhiteSpace(obj.OwnerList))
                //{
                //    var ids = obj.OwnerList.Split(',');
                //    foreach (var itemT in ids)
                //    {
                //        addItemObj.DirectSuperior = oa_user_DATA.FirstOrDefault(x => x.Id == itemT)?.JobNo;

                //        #region 
                //        obj.Bak3 = addItemObj.DirectSuperior;  //下周一把更新到这个字段上去，不要再从OA的用户表查了 ，不方便  

                 
                //        #endregion
                //    }
                //}


                if (obj.TaskStatus == "未开始")
                {
                    if (obj.Progress > 0)
                    {
                        addItemObj.TaskStatus = "进行中";
                        if (obj.Progress == 100)
                        {
                            addItemObj.TaskStatus = "已完成";
                        }
                    }
                    else
                    {
                        var oCount = await _sugarClient.Queryable<TaskDetails>().Where(e => e.DataFrom == 0 && e.ProjectId == obj.Id).CountAsync();
                        if (oCount > 0)
                        {
                            addItemObj.TaskStatus = "进行中";
                        }
                    }
                }

                if (obj.ParentId =="0")
                {
                    if (obj.Bak2 == "non_mes_pro_value") //表示非MES产品名称有值 
                    {
                        addItemObj.non_productNames = obj.ProductNames;
                        addItemObj.ProductNames = string.Empty;
                        addItemObj.ProductNos = string.Empty;
                    }

                    if (!string.IsNullOrWhiteSpace(obj.current_level))
                    {
                        addItemObj.current_level = string.Concat(obj.current_level.Where(char.IsDigit));  //提取为一整串数字字符 2026年8月18日17:15:33 
                    }
                   

                }

                addItemObj.DirectSuperior = obj.Bak3;// 临时处理
                listNewReturn.Add(addItemObj);
            }

            //if (!string.IsNullOrWhiteSpace(request.DirectSuperior)) 这段逻辑没有必要了。
            //{

            //    var updateResult = await _sugarClient.AsTenant().UpdateableWithAttr<TaskMain>(objs).ExecuteCommandAsync();
            //    // 增加直属上级搜索逻辑
            //    listNewReturn =  listNewReturn.Where(e => !string.IsNullOrWhiteSpace(e.DirectSuperior) && e.DirectSuperior.Contains(request.DirectSuperior)).ToList();
            //}

            return new TableData
            {
                data = listNewReturn,
                count = totalCount// listNewReturn.Count //totalCount
            };
        }

        /// <summary>
        /// 未立项列表
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public async Task<TableData> GetUnApprovedProList(QueryProjectListReq request)
        {
            var result = await _sugarClient.AsTenant().QueryableWithAttr<TaskMain_Green>()
                            .Where(e => e.ParentId == "0" && e.IsDelete == false && !string.IsNullOrWhiteSpace(e.TaskLabel) && !string.IsNullOrWhiteSpace(e.product_type))
                    .WhereIF(!string.IsNullOrWhiteSpace(request.productNames), e=>e.ProductNames.Contains(request.productNames))
                    .WhereIF(!string.IsNullOrWhiteSpace(request.TaskLabel), e => e.TaskLabel.Contains(request.TaskLabel))
                    .Mapper((item ,cache) =>
                    {

                        if (!string.IsNullOrWhiteSpace(item.current_level))
                        {
                            item.current_level = string.Concat(item.current_level.Where(char.IsDigit));
                        }
                        // Proceed  if item.bak2 is not empty  || If item.bak2 is not empty , execute this branch . 
                        if (!string.IsNullOrWhiteSpace(item.Bak2))
                        {
                            item.Bak2 = item.ProductNames;
                            item.ProductNames = string.Empty; // This should work .  应该是这样 [That should be it ]
                        }
                        else
                        {
                            
                        }   
                    })
                    .OrderByDescending(e=>e.CreateTime)
                            .Take(100)
                            .ToListAsync();
            var returnObj = new TableData
            {
                data = result,
                count = result.Count 
            };

            return returnObj;
        }


        /// <summary>
        /// New 个人项目
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public async Task<TableData> GetMyProjectList(QueryProjectListReq request)
        {
            var listLabel = new List<string>();
            listLabel.Add("二极管研发项目");
            listLabel.Add("封装研发项目");
            listLabel.Add("MOS研发项目");
            listLabel.Add("芯片其他研发项目");
            listLabel.Add("设备导入项目");
            listLabel.Add("电源研发项目");
            listLabel.Add("工艺实验项目");
            listLabel.Add("工艺开发项目");

            var user = _auth.GetCurrentUser().User;
            var cuNames = user.Name;


            if (request.AllDataFlag == "6")  // 新增逾期的项目
            {
                var PIE_child_Id_List = new List<string>();
                var RESEARCH_child_Id_List = new List<string>();

                //if (user.Id == "BJ000058" || user.Id == "BJ000019")
                //{
                //    PIE_child_Id_List = await _sugarClient.AsTenant().QueryableWithAttr<User>()
                //        .Where(e => e.ParentId == user.Id).Select(e => e.Id).ToListAsync();
                //}
                var top_id = new List<string>();
                var isManager_Role = false;
                 if (user.Id == "LY000260" || user.Id == "LY000259" || user.Id == "LY000806")
                {
                    isManager_Role = true;
                    RESEARCH_child_Id_List = await _sugarClient.AsTenant().QueryableWithAttr<User>()
                     .Where(e => e.ParentId == user.Id && e.Status == 0).Select(e => e.Id).ToListAsync();

                    RESEARCH_child_Id_List.Add(user.Id);
                     top_id = await _sugarClient.AsTenant().QueryableWithAttr<TaskMain>().Where(e => e.ParentId == "0" && e.IsDelete == false)
                        .Where(e => RESEARCH_child_Id_List.Contains(e.OwnerList)).Select(e => e.Id).ToListAsync();
                }
                ////var test = false;
                var rawList = await _sugarClient.AsTenant().QueryableWithAttr<TaskMain>()
                                .Where(e => e.PlanEndTime < DateTime.Now && e.Progress <= 99 && e.IsDelete == false)
                                .Where(e => e.GanttType != "Stage")
                                //.Where(e => e.OwnerList.Contains(user.Id))
                                .WhereIF( !isManager_Role, e => e.OwnerList.Contains(user.Id)) //只看组员自己的
                                .WhereIF(top_id.Count>0 && isManager_Role, e=> top_id.Contains(e.ProjectId))
                             
                                .Select(e => new GetAllProcessedTaskResp()
                                {
                                    Id = e.Id,
                                    ProjectId = e.ProjectId,
                                    TaskName = e.TaskName,
                                    Progress = Convert.ToDecimal(e.Progress),
                                    
                                    ownerNames = e.OwnerNames,
                                    managerNames = e.ManagerNames,
                                    EndTime = e.PlanEndTime,
                                })
                                .Mapper((item ,cache) =>
                                {
                                    var topData = cache.Get(list =>
                                    {
                                        var ids = list.Select(e => e.ProjectId).Distinct().ToList();
                                        return _sugarClient.AsTenant().QueryableWithAttr<TaskMain>()
                                                .Where(u => ids.Contains(u.Id) && u.ParentId == "0" && u.IsDelete == false)
                                                .Select(u => new 
                                                {
                                                    u.Id ,u.TaskName,u.ManagerNames,
                                                })
                                                .ToList();
                                    });

                                    var itemTop = topData.FirstOrDefault(x => x.Id == item.ProjectId);
                                    if (itemTop != null)
                                    {
                                        item.TopTaskName = itemTop.TaskName;
                                        item.managerNames = itemTop.ManagerNames;
                                    }
                                })
                                .ToListAsync();


                return new TableData
                {
                    data = rawList,
                    count = rawList.Count
                };
            }



            //&& listLabel.Contains(u.TaskLabel)
            var query = UnitWork.Find<TaskMain>(u => u.ParentId == "0"  && u.IsDelete == false);


            if (!string.IsNullOrEmpty(request.OrgId))
                query = query.Where(u => u.OrgId == request.OrgId);
            if (!string.IsNullOrEmpty(request.ProjectId))
                query = query.Where(u => u.ProjectId == request.ProjectId);
            if (!string.IsNullOrEmpty(request.ProjectName))
                query = query.Where(u => u.ProjectName.Contains(request.ProjectName));
            if (request.PlanStartTime.HasValue)
                query = query.Where(u => u.PlanStartTime >= request.PlanStartTime);
            if (request.PlanEndTime.HasValue)
                query = query.Where(u => u.PlanEndTime <= request.PlanEndTime);
            if (!string.IsNullOrEmpty(request.TaskStatus))
                query = query.Where(u => u.TaskStatus == request.TaskStatus);


            if (!string.IsNullOrEmpty(request.TaskName))
                query = query.Where(u => u.TaskName.Contains(request.TaskName));
            if (!string.IsNullOrEmpty(request.TaskLabel))
                query = query.Where(u => u.TaskLabel == request.TaskLabel);
 
            if (!string.IsNullOrEmpty(request.ManagerNames))
                query = query.Where(u => u.ManagerNames.Contains(request.ManagerNames));
            if (!string.IsNullOrEmpty(request.ProjectSubName))
                query = query.Where(u => u.ProjectInfo.Contains(request.ProjectSubName));
            if (!string.IsNullOrEmpty(request.ProjectNo))
                query = query.Where(u => u.ProjectInfo.Contains(request.ProjectNo));
            if (!string.IsNullOrEmpty(request.TypeDetail))
                query = query.Where(u => u.ProjectInfo.Contains(request.TypeDetail));
            if (!string.IsNullOrEmpty(request.TaskContent))
                query = query.Where(u => u.TaskContent.Contains(request.TaskContent));
            if (request.PlanStartTimeStart.HasValue)
                query = query.Where(u => u.PlanStartTime >= request.PlanStartTimeStart);
            if (request.PlanStartTimeEnd.HasValue)
                query = query.Where(u => u.PlanStartTime <= request.PlanStartTimeEnd);
            if (request.PlanEndTimeStart.HasValue)
                query = query.Where(u => u.PlanEndTime >= request.PlanEndTimeStart);
            if (request.PlanEndTimeEnd.HasValue)
                query = query.Where(u => u.PlanEndTime <= request.PlanEndTimeEnd);
            if (request.CreateTimeStart.HasValue)
                query = query.Where(u => u.CreateTime >= request.CreateTimeStart);
            if (request.CreateTimeEnd.HasValue)
                query = query.Where(u => u.CreateTime <= request.CreateTimeEnd);
            if (request.ProgressMin.HasValue)
                query = query.Where(u => u.Progress >= request.ProgressMin);
            if (request.ProgressMax.HasValue)
                query = query.Where(u => u.Progress <= request.ProgressMax);


            //if (!string.IsNullOrEmpty(request.Owner))
                query = query.Where(u => u.OwnerNames.Contains(cuNames));
            // 总数（不分页）
            var totalCount = await query.CountAsync();

            // 排序 + 分页
            var objs = await query
                .OrderByDescending(u => u.CreateTime)
                .Skip((request.page - 1) * request.limit)
                .Take(request.limit)
                .ToListAsync();


            var taskIds = objs.Select(e => e.Id).ToList();
            var teamResult = await _sugarClient.Queryable<TaskTeamRelation>()
                                .ToListAsync();

            // 计算时间进度
            var listNewReturn = new List<TopProjectResp>();
            var oa_user_DATA = await _sugarClient.AsTenant().QueryableWithAttr<User>()
                .Where(e => e.Status == 0)
                .Select(e => new User()
                {
                    Name = e.Name,
                    ParentId = e.ParentId,
                    JobNo = e.JobNo,
                    Id = e.Id,
                })
                .Mapper((item, cache) =>
                {
                    var pa_DATA = cache.Get(list =>
                    {
                        var ids_List = list.Select(e => e.ParentId).Distinct().ToList();
                        var ids = new List<string>();
                        foreach (var item in ids_List) // 因为parentId 字段时 A,B,C 这样存储的 、
                        {
                            if (!string.IsNullOrWhiteSpace(item))
                            {
                                var detailMany = item.Split(',');
                                foreach (var item_WLY in detailMany)
                                {
                                    if (!ids.Contains(item_WLY))
                                    {
                                        ids.Add(item_WLY);
                                    }

                                }
                            }

                        }
                        return _sugarClient.AsTenant().QueryableWithAttr<User>()
                          .Where(e => e.Status == 0 && ids.Contains(e.Id))
                                .Select(e => new User()
                                {
                                    Name = e.Name,
                                    Id = e.Id,
                                })
                            .ToList();
                    });


                    // 假定为直属上级名称
                    if (!string.IsNullOrWhiteSpace(item.ParentId))
                    {

                        var isManyParent = item.ParentId.Split(',');
                        foreach (var itemParent in isManyParent)//       continue; 好神奇 ，编译器自动把只能在循环中 写continue得逻辑 写死了【好严谨】
                        {

                            if (isManyParent.Length == 1)
                            {
                                item.JobNo = pa_DATA.FirstOrDefault(x => x.Id == item.ParentId)?.Name;
                            }
                            else
                            {
                                item.JobNo = string.Empty;
                                // 多个直属领导时逻辑有问题。  ly001,ly002
                                var detailMany = item.ParentId.Split(',');
                                foreach (var itemDM in detailMany)
                                {
                                    item.JobNo += pa_DATA.FirstOrDefault(x => x.Id == itemDM)?.Name + " ";
                                }

                            }

                        }
                    }

                })
                .ToListAsync();


            foreach (var obj in objs)
            {
                if (obj.PlanStartTime.HasValue && obj.PlanEndTime.HasValue)
                {
                    var totalDays = (obj.PlanEndTime.Value - obj.PlanStartTime.Value).TotalDays;
                    var elapsedDays = (DateTime.Now - obj.PlanStartTime.Value).TotalDays;
                    obj.TimeProgress = totalDays > 0
                        ? Math.Round((decimal)(elapsedDays / totalDays) * 100, 2)
                        : 0;
                }
                else
                {
                    obj.TimeProgress = 0;
                }

                obj.TeamIds = teamResult.Where(e => e.task_id == obj.Id).Select(e => e.team_id).Distinct().ToList();
                var addItemObj = obj.MapTo<TopProjectResp>();

                if (!string.IsNullOrWhiteSpace(obj.OwnerList))
                {
                    var ids = obj.OwnerList.Split(',');
                    foreach (var itemT in ids)
                    {
                        addItemObj.DirectSuperior = oa_user_DATA.FirstOrDefault(x => x.Id == itemT)?.JobNo;

                        #region 
                        obj.Bak3 = addItemObj.DirectSuperior;  //下周一把更新到这个字段上去，不要再从OA的用户表查了 ，不方便  


                        #endregion
                    }
                }



                listNewReturn.Add(addItemObj);
            }

            if (!string.IsNullOrWhiteSpace(request.DirectSuperior))
            {

                var updateResult = await _sugarClient.AsTenant().UpdateableWithAttr<TaskMain>(objs).ExecuteCommandAsync();
                // 增加直属上级搜索逻辑
                listNewReturn = listNewReturn.Where(e => !string.IsNullOrWhiteSpace(e.DirectSuperior) && e.DirectSuperior.Contains(request.DirectSuperior)).ToList();
            }

            return new TableData
            {
                data = listNewReturn,
                count = listNewReturn.Count 
            };
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public async Task<TableData> GetIndexProjectList(QueryProjectListReq request)
        {
            var user = _auth.GetCurrentUser().User;
            var cuNames = user.Name;
            var today = DateTime.Now;
            var result = await _sugarClient.AsTenant().QueryableWithAttr<TaskMain>().Where(x => x.IsDelete == false)
                    .Where(x => x.OwnerList.Contains(user.Account))
                    .Where(x => x.ParentId =="0")
                    .Select(x => new DashProResp
                    {
                         id = x.Id,
                         projectName = x.TaskName,
                    })
                    //.OrderByDescending(x =>x.cres)
                    .Mapper((item ,cache) =>
                    {
                        var detail = cache.Get(list =>
                        {
                            var ids = list.Select(e => e.id).ToList();

                            return _sugarClient.AsTenant().QueryableWithAttr<TaskDetails>().Where(e => e.DataFrom == 0)
                                        .Where(e => ids.Contains(e.ProjectId)  && e.CreateTime.ToString("yyyy-MM-dd") == DateTime.Now.ToString("yyyy-MM-dd"))
                                        .Select(e => new TaskDetails()
                                        {
                                            Id = e.Id ,
                                            TaskId = e.TaskId,
                                            ProjectId = e.ProjectId,
                                            CreateTime = e.CreateTime,
                                            CreateUser = e.CreateUser
                                        })
                                        .ToList();
                        });

                        item.reportCount = detail.Where(e => e.CreateUser == user.Account &&e.ProjectId == item.id).Count();
                        if (item.reportCount >0)
                        {
                            item.isToday = true;
                        }
                        //item.ss = 1;
                    })
                    .ToListAsync();

            return new TableData
            {
                data = result,
                count = result.Count
            };
        }
        /// <summary>
        /// 
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public async Task<TableData> GetMyRejectedList(QueryProjectListReq request)
        {


            var user = _auth.GetCurrentUser().User;
            var cuNames = user.Name;


             if (request.AllDataFlag == "7")  //被驳回待重新上传的项目
            {
                var PIE_child_Id_List = new List<string>();
                var RESEARCH_child_Id_List = new List<string>();


                var top_id = new List<string>();
                var isManager_Role = false;
                if (user.Id == "LY000260" || user.Id == "LY000259" || user.Id == "LY000806")
                {
                    isManager_Role = true;
                    RESEARCH_child_Id_List = await _sugarClient.AsTenant().QueryableWithAttr<User>()
                     .Where(e => e.ParentId == user.Id && e.Status == 0).Select(e => e.Id).ToListAsync();

                    RESEARCH_child_Id_List.Add(user.Id);
                    top_id = await _sugarClient.AsTenant().QueryableWithAttr<TaskMain>().Where(e => e.ParentId == "0" && e.IsDelete == false)
                       .Where(e => RESEARCH_child_Id_List.Contains(e.OwnerList)).Select(e => e.Id).ToListAsync();
                }

                var rejectedList = await _sugarClient.AsTenant().QueryableWithAttr<TaskMain>()
                .Where(e => e.Progress == 98 && e.IsDelete == false)
                .Where(e => e.GanttType != "Stage")
                //.Where(e => e.OwnerList.Contains(user.Id))
                .WhereIF(!isManager_Role, e => e.OwnerList.Contains(user.Id)) //只看组员自己的
                .WhereIF(top_id.Count > 0 && isManager_Role, e => top_id.Contains(e.ProjectId))
                .Select(e => new GetAllProcessedTaskResp()
                {
                    Id = e.Id,
                    ProjectId = e.ProjectId,
                    TaskName = e.TaskName,
                    ownerNames = e.OwnerNames,
                    managerNames = e.ManagerNames,
                    EndTime = e.PlanEndTime,
                })
                .Mapper((item, cache) =>
                {
                    var topData = cache.Get(list =>
                    {
                        var ids = list.Select(e => e.ProjectId).Distinct().ToList();
                        return _sugarClient.AsTenant().QueryableWithAttr<TaskMain>()
                                .Where(u => ids.Contains(u.Id) && u.ParentId == "0" && u.IsDelete == false)
                                .Select(u => new
                                {
                                    u.Id,
                                    u.TaskName,
                                    u.ManagerNames,
                                })
                                .ToList();
                    });

                    var logData = cache.Get(list =>
                    {
                        var ids = list.Select(e => e.Id).Distinct().ToList();
                        return _sugarClient.AsTenant().QueryableWithAttr<TaskLog>()
                                .Where(u => ids.Contains(u.TaskId) && u.LogType == "驳回")
                                .Select(u => new
                                {
                                    u.Id,
                                    u.LogContent,
                                    u.TaskId,
                                    //u.ManagerNames,
                                })
                                .ToList();
                    });

                    var itemTop = topData.FirstOrDefault(x => x.Id == item.ProjectId);
                    if (itemTop != null)
                    {
                        item.TopTaskName = itemTop.TaskName;
                        item.managerNames = itemTop.ManagerNames;
                    }

                    var item_logData = logData.FirstOrDefault(x => x.TaskId == item.Id);

                    if (item_logData != null)
                    {
                        item.LogContent = item_logData.LogContent;
                    }
                })
                .ToListAsync();


                return new TableData
                {
                    data = rejectedList,
                    count = rejectedList.Count
                };
            }


            var query = UnitWork.Find<TaskMain>(u => u.ParentId != "0" && u.IsDelete == false && u.Progress == 98);


            if (!string.IsNullOrEmpty(request.OrgId))
                query = query.Where(u => u.OrgId == request.OrgId);
            if (!string.IsNullOrEmpty(request.ProjectId))
                query = query.Where(u => u.ProjectId == request.ProjectId);
            if (!string.IsNullOrEmpty(request.ProjectName))
                query = query.Where(u => u.ProjectName.Contains(request.ProjectName));
            if (request.PlanStartTime.HasValue)
                query = query.Where(u => u.PlanStartTime >= request.PlanStartTime);
            if (request.PlanEndTime.HasValue)
                query = query.Where(u => u.PlanEndTime <= request.PlanEndTime);
            if (!string.IsNullOrEmpty(request.TaskStatus))
                query = query.Where(u => u.TaskStatus == request.TaskStatus);


            if (!string.IsNullOrEmpty(request.TaskName))
                query = query.Where(u => u.TaskName.Contains(request.TaskName));
            if (!string.IsNullOrEmpty(request.TaskLabel))
                query = query.Where(u => u.TaskLabel == request.TaskLabel);

            if (!string.IsNullOrEmpty(request.ManagerNames))
                query = query.Where(u => u.ManagerNames.Contains(request.ManagerNames));
            if (!string.IsNullOrEmpty(request.ProjectSubName))
                query = query.Where(u => u.ProjectInfo.Contains(request.ProjectSubName));
            if (!string.IsNullOrEmpty(request.ProjectNo))
                query = query.Where(u => u.ProjectInfo.Contains(request.ProjectNo));
            if (!string.IsNullOrEmpty(request.TypeDetail))
                query = query.Where(u => u.ProjectInfo.Contains(request.TypeDetail));
            if (!string.IsNullOrEmpty(request.TaskContent))
                query = query.Where(u => u.TaskContent.Contains(request.TaskContent));
            if (request.PlanStartTimeStart.HasValue)
                query = query.Where(u => u.PlanStartTime >= request.PlanStartTimeStart);
            if (request.PlanStartTimeEnd.HasValue)
                query = query.Where(u => u.PlanStartTime <= request.PlanStartTimeEnd);
            if (request.PlanEndTimeStart.HasValue)
                query = query.Where(u => u.PlanEndTime >= request.PlanEndTimeStart);
            if (request.PlanEndTimeEnd.HasValue)
                query = query.Where(u => u.PlanEndTime <= request.PlanEndTimeEnd);
            if (request.CreateTimeStart.HasValue)
                query = query.Where(u => u.CreateTime >= request.CreateTimeStart);
            if (request.CreateTimeEnd.HasValue)
                query = query.Where(u => u.CreateTime <= request.CreateTimeEnd);
            if (request.ProgressMin.HasValue)
                query = query.Where(u => u.Progress >= request.ProgressMin);
            if (request.ProgressMax.HasValue)
                query = query.Where(u => u.Progress <= request.ProgressMax);


            //if (!string.IsNullOrEmpty(request.Owner))
            query = query.Where(u => u.OwnerNames.Contains(cuNames));
            // 总数（不分页）
            var totalCount = await query.CountAsync();

            // 排序 + 分页
            var objs = await query
                .OrderByDescending(u => u.CreateTime)
                .Skip((request.page - 1) * request.limit)
                .Take(request.limit)
                .ToListAsync();


            var taskIds = objs.Select(e => e.Id).ToList();
            var teamResult = await _sugarClient.Queryable<TaskTeamRelation>()
                                .ToListAsync();

            // 计算时间进度
            var listNewReturn = new List<TopProjectResp>();
            var oa_user_DATA = await _sugarClient.AsTenant().QueryableWithAttr<User>()
                .Where(e => e.Status == 0)
                .Select(e => new User()
                {
                    Name = e.Name,
                    ParentId = e.ParentId,
                    JobNo = e.JobNo,
                    Id = e.Id,
                })
                .Mapper((item, cache) =>
                {
                    var pa_DATA = cache.Get(list =>
                    {
                        var ids_List = list.Select(e => e.ParentId).Distinct().ToList();
                        var ids = new List<string>();
                        foreach (var item in ids_List) // 因为parentId 字段时 A,B,C 这样存储的 、
                        {
                            if (!string.IsNullOrWhiteSpace(item))
                            {
                                var detailMany = item.Split(',');
                                foreach (var item_WLY in detailMany)
                                {
                                    if (!ids.Contains(item_WLY))
                                    {
                                        ids.Add(item_WLY);
                                    }

                                }
                            }

                        }
                        return _sugarClient.AsTenant().QueryableWithAttr<User>()
                          .Where(e => e.Status == 0 && ids.Contains(e.Id))
                                .Select(e => new User()
                                {
                                    Name = e.Name,
                                    Id = e.Id,
                                })
                            .ToList();
                    });


                    // 假定为直属上级名称
                    if (!string.IsNullOrWhiteSpace(item.ParentId))
                    {

                        var isManyParent = item.ParentId.Split(',');
                        foreach (var itemParent in isManyParent)//       continue; 好神奇 ，编译器自动把只能在循环中 写continue得逻辑 写死了【好严谨】
                        {

                            if (isManyParent.Length == 1)
                            {
                                item.JobNo = pa_DATA.FirstOrDefault(x => x.Id == item.ParentId)?.Name;
                            }
                            else
                            {
                                item.JobNo = string.Empty;
                                // 多个直属领导时逻辑有问题。  ly001,ly002
                                var detailMany = item.ParentId.Split(',');
                                foreach (var itemDM in detailMany)
                                {
                                    item.JobNo += pa_DATA.FirstOrDefault(x => x.Id == itemDM)?.Name + " ";
                                }

                            }

                        }
                    }

                })
                .ToListAsync();


            foreach (var obj in objs)
            {
                if (obj.PlanStartTime.HasValue && obj.PlanEndTime.HasValue)
                {
                    var totalDays = (obj.PlanEndTime.Value - obj.PlanStartTime.Value).TotalDays;
                    var elapsedDays = (DateTime.Now - obj.PlanStartTime.Value).TotalDays;
                    obj.TimeProgress = totalDays > 0
                        ? Math.Round((decimal)(elapsedDays / totalDays) * 100, 2)
                        : 0;
                }
                else
                {
                    obj.TimeProgress = 0;
                }

                obj.TeamIds = teamResult.Where(e => e.task_id == obj.Id).Select(e => e.team_id).Distinct().ToList();
                var addItemObj = obj.MapTo<TopProjectResp>();

                if (!string.IsNullOrWhiteSpace(obj.OwnerList))
                {
                    var ids = obj.OwnerList.Split(',');
                    foreach (var itemT in ids)
                    {
                        addItemObj.DirectSuperior = oa_user_DATA.FirstOrDefault(x => x.Id == itemT)?.JobNo;

                        #region 
                        obj.Bak3 = addItemObj.DirectSuperior;  //下周一把更新到这个字段上去，不要再从OA的用户表查了 ，不方便  


                        #endregion
                    }
                }



                listNewReturn.Add(addItemObj);
            }

            if (!string.IsNullOrWhiteSpace(request.DirectSuperior))
            {

                var updateResult = await _sugarClient.AsTenant().UpdateableWithAttr<TaskMain>(objs).ExecuteCommandAsync();
                // 增加直属上级搜索逻辑
                listNewReturn = listNewReturn.Where(e => !string.IsNullOrWhiteSpace(e.DirectSuperior) && e.DirectSuperior.Contains(request.DirectSuperior)).ToList();
            }

            return new TableData
            {
                data = listNewReturn,
                count = listNewReturn.Count
            };
        }

        /// <summary>
        ///    2026年2月12日15:29:17   工艺执行进度管理-项目管理
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public async Task<TableData> GetProcessProjectListAsync(QueryProjectListReq request)
        {
            var listLabel = new List<string>();
            listLabel.Add("工艺实验项目");
            listLabel.Add("工艺开发项目");
            var query = UnitWork.Find<TaskMain>(u => u.ParentId == "0" && listLabel.Contains(u.TaskLabel) && u.IsDelete == false);


            if (!string.IsNullOrEmpty(request.OrgId))
                query = query.Where(u => u.OrgId == request.OrgId);
            if (!string.IsNullOrEmpty(request.ProjectId))
                query = query.Where(u => u.ProjectId == request.ProjectId);
            if (!string.IsNullOrEmpty(request.ProjectName))
                query = query.Where(u => u.ProjectName.Contains(request.ProjectName));
            if (request.PlanStartTime.HasValue)
                query = query.Where(u => u.PlanStartTime >= request.PlanStartTime);
            if (request.PlanEndTime.HasValue)
                query = query.Where(u => u.PlanEndTime <= request.PlanEndTime);
            if (!string.IsNullOrEmpty(request.TaskStatus))
                query = query.Where(u => u.TaskStatus == request.TaskStatus);


            if (!string.IsNullOrEmpty(request.TaskName))
                query = query.Where(u => u.TaskName.Contains(request.TaskName));
            if (!string.IsNullOrEmpty(request.TaskLabel))
                query = query.Where(u => u.TaskLabel == request.TaskLabel);
            if (!string.IsNullOrEmpty(request.Owner))
                query = query.Where(u => u.OwnerNames.Contains(request.Owner));
            if (!string.IsNullOrEmpty(request.ManagerNames))//管理负责人  2025年9月29日18:28:11 
                query = query.Where(u => u.ManagerNames.Contains(request.ManagerNames));
            if (!string.IsNullOrEmpty(request.ProjectSubName))
                query = query.Where(u => u.ProjectInfo.Contains(request.ProjectSubName));
            if (!string.IsNullOrEmpty(request.ProjectNo))
                query = query.Where(u => u.ProjectInfo.Contains(request.ProjectNo));
            if (!string.IsNullOrEmpty(request.TypeDetail))
                query = query.Where(u => u.ProjectInfo.Contains(request.TypeDetail));
            if (!string.IsNullOrEmpty(request.TaskContent))
                query = query.Where(u => u.TaskContent.Contains(request.TaskContent));
            if (request.PlanStartTimeStart.HasValue)
                query = query.Where(u => u.PlanStartTime >= request.PlanStartTimeStart);
            if (request.PlanStartTimeEnd.HasValue)
                query = query.Where(u => u.PlanStartTime <= request.PlanStartTimeEnd);
            if (request.PlanEndTimeStart.HasValue)
                query = query.Where(u => u.PlanEndTime >= request.PlanEndTimeStart);
            if (request.PlanEndTimeEnd.HasValue)
                query = query.Where(u => u.PlanEndTime <= request.PlanEndTimeEnd);
            if (request.CreateTimeStart.HasValue)
                query = query.Where(u => u.CreateTime >= request.CreateTimeStart);
            if (request.CreateTimeEnd.HasValue)
                query = query.Where(u => u.CreateTime <= request.CreateTimeEnd);
            if (request.ProgressMin.HasValue)
                query = query.Where(u => u.Progress >= request.ProgressMin);
            if (request.ProgressMax.HasValue)
                query = query.Where(u => u.Progress <= request.ProgressMax);

            // 总数（不分页）
            var totalCount = await query.CountAsync();

            // 排序 + 分页
            var objs = await query
                .OrderByDescending(u => u.CreateTime)
                .Skip((request.page - 1) * request.limit)
                .Take(request.limit)
                .ToListAsync();


            var taskIds = objs.Select(e => e.Id).ToList();
            var teamResult = await _sugarClient.Queryable<TaskTeamRelation>()
                                //.Where(e => taskIds.Contains(e.task_id))
                                .Mapper((item, cache) =>
                                {

                                })
                                .ToListAsync();

            // 计算时间进度
            foreach (var obj in objs)
            {
                if (obj.PlanStartTime.HasValue && obj.PlanEndTime.HasValue)
                {
                    var totalDays = (obj.PlanEndTime.Value - obj.PlanStartTime.Value).TotalDays;
                    var elapsedDays = (DateTime.Now - obj.PlanStartTime.Value).TotalDays;
                    obj.TimeProgress = totalDays > 0
                        ? Math.Round((decimal)(elapsedDays / totalDays) * 100, 2)
                        : 0;
                }
                else
                {
                    obj.TimeProgress = 0;
                }

                if (obj.TaskStatus == "未开始")
                {
                    if (obj.Progress >0)
                    {
                        obj.TaskStatus = "进行中";
                        if (obj.Progress == 100)
                        {
                            obj.TaskStatus = "已完成";
                        }
                    }
                    else
                    {
                        var oCount =await _sugarClient.Queryable<TaskDetails>().Where(e => e.DataFrom == 0 && e.ProjectId == obj.Id).CountAsync();
                        if (oCount > 0)
                        {
                            obj.TaskStatus = "进行中";
                        }
                    }
                }

                obj.TeamIds = teamResult.Where(e => e.task_id == obj.Id).Select(e => e.team_id).Distinct().ToList();
            }

            return new TableData
            {
                data = objs,
                count = totalCount
            };
        }


        /// <summary>
        /// ERP历史项目
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public async Task<TableData> GetErpProjectListAsync(QueryProjectListReq request)
        {
            var query = UnitWork.Find<TaskMain>(u => u.ParentId == "0"  && u.OrgId == "ERP" && u.IsDelete == false);

            if (!string.IsNullOrEmpty(request.ProjectId))
                query = query.Where(u => u.ProjectId == request.ProjectId);
            if (!string.IsNullOrEmpty(request.ProjectName))
                query = query.Where(u => u.ProjectName.Contains(request.ProjectName));
            if (request.PlanStartTime.HasValue)
                query = query.Where(u => u.PlanStartTime >= request.PlanStartTime);
            if (request.PlanEndTime.HasValue)
                query = query.Where(u => u.PlanEndTime <= request.PlanEndTime);
            if (!string.IsNullOrEmpty(request.TaskStatus))
                query = query.Where(u => u.TaskStatus == request.TaskStatus);


            if (!string.IsNullOrEmpty(request.TaskName))
                query = query.Where(u => u.TaskName.Contains(request.TaskName));
            if (!string.IsNullOrEmpty(request.TaskLabel))
                query = query.Where(u => u.TaskLabel == request.TaskLabel);
            if (!string.IsNullOrEmpty(request.Owner))
                query = query.Where(u => u.OwnerNames.Contains(request.Owner));
            if (!string.IsNullOrEmpty(request.ManagerNames))
                query = query.Where(u => u.ManagerNames.Contains(request.ManagerNames));
            if (!string.IsNullOrEmpty(request.ProjectSubName))
                query = query.Where(u => u.ProjectInfo.Contains(request.ProjectSubName));
            if (!string.IsNullOrEmpty(request.ProjectNo))
                query = query.Where(u => u.ProjectInfo.Contains(request.ProjectNo));
            if (!string.IsNullOrEmpty(request.TypeDetail))
                query = query.Where(u => u.ProjectInfo.Contains(request.TypeDetail));
            if (!string.IsNullOrEmpty(request.TaskContent))
                query = query.Where(u => u.TaskContent.Contains(request.TaskContent));
            if (request.PlanStartTimeStart.HasValue)
                query = query.Where(u => u.PlanStartTime >= request.PlanStartTimeStart);
            if (request.PlanStartTimeEnd.HasValue)
                query = query.Where(u => u.PlanStartTime <= request.PlanStartTimeEnd);
            if (request.PlanEndTimeStart.HasValue)
                query = query.Where(u => u.PlanEndTime >= request.PlanEndTimeStart);
            if (request.PlanEndTimeEnd.HasValue)
                query = query.Where(u => u.PlanEndTime <= request.PlanEndTimeEnd);
            if (request.CreateTimeStart.HasValue)
                query = query.Where(u => u.CreateTime >= request.CreateTimeStart);
            if (request.CreateTimeEnd.HasValue)
                query = query.Where(u => u.CreateTime <= request.CreateTimeEnd);
            if (request.ProgressMin.HasValue)
                query = query.Where(u => u.Progress >= request.ProgressMin);
            if (request.ProgressMax.HasValue)
                query = query.Where(u => u.Progress <= request.ProgressMax);

            // 总数（不分页）
            var totalCount = await query.CountAsync();

            // 排序 + 分页
            var objs = await query
                .OrderByDescending(u => u.CreateTime)
                .Skip((request.page - 1) * request.limit)
                .Take(request.limit)
                .ToListAsync();


            var taskIds = objs.Select(e => e.Id).ToList();
            var listNewReturn = new List<TopProjectResp>();
            var oa_user_DATA = await _sugarClient.AsTenant().QueryableWithAttr<User>()
                .Where(e => e.Status == 0)
                .Select(e => new User()
                {
                    Name = e.Name,
                    ParentId = e.ParentId,
                    JobNo = e.JobNo,
                    Id = e.Id,
                })
                .Mapper((item, cache) =>
                {
                    var pa_DATA = cache.Get(list =>
                    {
                        var ids_List = list.Select(e => e.ParentId).Distinct().ToList();
                        var ids = new List<string>();
                        foreach (var item in ids_List) // 因为parentId 字段时 A,B,C 这样存储的 、
                        {
                            if (!string.IsNullOrWhiteSpace(item))
                            {
                                var detailMany = item.Split(',');
                                foreach (var item_WLY in detailMany)
                                {
                                    if (!ids.Contains(item_WLY))
                                    {
                                        ids.Add(item_WLY);
                                    }

                                }
                            }

                        }
                        return _sugarClient.AsTenant().QueryableWithAttr<User>()
                          .Where(e => e.Status == 0 && ids.Contains(e.Id))
                                .Select(e => new User()
                                {
                                    Name = e.Name,
                                    Id = e.Id,
                                })
                            .ToList();
                    });


                    // 假定为直属上级名称
                    if (!string.IsNullOrWhiteSpace(item.ParentId))
                    {

                        var isManyParent = item.ParentId.Split(',');
                        foreach (var itemParent in isManyParent)//       continue; 好神奇 ，编译器自动把只能在循环中 写continue得逻辑 写死了【好严谨】
                        {

                            if (isManyParent.Length == 1)
                            {
                                item.JobNo = pa_DATA.FirstOrDefault(x => x.Id == item.ParentId)?.Name;
                            }
                            else
                            {
                                item.JobNo = string.Empty;
                                // 多个直属领导时逻辑有问题。  ly001,ly002
                                var detailMany = item.ParentId.Split(',');
                                foreach (var itemDM in detailMany)
                                {
                                    item.JobNo += pa_DATA.FirstOrDefault(x => x.Id == itemDM)?.Name + " ";
                                }

                            }

                        }
                    }



                })
                .ToListAsync();

            // 计算时间进度
            foreach (var obj in objs)
            {
                if (obj.PlanStartTime.HasValue && obj.PlanEndTime.HasValue)
                {
                    var totalDays = (obj.PlanEndTime.Value - obj.PlanStartTime.Value).TotalDays;
                    var elapsedDays = (DateTime.Now - obj.PlanStartTime.Value).TotalDays;
                    obj.TimeProgress = totalDays > 0
                        ? Math.Round((decimal)(elapsedDays / totalDays) * 100, 2)
                        : 0;
                }
                else
                {
                    obj.TimeProgress = 0;
                }

                var addItemObj = obj.MapTo<TopProjectResp>();

                if (!string.IsNullOrWhiteSpace(obj.OwnerList))
                {
                    var ids = obj.OwnerList.Split(',');
                    foreach (var itemT in ids)
                    {
                        addItemObj.DirectSuperior = oa_user_DATA.FirstOrDefault(x => x.Id == itemT)?.JobNo; //"测试";//
                    }
                }


            
                listNewReturn.Add(addItemObj);
            }

            if (!string.IsNullOrWhiteSpace(request.DirectSuperior))
            {
                // 增加直属上级搜索逻辑
                listNewReturn = listNewReturn.Where(e => e.DirectSuperior.Contains(request.DirectSuperior)).ToList();
            }

            return new TableData
            {
                data = listNewReturn,
                count = listNewReturn.Count //totalCount
            };
        }

        /// <summary>
        /// /
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public async Task<TableData> GetProjectSatistics(QueryProjectListReq request)
        {
            var listLabel = new List<string>();


            if (request.AllDataFlag == "1")
            {
                listLabel.Add("工艺实验项目");
                listLabel.Add("工艺开发项目");
            }
            else if(request.AllDataFlag == "2") 
            {
                listLabel.Add("二极管研发项目");
                listLabel.Add("封装研发项目");
                listLabel.Add("MOS研发项目");
                listLabel.Add("芯片其他研发项目");
                listLabel.Add("设备导入项目");
                listLabel.Add("电源研发项目");
            }
            else if (request.AllDataFlag == "8")
            {
                listLabel.Add("工艺实验项目");
                listLabel.Add("工艺开发项目");
                listLabel.Add("二极管研发项目");
                listLabel.Add("封装研发项目");
                listLabel.Add("MOS研发项目");
                listLabel.Add("芯片其他研发项目");
                listLabel.Add("设备导入项目");
                listLabel.Add("电源研发项目");
            }
            var user = _auth.GetCurrentUser().User;

            var list_enter_role = new List<string>();
            list_enter_role.Add("09ee2ffa-7463-4938-ae0b-1cb4e80c7c13");
            list_enter_role.Add("1b730da6-3bb9-4f78-9a46-941a3dbd7afb");
            var isEnterUser = await _sugarClient.AsTenant().QueryableWithAttr<OARelevance>()
           .Where(e => e.FirstId == user.Account && e.Key == "UserRole" && list_enter_role.Contains(e.SecondId))
          // PLM中可以查看研发的所有项目，其他人只能查看自己的
          //.WhereIF(string.IsNullOrWhiteSpace(request.OrgId), e => e.Key == "UserRole" && e.SecondId == "1b730da6-3bb9-4f78-9a46-941a3dbd7afb")
          .CountAsync();





            var allData = await _sugarClient.AsTenant().QueryableWithAttr<TaskMain>()
                                    .Where(e => e.ParentId == "0" && e.IsDelete == false)
                                    .WhereIF(!string.IsNullOrWhiteSpace(request.OrgId), e => e.OrgId == request.OrgId)
                                    .WhereIF(!string.IsNullOrWhiteSpace(request.AllDataFlag) && request.AllDataFlag != "3", e => listLabel.Contains(e.TaskLabel))
                                    .WhereIF(!string.IsNullOrWhiteSpace(request.Owner), e => e.OwnerList.Contains(request.Owner))
                                    .WhereIF(isEnterUser == 0 , e => e.OwnerList.Contains(user.Account))
                                    .WhereIF(request.AllDataFlag == "8", e => e.OwnerList.Contains(user.Id)) //2026年7月27日17:23:22 
                                     .Select(e => new GetTaskEditorListResp()
                                     {
                                         Id = e.Id,
                                         ProjectId = e.ProjectId,
                                         TaskName = e.TaskName,
                                         Progress = e.Progress,
                                         PlanEndTime = e.PlanEndTime,
                                         OwnerNames = e.OwnerNames,
                                         EndTime = e.EndTime ,// 实际完成时间 2026年7月29日14:04:38
                                         TaskStatus = e.TaskStatus
                                     })
                                     .OrderByDescending(e => e.PlanEndTime)
                                     .Mapper((item, cache) =>
                                     {
                                         var childData = cache.Get(list =>
                                         {
                                             var ids = list.Select(x => x.Id).ToList();

                                             return _sugarClient.AsTenant().QueryableWithAttr<TaskMain>()
                                                .Where(x => ids.Contains(x.ProjectId))  // x.ParentId != "0"
                                                .Select(x => new TaskMain()
                                                {
                                                    Id = x.Id,
                                                    Progress = x.Progress,
                                                    TaskStatus = x.TaskStatus,
                                                    TaskName = x.TaskName,
                                                    PlanEndTime = x.PlanEndTime,
                                                    EndTime = x.EndTime,
                                                    ProjectId = x.ProjectId,
                                                    ParentId = x.ParentId,
                                                })
                                                .Mapper((itemX, cacheX) =>
                                                {
                                                    //if (itemX.ProjectId == "a1469ec5-8cc9-4167-8736-3f8469b511b7")   COG湿法腐蚀试验
                                                    //{
                                                    if (itemX.PlanEndTime.HasValue)
                                                    {
                                                        var toNow = DateTime.Now.ToString("yyyy-MM-dd");
                                                        var thisItemX = itemX.PlanEndTime.Value.ToString("yyyy-MM-dd");
                                                        if (toNow == thisItemX)
                                                        {
                                                            var hoursMinus = 23 - DateTime.Now.Hour; //为了解决 当天时间 不超期的问题 
                                                            itemX.PlanEndTime = DateTime.Now.AddHours(hoursMinus);
                                                        }

                                                    }
                                                    //}

                                                })
                                                .ToList();
                                         });


                                         //if (item.Id == "4ed351b6-e4e6-410f-ad30-18bd0aed3f4f") //  
                                         //{

                                         //}
                                         // 

                                         var cuDate = item.PlanEndTime.ToString("yyyy-MM-dd");
                                         if (item.PlanEndTime > DateTime.Now) //当前项目的时间大于当前时间
                                         {
                                             var fiChildData = childData.Where(x => x.ProjectId == item.Id).ToList();
                                             if (item.Progress < 100) // 这只是顶级项目的任务进度为0，
                                             {

                                                 //看所有子任务  2026-0414 的  刚好今天变为超期了  ，但是实际上14号当天还没过完
                                                 var lessDateTime = fiChildData.Where(e => e.PlanEndTime < DateTime.Now && e.Progress < 100).ToList();

                                                 //var firstTaskEnd = lessDateTime.Where(e => e.TaskStatus == "未开始" || e.TaskStatus == "进行中").ToList();

                                                 // 2026年7月15日11:21:30 
                                                 var firstTaskEnd = lessDateTime.Where(e => e.TaskStatus == "未开始"
                                                 || e.TaskStatus == "进行中" || e.TaskStatus == "已完成(待部门领导审核)"
                                                 || e.TaskStatus == "已完成").ToList();
                                                 //
                                                 //var firstTaskEnd = lessDateTime.Where(e => (e.TaskStatus == "未开始" || e.TaskStatus == "进行中") && e.Progress < 100).ToList();
                                                 if (firstTaskEnd.Count > 0)
                                                 {
                                                     item.TaskStatus = "超期项目"; // 
                                                 }
                                                 else
                                                 {
                                                     item.TaskStatus = "进行中"; // 
                                                 }

                                             }
                                             else   // if(item.Progress >= 100)
                                             {
                                                 if (item.TaskStatus != "已完成")
                                                 {
                                                     //var overDueData = childData.Where(x => x.ProjectId == item.Id && x.PlanEndTime <= DateTime.Now).ToList(); 
                                                     //处理 易可 TAL01项目 已完成问题
                                                     var overDueData = childData.Where(x => item.TaskStatus != "已完成" && x.ProjectId == item.Id && x.PlanEndTime <= DateTime.Now).ToList();

                                                     if (overDueData.Count > 0)
                                                     {
                                                         item.TaskStatus = "超期项目"; // 
                                                     }
                                                     else
                                                     {
                                                         // see  details 
                                                         var itemChildData = childData.Where(x => x.ProjectId == item.Id && x.Progress < 100).ToList();
                                                         if (itemChildData.Count > 0) item.TaskStatus = "进行中"; // 
                                                         else item.TaskStatus = "已完成"; //
                                                     }
                                                 }

                                             }

                                         }
                                         else  // 2026-03-29  < 2026-04-14
                                         {
                                             if (item.Progress < 100)
                                             {
                                                 item.TaskStatus = "超期项目"; //罗： 2026年4月13日15:56:25  这个改成里面只算超期未完成的
                                             }
                                             //else //默认是已完成
                                             //{
                                             //    item.TaskStatus = "unknown";
                                             //}
                                         }



                                         #region 树形逻辑
                                         if (string.IsNullOrWhiteSpace(request.ParentId))
                                         {
                                             item.TaskLevel = 1;
                                             var fiObj = childData.Where(e => e.ProjectId == item.ProjectId).FirstOrDefault();
                                             //var fiObj = nextAllData.Where(e => e.ProjectId == item.Id).FirstOrDefault();
                                             if (fiObj != null)
                                             {
                                                 item.HasChild = true;
                                                 item.HasChildren = true;
                                             }
                                             else
                                             {
                                                 item.HasChild = false;
                                                 item.HasChildren = false;
                                             }
                                         }
                                         else
                                         {
                                             var secObj = childData.Where(e => e.ParentId == item.Id).FirstOrDefault();

                                             if (secObj != null)
                                             {
                                                 item.HasChild = true;
                                                 item.HasChildren = true;
                                             }
                                             else
                                             {
                                                 item.HasChild = false;
                                                 item.HasChildren = false;
                                             }
                                             if (request.TaskLevel >= 2)
                                             {
                                                 item.TaskLevel = request.TaskLevel + 1;
                                             }
                                             else
                                             {
                                                 item.TaskLevel = 2;
                                             }
                                         }
                                         #endregion

                                     })
                                     .ToListAsync();
            // 进行中
            var returnObj = new ProjectSatisticsResp();


            returnObj.InProgress = allData.Where(e => e.TaskStatus == "进行中").Count();
            returnObj.InProgressList = allData.Where(e => e.TaskStatus == "进行中").ToList();//.OrderBy(e=>e.OwnerNames)
            // 已完成
            returnObj.Completed = allData.Where(e => e.TaskStatus == "已完成").Count();
            returnObj.CompletedList = allData.Where(e => e.TaskStatus == "已完成").ToList();

            // 超期项目
            returnObj.OverDue = allData.Where(e => e.TaskStatus == "超期项目").Count();

            returnObj.OverDueList =  allData.Where(e => e.TaskStatus == "超期项目").ToList();

            returnObj.DeletedList = await _sugarClient.AsTenant().QueryableWithAttr<TaskMain>()
                                .Where(e => e.ParentId == "0" && e.IsDelete == true)
                                .WhereIF(!string.IsNullOrWhiteSpace(request.OrgId), e => e.OrgId == request.OrgId)
                                .WhereIF(!string.IsNullOrWhiteSpace(request.AllDataFlag), e => listLabel.Contains(e.TaskLabel))
                                .WhereIF(!string.IsNullOrWhiteSpace(request.Owner), e => e.OwnerList.Contains(request.Owner))
                                 .Select(e => new GetTaskEditorListResp()
                                 {
                                     Id = e.Id,
                                     ProjectId = e.ProjectId,
                                     TaskName = e.TaskName,
                                     Progress = e.Progress,
                                     PlanEndTime = e.PlanEndTime,
                                     OwnerNames = e.OwnerNames,
                                     IsDelete =e.IsDelete,
                                     TaskStatus = e.TaskStatus
                                 }).ToListAsync();

            // 构建返回结果
            var result = new TableData
            {
                data = returnObj,
                count = allData.Count
            };

            return result;
        }



        public async Task<TableData> GetProcessProjectSatistics(QueryProjectListReq request)
        {
            var listLabel = new List<string>();


            if (request.AllDataFlag == "1")
            {
                listLabel.Add("工艺实验项目");
                listLabel.Add("工艺开发项目");
            }
            else if (request.AllDataFlag == "2")
            {
                listLabel.Add("二极管研发项目");
                listLabel.Add("封装研发项目");
                listLabel.Add("MOS研发项目");
                listLabel.Add("芯片其他研发项目");
                listLabel.Add("设备导入项目");
                listLabel.Add("电源研发项目");
            }
            else if (request.AllDataFlag == "8")
            {
                listLabel.Add("工艺实验项目");
                listLabel.Add("工艺开发项目");
                listLabel.Add("二极管研发项目");
                listLabel.Add("封装研发项目");
                listLabel.Add("MOS研发项目");
                listLabel.Add("芯片其他研发项目");
                listLabel.Add("设备导入项目");
                listLabel.Add("电源研发项目");
            }
            var user = _auth.GetCurrentUser().User;

            var allData = await _sugarClient.AsTenant().QueryableWithAttr<TaskMain>()
                                    .Where(e => e.ParentId == "0" && e.IsDelete == false)
                                    .WhereIF(!string.IsNullOrWhiteSpace(request.OrgId), e => e.OrgId == request.OrgId)
                                    .WhereIF(!string.IsNullOrWhiteSpace(request.AllDataFlag) && request.AllDataFlag != "3", e => listLabel.Contains(e.TaskLabel))
                                    .WhereIF(!string.IsNullOrWhiteSpace(request.Owner), e => e.OwnerList.Contains(request.Owner))
                                    .WhereIF(request.AllDataFlag == "8", e => e.OwnerList.Contains(user.Id)) //2026年7月27日17:23:22 
                                     .Select(e => new GetTaskEditorListResp()
                                     {
                                         Id = e.Id,
                                         ProjectId = e.ProjectId,
                                         TaskName = e.TaskName,
                                         Progress = e.Progress,
                                         PlanEndTime = e.PlanEndTime,
                                         OwnerNames = e.OwnerNames,
                                         EndTime = e.EndTime,// 实际完成时间 2026年7月29日14:04:38
                                         TaskStatus = e.TaskStatus
                                     })
                                     .OrderByDescending(e => e.PlanEndTime)
                                     .Mapper((item, cache) =>
                                     {
                                         var childData = cache.Get(list =>
                                         {
                                             var ids = list.Select(x => x.Id).ToList();

                                             return _sugarClient.AsTenant().QueryableWithAttr<TaskMain>()
                                                .Where(x => ids.Contains(x.ProjectId) && x.IsDelete == false)  // x.ParentId != "0"
                                                .Select(x => new TaskMain()
                                                {
                                                    Id = x.Id,
                                                    Progress = x.Progress,
                                                    TaskStatus = x.TaskStatus,
                                                    TaskName = x.TaskName,
                                                    PlanEndTime = x.PlanEndTime,
                                                    EndTime = x.EndTime,
                                                    ProjectId = x.ProjectId,
                                                    ParentId = x.ParentId,
                                                })
                                                .Mapper((itemX, cacheX) =>
                                                {
                                                    //if (itemX.ProjectId == "a1469ec5-8cc9-4167-8736-3f8469b511b7")   COG湿法腐蚀试验
                                                    //{
                                                    if (itemX.PlanEndTime.HasValue)
                                                    {
                                                        var toNow = DateTime.Now.ToString("yyyy-MM-dd");
                                                        var thisItemX = itemX.PlanEndTime.Value.ToString("yyyy-MM-dd");
                                                        if (toNow == thisItemX)
                                                        {
                                                            var hoursMinus = 23 - DateTime.Now.Hour; //为了解决 当天时间 不超期的问题 
                                                            itemX.PlanEndTime = DateTime.Now.AddHours(hoursMinus);
                                                        }

                                                    }
                                                    //}

                                                })
                                                .ToList();
                                         });


                                         //if (item.Id == "4ed351b6-e4e6-410f-ad30-18bd0aed3f4f") //  
                                         //{

                                         //}
                                         // 

                                         var cuDate = item.PlanEndTime.ToString("yyyy-MM-dd");
                                         if (item.PlanEndTime > DateTime.Now) //当前项目的时间大于当前时间
                                         {
                                             var fiChildData = childData.Where(x => x.ProjectId == item.Id).ToList();
                                             if (item.Progress < 100) // 这只是顶级项目的任务进度为0，
                                             {

                                                 //看所有子任务  2026-0414 的  刚好今天变为超期了  ，但是实际上14号当天还没过完
                                                 var lessDateTime = fiChildData.Where(e => e.PlanEndTime < DateTime.Now && e.Progress < 100).ToList();

                                                 //var firstTaskEnd = lessDateTime.Where(e => e.TaskStatus == "未开始" || e.TaskStatus == "进行中").ToList();

                                                 // 2026年7月15日11:21:30 
                                                 var firstTaskEnd = lessDateTime.Where(e => e.TaskStatus == "未开始"
                                                 || e.TaskStatus == "进行中" || e.TaskStatus == "已完成(待部门领导审核)"
                                                 || e.TaskStatus == "已完成").ToList();
                                                 //
                                                 //var firstTaskEnd = lessDateTime.Where(e => (e.TaskStatus == "未开始" || e.TaskStatus == "进行中") && e.Progress < 100).ToList();
                                                 if (firstTaskEnd.Count > 0)
                                                 {
                                                     item.TaskStatus = "超期项目"; // 
                                                 }
                                                 else
                                                 {
                                                     item.TaskStatus = "进行中"; // 
                                                 }

                                             }
                                             else   // if(item.Progress >= 100)
                                             {
                                                 if (item.TaskStatus != "已完成")
                                                 {
                                                     //var overDueData = childData.Where(x => x.ProjectId == item.Id && x.PlanEndTime <= DateTime.Now).ToList(); 
                                                     //处理 易可 TAL01项目 已完成问题
                                                     var overDueData = childData.Where(x => item.TaskStatus != "已完成" && x.ProjectId == item.Id && x.PlanEndTime <= DateTime.Now).ToList();

                                                     if (overDueData.Count > 0)
                                                     {
                                                         item.TaskStatus = "超期项目"; // 
                                                     }
                                                     else
                                                     {
                                                         // see  details 
                                                         var itemChildData = childData.Where(x => x.ProjectId == item.Id && x.Progress < 100).ToList();
                                                         if (itemChildData.Count > 0) item.TaskStatus = "进行中"; // 
                                                         else item.TaskStatus = "已完成"; //
                                                     }
                                                 }

                                             }

                                         }
                                         else  // 2026-03-29  < 2026-04-14
                                         {
                                             if (item.Progress < 100)
                                             {
                                                 item.TaskStatus = "超期项目"; //罗： 2026年4月13日15:56:25  这个改成里面只算超期未完成的
                                             }
                                             //else //默认是已完成
                                             //{
                                             //    item.TaskStatus = "unknown";
                                             //}
                                         }



                                         #region 树形逻辑
                                         if (string.IsNullOrWhiteSpace(request.ParentId))
                                         {
                                             item.TaskLevel = 1;
                                             var fiObj = childData.Where(e => e.ProjectId == item.ProjectId).FirstOrDefault();
                                             //var fiObj = nextAllData.Where(e => e.ProjectId == item.Id).FirstOrDefault();
                                             if (fiObj != null)
                                             {
                                                 item.HasChild = true;
                                                 item.HasChildren = true;
                                             }
                                             else
                                             {
                                                 item.HasChild = false;
                                                 item.HasChildren = false;
                                             }
                                         }
                                         else
                                         {
                                             var secObj = childData.Where(e => e.ParentId == item.Id).FirstOrDefault();

                                             if (secObj != null)
                                             {
                                                 item.HasChild = true;
                                                 item.HasChildren = true;
                                             }
                                             else
                                             {
                                                 item.HasChild = false;
                                                 item.HasChildren = false;
                                             }
                                             if (request.TaskLevel >= 2)
                                             {
                                                 item.TaskLevel = request.TaskLevel + 1;
                                             }
                                             else
                                             {
                                                 item.TaskLevel = 2;
                                             }
                                         }
                                         #endregion

                                     })
                                     .ToListAsync();
            // 进行中
            var returnObj = new ProjectSatisticsResp();


            returnObj.InProgress = allData.Where(e => e.TaskStatus == "进行中").Count();
            returnObj.InProgressList = allData.Where(e => e.TaskStatus == "进行中").ToList();//.OrderBy(e=>e.OwnerNames)
            // 已完成
            returnObj.Completed = allData.Where(e => e.TaskStatus == "已完成").Count();
            returnObj.CompletedList = allData.Where(e => e.TaskStatus == "已完成").ToList();

            // 超期项目
            returnObj.OverDue = allData.Where(e => e.TaskStatus == "超期项目").Count();

            returnObj.OverDueList = allData.Where(e => e.TaskStatus == "超期项目").ToList();

            returnObj.DeletedList = await _sugarClient.AsTenant().QueryableWithAttr<TaskMain>()
                                .Where(e => e.ParentId == "0" && e.IsDelete == true)
                                .WhereIF(!string.IsNullOrWhiteSpace(request.OrgId), e => e.OrgId == request.OrgId)
                                .WhereIF(!string.IsNullOrWhiteSpace(request.AllDataFlag), e => listLabel.Contains(e.TaskLabel))
                                .WhereIF(!string.IsNullOrWhiteSpace(request.Owner), e => e.OwnerList.Contains(request.Owner))
                                 .Select(e => new GetTaskEditorListResp()
                                 {
                                     Id = e.Id,
                                     ProjectId = e.ProjectId,
                                     TaskName = e.TaskName,
                                     Progress = e.Progress,
                                     PlanEndTime = e.PlanEndTime,
                                     OwnerNames = e.OwnerNames,
                                     IsDelete = e.IsDelete,
                                     TaskStatus = e.TaskStatus
                                 }).ToListAsync();

            // 构建返回结果
            var result = new TableData
            {
                data = returnObj,
                count = allData.Count
            };

            return result;
        }

        /// <summary>
        /// 获取所有项目及其子任务
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public async Task<TableData> GetAllProjectTasks(QueryProjectListReq request)
        {
            var query = UnitWork.Find<TaskMain>(1, int.MaxValue, string.Empty);

            if (!string.IsNullOrEmpty(request.OrgId))
            {
                query = query.Where(u => u.OrgId == request.OrgId);
            }
            if (!string.IsNullOrEmpty(request.ProjectId))
            {
                query = query.Where(u => u.ProjectId == request.ProjectId);
            }
            if (!string.IsNullOrEmpty(request.ProjectName))
            {
                query = query.Where(u => u.ProjectName.Contains(request.ProjectName));
            }
            if (!string.IsNullOrEmpty(request.TaskStatus))
            {
                query = query.Where(u => u.TaskStatus == request.TaskStatus);
            }
            
            if (!string.IsNullOrEmpty(request.TaskLabel))
            {
                if (request.TaskLabel == "工艺开发项目")
                {
                    var listProject = new List<string>();
                    listProject.Add("工艺实验项目");
                    listProject.Add("工艺开发项目");
                    query = query.Where(u => listProject.Contains(u.TaskLabel));
                }
                else
                {
                    query = query.Where(u => u.TaskLabel == request.TaskLabel);
                }


            }
            else
            {
                var listProject = new List<string>();
                listProject.Add("工艺实验项目");
                listProject.Add("工艺开发项目");
                query = query.Where(u => !listProject.Contains(u.TaskLabel));
            }
            //if (!string.IsNullOrEmpty(request.Owner))
            //{
            //    query = query.Where(u => u.OwnerList.Contains(request.Owner));
            //}
            if (!string.IsNullOrEmpty(request.Owner))  // 负责人
            {
                query = query.Where(u => u.OwnerNames.Contains(request.Owner));
            }
            if (!string.IsNullOrEmpty(request.ManagerNames)) // 管理负责人
            {
                query = query.Where(u => u.ManagerNames.Contains(request.ManagerNames));
            }
            if (request.PlanStartTime.HasValue)
            {
                query = query.Where(u => u.PlanStartTime >= request.PlanStartTime);
            }
            if (request.PlanEndTime.HasValue)
            {
                query = query.Where(u => u.PlanEndTime <= request.PlanEndTime);
            }
            var objs = await query.Where(u=>u.IsDelete == false).OrderBy(u => u.CreateTime).ToListAsync();
            var result = new TableData
            {
                data = objs,
                count = objs.Count
            };
            return result;
        }

        /// <summary>
        /// 获取指定项目的所有任务
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public async Task<TableData> GetProjectTasksAsync(QueryTaskMainListReq request)
        {
            // 获取项目及其所有子任务
            var allTasks = await GetAllTasksByParentIds(new List<string> { request.Id } ,request.OrgId);

            //将父任务添加到列表中
            //  && u.OrgId == request.OrgId
            var parentTask = await UnitWork.FirstOrDefaultAsync<TaskMain>(u => u.Id == request.Id  && u.IsDelete == false);
            if (parentTask != null)
            {
                allTasks.Add(parentTask);
            }

            // 按创建时间降序和排序字段升序排列
            var orderedTasks = allTasks.OrderBy(u => u.CreateTime).ThenBy(u => u.Sort).ToList();


            var listAssist = allTasks.Select(e => e.AssistantNames).Distinct().ToList(); //当前项目下的所有协助人员

            var orgData = await _sugarClient.AsTenant().QueryableWithAttr<SysOrg>()
                    .Select(e => new OrgView()
                    {
                        Name = e.Name,
                        ChairmanId = e.ChairmanId
                    }).ToListAsync();



            #region 取审核人
            var resultApproval = _sugarClient.AsTenant().QueryableWithAttr<User>() // User 放在第一个 才能查OA的库 ，放在后面 会查不到  Relevance

               .Where(t1 => t1.Id != null)
               .InnerJoin<Relevance>((t1, t2)  => t2.FirstId == t1.Id  && t2.Key == Define.USERROLE) 
               .WhereIF(request.OrgId == "LYTK",(t1,t2) => t2.SecondId == "ed054d95-f666-47a8-9460-9b4a8da8dfb0")
               .WhereIF(request.OrgId == "XRX", (t1, t2) => t2.SecondId == "70cd4c73-3042-4038-a959-f41fff1a499f")
               //.InnerJoinIF<Relevance>(request.OrgId == "LYTK", (t1, t2, Relevance) ==> t2.FirstId == t1.Id && t2.SecondId == "ed054d95-f666-47a8-9460-9b4a8da8dfb0" && t2.Key == Define.USERROLE)
               .Select((t1, t2) =>t1.Name).ToList();


            #endregion
            var allApName = string.Join(",", resultApproval);
            //select count(*)  from tasklog   --14695

            //var list_taskLog = _sugarClient.AsTenant().QueryableWithAttr<TaskLog>()
            //    .Where(e=>e.ProjectId == request.Id)
            //    .Where(e => e.LogType == "审批" &&e.LogContent.Contains("结果为通过"))
            //    .ToList();
            // 
            var taskApprovalTask = await _sugarClient.AsTenant()
                .QueryableWithAttr<TaskLog>().Where(e => e.LogType == "审批")
                .Where(e=> e.LogContent.Contains("结果为通过"))
                 .Where(e => e.ProjectId == request.Id)
                .WhereIF(false, e => e.Id =="1")

                .OrderByDescending(e=>e.CreateTime)
                .ToListAsync();

            var taskCount = orderedTasks.Count - 1;
            var isOneHundredCount = 0;

            var insertTopObj = new TaskMain();
            foreach (var item in orderedTasks)
            {
                //item.Bak1 = allApName; //   备份字段1 ：审核人
                // 当项目在LYTK且项目类型是这两个的时候，审批人为管理负责人

                //if (item.Id == "fe8af209-e778-4399-82f3-3d7c2dd46299")
                //{

                //}
                var itemLog = taskApprovalTask.FirstOrDefault(e => e.TaskId == item.Id);
                if (itemLog != null)
                {
                    int startIndex = itemLog.LogContent.IndexOf("】") + 1;
                    item.Bak1 = itemLog.LogContent.Substring(startIndex ,3).Replace("审","");
                    //item.Bak1 = itemLog.LogContent.Replace("【审批】", "").Replace("");
                }
                // 而且一次审批直接变完成
                if (parentTask.TaskLabel == "工艺实验项目" || parentTask.TaskLabel == "工艺开发项目")
                {
                    //item.Bak1 = parentTask.ManagerNames; //这里换成实际的审核人
                    if (item.Progress >= 99 && item.TaskStatus != "已审核")
                    {
                        item.Bak4 = parentTask.ManagerNames;
                    }
                    else
                    {
                        item.Bak4 = string.Empty; //
                    }
                       

                }
                else if (parentTask.TaskLabel == "二极管研发项目" || parentTask.TaskLabel == "封装研发项目"
                    || parentTask.TaskLabel == "MOS研发项目" || parentTask.TaskLabel == "芯片其他研发项目" || parentTask.TaskLabel == "设备导入项目")
                {
                    item.Bak1 = parentTask.Bak3;



                    if (item.TaskStatus.Contains("部门领导"))
                    {
                        item.Bak1 = parentTask.Bak3;  // 直属上级
                    }

                    if (item.Progress >= 99  && item.TaskStatus !="已审核")
                    {
                        item.Bak4 = parentTask.ManagerNames; //parentTask.Bak3;// 管理负责人

                        if (item.TaskStatus.Contains("部门领导"))
                        {
                            item.Bak4 = parentTask.Bak3; //直属上级
                        }
                    }

                }
                else
                {
                    if (item.Progress >= 99 && item.TaskStatus != "已审核")
                    {
                        item.Bak4 = parentTask.OwnerNames;//当前审核人

                        if (item.TaskStatus.Contains("部门领导"))
                        {
                            item.Bak4 = allApName; //parentTask.ManagerNames;
                        }
                    }
                }

                if (item.TaskStatus == "已审核")
                {
                    if (item.Progress == 100)
                    {
                        isOneHundredCount++;
                    }
                    var itemApprovalDATA = taskApprovalTask.FirstOrDefault(e => e.TaskId == item.Id);

                    if (itemApprovalDATA != null)
                    {
                        item.Bak2 = itemApprovalDATA.CreateTime.ToString("yyyy-MM-dd"); // DateTime.Now.ToString("yyyy-MM-dd"); //
                    }

                }
                

                if (item.ParentId == "0")
                {
                    insertTopObj = item;
                }



                if (string.IsNullOrWhiteSpace(item.AssistantNames)) continue;

            }

            if (orderedTasks.Count > 1)
            {
                insertTopObj.Progress = ((decimal)isOneHundredCount / taskCount) * 100;
                insertTopObj.TaskLevel = 1;//顶级项目默认为1
                if (insertTopObj.Progress >= 100) // 顶级项目下的所有子任务进度 均为100时 ，更新处理顶级项目的状态
                {
                    if (insertTopObj.TaskStatus == "未开始" || insertTopObj.TaskStatus == "进行中")
                    {
                        insertTopObj.TaskStatus = "已完成";
                    }
                }



                
                var returnData = orderedTasks.Where(e => e.ParentId != "0").ToList();


                var ok_Result = orderedTasks.Where(e => e.TaskStatus == "已审核"  && e.Progress == 100).ToList();
                if (ok_Result.Count == returnData.Count )
                {

                    var last_approval_data = taskApprovalTask.OrderByDescending(e => e.CreateTime).FirstOrDefault();
                    if (last_approval_data !=null)
                    {
                        insertTopObj.EndTime = last_approval_data.CreateTime; //去最后一个子任务的审批通过时间
                    }
                    
                }

                var updateResult = await _sugarClient.AsTenant().UpdateableWithAttr<TaskMain>(insertTopObj).ExecuteCommandAsync();

                //orderedTasks.Remove();
                returnData.Add(insertTopObj);

                // 构建返回结果
                var result = new TableData
                {
                    data = returnData,
                    count = orderedTasks.Count
                };

                return result;
            }
            else
            {
                // 构建返回结果
                var result = new TableData
                {
                    data = orderedTasks,
                    count = orderedTasks.Count
                };

                return result;
            }
           

    
        }


        /// <summary>
        /// 获取责任人为当前用户的项目列表及子任务
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public async Task<TableData> GetProjectListByUserAsync(QueryProjectListReq request)
        {
            var user = _auth.GetCurrentUser().User;
            //获取责任人为当前用户的项目列表
            var projects = await UnitWork.Find<TaskMain>(u => u.OwnerList.Contains(user.Id)).ToListAsync();

            //获取所有父节点在projectIds内的数据及其子数据
            var projectIds = projects.Select(p => p.Id).ToList();
            var allTasks = await GetAllTasksByParentIds(projectIds , request.OrgId);

            //将项目和子任务组合在一个列表中
            var result = new List<TaskMain>();
            result.AddRange(projects);
            result.AddRange(allTasks);
            //根据id去重
            result = result.GroupBy(p => p.Id).Select(p => p.First()).ToList();
            // 升序排序（按CreateTime升序，如需其他字段可调整）
            var orderedResult = result.OrderBy(p => p.PlanStartTime).ToList();
            //分页
            var pagedResult = orderedResult.Skip((request.page - 1) * request.limit).Take(request.limit).ToList();

            return new TableData
            {
                data = pagedResult,
                count = result.Count
            };
        }


        #region 1030下午 
        public async Task<TableData> NewAssignTaskList(QueryProjectListReq request)
        {
            var user = _auth.GetCurrentUser().User;            //var testUserId = "LY001012"; //郝天奇

            var projects = new List<TaskMain>();


            if (Define.SYSTEM_USERNAME != user.Account) //System 可查所有数据
            {

                return new TableData
                {
                    data = await GetNew1030(user.Id, request),  //第1版、
                                                                //data = await GetNewUserTreeList(user.Id, request),  //第1版、
                                                                //data = await GetNewUserList(user.Id),  //第2版，不行


                    count = request.TotalCount
                };

            }
            else
            {
                return await GetProjectListByUserToTree(request);
            }


        }

        /// <summary>
        /// 管理负责人和项目负责人显示项目下全部任务
        /// </summary>
        /// <param name="userId"></param>
        /// <param name="request"></param>
        /// <returns></returns>
        public async Task<List<TaskMainEntity>> GetNew1030(string userId, QueryProjectListReq request)
        {
            #region 当前用户是否是 管理负责人和 项目负责人 其中之一
            var listUser1030Task = new List<string>();
            var roots = await _sugarClient.AsTenant().QueryableWithAttr<TaskMainEntity>()
                        .Where(e => e.ParentId == "0" && e.IsDelete == false)
                        .Where(e => e.OwnerList.Contains(userId) || e.ManagerList.Contains(userId))
                        //.Select(e => new TaskMainEntity()
                        //{
                        //    Id = e.Id,
                        //    TaskName = e.TaskName
                        //})
                        .Mapper((item, cache) =>
                        {
                            listUser1030Task.Add(item.Id);

                        })
                        .GroupBy(e => e.Id)

                        .ToListAsync();

            var allIds = roots.Select(e => e.Id).ToList();

            var data = new List<TaskMainEntity>();
            foreach (var item in allIds)
            {
                var subNodes = _sugarClient.Queryable<TaskMainEntity>().ToChildList(e => e.ParentId, item); // 你可以循环拿
                data.AddRange(subNodes);
            }

    

            var tree = TestBuildTree1030(data); //子节点有产品编号

            #region 天奇的数据 ，查出来不对 他没有根节点的负责人数据，只有子节点的

            #endregion
            return tree;
            //}

            

            #endregion
        

        }

        private List<TaskMainEntity> TestBuildTree1030(List<TaskMainEntity> all, string parentId = "0", int level = 1, string rootProductNos = null)
        {
            var list = new List<TaskMainEntity>(); // 这里多了很多 多余的字段 不知道是干嘛的，比如 bak1 - bak 5 

            var currentLevelTasks = all.Where(t => t.ParentId == parentId).ToList();

            foreach (var task in currentLevelTasks)
            {
                var currentRootProductNos = parentId == "0" ? task.ProductNos : (rootProductNos ?? string.Empty);

                //
                var node = new TaskMainEntity()
                {
                    Id = task.Id,
                    TaskLevel = level,
                    ProjectId = task.ProjectId,
                    ParentId = task.ParentId,
                    TaskLabel = task.TaskLabel,
                    StartTime = task.StartTime,
                    EndTime = task.EndTime,
                    PlanEndTime = task.PlanEndTime,
                    PlanStartTime = task.PlanStartTime,
                    Sort = task.Sort,
                    Progress = task.Progress,
                    TaskContent = task.TaskContent,
                    CreateUser = task.CreateUser,
                    TaskStatus = task.TaskStatus,
                    ProductNames = task.ProductNames,
                    ProductNos = parentId == "0" ? task.ProductNos : currentRootProductNos,// 继承根节点编号
                    TaskName = task.TaskName,
                    OwnerNames = task.OwnerNames,
                    OwnerList = task.OwnerList,
                };

                node.Children = TestBuildTree1030(all, task.Id, level + 1, currentRootProductNos);

                list.Add(node);
            }

            return list.OrderBy(e => e.Sort).ToList();
        }
        #endregion

        #region 工作汇报列表页面接口  || 任务分配页面也是
        /// <summary>
        /// 获取责任人为当前用户的项目列表及子任务（去掉分页返回树形结构数据）  
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public async Task<TableData> GetProjectListByUserToTree(QueryProjectListReq request)
        {
            var user = _auth.GetCurrentUser().User;


            //var testUserId = "LY001012"; //郝天奇
            var projects = new List<TaskMain>();


            if (Define.SYSTEM_USERNAME != user.Account) //System 可查所有数据
            {
                //获取责任人为当前用户的项目列表

                projects = await UnitWork.Find<TaskMain>(u => u.OwnerList.Contains(user.Account))
                                        //.Take(10)  //性能限制 只取10条
                                        .ToListAsync();
            }
            else
            {
                projects = await _sugarClient.Queryable<TaskMain>()
                    .Where(e  =>e.ParentId  =="0")
                     .OrderByDescending(e=>e.CreateTime)
                    .Take(1)
                    .ToListAsync();
            }




        

            if (projects.Count > 0)
            {
        

                //获取所有父节点在projectIds内的数据及其子数据
                var projectIds = projects.Select(p => p.Id).ToList();
                var allTasks = await GetAllTasksByParentIds(projectIds, request.OrgId);

                //var allTasks = await  GetAllTasksByParentIdsLevel(projectIds);

                //将项目和子任务组合在一个列表中
                var result = new List<TaskMain>();
                result.AddRange(projects);
                result.AddRange(allTasks);
                //根据id去重
                result = result.GroupBy(p => p.Id).Select(p => p.First()).ToList();

                //将结果转换为树形结构
                var treeData = result.Select(p => new  // 
                {
                    id = p.Id,
                    taskName = p.TaskName, // 把name 更名为taskName  服了 ，他们之前都不对接口参数是吧
                    parentId = p.ParentId,
                    taskConten = p.TaskContent,
                    taskStatus = p.TaskStatus,
                    taskLabel = p.TaskLabel,
                    taskLevel = p.TaskLevel,
                    projectId = p.ProjectId, //new增 返回项目ID 用于工作汇报提交用
                    startime = p.StartTime,
                    endTime = p.EndTime,
                    planStartTime = p.PlanStartTime,
                    planEndTime = p.PlanEndTime,
                    progress = p.Progress,
                    ownerList = p.OwnerList,
                    sort = p.Sort,
                    productNos = p.ProductNos, //只有根节点有MES产品编号
                    ownerNames = p.OwnerNames,
                    children = result.Where(c => c.ParentId == p.Id).Select(c => new
                    {
                        id = c.Id,
                        taskName = c.TaskName,
                        parentId = c.ParentId,
                        projectId = c.ProjectId,//new增 返回项目ID 用于工作汇报提交用
                        taskConten = c.TaskContent,
                        taskStatus = c.TaskStatus,
                        taskLabel = c.TaskLabel,
                        taskLevel = c.TaskLevel,
                        startime = c.StartTime,
                        endTime = c.EndTime,
                        planStartTime = c.PlanStartTime,
                        planEndTime = c.PlanEndTime,
                        progress = c.Progress,
                        ownerList = c.OwnerList,
                        sort = c.Sort,
                        productNos = c.ProductNos, 
                        ownerNames = c.OwnerNames,
                    })
                    .ToList()
                }).ToList();

                return new TableData
                {
                    data = treeData,
                    count = result.Count
                };
            }

            return new TableData
            {
                data = projects,
                count = 0
            };
        }
        #endregion


        /// <summary>
        /// 更新任务表的层级与进度（支持多租户）
        /// </summary>
        /// <param name="tenantId">租户标识</param>
        public void UpdateTaskLevelAndProgress(string tenantId)
        {
            // 1. 获取指定租户的数据库操作对象
            var tenantDb = _sugarClient.AsTenant().GetConnection("PLM");

            // 2. 开启事务保证数据一致性
            tenantDb.Ado.UseTran(() =>
            {
                #region 第一步：更新 taskLevel 字段

                //1.1 先将所有顶级节点（parentId = "0"）的 level 置为 1
                //tenantDb.Updateable<TaskMain>()
                //    .SetColumns(it => it.TaskLevel == 1)
                //    .Where(it => it.ParentId == "0")
                //    .ExecuteCommand();

                // 1.2 循环向下更新子节点层级，直到没有受到影响的行数
                int currentLevel = 1;
                int affectedRows = 0;
                //do
                //{


                //    string updateLevelSql = @"
                //    UPDATE taskmain t1
                //    inner join taskmain t2 on t1.parentId = t2.id
                //    SET t1.taskLevel = @nextLevel 
                //    WHERE t2.taskLevel = @currentLevel";

                //    affectedRows = tenantDb.Ado.ExecuteCommand(updateLevelSql, new
                //    {
                //        currentLevel = currentLevel,
                //        nextLevel = currentLevel + 1
                //    });

                //    currentLevel++;
                //} while (affectedRows > 0);

                #endregion

                #region 第二步：更新非叶子节点的 progress 字段

                // 2.1 获取当前表中的最大层级
                int maxLevel = Convert.ToInt32(tenantDb.Queryable<TaskMain>().Max(it => it.TaskLevel));

                // 2.2 从倒数第二层开始向上计算（最底层的叶子节点不需要更新，其progress由人工或业务维护）
                for (int level = maxLevel - 1; level >= 1; level--)
                {
                    // 找出当前层级中【拥有子节点】的所有父节点ID
                    var parentIds = tenantDb.Queryable<TaskMain>()
                        .Where(it => it.TaskLevel == level)
                        .Where(p => SqlFunc.Subqueryable<TaskMain>().Where(c => c.ParentId == p.Id).Any())
                        .Select(it => it.Id)
                        .ToList();

                    if (parentIds.Count == 0) continue;

                    // 分批或循环更新每个父节点的进度
                    foreach (var pId in parentIds)
                    {
                        // 获取该节点下所有【直属子节点】的列表
                        var childList = tenantDb.Queryable<TaskMain>()
                            .Where(it => it.ParentId == pId)
                            .Select(it => new { it.Progress,it.TaskStatus,it.TaskLevel })
                            .ToList();

                        if (childList.Count > 0)  //这里有问题
                        {
                            // 计算进度为 100 的直属子节点数量
                            double fullProgressCount = childList.Count(c => c.Progress >= 100 );

                            if (fullProgressCount == 0) continue;


                            // 计算父节点的新进度：(进度为100的子节点数 / 总直属子节点数)
                            //decimal progressRate = fullProgressCount / childList.Count;
                            decimal progressRate =  ((decimal)fullProgressCount / childList.Count) * 100;

                            if (progressRate > 0)
                            {
                                // 转换为字符串存储（例如：0.6666 或 1）
                                //string progressStr = progressRate.ToString("0.####");

                                // 执行更新  (必须是已审核的才能够更新。),不用了，因为只有审核通过的才是100，而没有的则一直都是99 ！
                                tenantDb.Updateable<TaskMain>()
                                    .SetColumns(it => it.Progress == progressRate)
                                    .Where(it => it.Id == pId)
                                    .ExecuteCommand();
                            }
        
                        }
                    }
                }

                #endregion
            });
        }

        /// <summary>
        /// 先优化根节点
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public async Task<TableData> GetOptimizationTree(QueryProjectListReq request)
        {
            var user = _auth.GetCurrentUser().User;  //var testUserId = "LY001012"; //郝天奇


            // 2025年11月13日10:57:09 增加 管理负责人 可以看到他的所有项目及子节点。
            // 1.如何知道当前用户是不是管理负责人  2.
            var isManagerListUser = await _sugarClient.Queryable<TaskMain>()
                            .Where(e => e.ParentId == "0" && !string.IsNullOrWhiteSpace(e.ManagerList))
                            .Where(e => e.ManagerList.Contains(user.Account))
                            .WhereIF(!string.IsNullOrWhiteSpace(request.OrgId) , e => e.OrgId == request.OrgId)
                            .Select(e =>e.Id)
                            .ToListAsync();

            // 2025年11月18日11:13:10 ,当用户根据节点没有任务数据时
            var listChildData = new List<string>();
            if (isManagerListUser.Count == 0) //当前用户既不是管理负责人 ，根节点也没有配置负责人数据
            {
                 listChildData = await _sugarClient.Queryable<TaskMain>().Where(e => e.ParentId != "0") //(子节点存在负责人数据)
                               .Where(e => e.OwnerList.Contains(user.Account))
                               .GroupBy(e=>e.ProjectId)
                               .Select(e => e.ProjectId)
                             
                               .ToListAsync();
            }


            var rootTreeData = await _sugarClient.Queryable<TaskMain>()
                .Where(e => e.ParentId == "0")
                .WhereIF(!string.IsNullOrWhiteSpace(request.OrgId), e => e.OrgId == request.OrgId)
                .WhereIF(user.Account!="LY000006" && isManagerListUser.Count == 0 && listChildData.Count == 0, e=>e.OwnerList.Contains(user.Account) )
                .WhereIF(user.Account != "LY000006" && isManagerListUser.Count > 0, e => isManagerListUser.Contains(e.Id))
                .WhereIF(listChildData.Count >0 , e=> listChildData.Contains(e.Id)) //用于获取子节点负责人的对应根节点的数据
                .Select(e => new GetOptimizationTreeResp()
                {
                    Id = e.Id,
                    ParentId = e.ParentId,
                    TaskName = e.TaskName,
                    TaskStatus = e.TaskStatus,
                    PlanStartTime = e.PlanStartTime,
                    PlanEndTime = e.PlanEndTime,
                    StartTime = e.StartTime,
                    EndTime = e.EndTime,
                    CreateTime = e.CreateTime,
                    ProjectId = e.ProjectId,
                    OwnerNames = e.OwnerNames,
                    //HasChildren = true,
                    Progress = e.Progress
                })
                .OrderByDescending(e =>e.CreateTime)
                .Mapper((item ,cache) => 
                {
                    item.TaskLevel = 1;
                    var nextAllData  = cache.Get(list =>
                    {
                        return _sugarClient.Queryable<TaskMain>().Where(e => e.ParentId != "0")
                                .Select(e =>  new GetOptimizationTreeResp() 
                                {
                                    Id = e.Id,
                                    ParentId = e.ParentId,
                                    TaskName = e.TaskName,
                                    TaskStatus = e.TaskStatus,
                                    ProjectId = e.ProjectId,
                                    OwnerNames = e.OwnerNames,
                                    Progress = e.Progress
                                })
                                .ToList();
                    });

                    var fiObj = nextAllData.Where(e => e.ProjectId == item.Id).FirstOrDefault();
                    if (fiObj != null )
                    {
                        item.HasChildren = true;
                    }
                    else
                    {
                        item.HasChildren = false;
                    }
                })
                .ToListAsync();

            return new TableData
            {
                data = rootTreeData, 
                count = rootTreeData.Count
            };
        }


        /// <summary>
        /// 根据父节点 获取子节点的数据
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public async Task<TableData> LoadChildren(QueryProjectListReq request)
        {
            var user = _auth.GetCurrentUser().User;  //var testUserId = "LY001012"; //郝天奇

            if (string.IsNullOrWhiteSpace(request.Id))
            {
                throw new Exception("父节点ID不能为空");
            }

            var projects = new List<TaskMain>();

            var customTaskLevel = 0;
            //var tenantDb = _sugarClient.AsTenant().GetConnection("PLM");

            var getProjectId = await _sugarClient.Queryable<TaskMain>()
                .Where(e => e.IsDelete ==false)
                .Where(e => e.ParentId == request.Id).Select(e => e.ProjectId).FirstAsync();

            #region 查询超期任务时，如果
            var listParentID = new List<string>();
            if (request.OrgId == "XRX")
            {
                if (request.TaskStatus == "超期")
                {

                    var thisData = await _sugarClient.Queryable<TaskMain>()
                     .Where(e => e.ProjectId == getProjectId && e.ParentId != "0" && e.IsDelete == false)
                    .Where(e => DateTime.Now > e.PlanEndTime && e.TaskStatus != "已审核")
                                   .Select(e => new GetOptimizationTreeResp()
                                   {
                                       Id = e.Id,
                                       ParentId = e.ParentId,
                                       PlanStartTime = e.PlanStartTime,
                                       PlanEndTime = e.PlanEndTime,
                                       CompletionStandard = e.CompletionStandard,
                                       AssistantNames = e.AssistantNames,
                                       StartTime = e.StartTime,
                                       EndTime = e.EndTime,
                                       TaskName = e.TaskName,
                                       Sort = e.Sort,
                                       GanttType = e.GanttType,
                                       TaskStatus = e.TaskStatus,
                                       ProjectId = e.ProjectId,
                                       OwnerNames = e.OwnerNames,
                                       OwnerList = e.OwnerList,//任务分配界面
                                       Progress = e.Progress
                                   })
                                   .Mapper((item, cache) =>
                                   {
                                       if (request.TaskLevel >= 2)
                                       {
                                           item.TaskLevel = request.TaskLevel + 1;
                                       }
                                       else
                                       {
                                           item.TaskLevel = 2;

                                           if (!listParentID.Contains(item.ParentId))
                                           {
                                               listParentID.Add(item.ParentId);
                                           }

                                       }

                                   }).ToListAsync();


                    if (listParentID.Count > 0)
                    {
                        request.Id = "";
                    }

                    //var isB = false;
                }
            }
            #endregion
            else
            {
                // 那LYTK的呢 
                if (request.TaskStatus == "超期" && request.AllDataFlag =="2") //研发 LYTK
                {

                    var thisData = await _sugarClient.Queryable<TaskMain>()
                     .Where(e => e.ProjectId == getProjectId && e.ParentId != "0" && e.IsDelete == false)
                    .Where(e => DateTime.Now > e.PlanEndTime && e.TaskStatus != "已审核")
                                   .Select(e => new GetOptimizationTreeResp()
                                   {
                                       Id = e.Id,
                                       ParentId = e.ParentId,
                                       PlanStartTime = e.PlanStartTime,
                                       PlanEndTime = e.PlanEndTime,
                                       CompletionStandard = e.CompletionStandard,
                                       AssistantNames = e.AssistantNames,
                                       StartTime = e.StartTime,
                                       EndTime = e.EndTime,
                                       TaskName = e.TaskName,
                                       Sort = e.Sort,
                                       TaskStatus = e.TaskStatus,
                                       ProjectId = e.ProjectId,
                                       OwnerNames = e.OwnerNames,
                                       OwnerList = e.OwnerList,//任务分配界面
                                       Progress = e.Progress
                                   })
                                   .Mapper((item, cache) =>
                                   {
                                       if (request.TaskLevel >= 2)
                                       {
                                           item.TaskLevel = request.TaskLevel + 1;
                                       }
                                       else
                                       {
                                           item.TaskLevel = 2;

                                           if (!listParentID.Contains(item.ParentId))
                                           {
                                               listParentID.Add(item.ParentId);
                                           }

                                       }

                                   }).ToListAsync();


                    if (listParentID.Count > 0)
                    {
                        request.Id = "";
                    }
                }
                else // LYTK 工艺
                {

                }
            }



            var childrenTreeData = await _sugarClient.Queryable<TaskMain>()
                    .Where(e => e.ProjectId == getProjectId && e.ParentId !="0" && e.IsDelete == false)
                    //.Where(e => e.ParentId == request.Id)
                    .WhereIF(!string.IsNullOrWhiteSpace(request.Id) , e => e.ParentId == request.Id)
                .WhereIF(listParentID.Count> 0 , e=> listParentID.Contains(e.Id))
                 .OrderBy(e =>e.Sort)
                .Select(e => new GetOptimizationTreeResp()
                {
                    Id = e.Id,
                    ParentId = e.ParentId,
                    PlanStartTime = e.PlanStartTime,
                    PlanEndTime = e.PlanEndTime,
                    CompletionStandard = e.CompletionStandard,
                    AssistantNames = e.AssistantNames,
                    StartTime = e.StartTime,
                    EndTime = e.EndTime,
                    TaskName = e.TaskName,
                    GanttType = e.GanttType,
                    Sort = e.Sort,
                    //TaskLevel = e.TaskLevel,
                    TaskStatus = e.TaskStatus,
                    ProjectId = e.ProjectId,
                    OwnerNames = e.OwnerNames,
                    OwnerList = e.OwnerList,//任务分配界面
                    Progress = e.Progress
                })
                .Mapper((item, cache) =>
                {
                    #region 2026-04-15
                    if (item.PlanEndTime.HasValue)
                    {
                        var toNow = DateTime.Now.ToString("yyyy-MM-dd");
                        var thisItemX = item.PlanEndTime.Value.ToString("yyyy-MM-dd");
                        if (toNow == thisItemX)
                        {
                            var hoursMinus = 23 - DateTime.Now.Hour; //为了解决 当天时间 不超期的问题 
                            item.PlanEndTime = DateTime.Now.AddHours(hoursMinus);
                        }

                    } 
                    #endregion

                    if (request.TaskLevel >= 2)
                    {
                        item.TaskLevel = request.TaskLevel + 1;
                    }
                    else
                    {
                        item.TaskLevel = 2;
                    }
              
                    var nextAllData = cache.Get(list =>
                    {
                        return _sugarClient.Queryable<TaskMain>()
                                //.Where(e => e.ParentId != "0")
                                 //.Where(e => e.ProjectId == item.ProjectId)
                                 .Where(e => e.ProjectId == getProjectId && e.IsDelete == false)
                                .Select(e => new GetOptimizationTreeResp()
                                {
                                    Id = e.Id,
                                    ParentId = e.ParentId,
                                })
                                .ToList();
                    });
            
                    var fiObj = nextAllData.Where(e => e.ParentId == item.Id).FirstOrDefault();
                    if (fiObj != null)
                    {
                        item.HasChildren = true;
                        item.hasChild = true;
                    }
                    else
                    {
                        item.HasChildren = false;
                    }


                    customTaskLevel = item.TaskLevel;
                })
                .ToListAsync();



            //if (request.Id != "0")
            //{
            //    //var exSQL = @$" update taskmain set TaskLevel ={customTaskLevel}  where ParentId  ='{request.Id}'";



            //    //UpdateTaskLevelAndProgress("1"); //本地调试 由于我的本地mysql是5.7  而线上的是8.0.25 

            //}

            #region 增加只查 已经过期的子节点（任务）
            if (request.TaskStatus == "超期")
            {
                if (listParentID.Count == 0)
                {
                    return new TableData
                    {
                        data = childrenTreeData.Where(e => DateTime.Now > e.PlanEndTime && e.TaskStatus != "已审核").ToList(),
                        count = childrenTreeData.Count
                    };
                }

            }
            #endregion
            
            return new TableData
            {
                data = childrenTreeData,
                count = childrenTreeData.Count
            };
            



        }



        /// <summary>
        ///  划分阶段列表也调整为懒加载
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public async Task<TableData> GetPhaseDivisionList2(QueryProjectListReq request)
        {
            var user = _auth.GetCurrentUser().User;  //var testUserId = "LY001012"; //郝天奇
            // 2025年11月13日10:57:09 增加 管理负责人 可以看到他的所有项目及子节点。
            var isManagerListUser = await _sugarClient.Queryable<TaskMain>()
                            .Where(e => e.ParentId == "0" && !string.IsNullOrWhiteSpace(e.ManagerList) && e.IsDelete == false)
                            .Where(e => e.ManagerList.Contains(user.Account))
                             .WhereIF(!string.IsNullOrWhiteSpace(request.OrgId), e => e.OrgId == request.OrgId)
                            .Select(e => e.Id)
                            .ToListAsync();


            var rootTreeData = await _sugarClient.Queryable<TaskMain>()
                .Where(e => e.ParentId == "0" && e.IsDelete == false)
                .WhereIF(!string.IsNullOrWhiteSpace(request.OrgId) , e =>e.OrgId == request.OrgId)
                .WhereIF(user.Account != "LY000006" && isManagerListUser.Count == 0, e => e.OwnerList.Contains(user.Account))
                .WhereIF(user.Account != "LY000006" && isManagerListUser.Count > 0, e => isManagerListUser.Contains(e.Id))
                .Select(e => new GetOptimizationTreeResp()  // 前端调试完成后 这里也需要更改
                {
                    Id = e.Id,
                    ParentId = e.ParentId,
                    TaskName = e.TaskName,
                    ProjectId = e.ProjectId,
                    TaskStatus = e.TaskStatus,
                    PlanStartTime = e.PlanStartTime,
                    PlanEndTime = e.PlanEndTime,
                    StartTime = e.StartTime,
                    EndTime = e.EndTime,
                    CreateTime = e.CreateTime,
                    OwnerNames = e.OwnerNames,
                    //HasChildren = true,
                    Progress = e.Progress
                })
                .OrderByDescending(e => e.CreateTime)
                .Mapper((item, cache) =>
                {
                    item.TaskLevel = 1;
                    var nextAllData = cache.Get(list =>
                    {
                        return _sugarClient.Queryable<TaskMain>().Where(e => e.ParentId != "0" && e.IsDelete == false)
                                .Select(e => new GetOptimizationTreeResp()
                                {
                                    Id = e.Id,
                                    ParentId = e.ParentId,
                                    TaskName = e.TaskName,
                                    TaskStatus = e.TaskStatus,
                                    ProjectId = e.ProjectId,
                                    OwnerNames = e.OwnerNames,
                                    Progress = e.Progress
                                })
                                .ToList();
                    });

                    var fiObj = nextAllData.Where(e => e.ProjectId == item.Id).FirstOrDefault();
                    if (fiObj != null)
                    {
                        item.HasChildren = true;
                    }
                    else
                    {
                        item.HasChildren = false;
                    }
                })
                .ToListAsync();

            return new TableData
            {
                data = rootTreeData,
                count = rootTreeData.Count
            };
        }


        /// <summary>
        /// 调试一下  2026年1月27日17:02:55 
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public async Task<TableData> GetWorkReportTaskByTeam(QueryTeamInput request)
        {
            var user = _auth.GetCurrentUser().User;
            var returnData = new TableData();


            var userTopTasks = new List<GetTaskEditorListResp>();
            if (request.IsSkip == 1) // 表示跳过 ！ 2026年4月2日18:13:21 
            {
                // .IsSkip == 1  为什么要跳过呢？？  2026年4月9日09:44:23  我没理解 ，好像知道了 跟全部队伍这个功能有关
                //user.Account = request.userAccount;
                userTopTasks = await _sugarClient.Queryable<TaskMain>()
               .Where((t1) => t1.OwnerList.Contains(request.userAccount) && t1.ParentId =="0"  && t1.IsDelete ==false)//&& t1.OrgId !="ERP"
               //.WhereIF(!string.IsNullOrWhiteSpace(request.OrgId) , (t1)=> t1.OrgId == request.OrgId ) //2026年8月7日17:27:35 暂时去掉 ERP和LYTK要显示在同一界面
               .Distinct()
               .Select((t1) => new GetTaskEditorListResp()
               {
                   Id = t1.Id,
                   ParentId = t1.ParentId,
                   CompletionStandard = t1.CompletionStandard,
                   AssistantNames = t1.AssistantNames,
                   TaskName = t1.TaskName,
                   ProjectId = t1.ProjectId,
                   TaskStatus = t1.TaskStatus,
                   PlanStartTime = t1.PlanStartTime,
                   PlanEndTime = t1.PlanEndTime,
                   StartTime = t1.StartTime,
                   OrgId = t1.OrgId,
                   EndTime = t1.EndTime,
                   Sort = t1.Sort,
                   CreateTime = t1.CreateTime,
                   OwnerNames = t1.OwnerNames,
                   Progress = t1.Progress   //HasChildren = true,
               })
               .OrderByDescending((t1) => t1.CreateTime)
               .Mapper((item, cache) =>
               {
                   var nextAllData = cache.Get(list =>
                   {
                       var projectIds = list.Select(e => e.ProjectId).Distinct().ToList();
                       return _sugarClient.Queryable<TaskMain>().Where(e => e.ParentId != "0")
                               .WhereIF(!string.IsNullOrWhiteSpace(request.ParentId), e => projectIds.Contains(e.ProjectId))
                               .Select(e => new GetOptimizationTreeResp()
                               {
                                   Id = e.Id,
                                   ParentId = e.ParentId,
                                   TaskName = e.TaskName,
                                   TaskStatus = e.TaskStatus,
                                   ProjectId = e.ProjectId,
                                   OwnerNames = e.OwnerNames,
                                   Progress = e.Progress
                               })
                               .ToList();
                   });

                   if (string.IsNullOrWhiteSpace(request.ParentId))
                   {
                       item.TaskLevel = 1;
                       var fiObj = nextAllData.Where(e => e.ProjectId == item.ProjectId).FirstOrDefault();
                       //var fiObj = nextAllData.Where(e => e.ProjectId == item.Id).FirstOrDefault();
                       if (fiObj != null)
                       {
                           item.HasChild = true;
                           item.HasChildren = true;
                       }
                       else
                       {
                           item.HasChild = false;
                           item.HasChildren = false;
                       }
                   }
                   else
                   {
                       var secObj = nextAllData.Where(e => e.ParentId == item.Id).FirstOrDefault();

                       if (secObj != null)
                       {
                           item.HasChild = true;
                           item.HasChildren = true;
                       }
                       else
                       {
                           item.HasChild = false;
                           item.HasChildren = false;
                       }
                       if (request.TaskLevel >= 2)
                       {
                           item.TaskLevel = request.TaskLevel + 1;
                       }
                       else
                       {
                           item.TaskLevel = 2;
                       }
                   }



               })
               .ToListAsync();
            }
            else
            {
                //var result = await _sugarClient.AsTenant().QueryableWithAttr<TeamUserRelation>().FirstAsync();

                /*******************2026年1月28日14:18:59  ***********************/

                 userTopTasks = await _sugarClient.Queryable<TaskMain>()
                                .LeftJoin<TaskTeamRelation>((t1, t2) => t1.Id == t2.task_id && t1.ParentId == "0")
                                .LeftJoin<TeamMaintenacne>((t1, t2, t3) => t2.team_id == t3.Id)
                                .LeftJoin<TeamUserRelation>((t1, t2, t3, t4) => t3.Id == t4.team_id)
                                .Where((t1, t2, t3, t4) => t4.user_id == user.Account && t3.status == "ACTIVE" && t1.IsDelete == false)
                                          //.WhereIF(request.TaskLevel ==0 ,(t1,t2) =>t1.ParentId =="0")
                                          // .WhereIF(request.TaskLevel > 0, (t1, t2) => t1.ParentId != "0")
                                .WhereIF(!string.IsNullOrWhiteSpace(request.OrgId), (t1) => t1.OrgId == request.OrgId)
                                .Distinct()
                                .Select((t1, t2, t3, t4) => new GetTaskEditorListResp()
                                {
                                    Id = t1.Id,
                                    ParentId = t1.ParentId,
                                    TaskName = t1.TaskName,
                                    ProjectId = t1.ProjectId,
                                    TaskStatus = t1.TaskStatus,
                                    PlanStartTime = t1.PlanStartTime,
                                    PlanEndTime = t1.PlanEndTime,
                                    StartTime = t1.StartTime,
                                    EndTime = t1.EndTime,
                                    Sort = t1.Sort,
                                    CreateTime = t1.CreateTime,
                                    GanttType = t1.GanttType,
                                    OwnerNames = t1.OwnerNames,
                                    OwnerList = t1.OwnerList,//任务分配界面需要用到
                                    Progress = t1.Progress   //HasChildren = true,
                                })
                                .OrderByDescending((t1) => t1.CreateTime)
                                .Mapper((item, cache) =>
                                {
                                    var nextAllData = cache.Get(list =>
                                    {
                                        var projectIds = list.Select(e => e.ProjectId).Distinct().ToList();
                                        return _sugarClient.Queryable<TaskMain>().Where(e => e.ParentId != "0")
                                                .WhereIF(!string.IsNullOrWhiteSpace(request.ParentId), e => projectIds.Contains(e.ProjectId))
                                                .Select(e => new GetOptimizationTreeResp()
                                                {
                                                    Id = e.Id,
                                                    ParentId = e.ParentId,
                                                    TaskName = e.TaskName,
                                                    GanttType = e.GanttType,
                                                    TaskStatus = e.TaskStatus,
                                                    ProjectId = e.ProjectId,
                                                    OwnerNames = e.OwnerNames,
                                                    Progress = e.Progress
                                                })
                                                .ToList();
                                    });

                                    if (string.IsNullOrWhiteSpace(request.ParentId))
                                    {
                                        item.TaskLevel = 1;
                                        var fiObj = nextAllData.Where(e => e.ProjectId == item.ProjectId).FirstOrDefault();
                                        //var fiObj = nextAllData.Where(e => e.ProjectId == item.Id).FirstOrDefault();
                                        if (fiObj != null)
                                        {
                                            item.HasChild = true;
                                            item.HasChildren = true;
                                        }
                                        else
                                        {
                                            item.HasChild = false;
                                            item.HasChildren = false;
                                        }
                                    }
                                    else
                                    {
                                        var secObj = nextAllData.Where(e => e.ParentId == item.Id).FirstOrDefault();

                                        if (secObj != null)
                                        {
                                            item.HasChild = true;
                                            item.HasChildren = true;
                                        }
                                        else
                                        {
                                            item.HasChild = false;
                                            item.HasChildren = false;
                                        }
                                        if (request.TaskLevel >= 2)
                                        {
                                            item.TaskLevel = request.TaskLevel + 1;
                                        }
                                        else
                                        {
                                            item.TaskLevel = 2;
                                        }
                                    }

                                })
                                .ToListAsync();
            }


            returnData.data = userTopTasks;
            returnData.count = userTopTasks.Count;
            return returnData;
        }




        private List<OptimizationTreeResp> PhaseBuildTree(List<OptimizationTreeResp> all, string parentId = "0", int level = 1, string rootProductNos = null)
        {
            var list = new List<OptimizationTreeResp>(); 

            var currentLevelTasks = all.Where(t => t.ParentId == parentId).ToList();

            foreach (var task in currentLevelTasks)
            {
                //var currentRootProductNos = parentId == "0" ? task.ProductNos : (rootProductNos ?? string.Empty);

                //
                var node = new OptimizationTreeResp()
                {
                    Id = task.Id,
                    TaskLevel = level,
                    ProjectId = task.ProjectId,
                    ParentId = task.ParentId,
                    TaskLabel = task.TaskLabel,
                    StartTime = task.StartTime,
                    EndTime = task.EndTime,
                    PlanEndTime = task.PlanEndTime,
                    PlanStartTime = task.PlanStartTime,
                    Sort = task.Sort,
                    Progress = task.Progress,
                    TaskContent = task.TaskContent,
                    CreateUser = task.CreateUser,
                    TaskStatus = task.TaskStatus,
                    //ProductNames = task.ProductNames,
                    //ProductNos = parentId == "0" ? task.ProductNos : currentRootProductNos,// 继承根节点编号
                    TaskName = task.TaskName,
                    OwnerNames = task.OwnerNames,
                    OwnerList = task.OwnerList,
                };

                //node.Children = TestBuildTree(all, task.Id, level + 1, currentRootProductNos);
                node.Children = PhaseBuildTree(all, task.Id, level + 1, "");
                list.Add(node);
            }

            return list.OrderBy(e => e.Sort).ToList();
        }

        #region 任务分配接口独立出来
        /// <summary>
        /// 
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public async Task<TableData> NewGetProjectListByUserToTree(QueryProjectListReq request)
        {
            var user = _auth.GetCurrentUser().User;

            var projects = new List<OptimizationTreeResp>();            //var testUserId = "LY001012"; //郝天奇

            if (Define.SYSTEM_USERNAME != user.Account) //System 可查所有数据
            {
      
                return new TableData
                {
                    data = await GetNew1020(user.Id , request),  //第1版、
                                                                 //data = await GetNewUserTreeList(user.Id, request),  //第1版、
                                                                 //data = await GetNewUserList(user.Id),  //第2版，不行


                    count = request.TotalCount
                };

            }
            else
            {
                return await GetProjectListByUserToTree(request);
            }

     
        }


        /// <summary>
        ///  2025年11月17日09:53:37   任务编辑  ,
        ///  这是页面上 根节点和子节点 调用同一接口的写法  2025年11月18日17:40:11 
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public async Task<TableData> NewTaskEditorList(GetTaskEditorListReq request)
        {
            var user = _auth.GetCurrentUser().User;
            //if (!string.IsNullOrWhiteSpace(request.ParentId))
            //{
            //    var debugStr = "1";
            //}
            // 2025年11月13日10:57:09 增加 管理负责人 可以看到他的所有项目及子节点。
            var isManagerListUser = await _sugarClient.Queryable<TaskMain>()
                            .Where(e => e.ParentId == "0" && !string.IsNullOrWhiteSpace(e.ManagerList))
                            .Where(e => e.ManagerList.Contains(user.Account))
                            .WhereIF(!string.IsNullOrWhiteSpace(request.OrgId) , e=>e.OrgId == request.OrgId)
                            .Select(e => e.Id)
                            .ToListAsync();


            var rootTreeData = await _sugarClient.Queryable<TaskMain>()
                //.Where(e => e.ParentId == "0")
                .WhereIF(string.IsNullOrWhiteSpace(request.ParentId), e => e.ParentId == "0")
                 .WhereIF(!string.IsNullOrWhiteSpace(request.OrgId), e => e.OrgId == request.OrgId)
                .WhereIF(!string.IsNullOrWhiteSpace(request.ParentId), e => e.ParentId == request.ParentId)
                .WhereIF(user.Account != "LY000006" && isManagerListUser.Count == 0 && string.IsNullOrWhiteSpace(request.ParentId),
                e => e.OwnerList.Contains(user.Account))//子节点不执行该条件
                .WhereIF(user.Account != "LY000006" && isManagerListUser.Count > 0 && string.IsNullOrWhiteSpace(request.ParentId),
                e => isManagerListUser.Contains(e.Id))
                .OrderByIF(!string.IsNullOrWhiteSpace(request.ParentId), e=>e.Sort)
                .Select(e => new GetTaskEditorListResp()  // 前端调试完成后 这里也需要更改
                {
                    Id = e.Id,
                    ParentId = e.ParentId,
                    TaskName = e.TaskName,
                    ProjectId = e.ProjectId,
                    TaskStatus = e.TaskStatus,
                    PlanStartTime = e.PlanStartTime,
                    PlanEndTime = e.PlanEndTime,
                    ApprovalStatus = e.ApprovalStatus,
                    StartTime = e.StartTime,
                    EndTime = e.EndTime,
                    Sort = e.Sort,
                    CreateTime = e.CreateTime,
                    OwnerNames = e.OwnerNames,
                    Progress = e.Progress   //HasChildren = true,
                })
                .OrderByDescending(e => e.CreateTime)
                .Mapper((item, cache) =>
                {
                    var nextAllData = cache.Get(list =>
                    {
                        var projectIds = list.Select(e => e.ProjectId).Distinct().ToList();
                        return _sugarClient.Queryable<TaskMain>().Where(e => e.ParentId != "0")
                                .WhereIF(!string.IsNullOrWhiteSpace(request.ParentId) , e=> projectIds.Contains(e.ProjectId))
                                .Select(e => new GetOptimizationTreeResp()
                                {
                                    Id = e.Id,
                                    ParentId = e.ParentId,
                                    TaskName = e.TaskName,
                                    TaskStatus = e.TaskStatus,
                                    ProjectId = e.ProjectId,
                                    OwnerNames = e.OwnerNames,
                                    Progress = e.Progress
                                })
                                .ToList();
                    });

                    if (string.IsNullOrWhiteSpace(request.ParentId))
                    {
                        item.TaskLevel = 1;
                        var fiObj = nextAllData.Where(e => e.ProjectId == item.ProjectId).FirstOrDefault();
                        //var fiObj = nextAllData.Where(e => e.ProjectId == item.Id).FirstOrDefault();
                        if (fiObj != null)
                        {
                            item.HasChild = true;
                            item.HasChildren = true;
                        }
                        else
                        {
                            item.HasChild = false;
                            item.HasChildren = false;
                        }
                     }
                    else
                    {
                        var secObj = nextAllData.Where(e => e.ParentId == item.Id).FirstOrDefault();

                        if (secObj != null)
                        {
                            item.HasChild = true;
                            item.HasChildren = true;
                        }
                        else
                        {
                            item.HasChild = false;
                            item.HasChildren = false;
                        }
                        if (request.TaskLevel >= 2)
                        {
                            item.TaskLevel = request.TaskLevel + 1;
                        }
                        else
                        {
                            item.TaskLevel = 2;
                        }
                    }


                })
                .ToListAsync();

            return new TableData
            {
                data = rootTreeData,
                count = rootTreeData.Count
            };


        }


        /// <summary>
        ///  这是懒加载的表格方式。
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public async Task<TableData> GetTopProjectList(GetTaskEditorListReq request)
        {
            var user = _auth.GetCurrentUser().User;
            var cuNames = user.Name;


            var isEnterUser = await _sugarClient.AsTenant().QueryableWithAttr<OARelevance>()
                  .Where(e => e.Key == "UserRole" && e.SecondId == "ed054d95-f666-47a8-9460-9b4a8da8dfb0")
                  .Where(e => e.FirstId == user.Account)
                  .CountAsync();

            var rootTreeData = await _sugarClient.Queryable<TaskMain>()
                .Where(e=>e.ApprovalStatus != 1) //只取未审核的数据
            #region bug :当同时满足这两个条件时  有BUG ,
                  //.WhereIF(isEnterUser == 0, e => e.ApprovalStatus == 0)// 如果当前用户不是部门领导则 不显示已经审核过的数据
                 .WhereIF(string.IsNullOrWhiteSpace(request.ParentId), e => e.ParentId == "0")//parentId为空 则默认查所有顶级项目 .WhereIF(isEnterUser == 0, e => e.ParentId == "1")
            #endregion
                 .WhereIF(!string.IsNullOrWhiteSpace(request.OrgId), e => e.OrgId == request.OrgId ) //组织ID
                .WhereIF(!string.IsNullOrWhiteSpace(request.ParentId ), e => e.ParentId == request.ParentId)//反之 。
                // FIND_IN_SET这里是确实是否要根据人来查  2026年2月27日11:23:27 罗工说：项目负责人可以看到该下面的所有数据
                .WhereIF(!string.IsNullOrWhiteSpace(cuNames) && string.IsNullOrWhiteSpace(request.ParentId), $" FIND_IN_SET('{cuNames}',OwnerNames) > 0")

                .OrderByIF(!string.IsNullOrWhiteSpace(request.ParentId), e => e.Sort)
                .Select(e => new GetTaskEditorListResp()  // 前端调试完成后 这里也需要更改
                {
                    Id = e.Id,
                    ParentId = e.ParentId,
                    TaskName = e.TaskName,
                    ProjectId = e.ProjectId,
                    TaskStatus = e.TaskStatus,
                    PlanStartTime = e.PlanStartTime,
                    PlanEndTime = e.PlanEndTime,
                    ApprovalStatus = e.ApprovalStatus,
                    //StartTime = e.StartTime,
                    //EndTime = e.EndTime,
                    Sort = e.Sort,
                    CreateTime = e.CreateTime,
                    OwnerNames = e.OwnerNames,
                })
                .OrderByDescending(e => e.CreateTime)
                .Mapper((item, cache) =>
                {
                    var nextAllData = cache.Get(list =>
                    {
                        var projectIds = list.Select(e => e.ProjectId).Distinct().ToList();
                        return _sugarClient.Queryable<TaskMain>().Where(e => e.ParentId != "0")
                                .WhereIF(!string.IsNullOrWhiteSpace(request.ParentId), e => projectIds.Contains(e.ProjectId))
                                .Select(e => new GetOptimizationTreeResp()
                                {
                                    Id = e.Id,
                                    ParentId = e.ParentId,
                                    TaskName = e.TaskName,
                                    TaskStatus = e.TaskStatus,
                                    ProjectId = e.ProjectId,
                                    OwnerNames = e.OwnerNames,
                                    Progress = e.Progress
                                })
                                .ToList();
                    });

                    if (string.IsNullOrWhiteSpace(request.ParentId))
                    {
                        item.TaskLevel = 1;
                        var fiObj = nextAllData.Where(e => e.ProjectId == item.ProjectId).FirstOrDefault();
                        //var fiObj = nextAllData.Where(e => e.ProjectId == item.Id).FirstOrDefault();
                        if (fiObj != null)
                        {
                            item.HasChild = true;
                            item.HasChildren = true;
                        }
                        else
                        {
                            item.HasChild = false;
                            item.HasChildren = false;
                        }
                    }
                    else
                    {
                        var secObj = nextAllData.Where(e => e.ParentId == item.Id).FirstOrDefault();

                        if (secObj != null)
                        {
                            item.HasChild = true;
                            item.HasChildren = true;
                        }
                        else
                        {
                            item.HasChild = false;
                            item.HasChildren = false;
                        }
                        if (request.TaskLevel >= 2)
                        {
                            item.TaskLevel = request.TaskLevel + 1;
                        }
                        else
                        {
                            item.TaskLevel = 2;
                        }
                    }


                })
                .ToListAsync();

            return new TableData
            {
                data = rootTreeData,
                count = rootTreeData.Count
            };


        }

        public async Task<TableData> NewTaskEditorList2(GetTaskEditorListReq request)
        {
            var user = _auth.GetCurrentUser().User;

            // 2025年11月13日10:57:09 增加 管理负责人 可以看到他的所有项目及子节点。
            var isManagerListUser = await _sugarClient.Queryable<TaskMain>()
                            .Where(e => e.ParentId == "0" && !string.IsNullOrWhiteSpace(e.ManagerList))
                            .Where(e => e.ManagerList.Contains(user.Account))
                            .Select(e => e.Id)
                            .ToListAsync();


            var rootTreeData = await _sugarClient.Queryable<TaskMain>()
                //.Where(e => e.ParentId == "0")
                .WhereIF(string.IsNullOrWhiteSpace(request.ParentId), e => e.ParentId == "0")
                .WhereIF(!string.IsNullOrWhiteSpace(request.ParentId), e => e.ParentId == request.ParentId)
                .WhereIF(user.Account != "LY000006" && isManagerListUser.Count == 0 && string.IsNullOrWhiteSpace(request.ParentId),
                e => e.OwnerList.Contains(user.Account))//子节点不执行该条件
                .WhereIF(user.Account != "LY000006" && isManagerListUser.Count > 0 && string.IsNullOrWhiteSpace(request.ParentId),
                e => isManagerListUser.Contains(e.Id))

                .OrderByIF(!string.IsNullOrWhiteSpace(request.ParentId), e => e.Sort)
                .Select(e => new GetTaskEditorListResp()  // 前端调试完成后 这里也需要更改
                {
                    Id = e.Id,
                    ParentId = e.ParentId,
                    TaskName = e.TaskName,
                    ProjectId = e.ProjectId,
                    TaskStatus = e.TaskStatus,
                    PlanStartTime = e.PlanStartTime,
                    PlanEndTime = e.PlanEndTime,
                    StartTime = e.StartTime,
                    EndTime = e.EndTime,
                    Sort = e.Sort,
                    CreateTime = e.CreateTime,
                    OwnerNames = e.OwnerNames,
                    Progress = e.Progress   //HasChildren = true,
                })
                .OrderByDescending(e => e.CreateTime)
                .Mapper((item, cache) =>
                {

                    var nextAllData = cache.Get(list =>
                    {
                        var projectIds = list.Select(e => e.ProjectId).Distinct().ToList();
                        return _sugarClient.Queryable<TaskMain>().Where(e => e.ParentId != "0")
                                .WhereIF(!string.IsNullOrWhiteSpace(request.ParentId), e => projectIds.Contains(e.ProjectId))
                                .Select(e => new GetOptimizationTreeResp()
                                {
                                    Id = e.Id,
                                    ParentId = e.ParentId,
                                    TaskName = e.TaskName,
                                    TaskStatus = e.TaskStatus,
                                    ProjectId = e.ProjectId,
                                    OwnerNames = e.OwnerNames,
                                    Progress = e.Progress
                                })
                                .ToList();
                    });

                    if (string.IsNullOrWhiteSpace(request.ParentId))
                    {
                        item.TaskLevel = 1;
                        var fiObj = nextAllData.Where(e => e.ProjectId == item.ProjectId).FirstOrDefault();
                        //var fiObj = nextAllData.Where(e => e.ProjectId == item.Id).FirstOrDefault();
                        if (fiObj != null)
                        {
                            item.HasChild = true;
                        }
                        else
                        {
                            item.HasChild = false;
                        }
                    }
                    else
                    {
                        var secObj = nextAllData.Where(e => e.ParentId == item.Id).FirstOrDefault();

                        if (secObj != null)
                        {
                            item.HasChild = true;
                        }
                        else
                        {
                            item.HasChild = false;
                        }
                        if (request.TaskLevel >= 2)
                        {
                            item.TaskLevel = request.TaskLevel + 1;
                        }
                        else
                        {
                            item.TaskLevel = 2;
                        }
                    }


                })
                .ToListAsync();

            return new TableData
            {
                data = rootTreeData,
                count = rootTreeData.Count
            };


        }
        /// <summary>
        /// 2025年10月20日11:09:38  版本
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public async Task<TableData> GetTaskAssignmentList(QueryProjectListReq request)
        {
            var user = _auth.GetCurrentUser().User;
            //var testUserId = "LY001012"; //郝天奇
            var projects = new List<TaskMain>();

            if (Define.SYSTEM_USERNAME != user.Account) //System 可查所有数据
            {

                return new TableData
                {
                    data = await GetNewUserTreeList(user.Id, request),  //第1版、
                    //data = await GetNewUserList(user.Id),  //第2版，不行
                    count = 0
                };

            }
            else
            {
                return await GetProjectListByUserToTree(request);
            }


        }
        #endregion


    
        /// <summary>
        ///  这个版本 只有查询有问题 ，还有根节点负责人 看不到下面所有的子节点（子节点没有配置自己的工号外）
        /// </summary>
        /// <param name="userId"></param>
        /// <param name="request"></param>
        /// <returns></returns>
        public async Task<List<TaskMain>> GetNewUserTreeList(string userId , QueryProjectListReq request)
        {
            var strTestName = request.TaskName;

            var isSingleData = await _sugarClient.AsTenant().QueryableWithAttr<TaskMain>()
                .WhereIF(!string.IsNullOrWhiteSpace(request.TaskName), e => e.TaskName.Contains(request.TaskName) && e.ParentId == "0")
                .FirstAsync();

            var allTasks = new List<TaskMain>();
            if (isSingleData != null  && !string.IsNullOrWhiteSpace(request.TaskName))
            {
                allTasks =  await _sugarClient.AsTenant().QueryableWithAttr<TaskMain>()
                    .Where(e => e.ProjectId == isSingleData.Id)
                    .OrderByDescending(e => e.CreateTime)
                    .ToListAsync();
            }
            else
            {
                // 1.获取所有任务
                allTasks = await _sugarClient.AsTenant().QueryableWithAttr<TaskMain>()
                       .WhereIF(!string.IsNullOrWhiteSpace(request.TaskName), e => e.TaskName.Contains(request.TaskName)) //是否只支持顶级节点查询
                       .OrderByDescending(e => e.CreateTime)
                       .ToListAsync();
            }

     


            // 2️⃣ 找出当前用户参与的任务（owerList中包含）
            // 注意用逗号分割匹配，防止误匹配 (如 LY001 包含 LY0011)
            var matchedTasks = allTasks
                .Where(t => t.OwnerList != null && (
                    t.OwnerList == userId ||
                    t.OwnerList.StartsWith(userId + ",") ||
                    t.OwnerList.EndsWith("," + userId) ||
                    t.OwnerList.Contains("," + userId + ",")
                ))
                .ToList();



            // 3️⃣ 递归补齐所有上级任务
            var resultList = new List<TaskMain>();

            foreach (var task in matchedTasks)
            {
                AddTaskWithParents(task, allTasks, resultList);
            }

            //var stData = resultList.Where(e => e.OwnerList.Contains(userId)).ToList();

            // 4  按项目分组后 生成每个项目的shu
            var treeByProject = resultList.GroupBy(t =>t.ProjectId)
                 //.Select(g =>BuildTree(g.ToList()))
                 .Select(g => TestBuildTree(g.ToList()))
                 .SelectMany(x =>x)
                  .OrderByDescending(e => e.CreateTime)
                 .ToList();

            //var testDat = treeByProject.Where(e => e.Id == "6c681f46-7e4e-46cd-b90d-ccdbbba8582c").FirstOrDefault();
            //if (testDat != null)
            //{

            //}

            return treeByProject;
    
        }


        public async Task<List<TaskMain>> GetNew1020(string userId, QueryProjectListReq request)
        {
            var all = await _sugarClient.AsTenant().QueryableWithAttr<TaskMain>()
                // 这里不能这么加  ，因为这里目前的逻辑 直接加不对，因为所有子节点并没有维护OrgId字段。
                //.WhereIF(!string.IsNullOrWhiteSpace(request.OrgId) , e=>e.OrgId == request.OrgId)
                 .Select(e => new TaskMain() 
                 { 
                     Id = e.Id,
                     ParentId = e.ParentId,
                     TaskContent = e.TaskContent,
                     Sort = e.Sort,
                     StartTime = e.StartTime,
                     EndTime = e.EndTime,
                     PlanStartTime = e.PlanStartTime,
                     PlanEndTime = e.PlanEndTime,
                     TaskStatus = e.TaskStatus,
                     CreateTime = e.CreateTime,
                     CreateUser = e.CreateUser,
                     OwnerList = e.OwnerList,
                     OwnerNames = e.OwnerNames,
                     ProductNames = e.ProductNames,
                     ProductNos = e.ProductNos,
                     Progress =e.Progress,
                     ProjectId = e.ProjectId,
                     ProjectInfo = e.ProjectInfo,
                     ProjectName = e.ProjectName,
                     TaskLabel = e.TaskLabel,
                     TaskLevel =e.TaskLevel,
                     TaskName = e.TaskName,
                 })
                .ToListAsync();

            //  当前用户负责的任务
            List <TaskMain> userTask = new List<TaskMain>();
            if (userId =="LY000006")  // 是在这里做了限制
            {
                userTask = all;
            }
            else
            {
       
                 userTask = all.Where(t => t.OwnerList.Contains(userId)).ToList();
                var listOpenData = new List<string>();


                //两个子节点
                listOpenData.Add("e47dac6d-403c-458c-a964-c03364a4cee5");
                listOpenData.Add("f697f4ca-8ffc-44e6-8c88-4ac1907c4945");
                var task2 =  all.Where(e => listOpenData.Contains(e.Id)).ToList();

                //var ss = userTask.Exists(e => listOpenData.Contains(e.Id ));
                //userTask.AddRange(onlyHaveChildData);
                List<TaskMain> mergedList = userTask.Concat(task2.Where(t2 => !userTask.Any(t1 => t1.Id == t2.Id))).ToList();
                //var isAllUserLook = 
                userTask = mergedList;
            }


            // 记录用户可见节点 （包括父节点)
            var visibleIds = new HashSet<string>(userTask.Select(t => t.Id));

            foreach (var task in userTask)
            {
                var currentParentId = task.ParentId;
                while (!string.IsNullOrWhiteSpace(currentParentId)  && currentParentId !="0")
                {
                    var parent = all.FirstOrDefault(t => t.Id == currentParentId);
                    if (parent == null) break;
                    visibleIds.Add(parent.Id);
                    currentParentId = parent.ParentId;
                }
            }


            // 
            var visibleTasks = all.Where(t => visibleIds.Contains(t.Id)).ToList();


            var tree = TestBuildTree(visibleTasks); //子节点有产品编号
            
            return tree;
        }

        // 向上递归父节点
        private void AddTaskWithParents(TaskMain current, List<TaskMain> all, List<TaskMain> result)
        {


            if (!result.Any(t => t.Id == current.Id))
            {
                if (current.Id == "d46ad32c-b94b-4892-b316-f36da5d226a3")
                {

                }
                //else
                //{
                //    result.Add(current);
                //}
                //if (current.OwnerList.Contains("LY000260"))
                //{
                //    var isFindTop = all.FirstOrDefault(e => e.Id == current.ParentId);
                //    if (isFindTop != null)
                //    {
                //        if(!result.Exists(e => e.Id == isFindTop.Id))
                //        {
                //            result.Add(isFindTop);
                //        }
                       
                //    }
                    result.Add(current);
                //}
                //else
                //{

                //}

        }
                

            if (current.ParentId != "0")
            {
                var parent = all.FirstOrDefault(t => t.Id == current.ParentId);
                if (parent != null)
                {
                    AddTaskWithParents(parent, all, result);
                }
            }
        }

        // 生成树
        private List<TaskMain> BuildTree(List<TaskMain> all, string parentId = "0" ,int level = 1)
        {
            return all
                .Where(t => t.ParentId == parentId)
                .Select(t => new TaskMain
                {
                    Id = t.Id,
                    TaskLevel = level,
                    ProjectId = t.ProjectId,
                    ParentId = t.ParentId,
                    TaskLabel = t.TaskLabel,
                    StartTime = t.StartTime,
                    EndTime = t.EndTime,
                    PlanEndTime = t.PlanEndTime,
                    PlanStartTime = t.PlanStartTime,
                    Sort = t.Sort,
                    //TaskLevel = t.TaskLevel,
                    Progress = t.Progress,
                    TaskContent = t.TaskContent,
                    CreateUser = t.CreateUser,
                    TaskStatus = t.TaskStatus,
                    ProductNames = t.ProductNames,
                    ProductNos = t.ProductNos,
                    TaskName = t.TaskName,
                    OwnerNames = t.OwnerNames,
                    OwnerList = t.OwnerList,
                    Children = BuildTree(all, t.Id ,level + 1)
                }).OrderBy( t=>t.Sort)
                .ToList();
        }


        private TaskMain BuildTree1020(List<TaskMain> all, string rootId)
        {

            var root = all.First(t => t.Id == rootId);

            root.Children = all.Where(t => t.ParentId == rootId)
                        .Select(t => BuildTree1020(all, t.Id)).ToList();
            return root;
            

    ;
        }
        #region 继承根节点的产品编号
        private List<TaskMain> TestBuildTree(List<TaskMain> all, string parentId = "0", int level = 1,string rootProductNos =null)
        {
            var list = new List<TaskMain>(); // 这里多了很多 多余的字段 不知道是干嘛的，比如 bak1 - bak 5 

            var currentLevelTasks = all.Where( t=>t.ParentId == parentId).ToList();

            foreach (var task in currentLevelTasks)
            {
                var currentRootProductNos = parentId == "0" ? task.ProductNos : (rootProductNos ?? string.Empty);

                //
                var node = new TaskMain()
                {
                    Id = task.Id,
                    TaskLevel = level,
                    ProjectId = task.ProjectId,
                    ParentId = task.ParentId,
                    TaskLabel = task.TaskLabel,
                    StartTime = task.StartTime,
                    EndTime = task.EndTime,
                    PlanEndTime = task.PlanEndTime,
                    PlanStartTime = task.PlanStartTime,
                    Sort = task.Sort,
                    Progress = task.Progress,
                    TaskContent = task.TaskContent,
                    CreateUser = task.CreateUser,
                    TaskStatus = task.TaskStatus,
                    ProductNames = task.ProductNames,
                    ProductNos = parentId =="0" ? task.ProductNos : currentRootProductNos,// 继承根节点编号
                    TaskName = task.TaskName,
                    OwnerNames = task.OwnerNames,
                    OwnerList = task.OwnerList,
                };

                node.Children = TestBuildTree(all, task.Id, level + 1, currentRootProductNos);

                list.Add(node);
            }

            return list.OrderBy(e =>e.Sort).ToList(); 
        }
        #endregion

        private async Task<List<TaskMain>> GetAllTasksByParentIds(List<string> parentIds,string orgID)
        {
            var allTasks = new List<TaskMain>();
            var tasks = await UnitWork.Find<TaskMain>(u => parentIds.Contains(u.ParentId) && u.OrgId == orgID && u.IsDelete ==false).ToListAsync();
            allTasks.AddRange(tasks);

            if (tasks.Any())
            {
                var childParentIds = tasks.Select(t => t.Id).ToList();
                var childTasks = await GetAllTasksByParentIds(childParentIds,  orgID);
                allTasks.AddRange(childTasks);
            }

            return allTasks;
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="parentIds"></param>
        /// <returns></returns>
        private async Task<List<TaskMainResp>> GetAllTasksByParentIdsLevel(List<string> parentIds)
        {
            var allTasks = new List<TaskMainResp>();
            var tasks = await UnitWork.Find<TaskMain>(u => parentIds.Contains(u.ParentId)).ToListAsync();
            //allTasks.AddRange(tasks);
            foreach (var item in tasks)
            {
                var addItemObj = item.MapTo<TaskMainResp>();
                addItemObj.Level = 1;
                allTasks.Add(addItemObj);
            }

            if (tasks.Any())
            {
                var childParentIds = tasks.Select(t => t.Id).ToList();
                var childTasks = await GetAllTasksByParentIdsLevel(childParentIds);
                string[] arrayNumber = new string[100];
                for (int i = 0; i < arrayNumber.Length; i++)
                {
                    arrayNumber[i] = (i + 1).ToString();
                }
                foreach (var item in childTasks)
                {
                    var addItemObj = item.MapTo<TaskMainResp>();
                    addItemObj.Level = 2;

                    // 正则表达式提取开头的1~3位数字
                    var match = Regex.Match(addItemObj.TaskName, @"^\s*(\d{1,100})");

                    if (match.Success && int.TryParse(match.Groups[1].Value, out int number))
                    {
                        if (number >= 1 && number <= 100)
                        {
                            Console.WriteLine("提取到的数字为: " + number);
                            addItemObj.Sort = number;
                        }
                        else
                        {
                            Console.WriteLine("数字超出范围（1-100）");
                            addItemObj.Sort = 666;
                        }
                    }
                    else
                    {
                        Console.WriteLine("未提取到开头数字");
                        addItemObj.Sort = -1;
                    }
                    allTasks.Add(addItemObj);
                }
                //allTasks.AddRange(childTasks);
            }

            return allTasks;
        }


        /// <summary>
        /// 添加项目
        /// </summary>
        /// <param name="obj"></param>
        public void AddProject(AddOrUpdateTaskMainReq obj)
        {
            List<string> ownerNames = GetUserNameByStrId(obj);
            List<string> managerNames = GetUserNameByStrIdEx(obj.ManagerList);

            var user = _auth.GetCurrentUser().User;
            var id = Guid.NewGuid().ToString();
            var addObj = obj.MapTo<TaskMain>();
            addObj.OwnerNames = string.Join(",", ownerNames);
            addObj.ManagerNames = string.Join(",", managerNames);
            addObj.Id = id;

            if (obj.ProductNames != null )
            {
                addObj.ProductNames = string.Join(",", obj.ProductNames);
            }
            else
            {
                addObj.ProductNames = string.Empty;
            }


            if (obj.ProductNos != null)
            {
                addObj.ProductNos = string.Join(",", obj.ProductNos);
            }
            else
            {
                addObj.ProductNos = string.Empty;
            }

            addObj.ProjectId = id;
            addObj.ParentId = "0";
            addObj.GanttType = GanttType.项目;
            addObj.TaskStatus = ProjectStatus.未开始;
            addObj.Progress = 0;
            addObj.OrgId = obj.OrgId;//2026年2月3日14:34:59 
            addObj.ProjectInfo = obj.ProjectInfo;
            addObj.CreateUser = user.Id;
            addObj.CreateTime = DateTime.Now;
            addObj.product_type = obj.product_type;
            addObj.current_level = obj.current_level;
            addObj.voltage_level = obj.voltage_level;


            UnitWork.Add(addObj);
            //添加日志
            UnitWork.Add(new TaskLog
            {
                ProjectId = addObj.Id,
                TaskId = addObj.Id,
                LogType = TaskLogType.创建,
                LogContent = "【创建】" + user.Name + $"创建了项目{addObj.TaskName}",
                CreateUser = user.Id,
                CreateTime = DateTime.Now
            });
            UnitWork.Save();
        }


        
        /// <summary>
        /// 
        /// </summary>
        /// <param name="obj"></param>
        public void AddGreenProject(AddOrUpdateGreenReq obj)
        {
            //List<string> ownerNames = GetUserNameByStrId(obj);
            //List<string> managerNames = GetUserNameByStrIdEx(obj.ManagerList);

            var user = _auth.GetCurrentUser().User;
            var id = Guid.NewGuid().ToString();
            var addObj = obj.MapTo<TaskMain_Green>();
            //addObj.OwnerNames = string.Join(",", ownerNames);
            //addObj.ManagerNames = string.Join(",", managerNames);
            addObj.Id = id;



            if (!string.IsNullOrWhiteSpace(obj.Bak2))
            {
                //var non_list = new List<string>();
                //non_list.Add(obj.non_productNames);

                addObj.ProductNames = obj.Bak2;
                addObj.ProductNos = obj.Bak2;
                addObj.Bak2 = obj.Bak2; // "non_mes_pro_value";
            }
            else
            {
                if (obj.ProductNames != null)
                {
                    addObj.ProductNames = string.Join(",", obj.ProductNames);
                }
                else
                {
                    addObj.ProductNames = string.Empty;
                }


                if (obj.ProductNos != null)
                {
                    addObj.ProductNos = string.Join(",", obj.ProductNos);
                }
                else
                {
                    addObj.ProductNos = string.Empty;
                }

            }




            addObj.ProjectId = id;
            addObj.ParentId = "0";
       
            addObj.TaskStatus = obj.TaskStatus;//ProjectStatus.未开始;
            //addObj.Progress = 0;
            addObj.OrgId = obj.OrgId;//2026年2月3日14:34:59 
          
            addObj.CreateUser = user.Id;
            addObj.CreateTime = DateTime.Now;
            addObj.product_type = obj.product_type;
            addObj.current_level = obj.current_level;
            addObj.voltage_level = obj.voltage_level;


            UnitWork.Add(addObj);
            //添加日志
            UnitWork.Add(new TaskLog
            {
                ProjectId = addObj.Id,
                TaskId = addObj.Id,
                LogType = TaskLogType.创建,
                LogContent = "【创建】" + user.Name + $"创建了未立项项目{addObj.TaskName}",
                CreateUser = user.Id,
                CreateTime = DateTime.Now
            });
            UnitWork.Save();
        }

        /// <summary>
        /// 更新项目 ,udpate 2025年9月9日18:23:22 
        /// </summary>
        /// <param name="obj"></param>
        public void UpdateProject(UpdateProjectReq obj)
        {
           var ownerIds = _sugarClient.AsTenant().QueryableWithAttr<User>()
           .Where(u => obj.ownerNames.Contains(u.Name))
           .Select(u => u.Id).ToList();


            var managerIds = _sugarClient.AsTenant().QueryableWithAttr<User>()
            .Where(u => obj.ManagerNames.Contains(u.Name))
            .Select(u => u.Id).ToList();


            var chipIds = _sugarClient.AsTenant().QueryableWithAttr<User>()
             .Where(u => obj.ChipMakingNames.Contains(u.Name))
             .Select(u => u.Id).ToList();


            if (!string.IsNullOrWhiteSpace(obj.non_productNames)) // 优先取非MES产品名称，MES产品和非MES不会同存在！
            {
                // I have the value of the parameter .
                //updateObj.ProductNames = obj.non_productNames;
                var non_list = new List<string>();
                non_list.Add(obj.non_productNames);
                //updateObj.ProductNos = obj.non_productNames;
                obj.ProductNames = non_list;
                obj.ProductNos = non_list;
                obj.Bak2 = "non_mes_pro_value";


            }
            else
            {
                obj.Bak2 = string.Empty;
                if (obj.ProductNames.Count > 0)
                {
                    var green_data = _sugarClient.AsTenant().QueryableWithAttr<TaskMain_Green>()
                    .Where(e => e.ProductNames.Contains(obj.ProductNames[0]) && e.IsDelete == false)
                    .First();

                    if (green_data != null)
                    {
                        green_data.IsDelete = true;
                        var isfour = _sugarClient.Updateable<TaskMain_Green>(green_data).ExecuteCommand();
                    }
                }

            }

            UnitWork.Update<TaskMain>(u => u.Id == obj.Id, u => new TaskMain
            {
                TaskName = obj.TaskName,
                Progress = obj.Progress,
                ProductNos = obj.ProductNames.Count == 0 ? "" : string.Join(",", obj.ProductNos), // 页面传值有问题
                ProductNames = string.Join(",", obj.ProductNames), //产品名称 （有的产品名称和产品编号一致）
                TaskStatus = obj.TaskStatus,
                PlanEndTime = obj.PlanEndTime,
                PlanStartTime = obj.PlanStartTime,
                TaskLabel = obj.TaskLabel,
                TaskLevel = obj.TaskLevel,
                OwnerList = string.Join(",", ownerIds),//obj.OwnerList,
                OwnerNames = string.Join(",", obj.ownerNames),
                ManagerList = string.Join(",", managerIds),
                ManagerNames = string.Join(",", obj.ManagerNames),
                ChipMakingList = string.Join(",", chipIds),
                ChipMakingNames = string.Join(",", obj.ChipMakingNames),
                ProjectInfo = obj.ProjectInfo,
                TaskContent = obj.TaskContent,
                Sort = obj.Sort,
                FilePath = obj.FilePath,
                Bak1 = obj.Bak1,
                Bak2 = obj.Bak2,
                Bak3 = obj.Bak3,
                Bak4 = obj.Bak4,
                product_type = obj.product_type,
                voltage_level = obj.voltage_level,
                current_level = obj.current_level
            });
            //添加日志
            var user = _auth.GetCurrentUser().User;
            UnitWork.Add(new TaskLog
            {
                ProjectId = obj.ProjectId,
                TaskId = obj.Id,
                LogType = TaskLogType.修改,
                LogContent = "【修改】" + user.Name + $"修改了项目{obj.TaskName}",
                CreateUser = user.Id,
                CreateTime = DateTime.Now
            });
            UnitWork.Save();
        }


        /// <summary>
        /// 修改未立项项目
        /// </summary>
        /// <param name="obj"></param>
        public void UpdateGreenProject(UpdateProjectReq obj)
        {


            var chipIds = _sugarClient.AsTenant().QueryableWithAttr<User>()
             .Where(u => obj.ChipMakingNames.Contains(u.Name))
             .Select(u => u.Id).ToList();


            if (!string.IsNullOrWhiteSpace(obj.Bak2)) // 优先取非MES产品名称，MES产品和非MES不会同存在！
            {
                // I have the value of the parameter .
                //updateObj.ProductNames = obj.non_productNames;
                var non_list = new List<string>();
                non_list.Add(obj.Bak2);
                //updateObj.ProductNos = obj.non_productNames;
                obj.ProductNames = non_list;
                obj.ProductNos = non_list;
                obj.Bak2 = obj.Bak2;// "non_mes_pro_value";


            }
            else
            {
                obj.Bak2 = string.Empty;
                //if (obj.ProductNames.Count > 0)
                //{
                //    var green_data = _sugarClient.AsTenant().QueryableWithAttr<TaskMain_Green>()
                //    .Where(e => e.ProductNames.Contains(obj.ProductNames[0]) && e.IsDelete == false)
                //    .First();

                //    if (green_data != null)
                //    {
                //        green_data.IsDelete = true;
                //        var isfour = _sugarClient.Updateable<TaskMain_Green>(green_data).ExecuteCommand();
                //    }
                //}

            }

            UnitWork.Update<TaskMain_Green>(u => u.Id == obj.Id, u => new TaskMain_Green
            {
                TaskName = obj.TaskName,
                ProductNos = obj.ProductNames.Count == 0 ? "" : string.Join(",", obj.ProductNos), // 页面传值有问题
                ProductNames = string.Join(",", obj.ProductNames), //产品名称 （有的产品名称和产品编号一致）
                TaskStatus = obj.TaskStatus,
                Bak2 = obj.Bak2,
                TaskLabel = obj.TaskLabel,
                TaskLevel = obj.TaskLevel,
                //OwnerList = string.Join(",", ownerIds),//obj.OwnerList,
                //OwnerNames = string.Join(",", obj.ownerNames),/
                //ManagerList = string.Join(",", managerIds),
                //ManagerNames = string.Join(",", obj.ManagerNames),
                ChipMakingList = string.Join(",", chipIds),
                ChipMakingNames = string.Join(",", obj.ChipMakingNames),
                //ProjectInfo = obj.ProjectInfo,
                TaskContent = obj.TaskContent,
                //Sort = obj.Sort,
                //FilePath = obj.FilePath,
                product_type = obj.product_type,
                voltage_level = obj.voltage_level,
                current_level = obj.current_level
            });
            //添加日志
            var user = _auth.GetCurrentUser().User;
            UnitWork.Add(new TaskLog
            {
                ProjectId = obj.ProjectId,
                TaskId = obj.Id,
                LogType = TaskLogType.修改,
                LogContent = "【修改】" + user.Name + $"修改了未立项项目{obj.TaskName}",
                CreateUser = user.Id,
                CreateTime = DateTime.Now
            });
            UnitWork.Save();
        }
        /// <summary>
        /// 项目详情及统计信息
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        /// <exception cref="Exception"></exception>
        public async Task<TableData> GetProjectDetailAsync(QueryTaskMainListReq request)
        {
            //1.项目基础信息
            var project = await UnitWork.FirstOrDefaultAsync<TaskMain>(u => u.Id == request.Id && u.ParentId == "0");
            if (project == null)
            {
                throw new Exception("项目不存在");
            }

            //获取项目下的所有任务
            var AllTasks = await UnitWork.Find<TaskMain>(u => u.ProjectId == request.Id).ToListAsync();

            //2.计算每天未完成任务数
            var burnDownData = AllTasks
                .Where(t => t.TaskStatus != "已完成")
                .GroupBy(t => t.CreateTime.Value.Date)
                .Select(g => new BurnDownData
                {
                    Date = g.Key,
                    UnfinishedTaskCount = g.Count()
                }).ToList();

            //3.获取项目阶段信息
            var ParentTasks = await UnitWork.Find<TaskMain>(u => u.ParentId == request.Id).OrderBy(b => b.CreateTime).ToListAsync();
            //4. 计算未开始、进行中、已完成任务数
            var taskStatus = AllTasks.GroupBy(t => t.TaskStatus)
                .Select(g => new TaskStatusData
                {
                    TaskStatus = g.Key,
                    Count = g.Count()
                }).ToList();
            var response = new ProjectDetailResponse
            {
                Project = project,
                BurnDownData = burnDownData,
                ParentTasks = ParentTasks,
                TaskStatus = taskStatus
            };
            //将结果封装成响应对象
            var result = new TableData();
            result.data = response;
            result.count = 1;
            return result;
        }

        /// <summary>
        /// 项目拆分
        /// </summary>
        /// <param name="obj"></param>
        public void SplitProject(AddOrUpdateTaskMainReq obj)
        {
            //var ownerNames = UnitWork.Find<User>(u => obj.OwnerList.Contains(u.Id)).Select(u => u.Name).ToList();
            //var ownerNames = _sugarClient.AsTenant().QueryableWithAttr<User>()
            //.Where(u => obj.OwnerList.Contains(u.Id))
            //.Select(u => u.Name).ToList();

            var topData = _sugarClient.AsTenant().QueryableWithAttr<TaskMain>()
                            .Where(e => e.Id == obj.ProjectId).First();

            List<string> ownerNames = GetUserNameByStrId(obj);


            var user = _auth.GetCurrentUser().User;
            var addObj = obj.MapTo<TaskMain>();
            addObj.ParentId = obj.Id;
            addObj.ProjectId = obj.ProjectId;
            addObj.ProjectInfo = obj.ProjectInfo;
            addObj.OwnerList = obj.OwnerList;
            addObj.OwnerNames = string.Join(",", ownerNames);
            addObj.TaskName = obj.TaskName;
            addObj.PlanStartTime = obj.PlanStartTime;
            addObj.PlanEndTime = obj.PlanEndTime;
            addObj.TaskContent = obj.TaskContent;
            //addObj.TaskLabel = obj.TaskLabel;
            addObj.TaskLabel = topData.TaskLabel; // 继承顶级节点的label
            addObj.TaskLevel = obj.TaskLevel;
            addObj.OrgId = obj.OrgId; //2026年2月11日10:24:30 
            //if (addObj.ProductNos == "System.Collections.Generic.List`1[System.String]")
            //{

            //}

            addObj.FilePath = obj.FilePath;
            addObj.Bak1 = obj.Bak1;
            addObj.Bak2 = obj.Bak2;
            addObj.Bak3 = obj.Bak3;
            addObj.Bak4 = obj.Bak4;
            //addObj.Bak5 = obj.Bak5;

            addObj.Id = Guid.NewGuid().ToString();
            addObj.GanttType = GanttType.任务; //项目;
            addObj.TaskStatus = ProjectStatus.未开始;
            addObj.Progress = obj.Progress ?? 0;
            addObj.CreateUser = user.Id;
            addObj.CreateTime = DateTime.Now;
            UnitWork.Add(addObj);
            //添加日志
            UnitWork.Add(new TaskLog
            {
                ProjectId = addObj.ProjectId,
                TaskId = addObj.Id,
                LogType =  "划分阶段",//TaskLogType.创建,
                LogContent = "【拆分】" + user.Name + $"拆分了项目{addObj.ProjectName}",
                CreateUser = user.Id,
                CreateTime = DateTime.Now
            });
            UnitWork.Save();
        }

        /// <summary>
        /// 项目分解
        /// </summary>
        /// <param name="obj"></param>
        public string DecompositionProject(AddOrUpdateTaskMainReq obj)
        {
            //var ownerNames = UnitWork.Find<User>(u => obj.OwnerList.Contains(u.Id)).Select(u => u.Name).ToList();
            List<string> ownerNames = GetUserNameByStrId(obj);
            var user = _auth.GetCurrentUser().User;
            var addObj = obj.MapTo<TaskMain>();
            addObj.ParentId = obj.Id;
            addObj.ProjectId = obj.ProjectId;
            addObj.ProjectInfo = obj.ProjectInfo;

            addObj.OwnerList = obj.OwnerList;
            addObj.AssistantList = obj.AssistantList;

            List<string> asNames =  GetAssistantNames(obj);

            addObj.AssistantNames = string.Join(",", asNames);

            addObj.OwnerNames = string.Join(",", ownerNames);
            addObj.TaskName = obj.TaskName;
            addObj.PlanStartTime = obj.PlanStartTime;
            addObj.PlanEndTime = obj.PlanEndTime;
            addObj.TaskContent = obj.TaskContent;
            addObj.CompletionStandard = obj.CompletionStandard;


            addObj.TaskLabel = obj.TaskLabel;

            if (string.IsNullOrWhiteSpace(obj.TaskLabel))
            {
                var dad_taskLabel = _sugarClient.AsTenant().QueryableWithAttr<TaskMain>()
                        .Where(e => e.Id == obj.ProjectId).Select(e => e.TaskLabel).First();
                addObj.TaskLabel = dad_taskLabel;
            }
            //addObj.TaskLevel = obj.TaskLevel;
            addObj.OrgId = obj.OrgId; //2026年2月3日15:11:34 
            if (addObj.ProductNos == "System.Collections.Generic.List`1[System.String]")
            {
                addObj.ProductNos = string.Empty;
            }
            if (addObj.ProductNames == "System.Collections.Generic.List`1[System.String]")
            {
                addObj.ProductNames = string.Empty;
            }
            addObj.FilePath = obj.FilePath;
            addObj.Bak1 = obj.Bak1;
            addObj.Bak2 = obj.Bak2;
            addObj.Bak3 = obj.Bak3;
            addObj.Bak4 = obj.Bak4;
            //addObj.Bak5 = obj.Bak5;

            addObj.Id = Guid.NewGuid().ToString();
            addObj.GanttType = GanttType.任务;
            addObj.TaskStatus = ProjectStatus.未开始;
            addObj.Progress = 0;
            addObj.IsDelete = false;
            addObj.CreateUser = user.Id;
            addObj.CreateTime = DateTime.Now;
            UnitWork.Add(addObj);
            //添加日志
            UnitWork.Add(new TaskLog
            {
                ProjectId = addObj.ProjectId,
                TaskId = addObj.Id,
                LogType = TaskLogType.创建,
                LogContent = "【创建】" + user.Name + $"分解了项目{addObj.ProjectName}",
                CreateUser = user.Id,
                CreateTime = DateTime.Now
            });
            UnitWork.Save();

            return addObj.Id;
        }

        private List<string> GetUserNameByStrId(AddOrUpdateTaskMainReq obj)
        {
            return _sugarClient.AsTenant().QueryableWithAttr<User>()
            .Where(u => obj.OwnerList.Contains(u.Id))
            .Select(u => u.Name).ToList();
        }

        private List<string> GetAssistantNames(AddOrUpdateTaskMainReq obj)
        {
            return _sugarClient.AsTenant().QueryableWithAttr<User>()
            .Where(u => obj.AssistantList.Contains(u.Id))
            .Select(u => u.Name).ToList();
        }

        private List<string> GetUserNameByStrIdEx(string strList)
        {
            return _sugarClient.AsTenant().QueryableWithAttr<User>()
            .Where(u => strList.Contains(u.Id))
            .Select(u => u.Name).ToList();
        }

        /// <summary>
        /// 获取指定项目的每日工作进展   ,改版 接口 2025年9月25日09:01:56
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public async Task<TableData> GetProjectDailyProgressAsync(QueryTaskLogListReq request)
        {
            if (request.NewMonth <= 0 || request.NewMonth > 12 )
            {
                request.Year = DateTime.Now.Year;
                request.NewMonth = DateTime.Now.Month;
                //throw new Exception("月份不正常");
            }
            //IQueryable<TaskDetails> query = UnitWork.Find<TaskDetails>(u => true);
            //if (!string.IsNullOrEmpty(request.ProjectId))
            //{
            //    // 表结构里面的 projectId 和 taskId 的值 有点混乱 
            //    query = query.Where(u => u.ProjectId == request.ProjectId  || u.TaskId == request.ProjectId);

            //    #region 2025年9月26日10:16:12 子节点的数据 在taskDetails的prjectId里面没有值 只有taskId有值
            //    //需要用taskId 找对应的projectId (taskmain表中) ，在判断是否有数据 有值才可以 
            //    #endregion
            //}


            List<string> strList = new List<string>();

            var rootData = await _sugarClient.Queryable<TaskMain>().Where(e=>e.IsDelete ==false)
                .Select(e => new TaskMain() 
                { 
                    Id =e.Id,
                    TaskName =e.TaskName,
                    ProductNos = e.ProductNos
                }).Where(e => e.Id == request.ProjectId).FirstAsync();

            var objs = await _sugarClient.Queryable<TaskDetails>()

                .WhereIF(!string.IsNullOrWhiteSpace(request.ProjectId), e => e.ProjectId == request.ProjectId || e.TaskId == request.ProjectId)
                .WhereIF(!string.IsNullOrWhiteSpace(request.JobNo), e => e.CreateUser == request.JobNo)
                .WhereIF(!string.IsNullOrWhiteSpace(request.TaskId), e => e.TaskId == request.TaskId)
                .WhereIF(request.StartTime.HasValue, e => e.CreateTime >= request.StartTime.Value)
                .WhereIF(request.EndTime.HasValue, e => e.CreateTime >= request.EndTime.Value)

                .Select(e => new TaskDetailResp()
                {
                    ProjectId = e.ProjectId,

                    TaskId = e.TaskId
                }, true)
                .OrderByDescending(e => e.CreateTime)
                .Mapper((item, cache) =>
                {
                    var dateStr = item.CreateTime.ToString("yyyy-MM-dd");
                    strList.Add(dateStr);

                    //if (item.CreateUser == "LY000146")
                    //{

                    //}
                    if (string.IsNullOrWhiteSpace(item.ProjectId) && !string.IsNullOrWhiteSpace(item.TaskId))
                    {
                        //var detailData = cache.Get(list =>
                        //{
                        //    var ids = list.Select(e => e.TaskId).Distinct().ToList();
                        //    return _sugarClient.Queryable<TaskMain>()
                                    
                        //});
                    }
                })
                .ToPageListAsync(request.page, request.limit);

  


            var listReturn = new List<TaskDetailResp>();
            #region 动态获取当前月份的天数
            int year = request.Year; //DateTime.Now.Year;

            int month = request.NewMonth; //DateTime.Now.Month;

            int daysInMonth = DateTime.DaysInMonth(year, month);
            var newDateList = GetMonthDates(year, month);

            for (int i = 0; i < newDateList.Count; i++)
            {
                var newItem = new TaskDetailResp()
                {
                    TeStatus = 0,
                    DayIndex = i+1,
                    ProductNos = rootData?.ProductNos,
                    WorkDate = newDateList[i]
                };

                //if (newItem.DayIndex == 25) //临时测试
                //{
                //    newItem.TeStatus = 1;
                //} //前端没毛病 2025年9月25日10:34:22 
                listReturn.Add(newItem);
            }
            #endregion

            if (objs.Count > 0)
            {

                foreach (var item in listReturn) //日历数据
                {
                    if (strList.Contains(item.WorkDate))
                    {
                        item.TeStatus = 1;
                    }
                    //else
                    //{
                    //    item.TeStatus = 1;
                    //}
                }


                return  new TableData
                {
                    data = listReturn,
                    count = listReturn.Count
                };

            }
            else
            {
                
                return  new TableData
                {
                    data = listReturn,
                    count = listReturn.Count
                };
            }

        }


        /// <summary>
        ///  获取指定项目的每日工作进展 ==> 增加MES SQL查询
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public async Task<TableData> NewGetProjectDailyProgressAsync(QueryTaskLogListReq request)
        {
            if (request.NewMonth <= 0 || request.NewMonth > 12)
            {
                request.Year = DateTime.Now.Year;
                request.NewMonth = DateTime.Now.Month;
            }

            List<string> strList = new List<string>();
            List<string> strTwoList = new List<string>();

            var productNos = new string[] { }; //产品编号  
            var chipMakingList = new List<string>();
            var rootData = await _sugarClient.Queryable<TaskMain>().Where(e => e.ParentId == "0" && e.IsDelete == false)
                .Select(e => new TaskMain()
                {
                    Id = e.Id,
                    TaskName = e.TaskName,
                    ChipMakingList = e.ChipMakingList, //
                    ProductNos = e.ProductNos
                })
                .Where(e => e.Id == request.ProjectId)
                .Mapper((item, cache) =>
                {
                    if (!string.IsNullOrWhiteSpace(item.ProductNos))
                    {
                        productNos = item.ProductNos.Split(',');
                    }
                    if (!string.IsNullOrWhiteSpace(item.ChipMakingList))
                    {
                        chipMakingList = item.ChipMakingList.Split(',').ToList();
                    }
                }
                )
                .FirstAsync();

            var objs = await _sugarClient.Queryable<TaskDetails>()
                .Where(e=>e.DataFrom == 0)
                .WhereIF(!string.IsNullOrWhiteSpace(request.ProjectId), e => e.ProjectId == request.ProjectId || e.TaskId == request.ProjectId)
                .WhereIF(!string.IsNullOrWhiteSpace(request.JobNo), e => e.CreateUser == request.JobNo)
                .WhereIF(!string.IsNullOrWhiteSpace(request.TaskId), e => e.TaskId == request.TaskId)
                .WhereIF(request.StartTime.HasValue, e => e.CreateTime >= request.StartTime.Value)
                .WhereIF(request.EndTime.HasValue, e => e.CreateTime >= request.EndTime.Value)

                .Select(e => new TaskDetailResp()
                {
                    ProjectId = e.ProjectId,

                    TaskId = e.TaskId
                }, true)
                .OrderByDescending(e => e.CreateTime)
                .Mapper((item, cache) =>
                {
                    var dateStr = item.CreateTime.ToString("yyyy-MM-dd");
                    strList.Add(dateStr);

                  
                })
                .ToPageListAsync(request.page, request.limit);



            #region MES逻辑

            // 流片负责人   2025年12月29日16:39:17   罗工要求更改 
            var mes_SQL = @"	SELECT
	        a.LOTNO AS LOTNO,
            a.ERFNO AS erfNo,
            a.PLMFILE AS plmFile,
            a.PLMSTATUS ,
	        a.opno AS opno,
	        a.MCLASSNO AS MCLASSNO,
	        c.opname AS opname,
	a.HOLDDESCRIPTION AS HOLDDESCRIPTION,
	
	a.DISPDESCRIPTION AS DISPDESCRIPTION,
	b.CREATOR,
	a.CREATEDATE

        FROM
	        MESPROD.TBLWIPERFBASIS a
	        LEFT JOIN MESPROD.TBLWIPLOTBASIS b ON a.LOTNO = b.BASELOTNO
            LEFT JOIN MESPROD.TBLWIPLOTBASIS d ON b.ORGLOTNO = d.BASELOTNO
	        LEFT JOIN MESPROD.TBLOPBASIS c ON c.opno = a.opno 
        WHERE
	        a.PRODUCTNO in (@productNos)  
	        AND d.CREATOR IN (@chipMakingList)    
	        AND a.ERFNO NOT LIKE '%_CQ%'
            AND a.MCLASSNO NOT LIKE '%研发%'  ";

            #region 2026年9月3日12:00:24  取消了 disRemarkList  processInvestigationReasons 这两个字段，因为发现在初始化甘特图时没用

            #endregion

       

            if (productNos.Length >0 && chipMakingList.Count > 0)
            {
                var mesDb = _sugarClient.AsTenant().GetConnection("MES");

                // 带参数
                var mesList = await mesDb.Ado.SqlQueryAsync<MesHoldDescriptionResp>(mes_SQL, new { productNos, chipMakingList });

                foreach (var item in mesList)  //需要结合现有接口的 teStatus状态 
                {
                    var s_day = item.CREATEDATE.ToString("yyyy-MM-dd");
                    if (!strTwoList.Contains(s_day))
                    {
                        strTwoList.Add(s_day);  
                    }
                    
                }
            }


            #endregion


            var listReturn = new List<TaskDetailResp>();
            #region 动态获取当前月份的天数
            int year = request.Year; //DateTime.Now.Year;

            int month = request.NewMonth; //DateTime.Now.Month;

            int daysInMonth = DateTime.DaysInMonth(year, month);
            var newDateList = GetMonthDates(year, month);

            for (int i = 0; i < newDateList.Count; i++) 
            {
                var newItem = new TaskDetailResp()
                {
                    TeStatus = 0,
                    DayIndex = i + 1,
                    ProductNos = rootData?.ProductNos,
                    WorkDate = newDateList[i]
                };

                //前端没毛病 2025年9月25日10:34:22 
                listReturn.Add(newItem);
            }
            #endregion

            if (objs.Count > 0)
            {

                foreach (var item in listReturn) //日历数据
                {
                    if (strList.Contains(item.WorkDate))
                    {
                        item.TeStatus = 1;  // JFET产品开发==》杨达cheng 
                    }

                    if (strTwoList.Contains(item.WorkDate))  // 2025年12月10日10:59:17 
                    {
                        item.MesStatus = 1;
                    }
                }
                return new TableData
                {
                    data = listReturn,
                    count = listReturn.Count
                };

            }
            else
            {

                return new TableData
                {
                    data = listReturn,
                    count = listReturn.Count
                };
            }

        }


        /// <summary>
        /// 点击甘特图=日历cell 右半边弹窗列表组件数据
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public async Task<TableData> GetHoldDescriptionList(QueryTaskLogListReq request)
        {
            List<string> strTwoList = new List<string>();
            var productNos = new string[] { }; //产品编号
            var chipMakingList = new List<string>();
            var rootData = await _sugarClient.Queryable<TaskMain>()
                .Select(e => new TaskMain()
                {
                    Id = e.Id,
                    TaskName = e.TaskName,
                    ChipMakingList = e.ChipMakingList, //
                    ProductNos = e.ProductNos,
                    ChipMakingNames = e.ChipMakingNames
                })
                .Where(e => e.Id == request.ProjectId)
                .Mapper((item, cache) =>
                {
                    if (!string.IsNullOrWhiteSpace(item.ProductNos))
                    {
                        productNos = item.ProductNos.Split(',');
                    }
                    if (!string.IsNullOrWhiteSpace(item.ChipMakingList))
                    {
                        chipMakingList = item.ChipMakingList.Split(',').ToList();
                    }
                }
                )
                .FirstAsync();

            string nowToday = DateTime.Now.ToString("yyyy-MM-dd");
            if (request.StartTime.HasValue)
            {
                //nowToday = "2025-12-02"; // 强制指定【无区域依赖】的格式（推荐 适配所有系统），
                DateTime dt = new DateTime(request.StartTime.Value.Year, request.StartTime.Value.Month, request.StartTime.Value.Day);

                nowToday = dt.ToString("yyyy-MM-dd" ,System.Globalization.CultureInfo.InvariantCulture);
            }
            #region MES逻辑

            // 流片负责人  2025年12月29日16:41:07  更新
            var mes_SQL = @"	SELECT
	        a.LOTNO AS LOTNO,
	        a.opno AS opno,
            a.ERFNO AS erfNo,
             a.PLMFILE AS plmFile,
            a.PLMSTATUS ,
	        a.MCLASSNO AS MCLASSNO,
	        c.opname AS opname,
	        a.HOLDDESCRIPTION AS HOLDDESCRIPTION,
	        (
	        SELECT
		        LISTAGG ( TO_CHAR( DBMS_LOB.SUBSTR( d2.DESCRIPTION, 1000, 1 ) ), ', ' ) WITHIN GROUP ( ORDER BY d2.LOTSERIAL ) 
	        FROM
		        MESPROD.TBLWIPERFHOLDREASON d2 
	        WHERE
		        d2.ERFNO = a.ERFNO 
	        ) AS processInvestigationReasons , 
	        a.DISPDESCRIPTION AS DISPDESCRIPTION,
	        b.CREATOR,
	        a.CREATEDATE,
	        (
	        SELECT
		        LISTAGG ( TO_CHAR( DBMS_LOB.SUBSTR( d2.C_DISREMARK, 1000, 1 ) ), ', ' ) WITHIN GROUP ( ORDER BY d2.LOTSERIAL ) 
	        FROM
		        MESPROD.TBLWIPERFHOLDREASON d2 
	        WHERE
		        d2.ERFNO = a.ERFNO 
	        ) AS disRemarkList 
        FROM
	        MESPROD.TBLWIPERFBASIS a
	        LEFT JOIN MESPROD.TBLWIPLOTBASIS b ON a.LOTNO = b.BASELOTNO
            LEFT JOIN MESPROD.TBLWIPLOTBASIS d ON b.ORGLOTNO = d.BASELOTNO
	        LEFT JOIN MESPROD.TBLOPBASIS c ON c.opno = a.opno 
        WHERE
	        a.PRODUCTNO in (@productNos)  
	        AND d.CREATOR IN (@chipMakingList)    
	        AND a.CREATEDATE >= TRUNC(TO_DATE(@nowToday,'YYYY-MM-DD')) 
            AND a.CREATEDATE < TRUNC(TO_DATE(@nowToday,'YYYY-MM-DD')) + 1
	        AND a.ERFNO NOT LIKE '%_CQ%'
            AND a.MCLASSNO NOT LIKE '%研发%'  ";



            var listReturn = new List<MesHoldDescriptionResp>();
            if (productNos.Length > 0 && chipMakingList.Count > 0)
            {
                var mesDb = _sugarClient.AsTenant().GetConnection("MES");
                 listReturn = await mesDb.Ado.SqlQueryAsync<MesHoldDescriptionResp>(mes_SQL, new { productNos, chipMakingList, nowToday });
                foreach (var item in listReturn)  //需要结合现有接口的 teStatus状态 
                {
                    item.CREATOR = rootData?.ChipMakingNames;
                    item.projectId = request.ProjectId;
                    var isStatus = IsWithinTwoDays(DateTime.Now, item.CREATEDATE);
                    if (!isStatus && string.IsNullOrWhiteSpace(item.plmStatus))
                    {
                        item.plmStatus = "3";//  可不上传附件
                    }
                }
            }
            #endregion
            return new TableData
            {
                data = listReturn,
                count = listReturn.Count
            };

   

        }


        /// <summary>
        /// 根据异常单号更新PLM附件
        /// </summary>
        /// <param name="updateErfNoUpdateItem"></param>
        /// <returns></returns>
        public async Task<bool> UpdatePlmFileByErfNo(UpdateErfNoUpdateItem  updateErfNoUpdateItem)
        {
            var mesDb = _sugarClient.AsTenant().GetConnection("MES");
            var newPLM_FileStr = string.Empty;
            //异常单报告附件 审批通过逻辑 (只更新MES的异常单表的状态 不更新附件逻辑)
            if (updateErfNoUpdateItem.plmStatus == "2" && !string.IsNullOrWhiteSpace(updateErfNoUpdateItem.erfNo))
            {
                var twoSql = @$"update MESPROD.TBLWIPERFBASIS  set   PLMSTATUS = '{updateErfNoUpdateItem.plmStatus}'  where  ERFNO ='{updateErfNoUpdateItem.erfNo}' ";
                var twoResult = await mesDb.Ado.ExecuteCommandAsync(twoSql);
                if (twoResult > 0) return true;
                else return false;
            }

            //免除上传逻辑
            if (string.IsNullOrWhiteSpace(updateErfNoUpdateItem.plmFile) && !string.IsNullOrWhiteSpace(updateErfNoUpdateItem.plmStatus))
            {
                var shortSql = @$"update MESPROD.TBLWIPERFBASIS  set   PLMSTATUS = '1'  where  ERFNO ='{updateErfNoUpdateItem.erfNo}' ";
                var shortResult = await mesDb.Ado.ExecuteCommandAsync(shortSql);

                if (shortResult > 0)
                {
                    return true;
                }
                else
                {
                    return false;
                }

            }
            else
            {
                newPLM_FileStr = updateErfNoUpdateItem.plmFile;
            }

            var getCurrentData = await _sugarClient.AsTenant().QueryableWithAttr<TBLWIPERFBASIS>()
                .Where(e =>e.ERFNO == updateErfNoUpdateItem.erfNo)
                .FirstAsync();

            if (getCurrentData == null)
            {
                throw new Exception("当前异常单编号查询不到MES DATABASE的对应数据!");
            }

           

            if ( !string.IsNullOrWhiteSpace(getCurrentData.PLMFILE))  
            {
                var current_Files = getCurrentData.PLMFILE;
                if (current_Files.Contains("fileName"))
                {
                    // 把已有的上传附件 先解构出来
                    var file_Data = JsonConvert.DeserializeObject<List<CommonFileItem>>(current_Files); // SPC

                    // 把新上传的附件给一起udpate
                    if (!string.IsNullOrWhiteSpace(updateErfNoUpdateItem.plmFile))
                    {
                        var thisNewFile_List = JsonConvert.DeserializeObject<List<CommonFileItem>>(updateErfNoUpdateItem.plmFile);
                        if (thisNewFile_List.Count > 0)
                        {
                            file_Data.AddRange(thisNewFile_List);
                            newPLM_FileStr = JsonConvert.SerializeObject(file_Data); // 新的附件Str
                        }
                    }
                }
            }

            //if (string.IsNullOrWhiteSpace(getCurrentData.PLMSTATUS) )
            //{
            //    newPLM_FileStr = updateErfNoUpdateItem.plmFile;
            //}

            // 这样的话 更新完附件之后  哪怕只有一个  它这个ERFNO(异常单号的)附件都是至少有一个的
            //var updateSql = @$"update MESPROD.TBLWIPERFBASIS  set   PLMSTATUS = '1',PLMFILE ='{updateErfNoUpdateItem.plmFile}' where  ERFNO ='{updateErfNoUpdateItem.erfNo}' ";

            //  PLMSTATUS = '1', 上传文件后 不需要更改这个状态
            if (string.IsNullOrWhiteSpace(updateErfNoUpdateItem.erfNo))
            {
                throw new Exception("异常单编号不能为空");
            }
            if (string.IsNullOrWhiteSpace(newPLM_FileStr))
            {
                throw new Exception("上传附件不能为空");
            }
            var updateSql = @$"update MESPROD.TBLWIPERFBASIS  set  PLMFILE ='{newPLM_FileStr}' where  ERFNO ='{updateErfNoUpdateItem.erfNo}' ";
            var executeResult = await mesDb.Ado.ExecuteCommandAsync(updateSql);

            if (executeResult > 0)
            {
                return true;
            }

            return false;
        }


        /// <summary>
        /// 取消免除上传
        /// </summary>
        /// <param name="updateErfNoUpdateItem"></param>
        /// <returns></returns>
        public async Task<bool> CancelPlmFileByErfNo(UpdateErfNoUpdateItem updateErfNoUpdateItem)
        {
            var mesDb = _sugarClient.AsTenant().GetConnection("MES");
            //免除上传逻辑
            if (string.IsNullOrWhiteSpace(updateErfNoUpdateItem.plmFile) )
            {
                var shortSql = @$"update MESPROD.TBLWIPERFBASIS  set   PLMSTATUS = ''  where  ERFNO ='{updateErfNoUpdateItem.erfNo}' ";
                var shortResult = await mesDb.Ado.ExecuteCommandAsync(shortSql);

                if (shortResult > 0)
                {
                    return true;
                }
                else
                {
                    return false;
                }

            }

            return false;
        }
        /// <summary>
        /// 异常单总数  （好像就是把GetHoldDescriptionList里面传入的某天时间给去掉了？）
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public async Task<TableData> GetAbnoramlOrdersList(QueryTaskLogListReq request)
        {
            List<string> strTwoList = new List<string>();
            var productNos = new string[] { }; //产品编号
            var chipMakingList = new List<string>();
            var rootData = await _sugarClient.Queryable<TaskMain>()
                .Select(e => new TaskMain()
                {
                    Id = e.Id,
                    TaskName = e.TaskName,
                    ChipMakingList = e.ChipMakingList, //
                    ProductNos = e.ProductNos,
                    ChipMakingNames = e.ChipMakingNames
                })
                .Where(e => e.Id == request.ProjectId)
                .Mapper((item, cache) =>
                {
                    if (!string.IsNullOrWhiteSpace(item.ProductNos))
                    {
                        productNos = item.ProductNos.Split(',');
                    }
                    if (!string.IsNullOrWhiteSpace(item.ChipMakingList))
                    {
                        chipMakingList = item.ChipMakingList.Split(',').ToList();
                    }
                }
                )
                .FirstAsync();

            #region MES逻辑  2026年1月23日16:29:48  增加PLMSTATUS
            var mes_SQL = @"	SELECT
	        a.LOTNO AS LOTNO,
            a.ERFNO AS erfNo,
            a.PLMFILE AS plmFile,
            a.PLMSTATUS ,
	        a.opno AS opno,
	        a.MCLASSNO AS MCLASSNO,
	        c.opname AS opname,
	        a.HOLDDESCRIPTION AS HOLDDESCRIPTION,
	        (
	        SELECT
		        LISTAGG ( TO_CHAR( DBMS_LOB.SUBSTR( d2.DESCRIPTION, 1000, 1 ) ), ', ' ) WITHIN GROUP ( ORDER BY d2.LOTSERIAL ) 
	        FROM
		        MESPROD.TBLWIPERFHOLDREASON d2 
	        WHERE
		        d2.ERFNO = a.ERFNO 
	        ) AS processInvestigationReasons , 
	        a.DISPDESCRIPTION AS DISPDESCRIPTION,
	        b.CREATOR,
	        a.CREATEDATE,
	        (
	        SELECT
		        LISTAGG ( TO_CHAR( DBMS_LOB.SUBSTR( d2.C_DISREMARK, 1000, 1 ) ), ', ' ) WITHIN GROUP ( ORDER BY d2.LOTSERIAL ) 
	        FROM
		        MESPROD.TBLWIPERFHOLDREASON d2 
	        WHERE
		        d2.ERFNO = a.ERFNO 
	        ) AS disRemarkList 
        FROM
	        MESPROD.TBLWIPERFBASIS a
	        LEFT JOIN MESPROD.TBLWIPLOTBASIS b ON a.LOTNO = b.BASELOTNO
            LEFT JOIN MESPROD.TBLWIPLOTBASIS d ON b.ORGLOTNO = d.BASELOTNO
	        LEFT JOIN MESPROD.TBLOPBASIS c ON c.opno = a.opno 
        WHERE
	        a.PRODUCTNO in (@productNos)  
	        AND d.CREATOR IN (@chipMakingList)    
	        AND a.ERFNO NOT LIKE '%_CQ%'
            AND a.MCLASSNO NOT LIKE '%研发%'  ";

            if (request.ReportType == 4)
            {
                mes_SQL += @"    and a.PLMFILE LIKE '%file%'  ";
            }

            mes_SQL += @"      order by a.CREATEDATE desc ";

            //plmstatus字段为空且CREATEDATE只有两天内的显示免除上传报告按钮  2026年1月23日16:46:46 
            // 那就把PLMFILE字段 赋值为file ,OR 把plmstatus设置为 1.
            var listReturn = new List<MesHoldDescriptionResp>();
            if (productNos.Length > 0 && chipMakingList.Count > 0)
            {
                var mesDb = _sugarClient.AsTenant().GetConnection("MES");
                listReturn = await mesDb.Ado.SqlQueryAsync<MesHoldDescriptionResp>(mes_SQL, new { productNos, chipMakingList });
                foreach (var item in listReturn)  
                {
                    item.CREATOR = rootData?.ChipMakingNames;
                    item.projectId = request.ProjectId;
                    // 2026年1月23日16:48:27  在这里 根据当前时间 与创建时间对比 是否在两天内，是则免除前端报告上传按钮 否则显示

                    // 2026年1月26日10:08:51 
                    var isStatus = IsWithinTwoDays(DateTime.Now,item.CREATEDATE);
                    if (!isStatus  && string.IsNullOrWhiteSpace(item.plmStatus))
                    {
                        item.plmStatus = "3";//  可不上传附件
                    }
                }
            }
            #endregion
            return new TableData
            {
                data = listReturn,
                count = listReturn.Count
            };



        }


        /// <summary>
        /// 判断两个时间的差值是否在两天（48小时）内
        /// </summary>
        /// <param name="time1">第一个时间</param>
        /// <param name="time2">第二个时间</param>
        /// <returns>差值≤2天返回true，否则返回false</returns>
        public static bool IsWithinTwoDays(DateTime time1, DateTime time2)
        {
            // 计算两个时间的差值（TimeSpan），取绝对值避免时间顺序影响
            TimeSpan timeDiff = TimeSpan.FromTicks(Math.Abs((time1 - time2).Ticks));

            // 判断总天数是否≤2（TotalDays是小数，比如1.5表示1天12小时，也符合条件）
            return timeDiff.TotalDays <= 2;
        }


        /// <summary>
        /// 判断两个可空时间的差值是否在两天内（处理null值）
        /// </summary>
        /// <param name="time1">第一个可空时间</param>
        /// <param name="time2">第二个可空时间</param>
        /// <returns>
        /// 1. 两个时间都不为null且差值≤2天 → true
        /// 2. 任意一个时间为null → false
        /// 3. 差值>2天 → false
        /// </returns>
        public static bool IsWithinTwoDays(DateTime? time1, DateTime? time2)
        {
            // 先判断是否有null值，有则直接返回false
            if (!time1.HasValue || !time2.HasValue)
            {
                return false;
            }

            // 调用基础版逻辑
            return IsWithinTwoDays(time1.Value, time2.Value);
        }


        #region 1021-加班版
        public async Task<TableData> Get1021_ProjectDailyDetail(QueryTaskLogListReq request)
        {
            // 应该是要改这里 taskDetail 和 taskMain去做 连表查询
            //IQueryable<TaskDetails> query = UnitWork.Find<TaskDetails>(u => true);
            if (!string.IsNullOrEmpty(request.Owner))  // 负责人  ==>对应创建人
            {
                // . 把用户名称 转换为工号
                //query = query.Where(u => u.OwnerNames.Contains(request.Owner));
                request.Owner = await _sugarClient.AsTenant().QueryableWithAttr<User>()
                     .Where(e => e.Name == request.Owner)
                     .Select(e => e.Account)
                     .FirstAsync();
            }

            var listSearchStr = new List<string>();
            if (!string.IsNullOrEmpty(request.ManagerNames)) // 管理负责人
            {
                // 默认取当前月的时间
                //query = query.Where(u => u.ManagerNames.Contains(request.ManagerNames));

                //找到管理负责人项目对应的负责人
                var oneData = await _sugarClient.Queryable<TaskMain>()
                                .Where(e => e.ParentId == "0" && e.ManagerNames.Contains(request.ManagerNames) && e.IsDelete ==false)
                                .Where(e => !string.IsNullOrWhiteSpace(e.OwnerList))
                                .Select(e => e.OwnerList)
                                .Mapper((item ,cache) =>
                                {
                                    string[] str = item.Split(',');
                                    foreach (var itemStr in str)
                                    {
                                        if (!listSearchStr.Contains(itemStr))
                                        {
                                            listSearchStr.Add(itemStr);
                                        }
                        
                                    }
                                })
                                .ToListAsync();
                if (oneData.Count ==0  || listSearchStr.Count ==0)
                {
                   return new TableData
                    {
                        data = new List<TaskDetails>(),
                        count = 0
                    };
                   
                }
            }

            var list_Process = new List<string>();
            if (request.DepartmentType == 0)
            {
                 list_Process = await _sugarClient.AsTenant().QueryableWithAttr<TaskMain>()
                                .Where(e => e.ParentId == "0" && e.TaskLabel.Contains("工艺"))
                                .Select(e => e.ProjectId).ToListAsync();
            }
            else if (request.DepartmentType == 1)
            {
                list_Process = await _sugarClient.AsTenant().QueryableWithAttr<TaskMain>()
                       .Where(e => e.ParentId == "0" && !e.TaskLabel.Contains("工艺")) //非工艺项目
                       .Select(e => e.ProjectId).ToListAsync();
            }

                var query = _sugarClient.Queryable<TaskDetails>()
                        .Where(e => e.DataFrom == 0)
                        .WhereIF(!string.IsNullOrWhiteSpace(request.ProjectId), e => e.ProjectId == request.ProjectId)
                        .WhereIF(!string.IsNullOrWhiteSpace(request.JobNo), e => e.CreateUser == request.JobNo)
                        .WhereIF(!string.IsNullOrWhiteSpace(request.TaskId), e => e.TaskId == request.TaskId)
                        .WhereIF(request.StartTime.HasValue, u => u.CreateTime >= request.StartTime.Value)
                        .WhereIF(request.EndTime.HasValue, u => u.CreateTime <= request.EndTime.Value)
                        .WhereIF(!string.IsNullOrWhiteSpace(request.Owner), e => e.CreateUser == request.Owner)
                        .WhereIF(listSearchStr.Count > 0, e => listSearchStr.Contains(e.CreateUser))
                        //增加taskId处理，任务审批时只会看到当前任务的不同日期的工作汇报数据，无需区分工艺&&研发&&电源 2026年7月2日10:02:03 
                        .WhereIF(list_Process.Count > 0  && string.IsNullOrWhiteSpace(request.TaskId) , e => list_Process.Contains(e.ProjectId))
                         //.WhereIF(!string.IsNullOrWhiteSpace(request.Owner), e => e.CreateUser =
                         .Mapper((item, cache) =>
                         {
                             //if (item.FilePath.Contains())
                             //{

                             //}

                             if (!string.IsNullOrWhiteSpace(item.FilePath))
                             {
                                 //item.FilePath = item.FilePath.Replace(".xls", ".xlsx");
                                 item.FilePath = Regex.Replace(item.FilePath, @"\.xls(?![a-zA-Z])", ".xlsx", RegexOptions.IgnoreCase);
                             }
                         });


            RefAsync<int> totalNumber = 0;
            var taskDetails_List = await query.OrderByDescending(u => u.CreateTime)

                                .ToPageListAsync(request.page, request.limit, totalNumber);

            var listReturn = new List<TaskDetailResp>();

            if (taskDetails_List.Count > 0)
            {
                var userIds = taskDetails_List.Select(e => e.CreateUser).Distinct().ToList();

                var userData = await _sugarClient.AsTenant().QueryableWithAttr<User>()
                     .Where(e => userIds.Contains(e.Id))
                    .Select(e => new User()
                    {
                        Id = e.Id,
                        Name = e.Name,
                    })
                    .ToListAsync();

                var ids = taskDetails_List.Select(e => e.TaskId).Distinct().ToList();

                // 主表逻辑 
                //var mainData = await UnitWork.Find<TaskMain>(u => ids.Contains(u.Id)).ToListAsync();
                var mainData = await _sugarClient
                            .Queryable<TaskMain>()
                            .Where(u => ids.Contains(u.Id) && u.IsDelete ==false)
                            .Mapper((item, cache) =>
                            {

                            })
                            .ToListAsync();

                // 只拿根节点数据
                var rootTaskData = await _sugarClient
                            .Queryable<TaskMain>()
                            .Where(u => u.ParentId == "0" && u.IsDelete ==false)
                            .Select( e => new TaskMain()
                            {
                                Id = e.Id,
                                TaskName = e.TaskName,
                                ChipMakingNames = e.ChipMakingNames,
                                ProductNos = e.ProductNos
                            })
                            .ToListAsync();


                var strFix = "[{\"content\":\"\",\"files\":[],\"fileList\":[]}]";// this string is useful
                foreach (var item in taskDetails_List)
                {
                    var newItem = item.MapTo<TaskDetailResp>();

                    #region 查询递归顶级节点
                    //var parents = await _sugarClient.Queryable<TaskMain>().ToParentListAsync(it => it.ParentId, item.TaskId); //自动向上递归

                    //var topTask = parents.OrderBy(e => e.ParentId).FirstOrDefault(e => e.ParentId == "0");
                    var topTask = rootTaskData.FirstOrDefault(e => e.Id == item.ProjectId);
                    newItem.TopTaskName = topTask?.TaskName;
                    newItem.ProductNos = topTask?.ProductNos;
                    #endregion
                    var iNewObj = mainData.Where(e => e.Id == item.TaskId).FirstOrDefault();
                    if (iNewObj == null)  // 解决 2025-1021 上午11点遇到的 未将对象引用到实例化的问题
                    {
                        continue;
                    }
                    newItem.TaskName = mainData.Where(e => e.Id == item.TaskId).FirstOrDefault().TaskName;

                    newItem.OwnerNames = iNewObj.OwnerNames;
                    newItem.ChipMakingNames = topTask?.ChipMakingNames; //2025年11月28日10:59:17 流片负责人
                    newItem.taskStatus = iNewObj.TaskStatus;
                    newItem.Sort = iNewObj.Sort;
                    newItem.PlanEndTime = iNewObj.PlanEndTime;
                    newItem.PlanStartTime = iNewObj.PlanStartTime;
                    newItem.CreateUser = userData.FirstOrDefault(e => e.Id == item.CreateUser)?.Name;


                    if (newItem.ProblemsAndPlansToBeMade == strFix) newItem.ProblemsAndPlansToBeMade = string.Empty;

                    listReturn.Add(newItem);
                }

                return new TableData
                {
                    data = listReturn.OrderByDescending(e=>e.CreateTime).ToList(),
                    count = listReturn.Count
                };
            }

            var result = new TableData
            {
                data = taskDetails_List, 
                count = taskDetails_List.Count
            };
            return result;
        }
        #endregion

        /// <summary>
        /// 2026年9月22日18:56:01  获取APQP List
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public async Task<TableData> GetProjectAPQPList(QueryTaskLogListReq request)
        {
            if (!string.IsNullOrEmpty(request.Owner))  // 负责人  ==>对应创建人
            {
                request.Owner = await _sugarClient.AsTenant().QueryableWithAttr<User>()
                     .Where(e => e.Name == request.Owner)
                     .Select(e => e.Account)
                     .FirstAsync();
            }

            var listSearchStr = new List<string>();
            if (!string.IsNullOrEmpty(request.ManagerNames)) // 管理负责人
            {
                //找到管理负责人项目对应的负责人
                var oneData = await _sugarClient.Queryable<TaskMain>()
                                .Where(e => e.ParentId == "0" && e.ManagerNames.Contains(request.ManagerNames) && e.IsDelete == false)
                                .Where(e => !string.IsNullOrWhiteSpace(e.OwnerList))
                                .Select(e => e.OwnerList)
                                .Mapper((item, cache) =>
                                {
                                    string[] str = item.Split(',');
                                    foreach (var itemStr in str)
                                    {
                                        if (!listSearchStr.Contains(itemStr))
                                        {
                                            listSearchStr.Add(itemStr);
                                        }

                                    }
                                })
                                .ToListAsync();
                if (oneData.Count == 0 || listSearchStr.Count == 0)
                {
                    return new TableData
                    {
                        data = new List<TaskDetails>(),
                        count = 0
                    };

                }
            }

            //var list_Process = new List<string>();
            //if (request.DepartmentType == 0)
            //{
            //    list_Process = await _sugarClient.AsTenant().QueryableWithAttr<TaskMain>()
            //                   .Where(e => e.ParentId == "0" && e.TaskLabel.Contains("工艺"))
            //                   .Select(e => e.ProjectId).ToListAsync();
            //}
            //else if (request.DepartmentType == 1)
            //{
            //    list_Process = await _sugarClient.AsTenant().QueryableWithAttr<TaskMain>()
            //           .Where(e => e.ParentId == "0" && !e.TaskLabel.Contains("工艺")) //非工艺项目
            //           .Select(e => e.ProjectId).ToListAsync();
            //}

            var query = _sugarClient.Queryable<TaskDetails>()
                    .Where(e => e.DataFrom == 0  && e.Progress >= 99 && e.ProjectId == request.ProjectId)
                    //.WhereIF(!string.IsNullOrWhiteSpace(request.ProjectId), e => )
                    .WhereIF(!string.IsNullOrWhiteSpace(request.JobNo), e => e.CreateUser == request.JobNo)
                    .WhereIF(!string.IsNullOrWhiteSpace(request.TaskId), e => e.TaskId == request.TaskId)
                    //.WhereIF(request.StartTime.HasValue, e => e.CreateTime >= request.StartTime.Value)
                    //.WhereIF(request.EndTime.HasValue, e => e.CreateTime <= request.EndTime.Value)
                    .WhereIF(!string.IsNullOrWhiteSpace(request.Owner), e => e.CreateUser == request.Owner)
                    .WhereIF(listSearchStr.Count > 0, e => listSearchStr.Contains(e.CreateUser))
                    //增加taskId处理，任务审批时只会看到当前任务的不同日期的工作汇报数据，无需区分工艺&&研发&&电源 2026年7月2日10:02:03 
                    //.WhereIF(list_Process.Count > 0 && string.IsNullOrWhiteSpace(request.TaskId), e => list_Process.Contains(e.ProjectId))
                    .Select(it => new 
                    {
                        Id = it.Id,
                        ProjectId = it.ProjectId,
                        TaskId = it.TaskId,
                        CreateTime = it.CreateTime,
                        CreateUser = it.CreateUser,
                        Progress = it.Progress,
                        JobContent = it.JobContent,
                        FilePath = it.FilePath,
                        WorkingHoursOfToday = it.WorkingHoursOfToday,
                        ProductFlowState = it.ProductFlowState,
                        ProblemsAndPlansToBeMade = it.ProblemsAndPlansToBeMade,
                        TodaySummary = it.TodaySummary,
                        IsTaskList = it.IsTaskList,
                        MesInfomationList = it.MesInfomationList,
                        OtherDeptReportFile = it.OtherDeptReportFile,
                        PersonReportFile = it.PersonReportFile,
                        ReDeptReportFile = it.ReDeptReportFile,
                        DataFrom = it.DataFrom,
                        rn = SqlFunc.RowNumber(SqlFunc.Desc(it.CreateTime), it.TaskId)
                    }).MergeTable() // 把子查询变成临时表 ， 才能继续筛选
                    .Where(it => it.rn == 1)
                    .Select(it => new TaskDetails()
                    {
                        Id = it.Id,
                        ProjectId = it.ProjectId,
                        TaskId = it.TaskId,
                        CreateTime = it.CreateTime,
                        CreateUser = it.CreateUser,
                        Progress = it.Progress,
                        JobContent = it.JobContent,
                        FilePath = it.FilePath,
                        WorkingHoursOfToday = it.WorkingHoursOfToday,
                        ProductFlowState = it.ProductFlowState,
                        ProblemsAndPlansToBeMade = it.ProblemsAndPlansToBeMade,
                        TodaySummary = it.TodaySummary,
                        IsTaskList = it.IsTaskList,
                        MesInfomationList = it.MesInfomationList,
                        OtherDeptReportFile = it.OtherDeptReportFile,
                        PersonReportFile = it.PersonReportFile,
                        ReDeptReportFile = it.ReDeptReportFile,
                        DataFrom = it.DataFrom
                    })
                    .OrderBy(it => it.CreateTime,OrderByType.Desc)
                                //.WhereIF(!string.IsNullOrWhiteSpace(request.Owner), e => e.CreateUser =
                                //.Mapper((item, cache) =>
                                //{

                                //})
                                //.GroupBy(e => e.TaskId)
                                ;


            RefAsync<int> totalNumber = 0;
            var taskDetails_List = await
                               //query.OrderByDescending(e => e.CreateTime)
                               query.ToPageListAsync(request.page, request.limit, totalNumber);

            var listReturn = new List<TaskDetailResp>();

            if (taskDetails_List.Count > 0)
            {
                var userIds = taskDetails_List.Select(e => e.CreateUser).Distinct().ToList();

                var userData = await _sugarClient.AsTenant().QueryableWithAttr<User>()
                     .Where(e => userIds.Contains(e.Id))
                    .Select(e => new User()
                    {
                        Id = e.Id,
                        Name = e.Name,
                    })
                    .ToListAsync();

                var ids = taskDetails_List.Select(e => e.TaskId).Distinct().ToList();

                var mainData = await _sugarClient
                            .Queryable<TaskMain>()
                            .Where(u => ids.Contains(u.Id) && u.IsDelete == false)
                            .Mapper((item, cache) =>
                            {

                            })
                            .ToListAsync();

                // 只拿根节点数据
                var rootTaskData = await _sugarClient
                            .Queryable<TaskMain>()
                            .Where(u => u.ParentId == "0" && u.IsDelete == false)
                            .Select(e => new TaskMain()
                            {
                                Id = e.Id,
                                TaskName = e.TaskName,
                                ChipMakingNames = e.ChipMakingNames,
                                ProductNos = e.ProductNos
                            })
                            .ToListAsync();


                var strFix = "[{\"content\":\"\",\"files\":[],\"fileList\":[]}]";// this string is useful
                foreach (var item in taskDetails_List)
                {
                    var newItem = item.MapTo<TaskDetailResp>();

                    #region 查询递归顶级节点

                    var topTask = rootTaskData.FirstOrDefault(e => e.Id == item.ProjectId);
                    newItem.TopTaskName = topTask?.TaskName;
                    newItem.ProductNos = topTask?.ProductNos;
                    #endregion
                    var iNewObj = mainData.Where(e => e.Id == item.TaskId).FirstOrDefault();
                    if (iNewObj == null)  // 解决 2025-1021 上午11点遇到的 未将对象引用到实例化的问题
                    {
                        continue;
                    }
                    newItem.TaskName = mainData.Where(e => e.Id == item.TaskId).FirstOrDefault().TaskName;

                    newItem.OwnerNames = iNewObj.OwnerNames;
                    newItem.ChipMakingNames = topTask?.ChipMakingNames; //2025年11月28日10:59:17 流片负责人
                    newItem.taskStatus = iNewObj.TaskStatus;
                    newItem.Sort = iNewObj.Sort;
                    newItem.PlanEndTime = iNewObj.PlanEndTime;
                    newItem.PlanStartTime = iNewObj.PlanStartTime;
                    newItem.CreateUser = userData.FirstOrDefault(e => e.Id == item.CreateUser)?.Name;


                    if (newItem.ProblemsAndPlansToBeMade == strFix) newItem.ProblemsAndPlansToBeMade = string.Empty;

                    listReturn.Add(newItem);
                }

                return new TableData
                {
                    data = listReturn.OrderByDescending(e => e.CreateTime).ToList(),
                    count = listReturn.Count
                };
            }

            var result = new TableData
            {
                data = taskDetails_List,
                count = taskDetails_List.Count
            };
            return result;
        }

        public async Task<TableData> GetRemainingHours(QueryTaskLogListReq request)
        {
            var returnData = new TableData();
            var user = _auth.GetCurrentUser().User;
            decimal rust_Result = await _sugarClient.AsTenant().QueryableWithAttr<TaskDetails>()
                                        .Where(e => e.CreateUser == user.Id  && e.DataFrom != 2)
                                        .Where(e => e.CreateTime.Date == DateTime.Now.Date)
                                        //.Select(e=> e.WorkingHoursOfToday)
                                        .SumAsync(e=> e.WorkingHoursOfToday);

            //decimal rust_ResultOA = await _sugarClient.AsTenant().QueryableWithAttr<TaskDetails_oa>()
            //                .Where(e => e.CreateUser == user.Id)
            //                .Where(e => e.CreateTime.Date == DateTime.Now.Date)
            //                .SumAsync(e => e.WorkingHoursOfToday);

            returnData.data = 8 - rust_Result; //+ rust_ResultOA;
            return returnData;
        }

        #region MyRegion
        /// <summary>
        /// 把外层的数据 和 详情的数据 分开接口  这样绝对会快
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public async Task<TableData> GetAllCalendarList(QueryTaskLogListReq request)
        {
            if (!string.IsNullOrEmpty(request.Owner))  // 负责人  ==>对应创建人
            {
                request.Owner = await _sugarClient.AsTenant().QueryableWithAttr<User>()
                     .Where(e => e.Name == request.Owner)
                     .Select(e => e.Account)
                     .FirstAsync();
            }

            var listSearchStr = new List<string>();
            if (!string.IsNullOrEmpty(request.ManagerNames)) // 管理负责人
            {
                var oneData = await _sugarClient.Queryable<TaskMain>()
                                .Where(e => e.ParentId == "0" && e.ManagerNames.Contains(request.ManagerNames) && e.IsDelete == false)
                                .Where(e => !string.IsNullOrWhiteSpace(e.OwnerList))
                                .WhereIF(!string.IsNullOrWhiteSpace(request.OrgId) , e=>e.OrgId == request.OrgId)
                                .Select(e => e.OwnerList)
                                .Mapper((item, cache) =>
                                {
                                    string[] str = item.Split(',');
                                    foreach (var itemStr in str)
                                    {
                                        if (!listSearchStr.Contains(itemStr))
                                        {
                                            listSearchStr.Add(itemStr);
                                        }

                                    }
                                })
                                .ToListAsync();
                if (oneData.Count == 0 || listSearchStr.Count == 0)
                {
                    return new TableData
                    {
                        data = new List<TaskDetails>(),
                        count = 0
                    };
                }
            }


            var list_Process = new List<string>();
            if (request.DepartmentType == 0)
            {
                list_Process = await _sugarClient.AsTenant().QueryableWithAttr<TaskMain>()
                               .Where(e => e.ParentId == "0" && e.TaskLabel.Contains("工艺"))
                               .Select(e => e.ProjectId).ToListAsync();
            }
            else if (request.DepartmentType == 1)
            {
                list_Process = await _sugarClient.AsTenant().QueryableWithAttr<TaskMain>()
                       .Where(e => e.ParentId == "0" && !e.TaskLabel.Contains("工艺")) //非工艺项目
                       //.WhereIF(request.OrgId =="XRX" ,e =>e.TaskLabel.Contains("电源"))
                       //.WhereIF(request.OrgId == "LYTK", e => !e.TaskLabel.Contains("电源"))//待定！
                       .Select(e => e.ProjectId).ToListAsync();
            }


            //if (request.OrgId == "LYTK")
            //{

            //}
            //else
            //{

            //}

                var listReturn = new List<TaskDetailResp>();
            var query = _sugarClient.Queryable<TaskDetails>()
                // 这个表没有建ORGID ,
                    .Where(e => e.DataFrom == 0)
                    .WhereIF(!string.IsNullOrWhiteSpace(request.ProjectId), e => e.ProjectId == request.ProjectId)
                    .WhereIF(!string.IsNullOrWhiteSpace(request.JobNo), e => e.CreateUser == request.JobNo)
                    .WhereIF(!string.IsNullOrWhiteSpace(request.TaskId), e => e.TaskId == request.TaskId)
                    .WhereIF(request.StartTime.HasValue, u => u.CreateTime >= request.StartTime.Value)
                    .WhereIF(request.EndTime.HasValue, u => u.CreateTime <= request.EndTime.Value)
                    .WhereIF(!string.IsNullOrWhiteSpace(request.Owner), e => e.CreateUser == request.Owner)
                    .WhereIF(listSearchStr.Count > 0, e => listSearchStr.Contains(e.CreateUser))
                       .WhereIF(list_Process.Count > 0, e => list_Process.Contains(e.ProjectId))
            #region 解决  "Out of sort memory, consider increasing server sort buffer size"   2025年12月30日09:01:24 
                    .Select(e => new TaskDetails()
                    {
                        Id = e.Id,
                        TaskId = e.TaskId,
                        CreateUser = e.CreateUser,
                        CreateTime = e.CreateTime,
                        JobContent = e.JobContent,
                        Progress = e.Progress,
                    }); 
                 // 用主子表的逻辑 去拆分 多个text字段类型 。
                #endregion
            //.WhereIF(!string.IsNullOrWhiteSpace(request.Owner), e => e.CreateUser =

            //.Mapper((item, cache) =>
            //{

            //});


            RefAsync<int> totalNumber = 0;
            //request.limit = 1000;
            request.limit = 1600;
            var taskDetails_List = await query.OrderByDescending(u => u.CreateTime)

                                .ToPageListAsync(request.page, request.limit, totalNumber);


          

            if (taskDetails_List.Count > 0)
            {
                var userIds = taskDetails_List.Select(e => e.CreateUser).Distinct().ToList();

                var userData = await _sugarClient.AsTenant().QueryableWithAttr<User>()
                     .Where(e => userIds.Contains(e.Id))
                    .Select(e => new User()
                    {
                        Id = e.Id,
                        Name = e.Name,
                    })
                    .ToListAsync();

                var ids = taskDetails_List.Select(e => e.TaskId).Distinct().ToList();

                // 主表逻辑 
                //var mainData = await UnitWork.Find<TaskMain>(u => ids.Contains(u.Id)).ToListAsync();
                var mainData = await _sugarClient
                            .Queryable<TaskMain>()
                            .Where(u => ids.Contains(u.Id))
                            .WhereIF(!string.IsNullOrWhiteSpace(request.OrgId), u => u.OrgId == request.OrgId)
                            //.Mapper((item, cache) =>
                            //{

                            //})
                            .ToListAsync();


                foreach (var item in taskDetails_List)
                {
                    //var newItem = item.MapTo<TaskDetailResp>();
                    var newItem = new TaskDetailResp()
                    {
                        JobContent = item.JobContent,
                        CreateTime = item.CreateTime,
                        Progress = item.Progress
                    };
                    #region 查询递归顶级节点

                    //var topTask = rootTaskData.FirstOrDefault(e => e.Id == item.ProjectId);
                    //newItem.TopTaskName = topTask?.TaskName;
                    //newItem.ProductNos = topTask?.ProductNos;
                    #endregion
                    var iNewObj = mainData.Where(e => e.Id == item.TaskId).FirstOrDefault();
                    if (iNewObj == null)  // 解决 2025-1021 上午11点遇到的 未将对象引用到实例化的问题
                    {
                        continue;
                    }
                    
                    newItem.CreateUser = userData.FirstOrDefault(e => e.Id == item.CreateUser)?.Name;

                    listReturn.Add(newItem);
                }

                return new TableData
                {
                    data = listReturn.OrderByDescending(e => e.CreateTime).ToList(),
                    count = listReturn.Count
                };

            }

            var result = new TableData
            {
                data = taskDetails_List, // 不能只返回
                count = taskDetails_List.Count
            };
            return result;
        }
        #endregion


        public List<string> GetMonthDates(int year,int month)
        {
            int days = DateTime.DaysInMonth(year, month);

            var data = Enumerable.Range(1, days).Select(day => new DateTime(year, month, day).ToString("yyyy-MM-dd")).ToList();

            return data;
        }

        //public async Task<TableData> GetTaskReportByType(QueryTaskLogListReq request)
        //{

        //}
        /// <summary>
        /// 
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public async Task<TableData> GetTaskReportByType(QueryTaskLogListReq request)
        {
            var returnData = new TableData();

            var projectName = await _sugarClient.AsTenant().QueryableWithAttr<TaskMain>()
               .Where(e => e.Id == request.ProjectId).Select(e => e.TaskName).FirstAsync();
            if (request.ReportType == 1)
            {
                returnData.data = await _sugarClient.AsTenant().QueryableWithAttr<TaskDetails>()
               .Where(e => e.ProjectId == request.ProjectId && !string.IsNullOrWhiteSpace(e.OtherDeptReportFile))
               .Select(e => new TaskReportResp() 
               { 
                    Id = e.Id,
                    OtherDeptReportFile =e.OtherDeptReportFile,
                    CreateTime= e.CreateTime,
                    TaskId = e.TaskId,
                    CreateUser = e.CreateUser
               })
               .Mapper( (item ,cache) =>
               {
                   NewMethod(item, cache, projectName, request.ReportType);
               })
               .ToListAsync();
            }

            else if (request.ReportType == 2)
            {
                returnData.data = await _sugarClient.AsTenant().QueryableWithAttr<TaskDetails>()
               .Where(e => e.ProjectId == request.ProjectId && !string.IsNullOrWhiteSpace(e.ReDeptReportFile))
               .Select(e => new TaskReportResp()
               {
                   Id = e.Id,
                   ReDeptReportFile = e.ReDeptReportFile,
                   CreateTime = e.CreateTime,
                   TaskId = e.TaskId,
                   CreateUser = e.CreateUser
               })
                .Mapper((item, cache) =>
                {
                    NewMethod(item, cache, projectName, request.ReportType);
                })
               .ToListAsync();      
            }

            else if (request.ReportType == 3)
            {
                returnData.data = await _sugarClient.AsTenant().QueryableWithAttr<TaskDetails>()
                      .Where(e => e.ProjectId == request.ProjectId && !string.IsNullOrWhiteSpace(e.PersonReportFile))
                       .Select(e => new TaskReportResp()
                       {
                           Id = e.Id,
                           PersonReportFile = e.PersonReportFile,
                           CreateTime = e.CreateTime,
                           TaskId = e.TaskId,
                           CreateUser = e.CreateUser
                       })
                         .Mapper((item, cache) =>
                         {
                             NewMethod(item, cache, projectName, request.ReportType);
                         })
                       .ToListAsync();
            }
       
            return returnData;
        }

        private void NewMethod(TaskReportResp item, MapperCache<TaskReportResp> cache, string projectName,int reType)
        {
            item.topTaskName = projectName;
            item.ReportType = reType;
            var taskData = cache.Get(list =>
            {
                var ids = list.Select(e => e.TaskId).Distinct().ToList();
                return _sugarClient.AsTenant().QueryableWithAttr<TaskMain>()
                         .Where(x => ids.Contains(x.Id))
                         .Select(x => new
                         {
                             Id = x.Id,
                             taskName = x.TaskName
                         }).ToList();
            });

            var userData = cache.Get(list =>
            {
                var ids = list.Select(e => e.CreateUser).Distinct().ToList();
                return _sugarClient.AsTenant().QueryableWithAttr<User>()
                         .Where(x => ids.Contains(x.Id))
                         .Select(x => new
                         {
                             Id = x.Id,
                             Name = x.Name
                         }).ToList();
            });

            item.TaskName = taskData.FirstOrDefault(e => e.Id == item.TaskId)?.taskName;

            item.CreateUser = userData.FirstOrDefault(e => e.Id == item.CreateUser)?.Name;
        }

        /// <summary>
        /// 2025年12月17日17:42:15   ==> 2025年12月26日14:34:08  V2版本(  新增OA逻辑）
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public async Task<TableData> GetMesGanttList(QueryTaskLogListReq request)
        {
            List<string> strTwoList = new List<string>();
            var productNos = new string[] { }; //产品编号
            var chipMakingList = new List<string>(); // 流片负责人

            var one = 0;
            var two = 0;
            var three = 0;

            #region 罗工说不要了 
            //var listOthers = new List<string>();
            //listOthers.Add("其他部门报告");
            //listOthers.Add("研发部门报告");
            //listOthers.Add("个人撰写报告");
            //var oneReturn = 0; // 报告总数  与OA的报告表联查  formReport
            //foreach (var item in listOthers)
            //{
            //    var fourReturnData = await _sugarClient.AsTenant().QueryableWithAttr<FormReport>()
            //    .Where(e => e.ProjectId == request.ProjectId && e.CategoryName == item) // DeleteMark 目前这个删除字段并没有用到。
            //    .Select(e => new FormReport()
            //    {
            //        ProjectId = e.ProjectId,
            //        CategoryName = e.CategoryName,
            //        FlowInstanceId = e.FlowInstanceId
            //    })
            //    .Mapper((item, cache) =>
            //    {
            //        oneReturn = cache.Get(list =>
            //        {
            //            var ids = list.Select(e => e.FlowInstanceId).Distinct().ToList();
            //            return _sugarClient.AsTenant().QueryableWithAttr<FlowInstance>()

            //                    .Where(x => ids.Contains(x.Id) && x.IsFinish == 1) // IsFinish =4 表示驳回状态下
            //                    .Count();

            //        });

            //        if (item.CategoryName == "其他部门报告")
            //        {
            //            one = oneReturn;
            //        }
            //        else if (item.CategoryName == "研发部门报告")
            //        {
            //            two = oneReturn;
            //        }
            //        else if (item.CategoryName == "个人撰写报告")
            //        {
            //            three = oneReturn;
            //        }

            //    })
            //    .ToListAsync();

            //} 
            #endregion


            var detailCount = await _sugarClient.Queryable<TaskDetails>().Where(e => e.ProjectId == request.ProjectId)
                .Select(e => new TaskDetails()
                {
                    TaskId = e.TaskId,
                    OtherDeptReportFile = e.OtherDeptReportFile,
                    PersonReportFile = e.PersonReportFile,
                    ReDeptReportFile = e.ReDeptReportFile,
                    Progress = e.Progress,//2026年9月20日18:01:29 
                    CreateTime = e.CreateTime
                })
                .Mapper((item, cache) =>
                {
                    if (!string.IsNullOrWhiteSpace(item.OtherDeptReportFile)) // 其他部门报告
                    {
                        one++;
                    }

                    if (!string.IsNullOrWhiteSpace(item.ReDeptReportFile))  // 研发部门报告
                    {
                        two++;
                    }

                    if (!string.IsNullOrWhiteSpace(item.PersonReportFile)) // 个人撰写报告
                    {
                        three++;
                    }
                })
                .ToListAsync();

            var groupBy_Zero_Data = detailCount
                .Where(e=>e.Progress >98)
                .GroupBy(e => e.TaskId).Count();


            var rootData = await _sugarClient.Queryable<TaskMain>()
                .Select(e => new TaskMain()
                {
                    Id = e.Id,
                    ChipMakingList = e.ChipMakingList, //
                    ProductNos = e.ProductNos,
                })
                .Where(e => e.Id == request.ProjectId)
                .Mapper((item, cache) =>
                {
                    if (!string.IsNullOrWhiteSpace(item.ProductNos))
                    {
                        productNos = item.ProductNos.Split(',');
                    }
                    if (!string.IsNullOrWhiteSpace(item.ChipMakingList))
                    {
                        chipMakingList = item.ChipMakingList.Split(',').ToList();
                    }
                }
                )
                .FirstAsync();


            #region MES逻辑

            #region 异常单总数

            var mesNO_ONE_SQL = @"	
            SELECT
             COUNT( DISTINCT a.ERFNO ) AS exceptionCount 
            FROM
             MESPROD.TBLWIPERFBASIS a
             LEFT JOIN MESPROD.TBLWIPLOTBASIS b ON b.BASELOTNO = a.LOTNO
             LEFT JOIN MESPROD.TBLWIPLOTBASIS c ON b.ORGLOTNO = c.BASELOTNO 
            WHERE
             a.PRODUCTNO IN (@productNos) 
             AND c.CREATOR IN (@chipMakingList)   
             AND a.ERFNO NOT LIKE '%_CQ%' 
             AND a.MCLASSNO NOT LIKE '%研发%'
              ";
            #endregion

            // 批次总数
            var mesNO_TWO_SQL = @"		
                SELECT
                 COUNT( DISTINCT a.ORGLOTNO ) AS 批次总数 
                FROM
                 MESPROD.TBLWIPLOTBASIS a
                 LEFT JOIN MESPROD.TBLWIPLOTBASIS b ON b.BASELOTNO = a.ORGLOTNO 
                WHERE
                 b.CREATOR IN  (@chipMakingList) 
                 AND b.PRODUCTNO IN (@productNos) 
                              ";

            #region 异常单--报告数量(附件) 

            //这里要增加 PLM的项目ID 
            //var abnormalOrderCount = await _sugarClient.AsTenant().QueryableWithAttr<TBLWIPERFBASIS>()
            //                    //.Where(e => !string.IsNullOrWhiteSpace(e.PLMFILE)) 这个执行不到预期中的结果
            //                    .Where(e=>e.PLMFILE.Contains("file"))
            //                    .CountAsync();

            var abnormalSqlCount = @"	
            SELECT
             COUNT(*)
            FROM
             MESPROD.TBLWIPERFBASIS a
             LEFT JOIN MESPROD.TBLWIPLOTBASIS b ON b.BASELOTNO = a.LOTNO
             LEFT JOIN MESPROD.TBLWIPLOTBASIS c ON b.ORGLOTNO = c.BASELOTNO 
            WHERE
             a.PRODUCTNO IN (@productNos) 
             AND c.CREATOR IN (@chipMakingList)   
             AND a.ERFNO NOT LIKE '%_CQ%' 
             AND a.MCLASSNO NOT LIKE '%研发%'  and a.PLMFILE LIKE '%file%'
              ";
            #endregion
            // 总片数
            var mesNO_THREE_SQL = @"		

         SELECT
            SUM(b.INPUTQTY) AS 总片数
            FROM (
            SELECT DISTINCT ORGLOTNO
            FROM MESPROD.TBLWIPLOTBASIS
            ) a
            LEFT JOIN MESPROD.TBLWIPLOTBASIS b ON b.BASELOTNO = a.ORGLOTNO
            WHERE
            b.CREATOR IN  (@chipMakingList)
            AND b.PRODUCTNO IN (@productNos)
                              ";


            if (productNos.Length > 0 && chipMakingList.Count > 0)
            {
                var mesDb = _sugarClient.AsTenant().GetConnection("MES");
                var thisReturn = await mesDb.Ado.SqlQueryAsync<int>(mesNO_ONE_SQL, new { productNos, chipMakingList });
                var four = 0;
                var five = 0;
                var six = 0;
                if (thisReturn.Count > 0)
                {
                    four = thisReturn[0];
                }

                var twoThisReturn = await mesDb.Ado.SqlQueryAsync<int>(mesNO_TWO_SQL, new { productNos, chipMakingList });


                if (twoThisReturn.Count > 0)
                {
                    five = twoThisReturn[0];
                }

                var threeThisReturn = await mesDb.Ado.SqlQueryAsync<int>(mesNO_THREE_SQL, new { productNos, chipMakingList });

                if (threeThisReturn.Count > 0)
                {
                    six = threeThisReturn[0];
                }

                var sevenThisReturn = await mesDb.Ado.SqlQueryAsync<int>(abnormalSqlCount, new { productNos, chipMakingList });

                //if (sevenThisReturn.Count > 0)
                //{
                //    six = sevenThisReturn[0];
                //}

                return new TableData
                {
                    data = new
                    {
                        zeroCount = groupBy_Zero_Data,
                        oneCount = one,
                        twoCount = two,
                        threeCount = three,
                        fourCount = four,
                        fiveCount = five,
                        sixCount = six,
                        sevenCount = sevenThisReturn.Count > 0? sevenThisReturn[0]:0,
                    }
                };
            }

     
         
            #endregion
            return new TableData
            {
                data = new
                {
                    oneCount = one,
                    twoCount = two,
                    threeCount = three,
                    fourCount = 0,
                    fiveCount = 0,
                    sixCount = 0,
                    sevenCount = 0,
                }
            };



        }

        /// <summary>
        ///   复制项目这里  提交报参数错误  应该是负责人的传参数问题。
        /// </summary>
        /// <param name="request"></param>
        public void CopyProject(CopyProjectReq request)
        {
            // 获取原项目
            var originalProject = UnitWork.FirstOrDefault<TaskMain>(u => u.Id == request.ProjectId);
            if (originalProject == null)
            {
                throw new Exception("原项目不存在");
            }
            if (!request.PlanStartTime.HasValue)//|| !request.PlanEndTime.HasValue
            {
                throw new Exception("计划开始时间不能为空"); //和计划结束时间不能为空
            }

            if (request.PlanEndTime != null)
            {
                if (!request.PlanEndTime.HasValue)
                {
                    if (request.PlanStartTime.Value >= request.PlanEndTime.Value)
                    {
                        throw new Exception("计划开始时间必须小于计划结束时间");
                    }
                }
            }

            #region 更改 1030
            //旧的逻辑：根据负责人 ID 取找对应的名称。 ，但是这个前端传值有问题。
            //var ownerNames = _sugarClient.AsTenant().QueryableWithAttr<User>()
            //   .Where(u => request.OwnerList.Contains(u.Id))
            //   .Select(u => u.Name).ToList();

            var te_ownerName = request.ownerNames;
            var getOwnerListID = _sugarClient.AsTenant().QueryableWithAttr<User>()
               .Where(u => te_ownerName.Contains(u.Name))
               .Select(u => u.Account).ToList();

            //管理负责人
            var secIds = _sugarClient.AsTenant().QueryableWithAttr<User>()
               .Where(u => request.ManagerNames.Contains(u.Name))
               .Select(u => u.Account).ToList();

            //流片负责人
            var chipIds = _sugarClient.AsTenant().QueryableWithAttr<User>()
               .Where(u => request.ChipMakingNames.Contains(u.Name))
               .Select(u => u.Account).ToList();

            // 复制项目
            var newProject = originalProject.MapTo<TaskMain>();
            newProject.Id = Guid.NewGuid().ToString();
            newProject.ProjectId = newProject.Id;
            newProject.TaskName = request.ProjectName;
            newProject.PlanStartTime = request.PlanStartTime;
            newProject.Sort = originalProject.Sort;//排序 复制

            if (getOwnerListID.Count != 0)
            {
                newProject.OwnerList = string.Join(",", getOwnerListID);
            }
            if (request.ownerNames.Count != 0)
            {
                newProject.OwnerNames = string.Join(",", request.ownerNames);
            }

            if (secIds.Count != 0)
            {
                newProject.ManagerList = string.Join(",", secIds);
            }
            if (request.ManagerNames.Count != 0)
            {
                newProject.ManagerNames = string.Join(",", request.ManagerNames);
            }

            if (chipIds.Count != 0)
            {
                newProject.ChipMakingList = string.Join(",", chipIds);
            }

            if (request.ChipMakingNames != null)//2026年10月16日11:16:21  工艺项目复制报错 
            {
                if (request.ChipMakingNames.Count != 0)
                {
                    newProject.ChipMakingNames = string.Join(",", request.ChipMakingNames);
                }
            }

            #endregion


            //newProject.PlanEndTime = request.PlanEndTime;
            //newProject.PlanEndTime = originalProject.PlanEndTime;  //这里用旧项目的计划结束时间


            newProject.PlanEndTime = DateTimeCalculator.CalculateAndApplyOffset(originalProject.PlanStartTime, originalProject.PlanEndTime, request.PlanStartTime);// 
            newProject.CreateTime = DateTime.Now;
            newProject.ProjectInfo = request.ProjectInfo;
            newProject.CreateUser = _auth.GetCurrentUser().User.Id;
            newProject.ParentId = "0"; // 设置为顶级项目
            newProject.Progress = 0;  //复制后进度设置为0试试
            newProject.StartTime = null;
            newProject.EndTime = null;
            newProject.SubTime = null; //2026年9月30日16:42:58
            newProject.TaskStatus = "未开始";
            UnitWork.Add(newProject);

            // 递归复制所有子任务，并按比例调整时间
            CopyChildTasks(
                originalProject.Id,
                newProject.Id,
                newProject.Id,
                originalProject.PlanStartTime,
                originalProject.PlanEndTime,
                newProject.PlanStartTime,
                newProject.PlanEndTime,
                newProject.OwnerList,
                newProject.OwnerNames
            );
            UnitWork.Save();
        }

        /// <summary>
        /// 递归复制所有子任务，并按比例调整时间
        /// </summary>
        /// <param name="oldParentId">原父节点ID</param>
        /// <param name="newParentId">新父节点ID</param>
        /// <param name="newProjectId">新项目ID</param>
        /// <param name="oldRootStart">原项目计划开始时间</param>
        /// <param name="oldRootEnd">原项目计划结束时间</param>
        /// <param name="newRootStart">新项目计划开始时间</param>
        /// <param name="newRootEnd">新项目计划结束时间</param>
        private void CopyChildTasks(string oldParentId, string newParentId, string newProjectId,
            DateTime? oldRootStart, DateTime? oldRootEnd, DateTime? newRootStart, DateTime? newRootEnd, string ownerList, string ownerNames)
        {
            var childTasks = UnitWork.Find<TaskMain>(u => u.ParentId == oldParentId).ToList();
            foreach (TaskMain item in childTasks)
            {
                var newTask = item.MapTo<TaskMain>();
                var newTaskId = Guid.NewGuid().ToString();
                newTask.Id = newTaskId;
                newTask.ProjectId = newProjectId; // 关联到新项目
                newTask.ParentId = newParentId;   // 指向新父节点
                newTask.CreateTime = DateTime.Now;
                newTask.CreateUser = _auth.GetCurrentUser().User.Id;
                newTask.OwnerList = ownerList;
                newTask.OwnerNames = ownerNames;
                newTask.Sort = item.Sort;//排序
                newTask.Progress = 0;  //复制后进度设置为0试试
                newTask.StartTime = null;
                newTask.EndTime = null;
                newTask.PlanEndTime = item.PlanEndTime; //旧的时间本来就有
                newTask.SubTime = null;
                newTask.TaskStatus = "未开始";

                var subBeginTime = item.PlanStartTime;
                var parentBeginTime = oldRootStart;

                //方法 1：精确时间差
                //TimeSpan? diffValue = subBeginTime - parentBeginTime;

                // 1. 计算天数差
                //int? daysDiff = DateTimeCalculator.GetDaysDifference(start, end);
                //int? daysDiff = DateTimeCalculator.GetDaysDifference(parentBeginTime, subBeginTime);
                //Console.WriteLine($"天数差: {daysDiff ?? -1}"); // 输出: 9

                // 4. 完整流程：计算两个日期的时间差并应用到第三个日期
                DateTime? resultBeginCuIndexTime = DateTimeCalculator.CalculateAndApplyOffset(parentBeginTime, subBeginTime, newRootStart);//   subBeginTime -  parentBeginTime

                //var subEndTime = item.PlanEndTime;
                //var parentEndTime = oldRootEnd;
                //DateTime? endResultCuIndexTime = DateTimeCalculator.CalculateAndApplyOffset( subEndTime, parentEndTime, newRootEnd);
                //Console.WriteLine($"任务名称{item.TaskName}: {parentEndTime?.ToString("yyyy-MM-dd") ?? "null"}"); // 输出: 2023-03-10



                // 需求 复制项目的 计划结束时间可为空  ，那就是这里的逻辑有问题
                if (item.PlanStartTime.HasValue && item.PlanEndTime.HasValue && oldRootStart.HasValue && oldRootEnd.HasValue && newRootStart.HasValue) // && newRootEnd.HasValue
                {
                    newTask.PlanStartTime = resultBeginCuIndexTime;
                    //if (item.TaskName == "第一阶段  (计划和确定项目)")
                    //{
                    //    var debugFlag = false;

                    //    newTask.PlanEndTime = DateTimeCalculator.CalculateAndApplyOffset(item.PlanStartTime, item.PlanEndTime, resultBeginCuIndexTime);//
                    //}
                    //else
                    //{
                    newTask.PlanEndTime = DateTimeCalculator.CalculateAndApplyOffset(item.PlanStartTime, item.PlanEndTime, resultBeginCuIndexTime);//



                    // 子项目的计划开始时间 是， 等于 原（旧）项目的计划开始时间 与它的下级项目之间 开始日期（也就是计划开始时间的差值）。
                }
                else
                {
                    newTask.PlanStartTime = newRootStart;
                    newTask.PlanEndTime = newRootEnd;
                }

                UnitWork.Add(newTask);

                // 递归复制下一级
                CopyChildTasks(
                    item.Id,
                    newTaskId,
                    newProjectId,
                    oldRootStart,
                    oldRootEnd,
                    newRootStart,
                    newRootEnd,
                    ownerList,
                    ownerNames
                );
            }
        }

        #endregion



    }
}
