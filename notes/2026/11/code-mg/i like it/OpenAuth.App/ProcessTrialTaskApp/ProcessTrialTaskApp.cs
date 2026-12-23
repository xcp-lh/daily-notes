using Infrastructure;
using Infrastructure.Extensions;
using Infrastructure.Helpers;
using Microsoft.AspNetCore.Components.Forms;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using MySqlX.XDevAPI.Common;
using Newtonsoft.Json;
using OpenAuth.App.Interface;
using OpenAuth.App.ProcessTrialTaskApp.Request;
using OpenAuth.App.Request;
using OpenAuth.App.Response;
using OpenAuth.Repository;
using OpenAuth.Repository.Domain;
using OpenAuth.Repository.Interface;
using SqlSugar;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Linq.Expressions;
using System.Text;
using System.Threading.Tasks;
using System.Xml.Linq;

namespace OpenAuth.App.ProcessTrialTaskApp
{
    /// <summary>
    /// 工艺试验任务书
    /// </summary>
    public class ProcessTrialTaskApp : BaseStringApp<ProcessTrialTask, OpenAuthDBContext>
    {
        private readonly HttpHelper _httpHelper;
        private readonly IConfiguration _configuration;
        protected ISqlSugarClient _SugarClient;
        //const string OA_HTTP_URL = "http://localhost:52789"; // OA后端API

        private OrgManagerApp _orgManagerApp;

        public ProcessTrialTaskApp(
            IUnitWork<OpenAuthDBContext> unitWork,
            IRepository<ProcessTrialTask,
            OpenAuthDBContext> repository,
            ISqlSugarClient SugarClient,
            IConfiguration configuration,
            OrgManagerApp orgManagerApp,
            IAuth auth,
            HttpHelper httpHelper
            )
            : base(unitWork, repository, auth)
        {
            _httpHelper = httpHelper;
            _configuration = configuration;
            _SugarClient = SugarClient;
            _orgManagerApp = orgManagerApp;

        }

        /// <summary>
        /// 停滞批次列表
        /// </summary>
        /// <returns></returns>
        public async Task<TableData> GetWaitStayListAsync(GetWaitStayListResp input)
        {
            var mesDb = _SugarClient.AsTenant().GetConnection("MES");
            var result = new TableData();
            var mesSql = @"   SELECT
                A.WAITSTAY_REASON,
                A.WAITSTAY_TIME,
                A.LOTNO,
                A.OPNO ,
                A.CURQTY ,
                C.USERNAME as batchManager,
                -- 计算停滞时间（天数）
                ROUND(SYSDATE - a.EVENTTIME, 2) AS StagnationDays,
                -- 或者按小时计算
                ROUND((SYSDATE - a.EVENTTIME) * 24, 1)   AS StagnationHours,
                -- 或者格式化显示为 天:小时:分钟
                TRUNC(SYSDATE - a.EVENTTIME) || '天' ||
                TRUNC(MOD((SYSDATE - a.EVENTTIME) * 24, 24)) || '小时' ||
                TRUNC(MOD((SYSDATE - a.EVENTTIME) * 24 * 60, 60)) || '分钟' AS STAGNATION_TIME
                FROM
                MESPROD.TBLWIPLOTSTATE A
                LEFT JOIN MESPROD.TBLWIPLOTBASIS B ON A.ORGLOTNO = B.BASELOTNO
                LEFT JOIN MESPROD.TBLUSRUSERBASIS C ON C.USERNO = B.CREATOR
								LEFT JOIN MESPROD.TBLPRDPRODUCTBASIS D ON B.PRODUCTNO=D.PRODUCTNO
                WHERE D.PRODUCTTYPE not like  '%控片%' and D.PRODUCTTYPE !=  '实验' and 
                STATUS = 2 
								
    AND ROWNUM < = 500	 "; //  AND ROWNUM < = 1000 [1000条以内], 相当于mysql中limit

            #region 0323 update 去掉
            //     AND C.DEPARTMENTNO = '10'
            #endregion
            // a.EVENTTIME < SYSDATE - 5 这里由大于 改成 小于 2026年1月14日15:44:15 
            if (!string.IsNullOrWhiteSpace(input.batchManagerStr))
            {
                mesSql += @$" AND c.USERNAME like '%{input.batchManagerStr}%' ";
            }

            if (!string.IsNullOrWhiteSpace(input.lotNoKeyWord))
            {
                mesSql += @$" AND A.LOTNO like '%{input.lotNoKeyWord}%' ";
            }

            var list = await mesDb.Ado.SqlQueryAsync<MesStagnationResp>(mesSql);

            result.data = list;

            return result;
        }

        /// <summary>
        /// 根据批号修改停滞原因
        /// </summary>
        /// <param name="updateWaitByLotNo"></param>
        /// <returns></returns>
        public async Task<bool> UpdateWaitByLotNo(UpdateWaitByLotNo updateWaitByLotNo)
        {
            var mesDb = _SugarClient.AsTenant().GetConnection("MES");

            var updateSql = string.Empty;
            //if (!string.IsNullOrWhiteSpace(updateWaitByLotNo.WAITSTAY_TIME))
            //{
            //    updateSql = @$"update MESPROD.TBLWIPLOTSTATE  set WAITSTAY_TIME ='{updateWaitByLotNo.WAITSTAY_TIME}' where  LOTNO ='{updateWaitByLotNo.LOTNO}' ";
            //}

            //else if (!string.IsNullOrWhiteSpace(updateWaitByLotNo.WAITSTAY_REASON))
            //{
                updateSql = @$"update MESPROD.TBLWIPLOTSTATE  set WAITSTAY_REASON ='{updateWaitByLotNo.WAITSTAY_REASON}', 
                    WAITSTAY_TIME ='{updateWaitByLotNo.WAITSTAY_TIME}'
                    where  LOTNO ='{updateWaitByLotNo.LOTNO}' ";
            //}
            //else
            //{
            //    throw new Exception("修改参数为空：停滞列表异常！");
            //}

   

            var executeResult = await mesDb.Ado.ExecuteCommandAsync(updateSql);

            if (executeResult > 0)
            {
                return true;
            }

            return false;
        }

        /// <summary>
        /// 生成实验任务书编号（RWS-25年11月001 格式）
        /// </summary>
        public async Task<string> GenerateTaskNoAsync()
        {
            // 1. 生成当前年月前缀（如 "25年11月"）
            var now = DateTime.Now;
            var year = now.Year % 100; // 取年份后两位（2025 → 25）
            var month = now.Month;
            var yearMonthPrefix = $"{year}{month}"; // 结果："25年11月"
            var basePrefix = $"RWS-{yearMonthPrefix}"; // 基础前缀："RWS-25年11月"

            // 2. 开启事务，确保查询和后续操作的原子性
            var str = await _SugarClient.Ado.UseTranAsync(async () =>
            {
                // 3. 查询当前年月前缀下的最大编号
                // 若表中无数据，Max() 会返回 null，需处理
                var maxTaskNo = await _SugarClient.Queryable<ProcessTrialTask>()
                    .Where(t => t.application_code.StartsWith(basePrefix)) // 筛选同年月的编号
                    .MaxAsync(t => t.application_code); // 获取最大编号

                // 4. 解析最大序号（若不存在则从 0 开始）
                int currentMaxSeq = 0;
                if (!string.IsNullOrEmpty(maxTaskNo))
                {
                    // 从编号中提取序号部分（如 "RWS-25年11月002" → "002"）
                    var seqStr = maxTaskNo.Replace(basePrefix, "");
                    if (int.TryParse(seqStr, out int seq))
                    {
                        currentMaxSeq = seq;
                    }
                }

                // 5. 生成新序号（+1 后补 3 位零，如 1 → "001"）
                var newSeq = (currentMaxSeq + 1).ToString("D3");

                // 6. 拼接完整编号
                return $"{basePrefix}{newSeq}";
            });

            var returnStr = str.Data;
            return returnStr;
        }

        /// <summary>
        /// 创建业务表单流程
        /// </summary>
        /// <param name="obj"></param>
        /// <param name="access_token"></param>
        /// <returns></returns>
        public async Task<bool> Add(AddFlowInstanceReq obj, string access_token) //AddOrUpdateProcessTrialTaskReq
        {
            // 步骤1: 将JSON字符串转为Dictionary(通用键值对，适配任意表结构)

            Dictionary<string, object> dataDict = JsonConvert.DeserializeObject<Dictionary<string, object>>(obj.FrmData);
            //var strFile = "[\r\n{ name:\"员工test手册.docx\" ,url :\"http://google.com\"} ,\r\n{ name:\"在路上.jpg\" url:\"http://192.168.2.14:90/ee/11.jpg\"}\r\n]\r\n";
            // 如果frmData是通用的 该如何反序列化成具体的对象？

            // 2026年1月5日17:11:29 又来问题了，增加了 文件对象 这里好像报错了 因为传过来的file_upload是 []  (在obj.FrmData中)，
            var newOBJ = JsonConvert.DeserializeObject<ProcessTrialTask>(obj.FrmData);
            #region 测试 2026年1月5日17:33:42 ==>2026年1月5日17:38:07  可以没毛病，不过今天暂时不发选择文件附件的
            //var newOBJ = new ProcessTrialTask();
            //var parentId = dataDict.GetValue("parent_id").ToString();
            //var projectId = dataDict.GetValue("project_id").ToString();
            var file_upload = dataDict.GetValue("file_upload").ToString();
            #endregion
            var dbName = obj.DbName;
            if (string.IsNullOrEmpty(dbName) || string.IsNullOrWhiteSpace(obj.FrmData))
            {
                throw new CommonException("任意表名不能为空 或者JSON数据不能为空", Define.INVALID_TOKEN);
            }

            if (string.IsNullOrWhiteSpace(newOBJ.parent_id) || string.IsNullOrWhiteSpace(newOBJ.project_id))
            {
                throw new CommonException("项目ID和当前节点ID为空", Define.INVALID_TOKEN);
            }

            var addObj = newOBJ;
            if (newOBJ.dept_countersign != null && newOBJ.dept_countersign.Length > 0)  //表示协助部门会签  需要获取个部门负责人的工号
            {
                //返回这个部门的负责人 多个用逗号分割 分为1,2,3,4 我要把这个给拼成一个数据 ==， 好像不需要可以 直接传
                var orgDebugData = _orgManagerApp.GetChairmanId(newOBJ.dept_countersign); //这里得用

                #region 会签时多个 或同个部门下 有多个审批人 只需一个同意即可  用A;B,C;D形式  分号表示同部部门的人，逗号表示不同部门的

                #endregion
                obj.NodeDesignates = orgDebugData; //有值的话 表示存在会签

                obj.InputMakerList = await _orgManagerApp.GetChairmanId_1105(newOBJ.dept_countersign);
                addObj.dept_countersign_str = string.Join(",", orgDebugData.Where(s => !string.IsNullOrWhiteSpace(s)));
                addObj.review = addObj.dept_countersign_str;
                newOBJ.review = addObj.dept_countersign_str;

                //这一步需要优化一下  2026年1月6日10:57:16   重新把 ProcessTrialTask 的 file_upload放开了
                obj.FrmData = JsonConvert.SerializeObject(newOBJ); //为了拿到review的正常工号值  需要重新转为json。
            }

            addObj.create_id = _auth.GetCurrentUser().User.Id;
            if (string.IsNullOrWhiteSpace(addObj.create_id))
            {
                throw new CommonException("登录已过期", Define.INVALID_TOKEN);
            }

            addObj.created_time = DateTime.Now;
            addObj.updated_time = DateTime.Now;

            #region 调用OA的创建流程接口

            var url = _configuration.GetSection("AppSetting:OAApiUrl").Value + "/api/flowinstances/AddPlmToFlowInstance";


            obj.DbName = string.Empty; //暂时赋值为空值，因为还没调整OA中相关的PLM业务
            var getResponse = await _httpHelper.PostAsync(url, obj, access_token);
            Console.WriteLine($"{DateTime.Now}===>这个http请求返回的是啥:{getResponse}");
            Infrastructure.Response<string> str = JsonConvert.DeserializeObject<Infrastructure.Response<string>>(getResponse);

            if (str == null)
            {
                return false;
            }
            else
            {
                if (str.Code == 200)
                {
                    if (string.IsNullOrWhiteSpace(str.Result))
                    {
                        throw new CommonException("OA接口返回流程ID失败", Define.INVALID_TOKEN);
                    }

                    try
                    {
                        dataDict["flowInstance_id"] = str.Result;

                        ITenant tenant = _SugarClient.AsTenant();
                        var plmDb = tenant.GetConnectionScope("PLM");// 通过这种方式拿到操作多租户的指定数据库对象

                        dataDict["create_id"] = _auth.GetCurrentUser().User.Id;
                        dataDict["review"] = addObj.review;
                        dataDict["dept_countersign_str"] = addObj.review;
                        dataDict["created_time"] = DateTime.Now;
                        dataDict["updated_time"] = DateTime.Now;

                        //dataDict["file_upload"] = strFile;
                        dataDict.Remove("dept_countersign"); // 移除当前字段
                        // 步骤2使用SqlSugar的动态插入能力，指定表名+键值对数据
                        var insertTable = plmDb.Insertable(dataDict).AS(dbName).IgnoreColumns(ignoreNullColumn: true);

                        // 步骤3 ：执行插入 （根据表是否有自增ID选择返回值）
                        // 场景1：
                        var insertResult = await insertTable.ExecuteReturnIdentityAsync();
                        // 这里 返回0  表示失败 ？ 然而并没有  数据库显示insert成功了。 2026年1月5日10:11:58  
                        // 
                        //addObj.flowInstance_id = str.Result; // 能不能拿到流程实例ID
                    }
                    catch (Exception ex)
                    {

                        throw new CommonException("进入异常：" + ex.StackTrace + "____" + ex.Message, Define.INVALID_TOKEN);
                    }

                    //addObj.flowInstance_id = str.Result; // 能不能拿到流程实例ID
                    //var executeIndex = await Repository.AddAsync(addObj); //OA接口成功了 这里反而失败了
                    return true;
                }

                throw new Exception(str.Message);//throw new Exception(str.Message+"AAAAAA");

            }

            #endregion


        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="obj"></param>
        /// <returns></returns>
        public async Task<bool> UpdateCore(AddFlowInstanceReq obj)
        {
            var newItem = JsonConvert.DeserializeObject<ProcessTrialTask>(obj.FrmData);//万一这行代码 报错 怎么能搞
            if (string.IsNullOrWhiteSpace(newItem.Id))
            {
                throw new CommonException("业务数据主键为空", Define.INVALID_TOKEN);
            }
            var getObj = await Repository.FirstOrDefaultAsync(u => u.Id == newItem.Id);
            if (getObj != null)
            {
                newItem.updated_time = DateTime.Now;
                if (string.IsNullOrWhiteSpace(newItem.flowInstance_id) || string.IsNullOrWhiteSpace(newItem.create_id))

                {
                    newItem.flowInstance_id = getObj.flowInstance_id;//先临时这样解决 2025年8月16日11:49:19
                    newItem.create_id = getObj.create_id;
                    newItem.created_time = getObj.created_time;
                    newItem.dept_countersign_str = getObj.dept_countersign_str;
                }

                //newItem.created_time = DateTime.Now;
                UnitWork.Update(newItem);// 这tmd执行udpate
                UnitWork.Save();
            }

            var fiData = await _SugarClient.AsTenant().QueryableWithAttr<FlowInstance>().Where(x => x.Id == getObj.flowInstance_id).FirstAsync();
            if (fiData == null)
            {
                throw new CommonException("当前流程实例为空", Define.INVALID_TOKEN);
            }
            fiData.FrmData = obj.FrmData;

            var exResult = await _SugarClient.AsTenant().UpdateableWithAttr<FlowInstance>(fiData).ExecuteCommandAsync();
            if (exResult > 0)
            {
                return true;
            }

            return false;
        }

        public void Update(AddOrUpdateProcessTrialTaskReq obj)
        {
            UnitWork.Update<AddOrUpdateProcessTrialTaskReq>(u => u.Id == obj.Id, u => new AddOrUpdateProcessTrialTaskReq
            {
                //todo:要修改的字段赋值
            });
        }


        /// <summary>
        /// 加载列表
        /// </summary>
        public async Task<TableData> Load(QueryTaskMainListReq request)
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
                //增加筛选条件,如：
                //objs = objs.Where(u => u.Name.Contains(request.key));
            }
            result.data = objs.OrderByDescending(u => u.created_time)
            .Skip((request.page - 1) * request.limit)
            .Take(request.limit);



            result.count = await objs.CountAsync();
            return result;
        }

        /// <summary>
        ///   试验任务书列表
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public async Task<TableData> LoadByMe(QueryTaskMainListReq request)
        {
            var result = new TableData();

            var userData = _auth.GetCurrentUser();
            if (userData.User == null)
            {
                throw new CommonException("登录已过期", Define.INVALID_TOKEN);
            }

            // 增加OA部门领导角色 可查看所有  2025年11月13日 09:07:49  
            // tips : 我这里需要用到 OA的 OARelevance ，Relevance
            var isEnterUser = await _SugarClient.AsTenant().QueryableWithAttr<OARelevance>()
                        .Where(e => e.Key == "UserRole" && e.SecondId == "ed054d95-f666-47a8-9460-9b4a8da8dfb0")
                        .Where(e => e.FirstId == userData.User.Account)
                        .CountAsync();

            request.limit = 100;
            RefAsync<int> totalCount = 0;

            var oaProcess_Result = await _SugarClient.AsTenant().QueryableWithAttr<FormPLMProcess>()
                                        //.Where(e =>e.DeleteMark ==0)
                                        .OrderByDescending(x => x.created_time)
                                    .Where(e => e.DeleteMark != 1)
                            //.Where(e => e.create_id == userData.User.Id)
                            .WhereIF(isEnterUser == 0, e => e.create_id == userData.User.Id) //增加OA部门领导角色 可查看所有  
                            .WhereIF(!string.IsNullOrWhiteSpace(request.key), e => e.project_name.Contains(request.key))
                                    .Select(e => new ProcessTrialTaskResp()
                                    {
                                        Id = e.Id,
                                        created_time = e.created_time,
                                        create_id = e.create_id,
                                        project_name = e.project_name,
                                        flowInstance_id = e.flowInstance_id,
                                    })
                                        .Mapper((item, cache) =>
                                        {

                                            var fiData = cache.Get(list =>
                                            {
                                                var ids = list.Select(e => e.flowInstance_id).Distinct().ToList();
                                                return _SugarClient.AsTenant().QueryableWithAttr<FlowInstance>()
                                                            .Select(x => new FlowInstance()
                                                            {
                                                                IsFinish = x.IsFinish,
                                                                CreateDate = x.CreateDate,
                                                                CustomName = x.CustomName,
                                                                ActivityName = x.ActivityName,
                                                                Id = x.Id,
                                                                PreviousId = x.PreviousId
                                                                //ActivityType = x.ActivityType//string.IsNullOrWhiteSpace(x.DbName) &&
                                                            }, true)
                                                            .Where(x => ids.Contains(x.Id))
                                                            .Where(x => x.FrmType == 1)
                                                            .ToList();

                                            });

                                            var cuData = fiData.Where(e => e.Id == item.flowInstance_id).FirstOrDefault();
                                            if (cuData != null)
                                            {
                                                //item.flowInstance = cuData;
                                                if (!string.IsNullOrWhiteSpace(cuData.FrmData))
                                                {
                                                    var thisItem = JsonConvert.DeserializeObject<FormPLMProcess>(cuData.FrmData);
                                                    item.pre_product_model = thisItem.pre_product_model;
                                                    item.pre_product_name = thisItem.pre_product_name;
                                                    item.project_name = thisItem.project_name;
                                                    item.application_date = thisItem.application_date;
                                                    item.responsible_dept = thisItem.responsible_dept;
                                                    item.leader = thisItem.leader;
                                                    item.application_code = thisItem.application_code;
                                                }
                                                item.isFinish = cuData.IsFinish;
                                                item.ActivityName = cuData.ActivityName;
                                                item.PreviousId = cuData.PreviousId;
                                            }

                                        })
                                    .ToListAsync();


            var query = _SugarClient.Queryable<ProcessTrialTask>()
                            .Where(e => e.is_delete == 0)
                            //.Where(e => e.create_id == userData.User.Id)
                            .WhereIF(isEnterUser == 0, e => e.create_id == userData.User.Id) //增加OA部门领导角色 可查看所有  
                            .WhereIF(!string.IsNullOrWhiteSpace(request.key), e => e.project_name.Contains(request.key))
                            .OrderByDescending(x => x.created_time)
                            .Select(e => new ProcessTrialTaskResp
                            {
                                Id = e.Id,
                                flowInstance_id = e.flowInstance_id,
                            }, true)
                            .Mapper((item, cache) =>
                            {
                                var fiData = cache.Get(list =>
                                {
                                    var ids = list.Select(e => e.flowInstance_id).Distinct().ToList();
                                    return _SugarClient.AsTenant().QueryableWithAttr<FlowInstance>()
                                                .Select(x => new FlowInstance()
                                                {
                                                    IsFinish = x.IsFinish,
                                                    CreateDate = x.CreateDate,
                                                    CustomName = x.CustomName,
                                                    ActivityName = x.ActivityName,
                                                    Id = x.Id,
                                                    PreviousId = x.PreviousId
                                                    //ActivityType = x.ActivityType
                                                }, true)
                                                .Where(x => ids.Contains(x.Id))
                                                .Where(x => string.IsNullOrWhiteSpace(x.DbName) && x.FrmType == 2)
                                                .ToList();

                                });

                                var cuData = fiData.Where(e => e.Id == item.flowInstance_id).FirstOrDefault();
                                if (cuData != null)
                                {
                                    item.flowInstance = cuData;
                                    item.isFinish = cuData.IsFinish;
                                    item.ActivityName = cuData.ActivityName;
                                    item.PreviousId = cuData.PreviousId;
                                }

                            });
            var data = await query.ToPageListAsync(request.page, request.limit, totalCount);



            oaProcess_Result.AddRange(data);
            result.data = oaProcess_Result;
            result.count = totalCount;
            return result;
        }


        public async Task<TableData> LoadByMe2(QueryTaskMainListReq request)
        {
            var result = new TableData();

            var userData = _auth.GetCurrentUser();
            if (userData.User == null)
            {
                throw new CommonException("登录已过期", Define.INVALID_TOKEN);
            }

            var isEnterUser = await _SugarClient.AsTenant().QueryableWithAttr<OARelevance>()
                        .Where(e => e.Key == "UserRole" && e.SecondId == "ed054d95-f666-47a8-9460-9b4a8da8dfb0")
                        .Where(e => e.FirstId == userData.User.Account)
                        .CountAsync();


            RefAsync<int> totalCount = 0;
            var query = _SugarClient.AsTenant().QueryableWithAttr<FormPLMExperiment>() //   ProcessTrialTaskB
                               .OrderByDescending(x => x.created_time)
                             .Where(e => e.DeleteMark != 1)
                            //.Where(e => e.create_id == userData.User.Id)
                            .WhereIF(isEnterUser == 0, e => e.create_id == userData.User.Id) //增加OA部门领导角色 可查看所有  
                            .WhereIF(!string.IsNullOrWhiteSpace(request.key), e => e.project_name.Contains(request.key))
                            .OrderByDescending(x => x.created_time)
                            .Select(e => new ProcessTrialTaskResp
                            {
                                Id = e.Id,
                                created_time = e.created_time,
                                create_id = e.create_id,
                                project_name = e.project_name,
                                flowInstance_id = e.flowInstance_id,
                            })
                            .Mapper((item, cache) =>
                            {

                                var fiData = cache.Get(list =>
                                {
                                    var ids = list.Select(e => e.flowInstance_id).Distinct().ToList();
                                    return _SugarClient.AsTenant().QueryableWithAttr<FlowInstance>()
                                                .Select(x => new FlowInstance()
                                                {
                                                    IsFinish = x.IsFinish,
                                                    CreateDate = x.CreateDate,
                                                    CustomName = x.CustomName,
                                                    ActivityName = x.ActivityName,
                                                    Id = x.Id,
                                                    PreviousId = x.PreviousId
                                                    //ActivityType = x.ActivityType//string.IsNullOrWhiteSpace(x.DbName) &&
                                                }, true)
                                                .Where(x => ids.Contains(x.Id))
                                                .Where(x => x.FrmType == 1)
                                                .ToList();

                                });

                                var cuData = fiData.Where(e => e.Id == item.flowInstance_id).FirstOrDefault();
                                if (cuData != null)
                                {
                                    //item.flowInstance = cuData;
                                    if (!string.IsNullOrWhiteSpace(cuData.FrmData))
                                    {
                                        var thisItem = JsonConvert.DeserializeObject<FormPLMExperiment>(cuData.FrmData);
                                        item.pre_product_model = thisItem.pre_product_model;
                                        item.pre_product_name = thisItem.pre_product_name;
                                        item.application_date = thisItem.application_date;
                                        item.project_name = thisItem.project_name;
                                        item.responsible_dept = thisItem.responsible_dept;
                                        item.leader = thisItem.leader;
                                        item.application_code = thisItem.application_code;
                                    }
                                    item.isFinish = cuData.IsFinish;
                                    item.ActivityName = cuData.ActivityName;
                                    item.PreviousId = cuData.PreviousId;
                                }

                            });
            var data = await query.ToPageListAsync(request.page, request.limit, totalCount);
            result.data = data;
            result.count = totalCount;
            return result;
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="ids"></param>
        /// <returns></returns>
        public async Task DeleteAll(string[] ids)
        {
            foreach (var id in ids)
            {
                if (string.IsNullOrWhiteSpace(id)) continue;

                //var obj = await Repository.FirstOrDefaultAsync(u => u.Id == id); //看类的继承方法
                //if (obj != null)
                //{
                //    obj.is_delete = 1;
                //    UnitWork.Update(obj);
                //}
                // ids 这个ID还是传业务主键的

                FlowInstance flowItem = await _SugarClient.AsTenant().QueryableWithAttr<FlowInstance>().Where(x => x.Id == id).FirstAsync();
                if (flowItem != null)
                {
                    // 2026年2月9日11:57:14  这里和OA的删除逻辑 类似，但不完全一样
                    flowItem.DeleteMark = 1;
                    await _SugarClient.AsTenant().UpdateableWithAttr<FlowInstance>(flowItem)
                                .Where(x => x.Id == id).ExecuteCommandAsync();

                    if (string.IsNullOrWhiteSpace(flowItem.DbName)) continue;



                    if (flowItem.DbName == "FormPLMProcess") // PLM工艺开发项目申请 
                    {
                        var udpateObj = await _SugarClient.AsTenant().QueryableWithAttr<FormPLMProcess>()
                            .Where(e => e.flowInstance_id == id).FirstAsync();
                        udpateObj.DeleteMark = 1;
                        udpateObj.updated_time = DateTime.Now;


                        var resultIndex = await _SugarClient.AsTenant().UpdateableWithAttr<FormPLMProcess>(udpateObj)
                            //.Where(x => x.Id == id)
                            .ExecuteCommandAsync();
                    }
                    else if (flowItem.DbName == "FormPLMExperiment") // PLM工艺实验任务申请
                    {
                        var udpateObj = await _SugarClient.AsTenant().QueryableWithAttr<FormPLMExperiment>()
                     .Where(e => e.flowInstance_id == id).FirstAsync();
                        udpateObj.DeleteMark = 1;
                        udpateObj.updated_time = DateTime.Now;

                        var resultIndex = await _SugarClient.AsTenant().UpdateableWithAttr<FormPLMExperiment>(udpateObj)
                         //.Where(x => x.Id == id)
                         .ExecuteCommandAsync();
                        //UnitWork.Update<FormPLMExperiment>(u => u.flowInstance_id == id, u => new FormPLMExperiment { DeleteMark = 1 });
                    }
                }

                var user = _auth.GetCurrentUser();
                var log = new SysLog
                {
                    Content = id,
                    Result = 1,
                    CreateId = user.User.Id,
                    CreateName = user.User.Name,
                    TypeName = $"删除:" + flowItem.CustomName
                };
                UnitWork.Add(log);
            }
            UnitWork.Save();
        }



        //public async Task<string> GenerateTaskNoAsync()
        //{
        //    // 1. 生产
        //}
    }
}
