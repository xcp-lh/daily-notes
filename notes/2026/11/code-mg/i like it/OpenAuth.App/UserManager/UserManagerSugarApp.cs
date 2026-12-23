using Castle.Core.Internal;
using Infrastructure;
using Infrastructure.Extensions;
using Microsoft.Extensions.Caching.Memory;
using Microsoft.VisualStudio.TestPlatform.ObjectModel;
using Newtonsoft.Json;
using NUnit.Framework.Constraints;
using OpenAuth.App.Interface;
using OpenAuth.App.Request;
using OpenAuth.App.Response;
using OpenAuth.App.UserManager.Response;
using OpenAuth.Repository.Domain;
using SqlSugar;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace OpenAuth.App.UserManager
{
    public class UserManagerSugarApp : SqlSugarBaseApp<User>
    {
        private readonly IMemoryCache _memoryCache;

        public  const string userCacheStr = "cachaUserData";
        /// <summary>
        /// 能不能把的 ISqlSugarClient 无缝衔接到上面上去呢 
        /// </summary>
        /// <param name="client"></param>
        /// <param name="auth"></param>
        public UserManagerSugarApp(ISqlSugarClient client,

            IMemoryCache memoryCache,
            IAuth auth) : base(client, auth)
        {
            _memoryCache = memoryCache;
        }

        //public NormalAuthStrategy(ISqlSugarClient client, DbExtension dbExtension) : base(client, null)
        //{
        //    _dbExtension = dbExtension;
        //}

        public async Task<User> GetUserByAccountAsync(string userAccount)
        {
            //SugarClient.CodeFirst.InitTables<User, Role, SysOrg>();
            return await SugarClient.AsTenant().QueryableWithAttr<User>().FirstAsync(e => e.Account == userAccount);
        }


        public User GetUserByAccount(string userAccount)
        {
            return SugarClient.AsTenant().QueryableWithAttr<User>().First(e => e.Account == userAccount);
        }
        //获取所有组织机构 
        public async Task<List<OrgView>> GetAllOrgs()
        {
            return await SugarClient.AsTenant().QueryableWithAttr<SysOrg>()
                        .Select(u => new OrgView
                        {
                            Id = u.Id,
                            Name = u.Name,
                            ParentId = u.ParentId,
                            ChairmanId = u.ChairmanId
                        })
                        .ToListAsync();

            #region OLD
            //return UnitWork.Find<SysOrg>(null).Select(u => new OrgView
            //{
            //    Id = u.Id,
            //    Name = u.Name,
            //    ParentId = u.ParentId,
            //    ChairmanId = u.ChairmanId
            //}).ToList(); 
            #endregion
        }

        #region 增加缓存版 ：测试未通过  比如带条件查询
        ///// <summary>
        /////   || 也可以直接通过http请求掉OA的接口
        ///// </summary>
        ///// <param name="request"></param>
        ///// <returns></returns>
        //public async Task<TableData> Load(QueryUserListReq request)
        //{
        //    var loginContext = _auth.GetCurrentUser();
        //    if (loginContext == null)
        //    {
        //        throw new CommonException("登录已过期", Define.INVALID_TOKEN);
        //    }

        //    var initLimit = request.limit;
        //    #region MyRegion
        //    List<UserViewTemp> refdata = new List<UserViewTemp>();
        //    var value = _memoryCache.Get<string>(userCacheStr);
        //    //var value = "11";
        //    if (!string.IsNullOrWhiteSpace(value))
        //    {
        //        Console.WriteLine("原始 userCacheStr => " + value);
        //        Console.WriteLine("首字符 => " + value.FirstOrDefault());

        //        refdata = JsonConvert.DeserializeObject<List<UserViewTemp>>(value);
        //    }
        //    #endregion

        //    else
        //    {

        //        #region User  直接跟Relevance
        //        // 先查 t1 ,t2,t3 就能查出所有用户输  带t4 是页面上 存在根据部门查询用户 
        //        var userOrgs = SugarClient.AsTenant().QueryableWithAttr<User>() // 

        //          .Where(t1 => t1.Id != null)  // 这是必须的  ，不然会报 找不到fm的库的错 why  ,, 
        //                                       //.InnerJoin<User>((t1, t2) => t1.ParentId.Contains(t2.Id) && t1.Status == 0) // 直属上级，    left join 
        //             .InnerJoin<User>((t1, t2) => (t1.ParentId == null || t1.ParentId.Contains(t2.Id))) // 用 LeftJoin 才能保留 ParentId 为空的 t1
        //        .InnerJoin<Relevance>((t1, t2, t3) => t1.Id == t3.FirstId && t3.Key == Define.USERORG) // 关联表，FM库 left join 
        //        .InnerJoin<SysOrg>((t1, t2, t3, t4) => t3.SecondId == t4.Id) // 组织表， left join 
        //        .Where((t1, t2, t3, t4) => t1.Status == 0)
        //        .WhereIF(!string.IsNullOrWhiteSpace(request.key), (t1, t2) => t1.Name.Contains(request.key) || t1.Account.Contains(request.key))
        //        .WhereIF(!string.IsNullOrWhiteSpace(request.orgId), (t1, t2, t3, t4) => t3.Key == Define.USERORG && t4.Id == request.orgId)
        //        .Select((t1, t2, t3, t4) => new
        //        {
        //            t1.Account,
        //            t1.Name,
        //            t1.JobNo,
        //            t1.PositionName,
        //            t1.TitleName,
        //            t1.Pin,
        //            t1.Id,
        //            t1.Sex,
        //            t1.Status,
        //            t1.BizCode,
        //            t1.CreateId,
        //            t1.CreateTime,
        //            t1.TypeId,
        //            t1.InDate,
        //            t1.TypeName,
        //            t1.ParentId,
        //            t1.WorkTime,
        //            ParentName = t2.Name,
        //            t3.Key,
        //            t3.SecondId,
        //            OrgId = t4.Id,
        //            OrgName = t4.Name,
        //            OrganizationName = t4.ParentName
        //        });
        //        #endregion

        //        var data = await userOrgs.ToListAsync();
        //        var userViews = data.GroupBy(b => new { b.Account, b.OrgId })//工号分组 
        //            .Select(u => new UserViewTemp
        //            {
        //                Id = u.First().Id,
        //                Account = u.First().Account, //u.Key,
        //                Name = u.First().Name,
        //                JobNo = u.First().JobNo,
        //                PositionName = u.First().PositionName,
        //                TitleName = u.First().TitleName,
        //                InDate = u.First().InDate,
        //                Pin = u.First().Pin,
        //                WorkTime = u.First().WorkTime,
        //                ParentName = u.First().ParentName,
        //                Sex = u.First().Sex,
        //                Status = u.First().Status,
        //                ParentId = u.First().ParentId,
        //                CreateTime = u.First().CreateTime,
        //                CreateUser = u.First().CreateId,
        //                OrganizationIds = string.Join(",", u.Select(x => x.OrgId)),
        //                Organizations = string.Join(",", u.Select(x => x.OrgName)),
        //                OrganizationNames = string.Join(",", u.Select(x => x.OrganizationName))
        //            });

        //        request.limit = 600;
        //        if (!string.IsNullOrWhiteSpace(request.isSelectSort))
        //        {

        //            if (request.isSelectSort.Contains(","))
        //            {
        //                //request.limit = 30; 
        //            }
        //        }

        //        refdata = userViews.OrderBy(u => u.Name)
        //                .Skip((request.page - 1) * request.limit)
        //                .Take(request.limit)
        //                .ToList();
        //    }


        //    #region rewrite  or writing conversion
        //    var indexCount = 1;
        //    foreach (UserViewTemp userView in refdata)
        //    {
        //        indexCount++;
        //        if (userView.CreateUser == "00000000-0000-0000-0000-000000000000")
        //        {
        //            userView.CreateUser = "System";
        //        }
        //        if (!string.IsNullOrWhiteSpace(request.isSelectSort))
        //        {
        //            if (request.isSelectSort.Contains(userView.Account))
        //            {
        //                userView.Type = 1;
        //            }
        //            else
        //            {
        //                userView.Type = indexCount;
        //            }
        //        }

        //        if (userView.ParentName.IsNullOrEmpty() && !userView.ParentId.IsNullOrEmpty())
        //        {
        //            userView.ParentName = string.Join(",", userView.ParentId.Split(',').Select(GetParentname));
        //        }

        //        if (userView.ParentId.IsNullOrEmpty())
        //        {
        //            userView.ParentName = string.Empty;
        //        }

        //        if (!string.IsNullOrWhiteSpace(userView.OrganizationIds) && userView.OrganizationIds.Contains(","))
        //        {
        //            var distinctIds = userView.OrganizationIds
        //                .Split(',', StringSplitOptions.RemoveEmptyEntries)  // 按逗号分割并去掉空值
        //                .Select(id => id.Trim())                           // 去掉首尾空格
        //                .Where(id => !string.IsNullOrEmpty(id))            // 再次确保非空
        //                .Distinct()                                        // 去重
        //                .ToList();

        //            string newOrganizationIds = string.Join(",", distinctIds);

        //            // 赋值给新的变量
        //            userView.OrganizationIds = newOrganizationIds;
        //        }

        //        if (!string.IsNullOrWhiteSpace(userView.OrganizationNames) && userView.OrganizationNames.Contains(","))
        //        {
        //            var distinctIds = userView.OrganizationNames
        //                .Split(',', StringSplitOptions.RemoveEmptyEntries)  // 按逗号分割并去掉空值
        //                .Select(id => id.Trim())                           // 去掉首尾空格
        //                .Where(id => !string.IsNullOrEmpty(id))            // 再次确保非空
        //                .Distinct()                                        // 去重
        //                .ToList();

        //            string newOrganizationNames = string.Join(",", distinctIds);

        //            // 赋值给新的变量
        //            userView.OrganizationNames = newOrganizationNames;
        //        }

        //        if (!string.IsNullOrWhiteSpace(userView.Organizations) && userView.Organizations.Contains(","))
        //        {
        //            var distinctIds = userView.Organizations
        //                .Split(',', StringSplitOptions.RemoveEmptyEntries)  // 按逗号分割并去掉空值
        //                .Select(id => id.Trim())                           // 去掉首尾空格
        //                .Where(id => !string.IsNullOrEmpty(id))            // 再次确保非空
        //                .Distinct()                                        // 去重
        //                .ToList();

        //            string newOrganizations = string.Join(",", distinctIds);

        //            // 赋值给新的变量
        //            userView.Organizations = userView.OrganizationNames + " / " + newOrganizations;
        //        }
        //        else
        //        {
        //            userView.Organizations = userView.OrganizationNames + " / " + userView.Organizations;
        //        }

        //        //if(userView.Account == "BJ000001")
        //        //{
        //        //    userView.OrganizationIds = string.Empty;
        //        //}

        //        // SqlSugar 跨库查询角色
        //        //var roles = SugarClient.AsTenant().QueryableWithAttr<Relevance>()
        //        //    .LeftJoin<Role>((t1, t2) => t1.SecondId == t2.Id, "OA")
        //        //    .Where((t1, t2) => t1.FirstId == userView.Id && t1.Key == Define.USERROLE)
        //        //    .Select((t1, t2) => new { t2.Id, t2.Name })
        //        //    .ToList();

        //        var roles = SugarClient.AsTenant().QueryableWithAttr<Role>()
        //        .Where(t1 => t1.Id != null)
        //        .LeftJoin<Relevance>((t1, t2) => t2.SecondId == t1.Id)

        //        .Where((t1, t2) => t2.FirstId == userView.Id && t2.Key == Define.USERROLE)
        //        .Select((t1, t2) => new { t1.Id, t1.Name })
        //        .ToList();

        //        userView.RoleIds = string.Join(",", roles.Select(u => u.Id));
        //        userView.RoleNames = string.Join(",", roles.Select(u => u.Name));
        //    }
        //    #endregion


        //    #region 缓存至少600条用户   0909 1949
        //    var testStr = JsonConvert.SerializeObject(refdata);
        //    _memoryCache.Set(userCacheStr, testStr, TimeSpan.FromMinutes(480));//60* 8

        //    //_memoryCache.Set(userCacheStr, JsonConvert.SerializeObject(refdata), new MemoryCacheEntryOptions
        //    //{
        //    //    // 1. 绝对过期时间：缓存固定 5 分钟后失效
        //    //    AbsoluteExpirationRelativeToNow = TimeSpan.FromMinutes(480),

        //    //    // 2. 滑动过期时间：如果 2 分钟未访问，则缓存过期
        //    //    SlidingExpiration = TimeSpan.FromMinutes(10),

        //    //    // 3. 设置优先级（当内存不足时，优先被清理）
        //    //    Priority = CacheItemPriority.High
        //    //});
        //    #endregion
        //    //var deCount = userViews.Count();
        //    //var temData = refdata;
        //    return new TableData
        //    {
        //        count = refdata.Count(),
        //        //count = userViews.Count(),
        //        data = refdata.OrderBy(e => e.Type).Take(initLimit).ToList()
        //    };
        //} 
        #endregion
        /// <summary>
        ///   || 也可以直接通过http请求掉OA的接口
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public async Task<TableData> Load(QueryUserListReq request)
        {
            var loginContext = _auth.GetCurrentUser();
            if (loginContext == null)
            {
                throw new CommonException("登录已过期", Define.INVALID_TOKEN);
            }


            List<string> orgList = new List<string>();
            // 罗工说 那个部门有点问题：工艺部还有北京的工艺部也要算上  （生产，研发，质量，设备都是）
            if (request.orgId == "1dd15238-ae0f-4ab2-b395-3ee85182ede1") // 浏阳工艺开发部
            {
                orgList.Add(request.orgId);
                orgList.Add("d032887f-b1a4-44a4-a3ae-2dc3720c4066");// 北京的工艺开发
            }
            else if (request.orgId == "7bafaa58-3e1a-47f1-9b59-1c5b772a87fb")//工艺整合
            {
      
                orgList.Add("4da0b79c-de7d-4ed7-9dfa-1792fb0f1d9a");
                orgList.Add(request.orgId);
            }
            else if (request.orgId == "c26f1415-1c5b-493a-bdf5-216971708cd2")//生产
            {
                orgList.Add("db8d583e-c8dc-47c6-ad39-0dd70dbb1c7e");
                orgList.Add(request.orgId);
            }
            else if (request.orgId == "50a980f0-ff32-454c-a0ec-1f0e9ae8b0bf")//质量
            {
                orgList.Add("ba54f5b2-2782-4ab5-bc0c-bef9d6035f1c");
                orgList.Add(request.orgId);
            }
            else if (request.orgId == "9047fa7b-04ad-4be5-96f1-55ca0bf26a05")//设备
            {
                orgList.Add("c55bf4d7-89ce-4dda-86a2-a0f0395727b1");
                orgList.Add(request.orgId);
            }
            else if (request.orgId == "e243bce3-3d8e-4331-b5cf-52508b96b8b2")//研发
            {
                orgList.Add("56959cb2-31ce-4a70-9343-ab40416b5c7b");
                orgList.Add(request.orgId);
            }

            if (orgList.Count > 0)
            {
                request.limit = 130; // 为了让流程中可选到全部数据（目前部门最多人数为118）
            }

            #region User  直接跟Relevance
            // 先查 t1 ,t2,t3 就能查出所有用户输  带t4 是页面上 存在根据部门查询用户 
            var userOrgs = SugarClient.AsTenant().QueryableWithAttr<User>() // 

                  .Where(t1 => t1.Id != null)  // 这是必须的  ，不然会报 找不到fm的库的错 why  ,, 
                                               //.InnerJoin<User>((t1, t2) => t1.ParentId.Contains(t2.Id) && t1.Status == 0) // 直属上级，    left join 
                     .InnerJoin<User>((t1, t2) => (t1.ParentId == null || t1.ParentId.Contains(t2.Id))) // 用 LeftJoin 才能保留 ParentId 为空的 t1
                .InnerJoin<Relevance>((t1, t2, t3) => t1.Id == t3.FirstId && t3.Key == Define.USERORG) // 关联表，FM库 left join 
                .InnerJoin<SysOrg>((t1, t2, t3, t4) => t3.SecondId == t4.Id) // 组织表， left join 
                .Where((t1, t2, t3, t4) => t1.Status == 0)
                .WhereIF(!string.IsNullOrWhiteSpace(request.key), (t1, t2) => t1.Name.Contains(request.key) || t1.Account.Contains(request.key))
                .WhereIF(!string.IsNullOrWhiteSpace(request.orgId) && orgList.Count == 0, (t1, t2, t3, t4) => t3.Key == Define.USERORG && t4.Id == request.orgId)
                .WhereIF(orgList.Count > 0, (t1, t2, t3, t4) => t3.Key == Define.USERORG && orgList.Contains(t4.Id))
                .Select((t1, t2, t3, t4) => new
                {
                    t1.Account,
                    t1.Name,
                    t1.JobNo,
                    t1.PositionName,
                    t1.TitleName,
                    t1.Pin,
                    t1.Id,
                    t1.Sex,
                    t1.Status,
                    t1.BizCode,
                    t1.CreateId,
                    t1.CreateTime,
                    t1.TypeId,
                    t1.InDate,
                    t1.TypeName,
                    t1.ParentId,
                    t1.WorkTime,
                    ParentName = t2.Name,
                    t3.Key,
                    t3.SecondId,
                    OrgId = t4.Id,
                    OrgName = t4.Name,
                    OrganizationName = t4.ParentName
                });
            #endregion

            var data = await userOrgs.ToListAsync();
            //var userViews = data.GroupBy(b => new { b.Account, b.OrgId })//工号分组  ==>会导致有北京，浏阳 都有部门的数据 员工重复（其实工号是同一个）
            var userViews = data.GroupBy(b => new { b.Account})//工号分组 
    
                .Select(u => new UserView
                {
                    Id = u.First().Id,
                    Account = u.First().Account, //u.Key,
                    Name = u.First().Name,
                    JobNo = u.First().JobNo,
                    PositionName = u.First().PositionName,
                    TitleName = u.First().TitleName,
                    InDate = u.First().InDate,
                    Pin = u.First().Pin,
                    WorkTime = u.First().WorkTime,
                    ParentName = u.First().ParentName,
                    Sex = u.First().Sex,
                    Status = u.First().Status,
                    ParentId = u.First().ParentId,
                    CreateTime = u.First().CreateTime,
                    CreateUser = u.First().CreateId,
                    OrganizationIds = string.Join(",", u.Select(x => x.OrgId)),
                    Organizations = string.Join(",", u.Select(x => x.OrgName)),
                    OrganizationNames = string.Join(",", u.Select(x => x.OrganizationName))
                });
            var refdata = userViews
                .OrderBy(u => u.Name)
                .OrderByDescending(u => u.InDate)
                    .Skip((request.page - 1) * request.limit)
                    .Take(request.limit).ToList();



            #region rewrite  or writing conversion
            foreach (var userView in refdata)
            {
                if (userView.ParentName.IsNullOrEmpty() && !userView.ParentId.IsNullOrEmpty())
                {
                    userView.ParentName = string.Join(",", userView.ParentId.Split(',').Select(GetParentname));
                }

                if (userView.ParentId.IsNullOrEmpty())
                {
                    userView.ParentName = string.Empty;
                }

                if (!string.IsNullOrWhiteSpace(userView.OrganizationIds) && userView.OrganizationIds.Contains(","))
                {
                    var distinctIds = userView.OrganizationIds
                        .Split(',', StringSplitOptions.RemoveEmptyEntries)  // 按逗号分割并去掉空值
                        .Select(id => id.Trim())                           // 去掉首尾空格
                        .Where(id => !string.IsNullOrEmpty(id))            // 再次确保非空
                        .Distinct()                                        // 去重
                        .ToList();

                    string newOrganizationIds = string.Join(",", distinctIds);

                    // 赋值给新的变量
                    userView.OrganizationIds = newOrganizationIds;
                }

                if (!string.IsNullOrWhiteSpace(userView.OrganizationNames) && userView.OrganizationNames.Contains(","))
                {
                    var distinctIds = userView.OrganizationNames
                        .Split(',', StringSplitOptions.RemoveEmptyEntries)  // 按逗号分割并去掉空值
                        .Select(id => id.Trim())                           // 去掉首尾空格
                        .Where(id => !string.IsNullOrEmpty(id))            // 再次确保非空
                        .Distinct()                                        // 去重
                        .ToList();

                    string newOrganizationNames = string.Join(",", distinctIds);

                    // 赋值给新的变量
                    userView.OrganizationNames = newOrganizationNames;
                }

                if (!string.IsNullOrWhiteSpace(userView.Organizations) && userView.Organizations.Contains(","))
                {
                    var distinctIds = userView.Organizations
                        .Split(',', StringSplitOptions.RemoveEmptyEntries)  // 按逗号分割并去掉空值
                        .Select(id => id.Trim())                           // 去掉首尾空格
                        .Where(id => !string.IsNullOrEmpty(id))            // 再次确保非空
                        .Distinct()                                        // 去重
                        .ToList();

                    string newOrganizations = string.Join(",", distinctIds);

                    // 赋值给新的变量
                    userView.Organizations = userView.OrganizationNames + " / " + newOrganizations;
                }
                else
                {
                    userView.Organizations = userView.OrganizationNames + " / " + userView.Organizations;
                }

                var roles = SugarClient.AsTenant().QueryableWithAttr<Role>()
                .Where(t1 => t1.Id != null)
                .LeftJoin<Relevance>((t1, t2) => t2.SecondId == t1.Id)

                .Where((t1, t2) => t2.FirstId == userView.Id && t2.Key == Define.USERROLE)
                .Select((t1, t2) => new { t1.Id, t1.Name })
                .ToList();

                userView.RoleIds = string.Join(",", roles.Select(u => u.Id));
                userView.RoleNames = string.Join(",", roles.Select(u => u.Name));
            }
            #endregion

            //var deCount = userViews.Count();
            //var temData = refdata;
            return new TableData
            {
                count = userViews.Count(),
                data = refdata
            };
        }


       

        /// <summary>
        /// 获取用户的直属上级名称
        /// </summary>
        /// <param name="userid">用户ID</param>
        /// <returns></returns>
        public string GetParentname(string userid)
        {
            try
            {
                var result = SugarClient.AsTenant().QueryableWithAttr<User>()
                    .Where(t1 => t1.Id == userid)
                    .Select(t1 => t1.Name)
                   .First();
                if (result == null)
                {
                    return "";
                }
                return result;

            }
            catch (Exception ex)
            {
                throw new Exception("请检查直属上级名称！");

            }

        }

        /// <summary>
        /// 获取指定角色包含的用户列表  【用户表关联关系表】
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public async Task<TableData> LoadByRole(QueryUserListByRoleReq request)
        {
            var result = SugarClient.AsTenant().QueryableWithAttr<User>() // User 放在第一个 才能查OA的库 ，放在后面 会查不到  Relevance

                .Where(t1 => t1.Id != null)
                .InnerJoin<Relevance>((t1, t2) => t2.FirstId == t1.Id && t2.SecondId == request.roleId && t2.Key == Define.USERROLE)
                .Select((t1, t2) => new UserRoleOutputDto()
                {
                    Id = t1.Id,
                    Account = t1.Account,
                    BizCode = t1.BizCode,
                    CreateId = t1.CreateId,
                    CreateTime = t1.CreateTime,
                    JobNo = t1.JobNo,
                    Name = t1.Name,
                    ParentId = t1.ParentId,
                    Password = t1.Password,
                    Pin = t1.Pin,
                    Sex = t1.Sex,
                    Status = t1.Status,
                    TypeId = t1.TypeId,
                    TypeName = t1.TypeName,
                    WorkTime = t1.WorkTime,

                });
            //.ToListAsync();

            // 获取SQL语句
            //var sql = result.ToSql().Key; // .Key 是SQL，.Value是参数
            //Console.WriteLine(sql);      // 控制台输出

            // 或者
            //var sqlObj = result.ToSql();
            //Console.WriteLine(sqlObj.Key); // SQL
            //Console.WriteLine(string.Join(",", sqlObj.Value.Select(p => $"{p.ParameterName}={p.Value}"))); // 参数
            //var ss = string.Join(",", sqlObj.Value.Select(p => $"{p.ParameterName}={p.Value}"));

            return new TableData
            {
                count = await result.CountAsync(), //CountAsync(),
                data = await result.Skip((request.page - 1) * request.limit).Take(request.limit).ToListAsync()
            };
        }
    }
}
