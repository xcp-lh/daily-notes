// ***********************************************************************
// Assembly         : OpenAuth.App
// Author           : 李玉宝
// Created          : 06-06-2018
//
// Last Modified By : 李玉宝
// Last Modified On : 07-04-2018
// ***********************************************************************
// <copyright file="NormalAuthStrategy.cs" company="OpenAuth.App">
//     Copyright (c) http://www.openauth.net.cn. All rights reserved.
// </copyright>
// <summary>
// 普通用户授权策略
// </summary>
// ***********************************************************************


using System;
using System.Collections.Generic;
using System.Linq;
using Infrastructure;
using OpenAuth.App.Response;
using OpenAuth.Repository;
using OpenAuth.Repository.Domain;
using OpenAuth.Repository.Interface;
using SqlSugar;

namespace OpenAuth.App
{
    /// <summary>
    /// 普通用户授权策略
    /// </summary>
    public class NormalAuthStrategy : SqlSugarBaseApp<User>, IAuthStrategy
    {
        
        protected User _user;

        private List<string> _userRoleIds;    //用户角色GUID
        private DbExtension _dbExtension;

        public List<ModuleView> Modules
        {
            get {
                var moduleIds = SugarClient.AsTenant().QueryableWithAttr<Relevance>().Where(
                    u =>
                        (u.Key == Define.ROLEMODULE && _userRoleIds.Contains(u.FirstId))).Select(u => u.SecondId).ToList();




                var temId_List = new List<string>();
                //temId_List.Add("02b874fa-ccce-40b2-9918-d8448af8839d");//工时汇总, 暂时临时解决 放开所有人当前菜单权限问题
                //temId_List.Add("dd8414c9-a8e9-4463-b0e2-8888c9562981");
                //temId_List.Add("398f6762-9976-4b05-978c-5929d72a890d"); // 工艺开发项目申请
                //temId_List.Add("27fc992b-8df1-46ba-a069-99a8841740ef");// 停滞批次列表
                //temId_List.Add("ec73909b-98fe-4df8-8479-c6eb660805d7");// 工艺实验任务列表(树形))
                //temId_List.Add("66e53422-9494-4669-bfa4-bf024bd85b9e");//  COPY工作汇报
                //temId_List.Add("980bcfbc-ff71-4854-8460-61880d5e0afd");// 项目团队管理
                //temId_List.Add("2149df38-b52e-4cba-b448-0a5a56bc99f1");//团队维护
                //temId_List.Add("98e54c83-3d84-497f-996e-e824a88be4b5");//项目审批
                #region 产品工艺项目开发周期管理
                //temId_List.Add("987dbb1a-7d17-47b0-b0cb-2917091489dc");// 
                //temId_List.Add("1234992b-8df1-46ba-a069-99a8841740ef");// 
                //temId_List.Add("1d6a2cfa-a6f1-4182-8f62-708918398236");// 项目管理
                //temId_List.Add("412c0d17-b40d-4547-af7d-1fdc6490fac2"); // 甘特图

                //temId_List.Add("111c992b-8df1-46ba-a069-99a8841740ef");//全部队伍  工艺执行进度管理
                #endregion
                //temId_List.Add("9d654327-a7f9-4308-b45e-e68f8b6d4710"); //任务编辑这个页面 (不需要向所有人开放)

                //foreach (var item in temId_List)
                //{
                //    if (!moduleIds.Contains(item))
                //    {
                //        moduleIds.Add(item); //
                //    }

                //}
 
         


#if DEBUG
                //var temId_debug = "1ae54c83-3d84-497f-996e-e824a88be4b5"; // VXE-Table-Tree
                //if (!moduleIds.Contains(temId_debug))
                //{
                //    moduleIds.Add(temId_debug); //
                //}

#else


                                Console.WriteLine(  $"{DateTime.Now}==>发布模式下执行");

#endif

                var elementIds = GetElementIds();

                //var isFind = elementIds.Contains("98e54c83-3d84-497f-996e-e824a88be4b5");

                var accountResultStr = GetLytkOrXrxFlagByAccount();
                if (accountResultStr == "XRX" || string.IsNullOrWhiteSpace(accountResultStr))
                {
                    //|| accountResultStr.Contains("XRX") 取消兼容的情况。
                    //moduleIds.Remove("987dbb1a-7d17-47b0-b0cb-2917091489dc");
                    //moduleIds.Remove("1219d5bd-f910-49ea-80b7-a900d6a63467");//工艺申请
                    //moduleIds.Remove("ddb22199-be7e-468c-b06c-638ddaee11bd");// 工艺执行列表

                    //moduleIds.Remove("398f6762-9976-4b05-978c-5929d72a890d");// 工艺开发项目申请
                    //moduleIds.Remove("ec73909b-98fe-4df8-8479-c6eb660805d7");// 工艺实验任务列表(树形))
                    //moduleIds.Remove("b524b259-e1cf-480e-bd25-bf6eca81b066");
                    //moduleIds.Remove("377f6762-9976-4b05-978c-5929d72a890d");// 工艺开发实验
                    //moduleIds.Remove("73bc0ae1-a792-42c5-9b95-8f9c8f8f7bb0"); // 工艺开发项目申请
                    //moduleIds.Remove("ddb22199-be7e-468c-b06c-638ddaee11bd");


                }

                //if (elementIds.Count == 0 )
                //{
                //    var isFlag = false;
                //}

                //var orgName = "XRX";

                var filterList = new List<string>();
                filterList.Add("33f35a20-97e8-4aa8-ac3a-755ac54ba4ef");
                filterList.Add("dbe1dad3-fd71-436c-82c9-57e865941205");

                if (_user.Account == "LY000006")
                {
                    filterList.Clear();
                }

                var to_Data = SugarClient.AsTenant().QueryableWithAttr<ModuleView>()
                    //.Where(m => moduleIds.Contains(m.Id))
                    .Where(m => m.Status == 0   ) //(m.OrgName == "LYTK" || string.IsNullOrWhiteSpace(m.OrgName))
                    .WhereIF(filterList.Count> 0 , m => !filterList.Contains(m.Id))
                    //  .WhereIF(orgName == "LYTK", m => m.OrgName != "XRX")
                    //.Includes(x=>x.Elements.Where(u=>elementIds.Contains(u.Id))
                    //.ToList())
                    .ToList();

                if (to_Data.Count > 0)
                {
                    //to_Data.Remove("bded6567-9318-4cae-b076-a613da09dd99");
                }

                //var xrx_DATA = to_Data.Where(e =>e.OrgName =="XRX" || string.IsNullOrWhiteSpace(e.OrgName)).ToList();
                return to_Data;


            }
        }

        public List<ModuleElement> ModuleElements
        {
            get
            {
                var elementIds = GetElementIds();
                var usermoduleelements = SugarClient.Queryable<ModuleElement>().Where(u => elementIds.Contains(u.Id));
                return usermoduleelements.ToList();
            }
        }

        /// <summary>
        /// 获取角色可访问的菜单Id
        /// </summary>
        /// <returns></returns>
        private List<string> GetElementIds()
        {
            var elementIds = SugarClient.Queryable<Relevance>().Where(
                u =>
                    (u.Key == Define.ROLEELEMENT && _userRoleIds.Contains(u.FirstId))).Select(u => u.SecondId).ToList();
            return elementIds;
        }

        private string GetLytkOrXrxFlagByAccount()
        {
            //var returnList = new List<string>();
            var isExistsRoles = SugarClient.AsTenant().QueryableWithAttr<OARelevance>()
                            .Where(e => e.Key == "UserRole" && e.FirstId == _user.Account)
                            .Where(e => e.SecondId == "664a945e-3bb6-49c9-8139-0949e713d7ef" || e.SecondId == "ceb2dbac-e6ea-4797-9487-ab640bd6524f")
                            .ToList();

            if (isExistsRoles.Count <= 0)
            {
                //return returnList;
                return string.Empty;
            }
            else if (isExistsRoles.Count == 1)
            {
                if (isExistsRoles[0].SecondId == "664a945e-3bb6-49c9-8139-0949e713d7ef")
                {
                    //returnList.Add("LYTK");
                    return "LYTK";
                }
                else
                {

                    //returnList.Add("XRX");
                    return "XRX";
                }

                //return returnList;
            }
            else  //表示二者都有
            {
                //returnList.Add("LYTK");
                //returnList.Add("XRX");
                return "LYTK-XRX";
            }
        } 

        public List<Role> Roles
        {
            get { return SugarClient.AsTenant().QueryableWithAttr<Role>().Where(u => _userRoleIds.Contains(u.Id)).ToList(); }
        }

        public List<Resource> Resources
        {
            get
            {
                var resourceIds = SugarClient.Queryable<Relevance>().Where(
                    u =>
                        (u.Key == Define.ROLERESOURCE && _userRoleIds.Contains(u.FirstId))).Select(u => u.SecondId).ToList();
                return SugarClient.Queryable<Resource>().Where(u => resourceIds.Contains(u.Id)).ToList();
            }
        }

        public List<OrgView> Orgs
        {
            get
            {
                var orgids = SugarClient.AsTenant().QueryableWithAttr<OARelevance>().Where(
                    u =>u.FirstId == _user.Id && u.Key == Define.USERORG).Select(u => u.SecondId).ToList();

                return SugarClient.AsTenant().QueryableWithAttr<SysOrg>().Where(org =>orgids.Contains(org.Id))
                    .LeftJoin<User>((org, user) => org.ChairmanId ==user.Id)
                    .Select((org,user)=>new OrgView
                    {
                        Id = org.Id.SelectAll(),
                        ChairmanName = user.Name
                    })
                    .Mapper((item ,cache) =>
                    {
                        var administratorsFlag = cache.Get(list =>
                        {
                            return SugarClient.AsTenant().QueryableWithAttr<OARelevance>()
                                        //管理员角色  2026年1月20日17:25:48   用在前端的localStorage中
                                        .Where(e=>e.FirstId == _user.Id) 
                                        .Where(e => e.Key == "UserRole" && e.SecondId == "09ee2ffa-7463-4938-ae0b-1cb4e80c7c13")
                                        .Count();
                        });

                        if (administratorsFlag > 0)
                        {
                            item.IsAdministrators = true;
                        }

                        var departmentFlag = cache.Get(list =>
                        {
                            return SugarClient.AsTenant().QueryableWithAttr<OARelevance>()
                                        .Where(e => e.FirstId == _user.Id)
                                        .Where(e => e.Key == "UserRole" && e.SecondId == "ed054d95-f666-47a8-9460-9b4a8da8dfb0")
                                        .Count();
                        });

                        if (departmentFlag > 0)
                        {
                            item.IsDepartmentLeader = true;
                        }

                        var returnList = new List<string>();
                        var isExistsRoles = cache.Get(list =>
                        {
                            return SugarClient.AsTenant().QueryableWithAttr<OARelevance>()
                                    .Where(e => e.Key == "UserRole" && e.FirstId == _user.Id)
                                        .Where(e => e.SecondId == "664a945e-3bb6-49c9-8139-0949e713d7ef" || e.SecondId == "ceb2dbac-e6ea-4797-9487-ab640bd6524f")
                                        .ToList();
                        });


                        //await _sugarClient.AsTenant().QueryableWithAttr<OARelevance>()
                                      

                        if (isExistsRoles.Count <= 0)
                        {
                            //item.UserOrgIds = string.Empty;
                        }
                        else if (isExistsRoles.Count == 1)
                        {
                            if (isExistsRoles[0].SecondId == "664a945e-3bb6-49c9-8139-0949e713d7ef")
                            {
                                returnList.Add("LYTK");
                            }
                            else
                            {

                                returnList.Add("XRX");
                            }

                            item.UserOrgIds = returnList;
                        }
                        else  //表示二者都有
                        {
                            returnList.Add("LYTK");
                            returnList.Add("XRX");
                            item.UserOrgIds = returnList;// "LYTK," + "XRX";
                        }
                        
                    })
                    .ToList();
            }
        }

        public User User
        {
            get { return _user; }
            set
            {
                _user = value;
                _userRoleIds = SugarClient.Queryable<Relevance>().Where(u => u.FirstId == _user.Id && u.Key == Define.USERROLE)
                    .Select(u => u.SecondId).ToList();
            }
        }
        

        public List<BuilderTableColumn> GetTableColumns(string moduleCode)
        {
            var allprops = SugarClient.Queryable<BuilderTableColumn>()
                .Where(u => u.TableName.ToLower() == moduleCode.ToLower());
            //如果是子表，直接返回所有字段
            var builderTable = SugarClient.Queryable<BuilderTable>().First(u => u.TableName.ToLower() == moduleCode.ToLower());
            if (builderTable == null)
            {
                throw new Exception($"代码生成器中找不到{moduleCode.ToLower()}的定义");
            }
            //如果是子表，因为不能在模块界面分配，所以直接返回所有字段，后期可以优化。
            if (builderTable.ParentTableId != null)
            {
                return allprops.ToList();
            }

            //如果是系统模块，直接返回所有字段。防止开发者把模块配置成系统模块，还在外层调用loginContext.GetProperties("xxxx");
            bool? isSysModule = SugarClient.Queryable<Module>().First(u => u.Code == moduleCode)?.IsSys;
            if (isSysModule!= null && isSysModule.Value)
            {
                return allprops.ToList();
            }
            
            var props =SugarClient.Queryable<Relevance>().Where(u =>
                    u.Key == Define.ROLEDATAPROPERTY && _userRoleIds.Contains(u.FirstId) && u.SecondId == moduleCode)
                .Select(u => u.ThirdId).ToList();

            return allprops.Where(u => props.Contains(u.ColumnName)).ToList();
        }

        public List<BuilderTableColumn> GetTableColumnsFromDb(string moduleCode)
        {
            var allprops = _dbExtension.GetTableColumnsFromDb(moduleCode);

            //如果是系统模块，直接返回所有字段。防止开发者把模块配置成系统模块，还在外层调用loginContext.GetProperties("xxxx");
            bool? isSysModule = SugarClient.Queryable<Module>().First(u => u.Code == moduleCode)?.IsSys;
            if (isSysModule!= null && isSysModule.Value)
            {
                return allprops.ToList();
            }
            
            var props =SugarClient.Queryable<Relevance>().Where(u =>
                    u.Key == Define.ROLEDATAPROPERTY && _userRoleIds.Contains(u.FirstId) && u.SecondId == moduleCode)
                .Select(u => u.ThirdId).ToList();

            return allprops.Where(u => props.Contains(u.ColumnName)).ToList();
        }

        //用户角色

        public NormalAuthStrategy(ISqlSugarClient client,DbExtension dbExtension) : base(client, null)
        {
            _dbExtension = dbExtension;
        }
    }
}