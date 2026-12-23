using Infrastructure;
using Infrastructure.Extensions;
using Microsoft.AspNetCore.Components.Forms;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Infrastructure;
using Microsoft.EntityFrameworkCore.SqlServer.Query.Internal;
using Microsoft.VisualStudio.TestPlatform.ObjectModel.Client;
using NetTaste;
using Newtonsoft.Json;
using NUnit.Framework;
using NUnit.Framework.Constraints;
using OpenAuth.App.Interface;
using OpenAuth.App.Request;
using OpenAuth.App.Response;
using OpenAuth.Repository;
using OpenAuth.Repository.Domain;
using OpenAuth.Repository.Interface;
using Pipelines.Sockets.Unofficial.Arenas;
using Quartz.Util;
using SqlSugar;
using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using System.Security.AccessControl;
using System.Threading.Tasks;
using Z.BulkOperations.Internal;
using Z.EntityFramework.Extensions;
using Z.Expressions;

namespace OpenAuth.App
{
    public class TaskMainApp : BaseStringApp<TaskMain,OpenAuthDBContext>
    {
        protected ISqlSugarClient _sugarClient;
        protected TaskProgectApp _taskProgectApp;
        private SysMessageApp _messageApp;
        //public TaskMainApp()
        //{

        //}
        public TaskMainApp(
            IUnitWork<OpenAuthDBContext> unitWork,
            IRepository<TaskMain, OpenAuthDBContext> repository,
            ISqlSugarClient sugarClient,
            SysMessageApp messageApp,
            TaskProgectApp taskProgectApp,
            IAuth auth) : base(unitWork, repository, auth)
        {
            _sugarClient = sugarClient;
            _taskProgectApp = taskProgectApp;
            _messageApp = messageApp;
        }

        #region 重新甘特图-里面的getTaskDetail方法 2025年12月29日18:58:43  明天搞

        public async Task<TaskMain> GetTaskDetailAsync(string id)
        {
            var result = await _sugarClient.AsTenant().QueryableWithAttr<TaskMain>()
                                .Where(x =>x.Id ==id)
                                .Mapper((item ,cache) =>
                                {
                                    item.ProductNos = cache.Get( list =>
                                    {
                                        return _sugarClient.AsTenant().QueryableWithAttr<TaskMain>()
                                                .Where(e => e.Id == item.ProjectId)
                                                .Select(e => e.ProductNos)
                                                .First();
                                    });
                                    
                                })
                                .FirstAsync();

            //var tableData = new TableData();
            //tableData.data = result;
            return result;
        }
        #endregion

        /// <summary>
        /// 获取MES的批号 、 今日过站数 、今日过站总时长
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public async Task<TableData> GetMesBaseLotNoList(QueryTaskMainListReq request)
        {
            var loginContext = _auth.GetCurrentUser();
            if (loginContext == null)
            {
                throw new CommonException("登录已过期", Define.INVALID_TOKEN);
            }

            var result = new TableData();
            var productNos = new string[] { };
            if (string.IsNullOrWhiteSpace(request.projectId))
            {//这里要提示出  参数传入错误，不然用户会说PLM系统异常
                throw new CommonException("项目ID为空,请刷新页面再重试", Define.INVALID_TOKEN);
            }

            var ownerList = new string[] { }; //项目负责人  ==>取根节点的项目负责人，而不是任务节点的负责人
            if (!string.IsNullOrWhiteSpace(request.productNos))
            {
                productNos = request.productNos.Split(',');
            }

            var firstData = await _sugarClient.Queryable<TaskMain>()
                            .Where(e => e.Id == request.projectId) //通过项目ID去找根节点的 项目负责人
                            .Select(e => e.OwnerList)
                            .Mapper((item ,cache) =>
                            {

                                if (!string.IsNullOrWhiteSpace(item))
                                {
                                    ownerList = item.Split(',');
                                }
                            })
                            .FirstAsync();


            if (productNos.Length == 0) return result;

            RefAsync<int> totalNumber = 0;

            // oracle的sql 不允许加 ";" 在code中,但是在navicat 是可以的 

            var new1031_VersionSQL = @"		
                                  SELECT
	                d.BASELOTNO AS BaseLotNo,
	                COUNT( a.BASELOTNO ) AS CountToday,
	                COALESCE( ROUND( SUM( ( a.ENDTIME - a.STARTTIME ) * 24 * 60 ), 2 ), 0 ) AS TotalMinutes,
	                (
	                SELECT
		                parent.CREATOR 
	                FROM
		                MESPROD.TBLWIPLOTBASIS parent 
	                WHERE
		                parent.BASELOTNO = parent.ORGLOTNO 
		                AND parent.ORGLOTNO = c.ORGLOTNO 
		
		                AND ROWNUM = 1 
	                ) AS CREATOR 
                FROM
	                MESPROD.TBLWIPLOTSTATE d
	                LEFT JOIN MESPROD.TBLWIPLOTLOG a ON a.BASELOTNO = d.BASELOTNO 
	                AND a.STARTTIME IS NOT NULL 
	                AND a.ENDTIME IS NOT NULL 
	                AND a.STARTTIME >= TRUNC( SYSDATE - 1 ) + 17/24 
	
	                AND a.ENDTIME < TRUNC( SYSDATE ) + 17/24 
	                LEFT JOIN MESPROD.TBLWIPCONT_EQUIPMENT b ON a.LOTSERIAL = b.LOTSERIAL
	                LEFT JOIN MESPROD.TBLWIPLOTBASIS c ON c.BASELOTNO = d.LOTNO 
                WHERE
	                c.PRODUCTNO IN (@productNos)
	                AND CREATOR IN (@ownerList)
                GROUP BY
	                d.BASELOTNO,
	                c.ORGLOTNO 
                ORDER BY
	                COUNT( a.BASELOTNO ) DESC ";


            var mesDb = _sugarClient.AsTenant().GetConnection("MES");
            #region 增加日期查询   1031下午 

            if (!string.IsNullOrWhiteSpace(request.IsDetailDate))
            {
                //var inpuDate = DateTime.Now.AddDays(-2).ToString("yyyy-MM-dd"); // "2025-10-27";
                var cuTime =Convert.ToDateTime(request.IsDetailDate);
                var inpuDate = cuTime.ToString("yyyy-MM-dd"); 
            //           AND a.STARTTIME >= TRUNC( TO_DATE( '2024-10-29', 'YYYY-MM-DD' ) - 1 ) + 17 / 24 -- 10月28日下午5点
            new1031_VersionSQL = @"SELECT
	                    d.BASELOTNO AS BaseLotNo,
	                    COUNT( a.BASELOTNO ) AS CountToday,
	                    COALESCE( ROUND( SUM( ( a.ENDTIME - a.STARTTIME ) * 24 * 60 ), 2 ), 0 ) AS TotalMinutes,
	                    (
	                    SELECT
		                    parent.CREATOR 
	                    FROM
		                    MESPROD.TBLWIPLOTBASIS parent 
	                    WHERE
		                    parent.BASELOTNO = parent.ORGLOTNO 
		                    AND parent.ORGLOTNO = c.ORGLOTNO 
		
		                    AND ROWNUM = 1 
	                    ) AS CREATOR 
                    FROM
	                    MESPROD.TBLWIPLOTSTATE d
	                    LEFT JOIN MESPROD.TBLWIPLOTLOG a ON a.BASELOTNO = d.BASELOTNO 
	                    AND a.STARTTIME IS NOT NULL 
	                    AND a.ENDTIME IS NOT NULL 
	                    AND a.STARTTIME >= TRUNC( TO_DATE(@inpuDate, 'YYYY-MM-DD' ) -1 ) + 17/24 
	
	                    AND a.ENDTIME < TRUNC( TO_DATE(@inpuDate, 'YYYY-MM-DD' ) ) + 17/24 
	                    LEFT JOIN MESPROD.TBLWIPCONT_EQUIPMENT b ON a.LOTSERIAL = b.LOTSERIAL
	                    LEFT JOIN MESPROD.TBLWIPLOTBASIS c ON c.BASELOTNO = d.LOTNO 
                        WHERE
	                        c.PRODUCTNO IN (@productNos)
	                        AND CREATOR IN (@ownerList)
                        GROUP BY
	                        d.BASELOTNO,
	                        c.ORGLOTNO 
                        ORDER BY
	                        COUNT( a.BASELOTNO ) DESC ";
                var list2 = await mesDb.Ado.SqlQueryAsync<MesInfomationResp>(new1031_VersionSQL, new { inpuDate, productNos, ownerList });
                result.data = list2;

                return result;
            }
            #endregion



     

            var list = await mesDb.Ado.SqlQueryAsync<MesInfomationResp>(new1031_VersionSQL, new { productNos, ownerList });

            // 为什么加了 表之后  ，报错：  "ORA-00942: 表或视图不存在"
            // 一定要在纯SQL层面 添加 MESPROD.TBLWIPLOTSTAT   ，MESPROD表示当前表的表空间
            result.data = list;

            return result;
        }


        /// <summary>
        /// 获取MES的批号 、 今日过站数 、今日过站总时长
        /// 2025年11月27日09:13:10  新版 ：增加部分新字段，取消项目负责人匹配 ，增加流片负责人匹配
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public async Task<TableData> NewGetMesBaseLotNoList(QueryTaskMainListReq request)
        {
            var loginContext = _auth.GetCurrentUser();
            if (loginContext == null)
            {
                throw new CommonException("登录已过期", Define.INVALID_TOKEN);
            }

            var result = new TableData();
            var productNos = new string[] { };
            if (string.IsNullOrWhiteSpace(request.projectId)) //这里要提示出  参数传入错误，不然用户会说PLM系统异常
            {
                throw new CommonException("项目ID为空,请刷新页面再重试", Define.INVALID_TOKEN);
            }

            var chipMakingList = new string[] { };
            if (!string.IsNullOrWhiteSpace(request.productNos))
            {
                productNos = request.productNos.Split(',');
            }

            // 通过项目ID去找根节点的 流片负责人
            var firstData = await _sugarClient.Queryable<TaskMain>()
                            .Where(e => e.Id == request.projectId)
                            .Select(e => e.ChipMakingList)
                            .Mapper((item, cache) =>
                            {
                                if (!string.IsNullOrWhiteSpace(item))
                                {
                                    chipMakingList = item.Split(',');
                                }
                            })
                            .FirstAsync();


            if (productNos.Length == 0) return result;

            RefAsync<int> totalNumber = 0;

            var new1127_VersionSQL = @"                    SELECT
                d.BASELOTNO AS BaseLotNo,
                d.PLM_PURPOSE AS BatchUse,
                c.MONO AS MoNo,
                u.username AS ChipMakingName, 
                d.STATUS as Status,
                CASE 
                    WHEN d.opno LIKE '%RW%' THEN d.SMALLSHORTNAME
                    ELSE e.BIGSHORTNAME 
                END AS CurrentProcess,
                e.opname AS CurrentNode,
                d.EVENTTIME as LastestOperateTime,
                c.CREATEDATE as BatchCreateTime,
                d.STAY_REASON as StayReason,
                COUNT(a.BASELOTNO) AS CountToday,   
                COALESCE(ROUND(SUM((a.ENDTIME - a.STARTTIME) * 24 * 60), 2), 0) AS TotalMinutes,
                d.PLM_REMARK as remark
FROM
MESPROD.TBLWIPLOTSTATE d
LEFT JOIN MESPROD.TBLWIPLOTLOG a ON
a.BASELOTNO = d.BASELOTNO
AND a.STARTTIME IS NOT NULL
AND a.ENDTIME IS NOT NULL
AND a.STARTTIME >= TRUNC( SYSDATE - 1 ) + 17/24  
AND a.ENDTIME  < TRUNC( SYSDATE ) + 17/24 
LEFT JOIN MESPROD.TBLWIPCONT_EQUIPMENT b ON a.LOTSERIAL = b.LOTSERIAL
LEFT JOIN MESPROD.TBLWIPLOTBASIS c ON c.BASELOTNO = d.LOTNO
LEFT JOIN MESPROD.TBLOPBASIS e ON e.opno = d.opno
LEFT JOIN MESPROD.TBLUSRUSERBASIS u ON u.userno = (
    SELECT parent.CREATOR
    FROM MESPROD.TBLWIPLOTBASIS parent
    WHERE parent.BASELOTNO = parent.ORGLOTNO
    AND parent.ORGLOTNO = c.ORGLOTNO
    AND ROWNUM = 1
)  
WHERE
c.PRODUCTNO IN (@productNos)  AND d.STATUS <99
AND (SELECT parent.CREATOR
     FROM MESPROD.TBLWIPLOTBASIS parent
     WHERE parent.BASELOTNO = parent.ORGLOTNO
     AND parent.ORGLOTNO = c.ORGLOTNO
     AND ROWNUM = 1) IN (@chipMakingList)
GROUP BY
d.BASELOTNO, 
c.ORGLOTNO, 
d.EVENTTIME, 
e.opname,
c.MONO,
d.STATUS,
c.CREATEDATE,
u.username,  
d.PLM_PURPOSE,
d.STAY_REASON,
d.PLM_REMARK,
CASE 
    WHEN d.opno LIKE '%RW%' THEN d.SMALLSHORTNAME
    ELSE e.BIGSHORTNAME 
END
ORDER BY
COUNT(a.BASELOTNO) DESC   ";
            var mesDb = _sugarClient.AsTenant().GetConnection("MES");
            var inpuDate = string.Empty;



            #region 获取按钮的固定日期 
            if (!string.IsNullOrWhiteSpace(request.IsDetailDate))  // 这里先暂定 ，它是甘特图里面获取某个日期的按钮操作 
            {
                //var inpuDate = DateTime.Now.AddDays(-2).ToString("yyyy-MM-dd"); // "2025-10-27";

                var cuTime = Convert.ToDateTime(request.IsDetailDate);
                inpuDate = cuTime.ToString("yyyy-MM-dd");
             
                new1127_VersionSQL = @"                    SELECT
                                d.BASELOTNO AS BaseLotNo,
                                d.PLM_PURPOSE AS BatchUse,
                                c.MONO AS MoNo,
                                u.username AS ChipMakingName, 
                                d.STATUS as Status,
                                CASE 
                                    WHEN d.opno LIKE '%RW%' THEN d.SMALLSHORTNAME
                                    ELSE e.BIGSHORTNAME 
                                END AS CurrentProcess,
                                e.opname AS CurrentNode,
                                d.EVENTTIME as LastestOperateTime,
                                c.CREATEDATE as BatchCreateTime,
                                d.STAY_REASON as StayReason,
                                COUNT(a.BASELOTNO) AS CountToday,   
                                COALESCE(ROUND(SUM((a.ENDTIME - a.STARTTIME) * 24 * 60), 2), 0) AS TotalMinutes,
                                d.PLM_REMARK as remark
                FROM
                MESPROD.TBLWIPLOTSTATE d
                LEFT JOIN MESPROD.TBLWIPLOTLOG a ON
                a.BASELOTNO = d.BASELOTNO
                AND a.STARTTIME IS NOT NULL
                AND a.ENDTIME IS NOT NULL
                AND a.STARTTIME >= TRUNC(  TO_DATE(@inpuDate, 'YYYY-MM-DD' ) - 1 ) + 17/24  
                AND a.ENDTIME  < TRUNC( TO_DATE(@inpuDate, 'YYYY-MM-DD' ) ) + 17/24 
                LEFT JOIN MESPROD.TBLWIPCONT_EQUIPMENT b ON a.LOTSERIAL = b.LOTSERIAL
                LEFT JOIN MESPROD.TBLWIPLOTBASIS c ON c.BASELOTNO = d.LOTNO
                LEFT JOIN MESPROD.TBLOPBASIS e ON e.opno = d.opno
                LEFT JOIN MESPROD.TBLUSRUSERBASIS u ON u.userno = (
                    SELECT parent.CREATOR
                    FROM MESPROD.TBLWIPLOTBASIS parent
                    WHERE parent.BASELOTNO = parent.ORGLOTNO
                    AND parent.ORGLOTNO = c.ORGLOTNO
                    AND ROWNUM = 1
                )  
                WHERE
                c.PRODUCTNO IN (@productNos)  AND d.STATUS <99
                AND (SELECT parent.CREATOR
                     FROM MESPROD.TBLWIPLOTBASIS parent
                     WHERE parent.BASELOTNO = parent.ORGLOTNO
                     AND parent.ORGLOTNO = c.ORGLOTNO
                     AND ROWNUM = 1) IN (@chipMakingList)
                GROUP BY
                d.BASELOTNO, 
                c.ORGLOTNO, 
                d.EVENTTIME, 
                e.opname,
                c.MONO,
                d.STATUS,
                c.CREATEDATE,
                u.username,  
                d.PLM_PURPOSE,
                d.STAY_REASON,
                d.PLM_REMARK,
                CASE 
                    WHEN d.opno LIKE '%RW%' THEN d.SMALLSHORTNAME
                    ELSE e.BIGSHORTNAME 
                END
                ORDER BY
                COUNT(a.BASELOTNO) DESC   ";

                var list3 = await mesDb.Ado.SqlQueryAsync<MesInfomationResp>(new1127_VersionSQL, new { inpuDate, productNos, chipMakingList });

              
                NewMethod(list3);

                result.data = list3;

                return result;
            }
            #endregion


            // 带参数
            var list = await mesDb.Ado.SqlQueryAsync<MesInfomationResp>(new1127_VersionSQL, new { productNos, chipMakingList });
            NewMethod(list);

            result.data = list;

            return result;
        }

        private static void NewMethod(List<MesInfomationResp> list)
        {
            #region 批号状态文字提示
            foreach (var item in list)
            {
                // 90%以上的场景(尤其是中大型项目、需要多语言、状态可能变更的项目),选择后端返回数字 + 前端映射文字
                // 仅小型、简单、固定状态的项目，可简化为后端返回文字
                // 核心原则:状态表示(数字) 由后端控制，展示文案（文字）由前端控制，解耦前后端，提升可维护性金和扩展性。
                if (item.status == 0)
                {
                    item.statusText = "Queue";
                }
                else if (item.status == 1)
                {
                    item.statusText = "Running";
                }
                else if (item.status == 2)
                {
                    item.statusText = "Wait";
                }
                else if (item.status == 3)
                {
                    item.statusText = "Hold";
                }
                else if (item.status == 4)
                {
                    item.statusText = "Complete";
                }
                else if (item.status == 5)
                {
                    item.statusText = "OS";
                }
                else if (item.status == 11)
                {
                    item.statusText = "INV";
                }
                else if (item.status == 12)
                {
                    item.statusText = "Scrap INV";
                }
                else if (item.status == 99)
                {
                    item.statusText = "Closed";
                }
            }
            #endregion
        }


        /// <summary>
        ///  根据批号获取作业站数据  || 增加时间 2025年12月5日18:00:51  产品编号去掉
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>

        public async Task<TableData> GetMesJobByLotNo(GetMesJobByLotNoReq request)
        {
            var loginContext = _auth.GetCurrentUser();
            if (string.IsNullOrWhiteSpace(request.LOTNO))
            {
                throw new CommonException("登录已过期", Define.INVALID_TOKEN);
            }

            var LOTNO = request.LOTNO;
            var inpuDate = string.Empty;
            if (!string.IsNullOrWhiteSpace(request.IsDetailDate))
            {
                //var inpuDate = DateTime.Now.AddDays(-2).ToString("yyyy-MM-dd"); // "2025-10-27";
                var cuTime = Convert.ToDateTime(request.IsDetailDate);
                 inpuDate = cuTime.ToString("yyyy-MM-dd");
            }
            else  //前端没传时间则默认为 今天的时间
            {
                inpuDate = DateTime.Now.ToString("yyyy-MM-dd");
            }
           
            var result = new TableData();

            //RefAsync<int> totalNumber = 0;
            var newSQL = @"     SELECT
	m.LOTNO   ,
	m.OPNO ,
	m.OPNAME ,  
	m.PROCESSNO,
	v1.LG_EQUIPMENTNO ,
	v1.starttime ,
		v1.endtime ,
	v2.LG_USERNO,
		v2.LG_BRNO,
	v3.LG_MATERIALNO ,
	v3.LG_materialname 
FROM
	MESPROD.RPT_LotHistory m
	LEFT JOIN ( SELECT listagg ( DISTINCT EQUIPMENTNO, ',' ) LG_EQUIPMENTNO, starttime, endtime, LOGGROUPSERIAL FROM MESPROD.TBLWIPCONT_EQUIPMENT GROUP BY LOGGROUPSERIAL, starttime, endtime ) v1 ON m.LOGGROUPSERIAL = v1.LOGGROUPSERIAL
	LEFT JOIN ( SELECT listagg ( DISTINCT USERNO, ',' ) LG_USERNO, listagg ( DISTINCT BRNO, ',' ) LG_BRNO, LOGGROUPSERIAL FROM MESPROD.TBLWIPCONT_EMPLOYEE GROUP BY LOGGROUPSERIAL ) V2 ON m.LOGGROUPSERIAL = v2.LOGGROUPSERIAL
	LEFT JOIN (
	SELECT
		listagg ( DISTINCT a.MATERIALNO, ',' ) LG_MATERIALNO,
		listagg ( DISTINCT b.materialname, ',' ) LG_materialname,
		a.LOGGROUPSERIAL 
	FROM
		MESPROD.tblWIPCout_supplementMTL a
		LEFT JOIN MESPROD.tblmtlmaterialbasis b ON a.materialno = b.materialno 
	GROUP BY
		a.LOGGROUPSERIAL 
	) V3 ON m.LOGGROUPSERIAL = v3.LOGGROUPSERIAL 
WHERE
	m.lotno = @LOTNO  AND v1.STARTTIME >= TRUNC( TO_DATE(@inpuDate, 'YYYY-MM-DD' ) -1 ) + 17/24 
  AND v1.ENDTIME < TRUNC( TO_DATE(@inpuDate, 'YYYY-MM-DD' ) ) + 17/24 
	AND m.DTYPE = 9    ";

            //  'LEEMT59-084NPM580M-7'
            var mesDb = _sugarClient.AsTenant().GetConnection("MES");

            // 带参数 	m.lotno = @LOTNO
            var list = await mesDb.Ado.SqlQueryAsync<MesJobsResp>(newSQL, new { LOTNO,inpuDate });
            //var list = await mesDb.Ado.SqlQueryAsync<MesJobsResp>(newSQL);

            //原始数据
            var originalList = list.Select(e => e.lg_userNo).Distinct().ToList(); //这里有逗号分隔的字符串  这样去重有问题

            // 核心逻辑：拆分 =》去重 =》提取
            var nextResultList = originalList.SelectMany(e => e.Split(',', StringSplitOptions.RemoveEmptyEntries))
                .Distinct(StringComparer.OrdinalIgnoreCase)
                .Where(e => !string.IsNullOrEmpty(e))
                .ToList();

            var userNameList = await _sugarClient.AsTenant().QueryableWithAttr<User>()
                            .Where(e => e.Status == 0)
                            .WhereIF(nextResultList.Count > 0 , e=> nextResultList.Contains(e.Id))
                            .Select(e => new User()
                            {
                                Id = e.Id,
                                Name = e.Name
                            })
                            //.Mapper((item ,cache) => 
                            //{ 
                            //    //这个作业人员还有可能存在多个
                            //})
                            .ToListAsync();
            foreach (var item in list)
            {
                if (item.lg_userNo.Contains(','))
                {
                    var strA = item.lg_userNo.Split(',');
                    var strName = string.Empty;
                    foreach (var itemSP in strA)
                    {
                        strName+= userNameList.FirstOrDefault(e => e.Id == itemSP)?.Name +" 、 ";
                    }

                    item.lg_userNo = strName;
                }
                else
                {
                    item.lg_userNo = userNameList.FirstOrDefault(e => e.Id == item.lg_userNo)?.Name;
                }

                var start = Convert.ToDateTime(item.startTime);
                var end = Convert.ToDateTime(item.endTime);
                var  cuNextResultTime = (end - start);
                item.minusTime = cuNextResultTime.Minutes.ToString() +"分钟";
              
               
            }
            result.data = list;

            return result;
        }

        /// <summary>
        /// 获取 MES 产品基本资料 
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public async Task<TableData> GetMesProductBasisList(QueryTaskMainListReq request)
        {
            var loginContext = _auth.GetCurrentUser();
            if (loginContext == null)
            {
                throw new CommonException("登录已过期", Define.INVALID_TOKEN);
            }


            var result = new TableData();
            RefAsync<int> totalNumber = 0;

             result.data = await _sugarClient.AsTenant().QueryableWithAttr<TBLPRDPRODUCTBASIS>()
                   .WhereIF(!string.IsNullOrWhiteSpace(request.key) , e=> e.PRODUCTNAME.Contains(request.key))
                 .Select(e => new TBLPRDPRODUCTBASIS()
                 {
                     PRODUCTNAME = e.PRODUCTNAME,
                     PRODUCTVERSION = e.PRODUCTVERSION,
                     PRODUCTNO = e.PRODUCTNO,
                 })
                 .Mapper((item, cache) =>
                 {

                 })
                .ToPageListAsync(request.page,request.limit, totalNumber); 
       
            result.count = totalNumber;
            return result;
        }

        #region 任务信息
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
            result.data = objs.OrderBy(u => u.Id)
            .Skip((request.page - 1) * request.limit)
            .Take(request.limit);
            result.count =await objs.CountAsync();
            return result;
        }



        private List<string> GetUserNameByStrId(string strInput)
        {
            return _sugarClient.AsTenant().QueryableWithAttr<User>()
            .Where(u => strInput.Contains(u.Id))
            .Select(u => u.Name).ToList();
        }


        /// <summary>
        ///  这里和 项目分解是同一个意思 。。
        /// </summary>
        /// <param name="obj"></param>
        /// <exception cref="CommonException"></exception>
        public void AddTask(AddOrUpdateTaskMainReq obj)
        {
            if (string.IsNullOrEmpty(obj.ParentId))
            {
                throw new CommonException("父节点不能为空", Define.INVALID_TOKEN);
            }

            if (string.IsNullOrEmpty(obj.TaskLabel))
            {
                throw new CommonException("项目类型不能为空", Define.INVALID_TOKEN);
            }

            var topMain_ManagerList = _sugarClient.AsTenant().QueryableWithAttr<TaskMain>().Where(e => e.Id == obj.ProjectId)
                .Select(e => e.ManagerList)
                .First();

            var user = _auth.GetCurrentUser().User;
            var addObj = obj.MapTo<TaskMain>();
            addObj.TaskStatus = ProjectStatus.未开始;
            addObj.Progress = 0;
            addObj.CreateUser = user.Id;
            addObj.CreateTime = DateTime.Now;


            //var ownerNames = UnitWork.Find<User>(u => obj.OwnerList.Contains(u.Id)).Select(u => u.Name).ToList();
            var ownerNames = GetUserNameByStrId(obj.OwnerList);

            addObj.ManagerList = topMain_ManagerList; //2026年6月15日16:35:30  补足
            addObj.OwnerNames = string.Join(",", ownerNames);
            UnitWork.Add(addObj);
            //添加日志
            UnitWork.Add(new TaskLog
            {
                ProjectId = obj.ProjectId,
                TaskId = addObj.Id,
                LogType = TaskLogType.创建,
                LogContent = "【创建】" + user.Name + $"创建了任务{addObj.TaskName}",
                CreateUser = user.Id,
                CreateTime = DateTime.Now
            });
            UnitWork.Save();
        }


        public async Task SaveProductReport(SaveProductReportReq obj)
        {
            if (string.IsNullOrEmpty(obj.ProjectId))
            {
                throw new CommonException("项目ID不能为空", Define.INVALID_TOKEN);
            }
            var user = _auth.GetCurrentUser().User;
            //
            //addObj.TaskStatus = ProjectStatus.未开始;
            //addObj.Progress = 0;
            //addObj.CreateUser = user.Id;
            //addObj.CreateTime = DateTime.Now;

            //  Existence is the basis for updating  (存在即更新)
            var exObj = await _sugarClient.AsTenant().QueryableWithAttr<TopProject>().Where(e => e.ProjectId == obj.ProjectId).FirstAsync();
            var addObj = obj.MapTo<TopProject>();
            addObj.CreateTime = DateTime.Now;
            addObj.CreateUser = user.Account;
            if (exObj == null )
            {
                //if (addObj.SampleTime.is)
                //{

                //}
                // 样件时间 和量产时间为空的时候要处理下
                await _sugarClient.AsTenant().InsertableWithAttr<TopProject>(addObj).ExecuteCommandAsync();

            }
            else
            {
                //exObj = obj.MapTo<TopProject>();
                await _sugarClient.AsTenant().DeleteableWithAttr<TopProject>(exObj).ExecuteCommandAsync();
       
                var sssResult = await _sugarClient.AsTenant().InsertableWithAttr<TopProject>(addObj).ExecuteCommandAsync();
            }

        }


        public async Task<TableData> GetProductReportById(SaveProductReportReq obj)
        {
            var returnData = new TableData();
            //if (!string.IsNullOrWhiteSpace(obj.ProjectId))
            //{

            returnData.data = await _sugarClient.AsTenant().QueryableWithAttr<TopProject>()
                                    .Where(e => e.ProjectId == obj.ProjectId)
                                    .Select(e => new TopProject())
                                     .Mapper((item, cache) =>
                                     {
                                        
                                     })
                                    .ToListAsync();

   
            //}


            return returnData;
        }

        public void AddTaskCore(AddOrUpdateTaskMainReq obj)
        {
            try
            {
                ConvertToReq tryObj = JsonConvert.DeserializeObject<ConvertToReq>(obj.FrmData);

                if (string.IsNullOrWhiteSpace(tryObj.project_name) || string.IsNullOrWhiteSpace(tryObj.project_id)
                    || string.IsNullOrWhiteSpace(tryObj.parent_id))
                {
                    throw new CommonException("项目ID 以及 父节点不能为空", Define.INVALID_TOKEN);
                }


                //var user = _auth.GetCurrentUser().User;  //这里要跳过sso的验证 - -、 直接根据createId创建人的工号来处理
                var addObj = obj.MapTo<TaskMain>();
                addObj.TaskStatus = ProjectStatus.未开始;
                addObj.Progress = 0;
                addObj.CreateTime = DateTime.Now;
                addObj.CreateUser = tryObj.create_id; // user.Id;
                addObj.ProjectId = tryObj.project_id;

                var preData = new TaskMain();
                if (tryObj.parent_id =="0")
                {
                    addObj.ParentId = tryObj.project_id;
                    preData = _sugarClient.AsTenant().QueryableWithAttr<TaskMain>().Where(e => e.Id == tryObj.project_id).First();
                }
                else
                {
                     preData = _sugarClient.AsTenant().QueryableWithAttr<TaskMain>().Where(e => e.Id == tryObj.parent_id).First();
                    addObj.ParentId = tryObj.parent_id;
                }
            
                addObj.TaskName = tryObj.project_name;
                addObj.GanttType = "Task";

                //var ownerNames = UnitWork.Find<User>(u => obj.OwnerList.Contains(u.Id)).Select(u => u.Name).ToList();
                //var ownerNames = GetUserNameByStrId(obj.OwnerList);

                //addObj.OwnerNames = string.Join(",", ownerNames);
                //自动继承上一个节点的负责人

              
                if (preData != null)
                {
                    addObj.OwnerList = preData.OwnerList;
                    addObj.Sort = preData.Sort;
                    addObj.OwnerNames = preData.OwnerNames;
                    addObj.GanttType = preData.GanttType;
                }

                if (addObj.Id == "string") //奇怪这里会出现值为string的情况
                {
                    addObj.Id = Guid.NewGuid().ToString();
                }


                UnitWork.Add(addObj);

                #region 修改对应业务表的数据 1105 2025年11月5日19:00:08 ,比如 process_trial_task ，process_trial_task222

                #endregion
                //添加日志
                UnitWork.Add(new TaskLog
                {
                    ProjectId = tryObj.project_id,
                    TaskId = addObj.Id,
                    LogType = TaskLogType.创建,
                    LogContent = "【工艺试验流程审批通过,创建】" + tryObj.create_id + $"创建了任务{addObj.TaskName}",
                    CreateUser = tryObj.create_id,
                    CreateTime = DateTime.Now
                });
                UnitWork.Save();
            }
            catch (Exception ex)
            {
                var exceptionLog = new SysLog
                {
                    Content = obj.Id + $"{ex.Message}====>{ex.StackTrace}",
                    Result = 1,
                    CreateTime = DateTime.Now,
                    CreateId = obj.CreateUser,// user.User.Id,
                    CreateName = obj.CreateUser,
                    TypeName = $"PLM工艺试验流程回调异常:",

                };
                UnitWork.Add(exceptionLog);
                UnitWork.Save();
            }
        }


        /// <summary>
        /// 
        /// </summary>
        /// <param name="obj"></param>
        /// <returns></returns>
        public async Task<TableData> GetOrgUserById(AddOrUpdateTaskMainReq obj)
        {
            var returnData = new  TableData();
            if (!string.IsNullOrWhiteSpace(obj.Id))
            {
                var queryList = obj.Id.Split(',').ToList();
                var userDATA = new List<string>();
                await _sugarClient.AsTenant().QueryableWithAttr<SysOrg>()
                                    .Where(e => queryList.Contains(e.Id))
                                    .Select(e => e.ChairmanId)
                                     .Mapper((item, cache) =>
                                     {
                                         if (!string.IsNullOrWhiteSpace(item))
                                         {
                                             var userIdData = item.Split(',');
                                             var strs = _sugarClient.AsTenant().QueryableWithAttr<User>()
                                                    .Where(e => userIdData.Contains(e.Account))
                                                    .Select(e => e.Name)
                                                    .ToList();

                                             foreach (var itemStr in strs)
                                             {
                                                 userDATA.Add(itemStr);
                                             }
                                     

                                           
                                         }
                                     })
                                    .ToListAsync();

                returnData.data += string.Join(",", userDATA);
            }


            return returnData;
        }
        /// <summary>
        /// 
        /// </summary>
        /// <param name="obj"></param>
        public void UpdateTask(AddOrUpdateTaskMainReq obj)
        {
            var topData_Label = _sugarClient.AsTenant().QueryableWithAttr<TaskMain>()
                            .Where(e => e.Id == obj.ProjectId).Select(e => e.TaskLabel).First();

            if (string.IsNullOrWhiteSpace(topData_Label)) 
            {
                throw new ArgumentException("TaskLabel：当前TaskLabel数据为空");
            }

            var ownerIds= _sugarClient.AsTenant().QueryableWithAttr<User>()
            .Where(u => obj.ownerNames.Contains(u.Name))  // 注意 这里是用户名称
            .Select(u => u.Id).ToList();

            UnitWork.Update<TaskMain>(u => u.Id == obj.Id, u => new TaskMain
            {
                TaskName = obj.TaskName,
                Progress = obj.Progress,
                PlanEndTime = obj.PlanEndTime,
                PlanStartTime = obj.PlanStartTime,
                TaskLabel = topData_Label, //obj.TaskLabel,
                TaskLevel = obj.TaskLevel,
                //OwnerList = obj.OwnerList, //这里有问题 
                OwnerList = string.Join(",", ownerIds),
                TaskContent = obj.TaskContent,
                Sort = obj.Sort,
                //OwnerNames = string.Join(",", ownerNames),
                OwnerNames = string.Join(",", obj.ownerNames),
                FilePath = obj.FilePath,
                Bak1 = obj.Bak1,
                Bak2 = obj.Bak2,
                Bak3 = obj.Bak3,
                Bak4 = obj.Bak4,
                //Bak5 = obj.Bak5,
            });
            //添加日志
            var user = _auth.GetCurrentUser().User;
            UnitWork.Add(new TaskLog
            {
                ProjectId = obj.ProjectId,
                TaskId = obj.Id,
                LogType = TaskLogType.修改,
                LogContent = "【修改】" + user.Name + $"修改了任务{obj.TaskName}",
                CreateUser = user.Id,
                CreateTime = DateTime.Now
            });
            UnitWork.Save();
        }


        /// <summary>
        /// 2025年9月11日15:01:26    MainUpdateTask
        /// </summary>
        /// <param name="obj"></param>
        public void MainUpdateTask(MainUpdateTaskReq obj)
        {
            var topData_Label = _sugarClient.AsTenant().QueryableWithAttr<TaskMain>()
                .Where(e => e.Id == obj.ProjectId).Select(e => e.TaskLabel).First();

            if (string.IsNullOrWhiteSpace(topData_Label))
            {
                throw new ArgumentException("TaskLabel：当前TaskLabel数据为空");
            }

            var ownerIds = _sugarClient.AsTenant().QueryableWithAttr<User>()
            .Where(u => obj.ownerNames.Contains(u.Name))  // 注意 这里是用户名称
            .Select(u => u.Id).ToList();


            // 2026年4月17日14:13:59  新增协助人 补足逻辑

            //updateObj.AssistantList = obj.AssistantList;

            List<string> asNames = GetAssistantNames(obj);
            //updateObj.AssistantNames = string.Join(",", asNames);

            UnitWork.Update<TaskMain>(u => u.Id == obj.Id, u => new TaskMain
            {
                TaskName = obj.TaskName,
                Progress = obj.Progress,
                PlanEndTime = obj.PlanEndTime,
                PlanStartTime = obj.PlanStartTime,
                TaskLabel = topData_Label,//obj.TaskLabel,
                TaskLevel = obj.TaskLevel,
                //GanttType = obj.GanttType,
                TaskStatus = obj.TaskStatus, // 2025年10月20日09:34:59 new 新增反馈 何佳（LY000260）的问题
                //OwnerList = obj.OwnerList, //这里有问题 
                OwnerList = string.Join(",", ownerIds),
                TaskContent = obj.TaskContent,
                CompletionStandard = obj.CompletionStandard,
                Sort = obj.Sort,
                AssistantList = obj.AssistantList,
                AssistantNames = string.Join(",", asNames),
                //OwnerNames = string.Join(",", ownerNames),
                OwnerNames = string.Join(",", obj.ownerNames),
                FilePath = obj.FilePath,
                Bak1 = obj.Bak1,
                Bak2 = obj.Bak2,
                Bak3 = obj.Bak3,
                Bak4 = obj.Bak4,
                //Bak5 = obj.Bak5,
            });
            //添加日志
            var user = _auth.GetCurrentUser().User;
            UnitWork.Add(new TaskLog
            {
                ProjectId = obj.ProjectId,
                TaskId = obj.Id,
                LogType = TaskLogType.修改,
                LogContent = "【修改】" + user.Name + $"修改了任务{obj.TaskName}",
                CreateUser = user.Id,
                CreateTime = DateTime.Now
            });
            UnitWork.Save();
        }


        private List<string> GetAssistantNames(MainUpdateTaskReq obj)
        {
            return _sugarClient.AsTenant().QueryableWithAttr<User>()
            .Where(u => obj.AssistantList.Contains(u.Id))
            .Select(u => u.Name).ToList();
        }


        public void DeleteTask(string[] ids)
        {
            var user = _auth.GetCurrentUser().User;
            foreach (var id in ids)
            {
                var obj = UnitWork.Find<TaskMain>(u => u.Id == id).FirstOrDefault();
                if (obj != null)
                {
                    //UnitWork.Delete<TaskMain>(u => u.Id == id);
                    obj.IsDelete = true;

                    _sugarClient.AsTenant().UpdateableWithAttr<TaskMain>(obj).ExecuteCommand();

                    //添加日志
                    UnitWork.Add(new TaskLog
                    {
                        ProjectId = obj.ProjectId,
                        TaskId = obj.Id,
                        LogType = TaskLogType.删除,
                        LogContent = "【删除】" + user.Name + $"删除了任务{obj.TaskName}",
                        CreateUser = user.Id,
                        CreateTime = DateTime.Now
                    });
                }
            }


            UnitWork.Save();

            // 步骤1：获取所有待删除的节点ID（包括根节点+所有子节点）
            var rootId = ids[0];
            List<string> deleteIds = GetAllChildIdsByIteration(rootId);

            if (!deleteIds.Any())
            {
              //return false
            }


            if (deleteIds.Count > 0 )
            {
                // 步骤2：批量删除（效率远高于逐个删除）
                //int deleteCount = _sugarClient.AsTenant().DeleteableWithAttr<TaskMain>()
                //                     .In(deleteIds) // 
                //                     .ExecuteCommand();

                var logic_Delete_DATA = _sugarClient.AsTenant().QueryableWithAttr<TaskMain>().In(deleteIds).Mapper((item, cache) =>
                {
                    item.IsDelete = true;
                }).ToList();
                              //.In(deleteIds) // 批量传入待删除ID
                int deleteCount = _sugarClient.AsTenant().UpdateableWithAttr<TaskMain>(logic_Delete_DATA)
                              .ExecuteCommand();
            }
            


    
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="ids"></param>
        public void DeleteGreenTask(string[] ids)
        {
            var user = _auth.GetCurrentUser().User;
            foreach (var id in ids)
            {
                var obj = UnitWork.Find<TaskMain_Green>(u => u.Id == id).FirstOrDefault();
                if (obj != null)
                {
           
                    obj.IsDelete = true;

                    _sugarClient.AsTenant().UpdateableWithAttr<TaskMain_Green>(obj).ExecuteCommand();

                    //添加日志
                    UnitWork.Add(new TaskLog
                    {
                        ProjectId = obj.ProjectId,
                        TaskId = obj.Id,
                        LogType = TaskLogType.删除,
                        LogContent = "【删除】" + user.Name + $"删除了未立项项目{obj.TaskName}",
                        CreateUser = user.Id,
                        CreateTime = DateTime.Now
                    });
                }
            }


            UnitWork.Save();

         

        }

        /// <summary>
        /// 【推荐】迭代方式获取所有子节点ID（避免递归栈溢出）
        /// </summary>
        /// <param name="rootId">根节点ID</param>
        /// <returns>所有待删除ID集合</returns>
        private List<string> GetAllChildIdsByIteration(string rootId)
        {
            List<string> allIds = new List<string>();
            // 用队列存储待查询的节点ID（迭代核心）
            Queue<string> queue = new Queue<string>();
            queue.Enqueue(rootId);

            while (queue.Count > 0)
            {
                string currentId = queue.Dequeue();
                allIds.Add(currentId);

                // 查询当前节点的直接子节点ID
                List<string> childIds = _sugarClient.AsTenant().QueryableWithAttr<TaskMain>()
                                       .Where(d => d.ParentId == currentId )
                                       .Select(d => d.Id)
                                       .ToList();

                // 子节点入队，继续迭代查询
                foreach (string childId in childIds)
                {
                    queue.Enqueue(childId);
                }
            }

            return allIds;
        }
        #endregion



        //根据TaskStatus在TaskMain表内分组统计数量
        public async Task<List<TaskMainGroupByStatusResponse>> GetTaskMainGroupByTaskStatusAsync()
        {
            var result = await Repository.Find(exp: null)
                .GroupBy(u => u.TaskStatus)
                .Select(g => new TaskMainGroupByStatusResponse
                {
                    TaskStatus = g.Key,
                    Count = g.Count()
                }).ToListAsync();
            return result;
        }


        public async Task<bool> RecursionApproval(QueryApproveTaskReq input)
        {
            var user = _auth.GetCurrentUser().User;
            if (input.ids.Length <= 0 )
            {
                throw new Exception("参数不正确");

            }


            var taskId = input.ids[0];

            var rootNode = await _sugarClient.AsTenant().QueryableWithAttr<TaskMain>()
                                    .Where(e => e.Id == taskId) //&& e.ParentId == "0")
                                    .FirstAsync();

            if (rootNode == null)
            {
                //传入的不是根节点，不执行更新逻辑
                return false;
            }

            //根节点逻辑
            var allNodeIds = new List<string>();
            GetAllChildNodeIds(input.ids[0], allNodeIds);

            var updateResult = await _sugarClient.Updateable<TaskMain>()
                    //.SetColumns(t => t.ApprovalStatus, 1)  // 1表示审核通过
                              .SetColumns(t => t.ApprovalStatus, input.ApproveStatus)
                    .Where(t => allNodeIds.Contains(t.Id))
                    .ExecuteCommandAsync(); //执行更新 ，返回受影响行数


            var taskLogInsert = new TaskLog
            {
                ProjectId = "",
                TaskId = taskId,
                LogType = TaskLogType.审批,
                LogContent = "【项目审批（无）】" + user.Name + $"审核了任务",
                CreateUser = user.Id,
                CreateTime = DateTime.Now
            };

            if (input.ApproveStatus == 3) //
            {
                taskLogInsert.LogContent = "【项目审批（负责人）】" + user.Name + $"审核了任务";
            }
            else if (input.ApproveStatus == 1)
            {
                taskLogInsert.LogContent = "【项目审批（部门领导）】" + user.Name + $"审核了任务";
            }

            await _sugarClient.Insertable<TaskLog>(taskLogInsert).ExecuteCommandAsync();

            return updateResult > 0;
        }


        private  void GetAllChildNodeIds(string parentId , List<string> nodeIds)
        {
            nodeIds.Add(parentId);

            var childNodes =  _sugarClient.AsTenant().QueryableWithAttr<TaskMain>()
                    .Where(e => e.ParentId == parentId).Select(e => e.Id).ToList();

            foreach (var item in childNodes)
            {
                GetAllChildNodeIds(item, nodeIds);
            }
        }
        #region 执行任务
        //任务分派
        public void AssignTask(QueryAssignTaskReq obj)
        {
            //任务分派即修改任务的负责人
            //var ownerNames = UnitWork.Find<User>(u => obj.OwnerList.Contains(u.Id)).Select(u => u.Name).ToList();
            var ownerNames = GetUserNameByStrId(obj.OwnerList);


            UnitWork.Update<TaskMain>(u => u.Id == obj.TaskId, u => new TaskMain
            {
                OwnerList = obj.OwnerList,
                OwnerNames = string.Join(",", ownerNames)
            });
            //添加日志
            var user = _auth.GetCurrentUser().User;
            UnitWork.Add(new TaskLog
            {
                ProjectId = obj.ProjectId,
                TaskId = obj.TaskId,
                LogType = TaskLogType.分派,
                LogContent = "【分派】" + user.Name + $"分派了任务给{obj.OwnerList}",
                CreateUser = user.Id,
                CreateTime = DateTime.Now
            });
            UnitWork.Save();
        }

        /// <summary>
        /// 工作汇报
        /// </summary>
        /// <param name="obj"></param>
        public void WorkReport(QueryReportTaskReq obj)
        {
            var user = _auth.GetCurrentUser().User;
            #region 非工艺类项目  工作汇报提交限制。
            //var listProjectType = new List<string>();
            var listLabel = new List<string>();
            listLabel.Add("二极管研发项目");
            listLabel.Add("封装研发项目");
            listLabel.Add("MOS研发项目");
            listLabel.Add("芯片其他研发项目");
            listLabel.Add("设备导入项目");
            //listLabel.Add("电源研发项目");// 罗工说不控制
            var limitData = _sugarClient.Queryable<TaskMain>()
                .Where(e => e.Id == obj.ProjectId && e.ParentId == "0")
                .Select(e => new TaskMain()
                { 
                    Id = e.Id ,
                    TaskLabel = e.TaskLabel,
                    OrgId = e.OrgId ,
                    OwnerList = e.OwnerList, // 负责人。
                })
                .First();

            if (limitData == null) throw new ArgumentException("数据异常：当前项目数据为空");


            if (listLabel.Contains(limitData.TaskLabel))
            {
                var cuAccount = user.Id;
                if (!limitData.OwnerList.Contains(cuAccount))
                {
                    throw new ArgumentException("当前项目只能由负责人提交工作汇报");
                }
            }

            var taskMain = UnitWork.Find<TaskMain>(u => u.Id == obj.TaskId).FirstOrDefault();
            if (taskMain == null )
            {
                throw new ArgumentException("数据异常");
            }

            if (taskMain.ParentId == "0")
            {
                throw new ArgumentException("根节点项目不能汇报");
            }


            if (taskMain.GanttType == "Stage")
            {
                throw new ArgumentException("类型是Stage的不能汇报"); //参数异常
            }
            #endregion

            //工作汇报为提交新的日志记录，并更新任务进度
            #region 工作汇报的时候加个可以填写创建时间的地放  [这个有没有办法补之前的记录]
            var strNowTime = obj.CreateTime;
            if (strNowTime != null && strNowTime.Year <= DateTime.Now.Year && strNowTime.Year >= 2020)
            {

            }
            else
            {
                strNowTime = DateTime.Now;
            } 
            #endregion

            var work_report_id = Guid.NewGuid().ToString();

            //if (taskMain.TaskStatus == "已审核")
            //{

            //}
            //if (taskMain.Id )
            //{

            //}

            var add_taskLog = new TaskLog
            {
                ProjectId = obj.ProjectId,//这个是前端传过来的
                TaskId = obj.TaskId,
                LogType = TaskLogType.汇报,
                LogContent = "【汇报】" + user.Name + $"提交了工作汇报",
                CreateUser = user.Id,
                // 增加审批时，需要的工作汇报ID
                WorkReportId = obj.Progress >= 99 ? work_report_id : " no approval required",
                Progress = obj.Progress,
                CreateTime = DateTime.Now
            };
            UnitWork.Add(add_taskLog);
            //添加记录到任务详情表

            var re_mes_infoStr = string.Empty;
            if (!string.IsNullOrWhiteSpace(obj.MesInfomationList))
            {
                var tes_Obj = JsonConvert.DeserializeObject<List<MesInfomationResp>>(obj.MesInfomationList).Take(100).ToList();
                //var tes_Obj = JsonConvert.DeserializeObject<List<MesInfomationResp>>(obj.MesInfomationList).Take(2).ToList();
                if (tes_Obj.Count > 0)
                {
                    re_mes_infoStr = JsonConvert.SerializeObject(tes_Obj); //tes_Obj.ToString();
                }
          
            }
        
            UnitWork.Add(new TaskDetails
            {
                Id = work_report_id,
                ProjectId = obj.ProjectId,
                TaskId = add_taskLog.TaskId, //obj.TaskId,
                Progress = obj.Progress,
                OrgId = limitData.OrgId,
                IsTaskList = obj.IsTaskList, // 用于判断是否从 任务清单日历来的数据  2025年10月13日17:15:20 
                //MesInfomationList = obj.MesInfomationList,//2025年10月13日09:35:20 
                MesInfomationList = re_mes_infoStr,// 2026年10月9日16:31:04 
                WorkingHoursOfToday = obj.WorkingHoursOfToday,//今日工时
                ProductFlowState = obj.ProductFlowState,//制品流动状态
                ProblemsAndPlansToBeMade = obj.ProblemsAndPlansToBeMade,
                TodaySummary = obj.TodaySummary,
                FilePath = obj.FilePath,
                OtherDeptReportFile = obj.OtherDeptReportFile,
                PersonReportFile = obj.PersonReportFile,
                ReDeptReportFile = obj.ReDeptReportFile,
                CreateUser = user.Id,
                CreateTime =  strNowTime// DateTime.Now
            });
          
            if (taskMain != null ) {
                if (taskMain.TaskStatus !="已审核")
                {
                    taskMain.Progress = obj.Progress;

                    //  2026年4月15日10:21:49  现在想做成工作汇报已完成的进度成99  ， 审批完之后才是100

                    var auto_progress = 99;

                    taskMain.TaskStatus = taskMain.TaskStatus == ProjectStatus.未开始 && obj.Progress > 0 ? ProjectStatus.进行中 : obj.Progress == auto_progress ? ProjectStatus.已完成 : taskMain.TaskStatus;
                    // 设置任务开始时间为第一次提交的时间
                    taskMain.StartTime = taskMain.StartTime == null && obj.Progress > 0 ? DateTime.Now : taskMain.StartTime;


                    if (taskMain.Progress == auto_progress)
                    {
                        taskMain.SubTime = DateTime.Now;
                        taskMain.TaskStatus = ProjectStatus.已完成;  //补足 Completed .
                    }

                    if (string.IsNullOrWhiteSpace(taskMain.TaskLabel))
                    {
                        taskMain.TaskLabel = limitData.TaskLabel;//2026年6月12日08:49:29 
                    }
                }


            }
            UnitWork.Update(taskMain);

            if (taskMain.Progress >= 99)
            {
                // 如果是研发人员 则第一步首先需要自己审核  【 提醒】您有采购部-罗晓凤的[系统功能变更申请]需要处理 】
                // 如果是工艺开发 则直接由项目的管理负责人审核 

                //var sendMessage = "项目名称-任务名称 ==》审批结果 --  审批意见";
                //_messageApp.SendMsgTo("LY001102", $"【提醒】您有{sendMessage}，请尽快处理。", "/flowinstances/verify/");
            }


            //var topProject = _sugarClient.AsTenant().QueryableWithAttr<TaskMain>().

            #region 更新ORACLE 19C 对应数据
            if (!string.IsNullOrWhiteSpace(obj.MesInfomationList))
            {
                var getNewVersionObject = JsonConvert.DeserializeObject<List<MesInfomationResp>>(obj.MesInfomationList);

 
                if (getNewVersionObject.Count >0)
                {
                    BatchUpdateByRawSql(getNewVersionObject);
                }
               
            }
            #endregion

            UnitWork.Save();


    
        }



        /// <summary>
        /// 批量更新：每个批号对应不同的字段值（原生 Oracle SQL 方案）
        /// </summary>
        /// <param name="dto">接口入参（含多个批号及对应更新值）</param>
        /// <returns>影响的行数</returns>
        //public int BatchUpdateByRawSql(BatchLotUpdateDto dto)
        public int BatchUpdateByRawSql(List<MesInfomationResp> dto)
        {
            var mesDb = _sugarClient.AsTenant().GetConnection("MES");
            // 校验入参
            if ( !dto.Any())
                throw new ArgumentException("MES InfoMation 更新列表不能为空");

            // 去重批号（避免重复更新同一批号）
            var distinctItems = dto.GroupBy(x => x.baseLotNo)
                                               .Select(g => g.First())
                                               .ToList();

            // 1. 构建 PLM_PURPOSE 的 CASE WHEN 逻辑
            var plmPurposeCase = "CASE BASELOTNO ";
            foreach (var item in distinctItems)
            {
                // 转义单引号（Oracle 中单引号需用两个单引号表示）
                var safePurpose = item.batchUse?.Replace("'", "''") ?? "";
                plmPurposeCase += $"WHEN '{item.baseLotNo}' THEN '{safePurpose}' ";
            }
            plmPurposeCase += "ELSE PLM_PURPOSE END"; // 不匹配的批号保持原值

            // 2. 构建 PLM_REMARK 的 CASE WHEN 逻辑
            var plmRemarkCase = "CASE BASELOTNO ";
            foreach (var item in distinctItems)
            {
                var safeRemark = item.remark?.Replace("'", "''") ?? "";
                plmRemarkCase += $"WHEN '{item.baseLotNo}' THEN '{safeRemark}' ";
            }
            plmRemarkCase += "ELSE PLM_REMARK END";

            // 3. 构建 STAY_REASON 的 CASE WHEN 逻辑
            var stayReasonCase = "CASE BASELOTNO ";
            foreach (var item in distinctItems)
            {
                var safeReason = item.stayReason?.Replace("'", "''") ?? "";
                stayReasonCase += $"WHEN '{item.baseLotNo}' THEN '{safeReason}' ";
            }
            stayReasonCase += "ELSE STAY_REASON END";

            // 4. 构建 WHERE 条件（IN 所有批号，避免全表扫描）
            var lotNos = distinctItems.Select(x => $"'{x.baseLotNo.Replace("'", "''")}'").ToList();
            var whereCondition = $"WHERE BASELOTNO IN ({string.Join(",", lotNos)})";

            // 5. 拼接完整 Oracle 原生 SQL
            var sql = $@"UPDATE MESPROD.TBLWIPLOTSTATE
                     SET PLM_PURPOSE = {plmPurposeCase},
                         PLM_REMARK = {plmRemarkCase},
                         STAY_REASON = {stayReasonCase}
                     {whereCondition}";

            var debugSql = sql;
            // 6. SqlSugar 执行原生 SQL（返回影响行数）
            int affectedRows = mesDb.Ado.ExecuteCommand(sql);
            return affectedRows;
        }

        #region 个人任务清单

        /// <summary>
        /// 个人任务清单
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        /// <exception cref="CommonException"></exception>
        public async Task<TableData> PersonalTaskList(QueryTaskMainListReq request)
        {
            //查找责任人为当前用户的任务
            var loginContext = _auth.GetCurrentUser();
            if (loginContext == null)
            {
                throw new CommonException("登录已过期", Define.INVALID_TOKEN);
            }


            var userId = loginContext.User.Id; //ID 和 Account 一样的
            var objs = GetDataPrivilege("u");

            if (Define.SYSTEM_USERNAME != loginContext.User.Account)//System 可查所有的数据
            {
                objs = objs.Where(u => u.OwnerList.Contains(userId));
            }

            objs = objs.Where(u => u.GanttType == GanttType.任务);
            if (!string.IsNullOrEmpty(request.key))
            {
                objs = objs.Where(u => u.TaskName.Contains(request.key));
            }

            #region 点击日历组件中的具体日期从而触发的逻辑

            if (request.planStartTime.HasValue)
            {
                objs = objs.Where(e => e.PlanStartTime >= request.planStartTime.Value);
            }

            if (request.planEndTime.HasValue)
            {
                objs = objs.Where(e => e.PlanEndTime <= request.planEndTime.Value);
            }

            #endregion

            #region MyRegion
            var userData = await _sugarClient.AsTenant().QueryableWithAttr<User>()
                   .Where(e => e.Status == 0)
            //.Where(e => userIds.Contains(e.Id))
               .Select(e => new User()
               {
                   Id = e.Id,
                   Name = e.Name,
               })
            .ToListAsync();


            
            #endregion
            var result = new TableData();
            //request.limit = 100;
            //result.data = await objs.OrderBy(u => u.Id)
            // .Skip((request.page - 1) * request.limit)
            // .Take(request.limit);  //old
            var test0917_Result = await objs
                .Select(e=> new TaskMain() 
                { 
                    Id = e.Id,
                    CreateTime = e.CreateTime,
                    CreateUser= e.CreateUser,
                    Sort = e.Sort,
                    PlanStartTime = e.PlanStartTime,
                    PlanEndTime = e.PlanEndTime,
                    TaskStatus = e.TaskStatus,
                    Progress = e.Progress,
                    ProjectId = e.ProjectId,
                    OwnerList = e.OwnerList,
                    TaskLabel = e.TaskLabel,
                    GanttType = e.GanttType,
                    ParentId = e.ParentId,
                    TaskName = e.TaskName
                })
                .Skip((request.page - 1) * request.limit)
                .Take(request.limit)
                .ToListAsync();


            var rootTaskMain = await _sugarClient.Queryable<TaskMain>().Where(e => e.ParentId == "0")
                 .Select(e => new TaskMain()
                 {
                     Id = e.Id,
                     TaskName = e.TaskName,
                     ProductNos = e.ProductNos,
                 })
                 .ToListAsync();
            var listReturn = new List<TaskMainResp>();
            foreach (TaskMain item in test0917_Result)
            {
                var newItem = item.MapTo<TaskMainResp>();

                var rePeople = item.OwnerList; //这是负责人 LY000260,LY000960,LY001012

                if (item.OwnerList.Contains(userId))
                {
                    #region 查询递归顶级节点  -- 2025年10月22日17:32:38  为什么之前要这么写呢
                    //var parents = await _sugarClient.Queryable<TaskMain>().ToParentListAsync(it => it.ParentId, item.Id); //自动向上递归

                    //var topTask = parents.OrderBy(e => e.ParentId).FirstOrDefault(e => e.ParentId == "0");
                    var topTask = rootTaskMain.FirstOrDefault(e => e.Id == item.ProjectId);
                    newItem.TopTaskName = topTask?.TaskName;
                    newItem.ProductNos = topTask?.ProductNos;
                    if (string.IsNullOrWhiteSpace(newItem.TopTaskName))
                    {
                        continue;
                    }
                    #endregion

                    newItem.CreateUser = userData.FirstOrDefault(e => e.Id == userId)?.Name;
                    listReturn.Add(newItem);
                }

                continue;

            }

            result.data = listReturn;//test0917_Result;
            if (request.planStartTime.HasValue && request.planEndTime.HasValue)
            {
                result.count = listReturn.Count;//这里个人清单 列表点击日期进去详情的返回
            }
            else
            {
                //result.count = await objs.CountAsync();
                result.count = 0;// 这个总数在 日历组件中不重要
            }
        
            return result;
        } 
        #endregion

        //获取任务日志 GetTaskLog
        public async Task<TableData> GetTaskLog(QueryTaskLogListReq request)
        {
            var objs = UnitWork.Find<TaskLog>(u => u.TaskId == request.TaskId);
            var result = new TableData();
            result.data = objs.OrderBy(u => u.CreateTime)
                .Skip((request.page - 1) * request.limit)
                .Take(request.limit);
            result.count = await objs.CountAsync();
            return result;
        }

        /// <summary>
        /// 获取任务提交记录 GetTaskSubmitLog
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public async Task<TableData> GetTaskSubmitLog(QueryTaskLogListReq request)
        {
            //var objs = UnitWork.Find<TaskDetails>(u => u.TaskId == request.TaskId && u.DataFrom == 0); //任务ID 

            var result = new TableData();

            var data = await _sugarClient.AsTenant().QueryableWithAttr<TaskDetails>()
                            .Where(u => u.TaskId == request.TaskId && u.DataFrom == 0)

                            .Select(u => new TaskDetails()
                            {
                                CreateTime =u.CreateTime,
                                TaskId = u.TaskId,
                                DataFrom = u.DataFrom,
                                CreateUser = u.CreateUser.ToUpper(),
                                Id = u.Id,
                                Progress = u.Progress,
                                TodaySummary = u.TodaySummary,
                                ProductFlowState = u.ProductFlowState,
                                FilePath = u.FilePath,
                                OtherDeptReportFile = u.OtherDeptReportFile,
                                JobContent =u.JobContent,
                                PersonReportFile = u.PersonReportFile,
                                ReDeptReportFile =u.ReDeptReportFile,
                                ProblemsAndPlansToBeMade = u.ProblemsAndPlansToBeMade,
                                WorkingHoursOfToday = u.WorkingHoursOfToday,
                                ProjectId = u.ProjectId,
                            })
                            .OrderByDescending(u => u.CreateTime)
                            .Mapper((item ,cache) =>
                            {
                                var userData = cache.Get(list =>// .ToUpper()
                                {
                                    var ids = list.Select(e => e.CreateUser).Distinct().ToList();
                                    return _sugarClient.AsTenant().QueryableWithAttr<User>()
                                        .Where(e => ids.Contains(e.Id))
                                        .Select(e => new User()
                                        {
                                            Id = e.Id,
                                            Name = e.Name,
                                        }).ToList();
                                });

                                var isEx_User = userData.FirstOrDefault(e => e.Id == item.CreateUser);
                                if (isEx_User != null)
                                {
                                    item.CreateUser = isEx_User.Name + $"({isEx_User.Id})";
                                }

                            })
                            .Take(499)
                            .ToListAsync();

            //.ToPageListAsync(request.page, request.limit);


            //result.data = objs.OrderByDescending(u => u.CreateTime)
            //    .Skip((request.page - 1) * request.limit)
            //    .Take(request.limit);

            //result.count = await objs.CountAsync();
            result.data = data;
            result.count = data.Count;
            return result;
        }


        public async Task<TableData> GetTaskLogByTaskId(QueryTaskLogListReq request)
        {
            //判断任务ID 是否 同时也是项目ID ?
            //var objs = UnitWork.Find<TaskDetails>(u => u.TaskId == request.TaskId); //任务ID 
            var result = new TableData();

             result.data = await _sugarClient.AsTenant().QueryableWithAttr<TaskLog>().Where(e => e.TaskId == request.TaskId)
                            .Where(e => e.LogType == "审批" || e.LogType== "驳回")
                            .OrderByDescending(e=>e.CreateTime)
                            .Select(e => new TaskLogHistoryResp
                            {
                                Id = e.Id,
                                Operator = e.CreateUser,
                                Time = e.CreateTime,
                                Action =e.LogType,
                                Remark = e.LogContent
                            })
                            .Mapper((item ,cache) =>
                            {
                                if (item.Remark.Contains("不通过"))
                                {
                                    item.Action = "拒绝";
                                }
                                else
                                {
                                    item.Action = "同意";
                                }
                            })
                            .ToListAsync();

      

            return result;
        }


        #endregion

        #region 任务审批
        /// <summary>
        /// 任务审批  Update 要修改为项目审批一样的逻辑
        /// </summary>
        /// <param name="obj"></param>
        public  async Task ApproveTask(QueryApproveTaskReq input)
        {
            var approveStatusName = input.ApproveStatus == 1 ? "通过" : "不通过";

            var itemLabelProject = _sugarClient.Queryable<TaskMain>()
                .Where(e => e.Id == input.ProjectId).First();

            if (itemLabelProject == null) throw new CommonException("顶级项目数据为空", Define.INVALID_TOKEN);


            var udpateStatus = input.ApproveStatus == 1 ? ProjectStatus.已完成待部门领导审核 : ProjectStatus.进行中;
            decimal engProgess = 99;
            //添加日志
            var user = _auth.GetCurrentUser().User;


            if (input.OrgId =="LYTK" )
            {
                if (itemLabelProject.TaskLabel == "工艺开发项目" || itemLabelProject.TaskLabel == "工艺实验项目")
                {
                    udpateStatus = ProjectStatus.已审核; // 而且一次审批直接变完成
                    engProgess = 100;
                }
                else
                {
                    if (input.taskStatus == "已完成")
                    {
                        udpateStatus = input.ApproveStatus == 1 ? ProjectStatus.已完成待部门领导审核 : ProjectStatus.进行中;
                    }
                    else if (input.taskStatus == "已完成(待部门领导审核)") 
                    {
                        //拒绝的话 状态变更为了进行中，有问题吧？ 2026年5月19日19:30:33 
                        udpateStatus = input.ApproveStatus == 1 ? ProjectStatus.已审核 : ProjectStatus.进行中;  
                        engProgess = 100;
                    }
                    else
                    {
                        udpateStatus = ProjectStatus.未知;
                    }
                }
            }
            else //XRX 的任务审批逻辑 no change
            {

                if (input.taskStatus == "已完成")
                {
                    udpateStatus = input.ApproveStatus == 1 ? ProjectStatus.已完成待部门领导审核 : ProjectStatus.进行中;
                }
                else if (input.taskStatus == "已完成(待部门领导审核)")
                {
                    udpateStatus = input.ApproveStatus == 1 ? ProjectStatus.已审核 : ProjectStatus.进行中;
                    engProgess = 100;
                }
                else
                {
                    udpateStatus = ProjectStatus.未知;
                }
                
            }


            #region 0429-
            /***
             * 研发的审批逻辑  改为，去掉负责人自己审核，改为管理负责人审核，再直属上级审核
             * 研发的审批逻辑再细化 ：区分LYTK 和 XRX
             * 
             */
            #endregion
      


            var text_LogContent = $"【审批】{user.Name}审批了任务，结果为{approveStatusName}, 原因为{input.ApproveContent}";
            if (approveStatusName == "不通过")
            {
                udpateStatus = "进行中"; //驳回的时候: 这个状态最好也改成进行中
                engProgess = 98; //驳回变为98 ，颜色变为大红色 2026年7月15日11:01:28 
                text_LogContent = $"【审批】{user.Name}审批了任务，结果:{approveStatusName}, 原因:{input.ApproveContent}";
            }
            else
            {
                text_LogContent = $"【审批】{user.Name}审批了任务，结果为{approveStatusName},审批内容:{input.ApproveContent}";
            }



            var task_detail_data =  _sugarClient.AsTenant().QueryableWithAttr<TaskMain>()
                                        .Where(e => e.Id == input.TaskId)
                                        .Select(e => new TaskMain()
                                        {
                                            TaskName = e.TaskName,
                                            GanttType = e.GanttType,
                                            ParentId = e.ParentId,
                                            SubTime = e.SubTime,//上报完成时间
                                            OwnerList = e.OwnerList,
                                        })
                                        .First();



            //任务审批即修改任务的状态
            if (udpateStatus == "已审核")
            {
                UnitWork.Update<TaskMain>(u => u.Id == input.TaskId, u => new TaskMain
                {
                    TaskStatus = udpateStatus,
                    EndTime = DateTime.Now,
                    Progress =  engProgess//input.ApproveStatus == 1 ? 100 : 99, 
                });
            }
            else
            {
                if (approveStatusName == "不通过")
                {
                    task_detail_data.SubTime = null;
                    engProgess = 98;
                }
                UnitWork.Update<TaskMain>(u => u.Id == input.TaskId, u => new TaskMain
                {
                    TaskStatus = udpateStatus,
                    SubTime = task_detail_data.SubTime,
                    //TaskStatus = obj.ApproveStatus == 1 ? ProjectStatus.已审核 : ProjectStatus.进行中, OLD
                    Progress = engProgess//input.ApproveStatus == 1 ? 100 : 99, // 审批通过设置设置任务状态为100% ，否则99

                });
            }

            #region 更新GrantType为Stage的阶段任务进度 
            //当前任务不是顶级节点 Project 节点 && 当前任务必须是stage节点
            if (task_detail_data.ParentId !="0")
            {
                //  && task_detail_data.GanttType =="Stage"
                // task_detail_data.GanttType != "Stage" &&  2026年6月8日17:02:11 去掉  ，存在stage 任务是上下级的关系！
                if ( approveStatusName == "通过")
                {
                    //查找当前任务的上级是否是stage阶段。 
                    var isStageFlag = _sugarClient.AsTenant().QueryableWithAttr<TaskMain>()
                           .Where(e => e.Id == task_detail_data.ParentId  &&e.GanttType == "Stage").First();
                    if (isStageFlag != null)
                    {

                        var stage_direct_data = _sugarClient.AsTenant().QueryableWithAttr<TaskMain>() // update  :拿到当前stage下面 直属子任务的节点 （不区分 task,stage）
                           .Where(e => e.ParentId == isStageFlag.Id)
                           .Select(e => new TaskMain()
                           {
                               Progress = e.Progress,
                               Id = e.Id
                           }).ToList();

                        var one = stage_direct_data.Where(e => e.Progress >= 100).Count();

                        isStageFlag.Progress = ((decimal)one / stage_direct_data.Count) * 100;
                        isStageFlag.EndTime = DateTime.Now;
                        if (isStageFlag.Progress == 100)
                        {
                            //isStageFlag.TaskStatus = "已完成";
                            isStageFlag.TaskStatus = "已审核";//自动审核
                        }


                        var updateResult =  _sugarClient.AsTenant().UpdateableWithAttr<TaskMain>(isStageFlag).ExecuteCommand();
                        if (updateResult > 0)
                        {
                            Console.WriteLine(  $"{DateTime.Now}===阶段任务进度update successful");
                        }

                    }
                }
            }
            #endregion

            var latest_workReport = _sugarClient.AsTenant().QueryableWithAttr<TaskDetails>()
                            .Where(e => e.DataFrom == 0 && e.TaskId == input.TaskId)
                            .Where(e => e.Progress == 99) //
                            .OrderByDescending(e => e.CreateTime)
                            .First();

            _sugarClient.AsTenant().InsertableWithAttr<TaskLog>(new TaskLog
            {
                ProjectId = input.ProjectId,
                WorkReportId  = latest_workReport != null ? latest_workReport.Id : "xx", //input.WorkReportId,
                TaskId = input.TaskId,
                LogType = approveStatusName =="不通过" ? TaskLogType.驳回 : TaskLogType.审批,
                LogContent = text_LogContent,
                CreateUser = user.Id,
                CreateTime = DateTime.Now
            }).ExecuteCommand();



            if (task_detail_data != null)
            {
                var sendMessage = $"项目名称：{itemLabelProject.TaskName}  , 任务名称:{task_detail_data.TaskName} ";

                #if DEBUG
                                // 仅在Debug 模式下运行的代码

                #else
                                      // 仅在Release运行的代码
                                    var sendIdList = task_detail_data.OwnerList.Split(',');  //任务
                                    foreach (var item in sendIdList)
                                    {
                                    //_messageApp.SendMsgTo("LY001102", $"【提醒】您有{text_LogContent}，请尽快处理。", "");
                                        if (approveStatusName == "不通过")
                                        {
                                            _messageApp.SendMsgTo(item, $"【审批提醒】您有{sendMessage} ---- {text_LogContent}，请尽快处理。", "");
                                        }
                                        else
                                        {
                                            _messageApp.SendMsgTo(item, $"【审批提醒】您有{sendMessage} ---- {text_LogContent}", "");
                                        }

                                    }
                #endif

            }

            Console.WriteLine($"{DateTime.Now}===>执行成功 未报错");
        }


        /// <summary>
        /// 获取待审批任务列表  ==> 需要增加项目名称 （顶级任务名称 || 根节点） 2025年10月10日17:56:52 
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public async Task<TableData> GetApproveTaskList(QueryTaskMainListReq request)
        {
            var user = _auth.GetCurrentUser().User;
            var cuNames = user.Name;
            var result = new TableData();

            if (string.IsNullOrWhiteSpace(request.OrgId))
            {
                throw new Exception("组织ID为空指针异常");
            }


            var direct_LeaderList = new List<string>();
            direct_LeaderList.Add("LY000260");
            direct_LeaderList.Add("LY000806");
            direct_LeaderList.Add("LY000259");
            direct_LeaderList.Add("LY000994");
            direct_LeaderList.Add("LY000231");
            direct_LeaderList.Add("BJ000058");
            direct_LeaderList.Add("BJ000019");
            direct_LeaderList.Add("LY000148");//周海

            var isEnterUser = await _sugarClient.AsTenant().QueryableWithAttr<OARelevance>()
               .Where(e => e.FirstId == user.Account)
              //.WhereIF(request.OrgId == "LYTK", e => e.Key == "UserRole" && e.SecondId == "ed054d95-f666-47a8-9460-9b4a8da8dfb0")//部门领导角色
              .WhereIF(request.OrgId == "LYTK", e => e.Key == "UserRole" && e.SecondId == "09ee2ffa-7463-4938-ae0b-1cb4e80c7c13")// 管理员角色
              .WhereIF(request.OrgId =="XRX" , e => e.Key == "UserRole" && e.SecondId == "70cd4c73-3042-4038-a959-f41fff1a499f")// XRX项目审批领导
              .CountAsync();

            if (direct_LeaderList.Any(e => e.Contains(user.Account)))
            {
                if (isEnterUser <= 0)
                {
                    isEnterUser = 11;
                }
         
            }

            var getTopDATA = await _sugarClient.Queryable<TaskMain>() //当前是否有负责人项目
                .Where(e => e.ParentId == "0" )
                .WhereIF(!string.IsNullOrWhiteSpace(cuNames), $" FIND_IN_SET('{cuNames}',OwnerNames) > 0")
                .Select(e => new TaskMain() 
                { 
                  Id = e.Id,
                  TaskName = e.TaskName,
                  ProjectId= e.ProjectId,
                  OwnerNames = e.OwnerNames
                })
                .ToListAsync();

            #region 当前用户是否即是工艺的管理负责人 又是研发的管理负责人？2026年7月13日17:59:46 
            List<string> isAll_ManagerName = await _sugarClient.Queryable<TaskMain>() //当前是否有负责人项目
                .Where(e => e.ParentId == "0" && e.IsDelete == false && e.ManagerList.Contains(user.Id))

                .Select(e => e.TaskLabel)
                .Mapper((item, cache)=>{

                    if (item.Contains("工艺"))
                    {

                    }

                     })
                .Distinct().ToListAsync();

            var is_Permission = 0;
            if (isAll_ManagerName.Any(e=>e.Contains("工艺")))
            {
                is_Permission = 1;
            }

            if (isAll_ManagerName.Any(e => e.Contains("工艺")) && isAll_ManagerName.Any(e => e.Contains("研发")))
            {
                is_Permission = 2;
            }

            #endregion

            // 2026年5月18日15:05:51  根据BAK3根据查询直属上级逻辑
            var isParentFlagIds = await _sugarClient.AsTenant().QueryableWithAttr<TaskMain>()
                                .Where(e => e.ParentId == "0" && e.Bak3.Contains(cuNames))
                                .Select(e => e.Id).ToListAsync();

            if (isParentFlagIds.Count > 0) //自己是直属上级 又是某个项目的负责人  比如电源 袁豪
            {
                var list_owner =await _sugarClient.AsTenant().QueryableWithAttr<TaskMain>()
                                .Where(e => e.ParentId == "0" && e.OwnerList.Contains(user.Account))
                                .Select(e => e.Id).ToListAsync();
                if (list_owner.Count > 0)
                {
                    isParentFlagIds.AddRange(list_owner);
                }
            }


            var top_ids = new List<string>();
            if (!string.IsNullOrWhiteSpace(request.managerNames))
            {
                 top_ids = await _sugarClient.AsTenant().QueryableWithAttr<TaskMain>()
                    .Where(e => e.ParentId == "0" && e.ManagerNames.Contains(request.managerNames))
                    .Select(e => e.Id)
                    .ToListAsync();
            }


            RefAsync<int> totalNumber = 0;
            //request.limit = 100;
            var number = (request.page - 1) * request.limit;
            var returnList = new List<GetApproveTaskListResp>();
            var strData = new List<TaskMain>();
            var listLabel = new List<string>();
            listLabel.Add("工艺实验项目");
            listLabel.Add("工艺开发项目");

            /**
             * 1.属于部门领导  
             * 2.有工艺项目负责人 又有研发项目负责人 有
             * 
             ***/
            if (isEnterUser > 0 )  // BJ000058  艾斯 进入了这里
            {
                is_Permission = 3;//还是部门领导 ||或者是审批角色
                if (user.Id == "BJ000058" || user.Id == "LY000148" || user.Id == "BJ000019")
                {
                    var manager_top_List = await _sugarClient.Queryable<TaskMain>()
                    .Where(e => e.ParentId == "0" && e.IsDelete == false && e.ManagerList.Contains(user.Account))
                     .Select(e => e.Id).ToListAsync();
                    if (user.Id == "BJ000058" || user.Id == "BJ000019")
                    {
                        listLabel.Add("MOS研发项目"); //既有工艺的也有研发的管理负责人项目
                        listLabel.Add("二极管研发项目");
                        listLabel.Add("芯片其他研发项目");
                        listLabel.Add("封装研发项目");
                        strData = await _sugarClient.Queryable<TaskMain>()
                        .Where(e => e.TaskStatus == ProjectStatus.已完成 && listLabel.Contains(e.TaskLabel) && e.IsDelete == false)  //
                        .WhereIF(manager_top_List.Count > 0, e => manager_top_List.Contains(e.ProjectId))
                        .WhereIF(manager_top_List.Count == 0, e => e.Id == "0")
                        .WhereIF(!string.IsNullOrWhiteSpace(request.Search), e => e.TaskName.Contains(request.Search))
                        .WhereIF(!string.IsNullOrWhiteSpace(request.key), e => e.TaskName.Contains(request.key))
                        .WhereIF(top_ids.Count > 0 && !string.IsNullOrWhiteSpace(request.managerNames), e => top_ids.Contains(e.ProjectId))
                        .WhereIF(top_ids.Count == 0 && !string.IsNullOrWhiteSpace(request.managerNames), e => e.Id == "0") //故意查不出
                        .WhereIF(!string.IsNullOrWhiteSpace(request.OrgId), e => e.OrgId == request.OrgId)
                        .OrderByDescending(e => e.CreateTime)
                        .ToPageListAsync(request.page, request.limit, totalNumber);
                    }

                    else
                    {  // 纯工艺的 只有工艺项目的管理负责人


                        //  研发的项目审核是项目负责人-部门领导角色
                        // 工艺的项目审核是管理负责人审核完就算审核完成
                        strData = await _sugarClient.Queryable<TaskMain>()
                        .Where(e => e.TaskStatus == ProjectStatus.已完成 && listLabel.Contains(e.TaskLabel))
          //.Where(e => e.OwnerList.Contains(user.Account))
                        #region 工艺的部门领导无需看到，只有工艺项目的 管理负责人可查
                        .WhereIF(manager_top_List.Count > 0, e => manager_top_List.Contains(e.ProjectId))
                         .WhereIF(manager_top_List.Count == 0, e => e.Id == "0") 
                        #endregion
                        .WhereIF(!string.IsNullOrWhiteSpace(request.Search), e => e.TaskName.Contains(request.Search))
                        .WhereIF(!string.IsNullOrWhiteSpace(request.key), e => e.TaskName.Contains(request.key))
                        .WhereIF(top_ids.Count > 0 && !string.IsNullOrWhiteSpace(request.managerNames), e => top_ids.Contains(e.ProjectId))
                        .WhereIF(top_ids.Count == 0 && !string.IsNullOrWhiteSpace(request.managerNames), e => e.Id == "0") //故意查不出
                        .WhereIF(!string.IsNullOrWhiteSpace(request.OrgId), e => e.OrgId == request.OrgId)
                        .OrderByDescending(e => e.CreateTime)
                        .ToPageListAsync(request.page, request.limit, totalNumber);
                    }

                }
                else  //研发项目的逻辑
                {
                    if (user.Id == "LY000231")//袁豪 即是负责人 又是管理负责人 自己又是自己的直属上级！
                    {
                        strData = await _sugarClient.Queryable<TaskMain>()
                        .Where(e => e.TaskStatus == ProjectStatus.已完成待部门领导审核 || e.TaskStatus == ProjectStatus.已完成)//OLD
                        .WhereIF(!string.IsNullOrWhiteSpace(request.Search), e => e.TaskName.Contains(request.Search))
                        .WhereIF(!string.IsNullOrWhiteSpace(request.key), e => e.TaskName.Contains(request.key))
                        .WhereIF(top_ids.Count > 0 && !string.IsNullOrWhiteSpace(request.managerNames), e => top_ids.Contains(e.ProjectId))
                        .WhereIF(top_ids.Count == 0 && !string.IsNullOrWhiteSpace(request.managerNames), e => e.Id == "0")
                        .WhereIF(!string.IsNullOrWhiteSpace(request.OrgId), e => e.OrgId == request.OrgId)
                        .WhereIF(request.OrgId == "LYTK" , e=>e.OrgId  == "NO") //select no 
                        .WhereIF(isParentFlagIds.Count > 0, e => isParentFlagIds.Contains(e.ProjectId) ) //直属上级逻辑
                        .OrderByDescending(e => e.CreateTime)
                        .OrderByDescending(e => e.TaskStatus)
                        .ToPageListAsync(request.page, request.limit, totalNumber);
                    }
                    else
                    {
                        strData = await _sugarClient.Queryable<TaskMain>()
                        .Where(e => e.TaskStatus == ProjectStatus.已完成待部门领导审核 && e.IsDelete == false)//OLD
                        .WhereIF(!string.IsNullOrWhiteSpace(request.Search), e => e.TaskName.Contains(request.Search))
                        .WhereIF(!string.IsNullOrWhiteSpace(request.key), e => e.TaskName.Contains(request.key))
                        .WhereIF(top_ids.Count > 0 && !string.IsNullOrWhiteSpace(request.managerNames), e => top_ids.Contains(e.ProjectId))
                        .WhereIF(top_ids.Count == 0 && !string.IsNullOrWhiteSpace(request.managerNames), e => e.Id == "0")
                        .WhereIF(!string.IsNullOrWhiteSpace(request.OrgId), e => e.OrgId == request.OrgId)
                        .WhereIF(isParentFlagIds.Count > 0, e => isParentFlagIds.Contains(e.ProjectId)) //直属上级逻辑
                        .OrderByDescending(e => e.CreateTime)
                        .ToPageListAsync(request.page, request.limit, totalNumber);
                    }

                }
            }
            else  //原先OLD优化逻辑
            {

                #region 2026年5月18日14:52:25  临时补充逻辑
                if (user.Id == "LY000806") //  谢进 既有负责人项目  也是直属上级的用户
                {
                    strData = await _sugarClient.AsTenant().QueryableWithAttr<TaskMain>()
                    .Where(e => e.TaskStatus == ProjectStatus.已完成 || e.TaskStatus == ProjectStatus.已完成待部门领导审核)
                    .WhereIF(!string.IsNullOrWhiteSpace(request.Search), e => e.TaskName.Contains(request.Search))
                    //.WhereIF(getTopDATA.Count == 1, e => e.ProjectId == getTopDATA[0].Id)
                    //.WhereIF(getTopDATA.Count > 1, e => getTopDATA.Select(x => x.ProjectId).Contains(e.ProjectId))
                    .WhereIF(isParentFlagIds.Count > 0, e => isParentFlagIds.Contains(e.ProjectId)) //直属上级逻辑
                    .WhereIF(!string.IsNullOrWhiteSpace(request.key), e => e.TaskName.Contains(request.key))

                    .WhereIF(!string.IsNullOrWhiteSpace(request.OrgId), e => e.OrgId == request.OrgId)
                    .OrderByDescending(e => e.CreateTime)
                    .ToPageListAsync(request.page, request.limit, totalNumber);
                }
                #endregion
                else
                {
                    var listOnlyManageUserList = new List<string>(); //2026年3月30日11:14:27  只有管理负责人，不是项目负责人。且不是部门领导。
                    if (getTopDATA.Count == 0)
                    {
                        // 当前用户是否有管理负责人项目
                        var haveManagementList = await _sugarClient.AsTenant().QueryableWithAttr<TaskMain>()
                                            .Where(e => e.ManagerNames.Contains(user.Name) && e.ParentId == "0")
                                            .Select(e => e.Id)
                                            .ToListAsync();

                        if (haveManagementList.Count > 0)
                        {
                            var getManageChildList = await _sugarClient.AsTenant().QueryableWithAttr<TaskMain>()
                             .Where(e => haveManagementList.Contains(e.ProjectId)).Select(e => e.Id).ToListAsync();

                            listOnlyManageUserList.AddRange(getManageChildList);
                        }
                        else
                        {
                            if (isEnterUser == 0 && getTopDATA.Count == 0)  // 针对 陈龙LY000225
                            {
                                result.count = isEnterUser;
                                return result;
                            }
                        }
                    }
                    else
                    {



                        // 如果是工艺项目 则需要找到对应的管理负责人    。。。 
                        // 赵小龙 既是 A项目的负责人 又是B项目的管理负责人
                        // 当前用户是否有管理负责人项目
                        List<string> haveManagementList = await _sugarClient.Queryable<TaskMain>()
                                            .Where(e => e.ManagerNames.Contains(user.Name) && e.ParentId == "0")
                                            .Select(e => e.Id)
                                            .ToListAsync();


                        if (haveManagementList.Count > 0)
                        {
                            getTopDATA = new List<TaskMain>(); //清空 （处理 负责人 和 管理负责人 都存在情况）
                            var getManageChildList = await _sugarClient.Queryable<TaskMain>()
                             .Where(e => haveManagementList.Contains(e.ProjectId)).Select(e => e.Id).ToListAsync();

                            listOnlyManageUserList.AddRange(getManageChildList);
                        }
                        else
                        {
                            //2026年5月15日15:15:19 
                            //当前用户不是管理负责人 且是 研发项目 ==>直接return 空数组 ,比如张贤玉

                            // 2026年5月19日09:50:41  跟电源审批项目的逻辑冲突了
                            if (request.OrgId =="LYTK")
                            {
                                result.data = returnList;
                                result.count = 0;
                                return result;
                            }

                        }
                    }

                    strData = await _sugarClient.Queryable<TaskMain>()
                        .Where(e => e.TaskStatus == ProjectStatus.已完成)//OLD
                        .WhereIF(!string.IsNullOrWhiteSpace(request.Search), e => e.TaskName.Contains(request.Search))
                        .WhereIF(getTopDATA.Count == 1, e => e.ProjectId == getTopDATA[0].Id)
                        .WhereIF(getTopDATA.Count > 1, e => getTopDATA.Select(x => x.ProjectId).Contains(e.ProjectId))
                        // 既不是部门领导角色 也没有对应项目是负责人，但是有N个项目是管理负责人，2026年3月30日11:24:13 BUG 补足（打补丁）
                        .WhereIF(getTopDATA.Count == 0 && listOnlyManageUserList.Count > 0, e => listOnlyManageUserList.Contains(e.Id))
                        .WhereIF(!string.IsNullOrWhiteSpace(request.key), e => e.TaskName.Contains(request.key))
                        // 可以不用加这个条件 因为子任务的负责人 可以不是顶级项目的负责人
                        // .WhereIF(!string.IsNullOrWhiteSpace(cuNames), $" FIND_IN_SET('{cuNames}',OwnerNames) > 0")
                        .WhereIF(!string.IsNullOrWhiteSpace(request.OrgId), e => e.OrgId == request.OrgId)
                        .OrderByDescending(e => e.CreateTime)
                        .Mapper((item, cache) =>
                        {


                        })
                        .ToPageListAsync(request.page, request.limit, totalNumber);
                }

            }

            Dictionary<string,string> keyValuePairs = new Dictionary<string,string>();
            var list_bak = new List<TaskMain>();
            foreach (var item in strData)  
            {
                if (item.ProjectId == "44946280-a58b-4e91-83b5-f46f6b54ad75")
                {

                }
                #region 查询递归顶级节点
                if (string.IsNullOrWhiteSpace(item.ParentId) || item.ParentId =="0")
                {
                    continue;
                }

                var newItem = item.MapTo<GetApproveTaskListResp>();
                var node_Id = item.Id;
                if (keyValuePairs.ContainsKey(item.ParentId)) //先查字典
                {
                    newItem.TopTaskName = keyValuePairs[item.ParentId];
             
                }
                else
                {

                    var parents = await _sugarClient.Queryable<TaskMain>().ToParentListAsync(it => it.ParentId, item.Id); //自动向上递归

                    //1.查到顶级任务 对应的ID后 用Dictionary 存起来，下次优先查这个 ，查不到 再用递归，依次循环记录 。。
                    var topTask = parents.OrderBy(e => e.ParentId).FirstOrDefault(e => e.ParentId == "0");

                    if (topTask != null)
                    {
                        if (!keyValuePairs.ContainsKey(topTask.Id))
                        {
                            keyValuePairs.Add(topTask.Id, topTask.TaskName);
                            //keyValuePairs.Add(topTask.Id, topTask.Bak3);
                            list_bak.Add(topTask);
                        }

                        newItem.TopTaskName = topTask?.TaskName;
                        newItem.TaskLabel = topTask?.TaskLabel; //直接用顶级的LABEL
                        newItem.Bak3 = topTask.Bak3;

                        if (!string.IsNullOrWhiteSpace(topTask.TaskLabel))
                        {
                            if (listLabel.Contains(topTask.TaskLabel))  //工艺的
                            {
                                newItem.ApprovalName = topTask.ManagerNames; //管理负责人
                                //if (user.Id == "BJ000058" || user.Id == "LY000150" || user.Id == "LY000148")  //工艺的 || user.Id == "LY000006"
                                //{
                                if (!topTask.ManagerList.Contains(user.Account))  //    工艺的项目审核是管理负责人审核完就算审核完成
                                {
                                    continue;
                                }
                                //}
                            }
                            else
                            {
                                if (newItem.TaskStatus == "已完成(待部门领导审核)" )
                                {
                                    newItem.ApprovalName = topTask.Bak3;  //直属上级
                                }
                                else if((newItem.TaskStatus == "已完成"))
                                {
                                    newItem.ApprovalName = topTask.ManagerNames; //管理负责人
                                }
                            }


                        }


   
                    }
                    else
                    {
                        continue;
                    }

    
                }


                if (!string.IsNullOrWhiteSpace(newItem.TopTaskName))
                {
                    //list_bak.Add(newItem);
                    var isEx_Data = list_bak.FirstOrDefault(x => x.Id == newItem.ProjectId);
                    if (isEx_Data != null)
                    {
                        if (newItem.TaskStatus == "已完成(待部门领导审核)")
                        {
                            newItem.ApprovalName = isEx_Data.Bak3;  //直属上级
                        }
                        else if ((newItem.TaskStatus == "已完成"))
                        {
                            newItem.ApprovalName = isEx_Data.ManagerNames; //管理负责人
                        }
                
                    }
             
                    if (newItem.TaskLabel.Contains("电源研发"))
                    {
                        //newItem.ApprovalName = "电源研发";
                    }
                    else
                    {
                        //newItem.ApprovalName = newItem.TaskLabel;
                    }


                
                    returnList.Add(newItem);
                }
    
                
                #endregion

            }


            result.data = returnList;
            result.count = totalNumber;// returnList.Count; //totalNumber;//await objs.CountAsync();

            if (request.limit <= 100 )
            {
                if (totalNumber < 100)// <=
                {
                    if (returnList.Count <= totalNumber) // 艾斯数据条数 问题对不上处理 2026年8月28日09:21:42 
                    {
                        result.count = returnList.Count;
                    }
                }
            }
         

            if (returnList.Count == 0) result.count = returnList.Count;

            return result;
        }



        /// <summary>
        /// 2026年7月21日11:32:11  所有待审核的任务
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public async Task<TableData> GetAllApproveTask(QueryTaskMainListReq request)
        {
            var user = _auth.GetCurrentUser().User;
            var cuNames = user.Name;
            var result = new TableData();

            if (string.IsNullOrWhiteSpace(request.OrgId))
            {
                throw new Exception("组织ID为空指针异常");
            }


            var direct_LeaderList = new List<string>();
            direct_LeaderList.Add("LY000260");
            direct_LeaderList.Add("LY000806");
            direct_LeaderList.Add("LY000259");
            direct_LeaderList.Add("LY000994");
            direct_LeaderList.Add("LY000231");
            direct_LeaderList.Add("BJ000058");
            direct_LeaderList.Add("BJ000019");
            direct_LeaderList.Add("System");
            direct_LeaderList.Add("LY000148");//周海
            direct_LeaderList.Add("LY001430");
            direct_LeaderList.Add("LY001431");
            direct_LeaderList.Add("LY000275");
            direct_LeaderList.Add("LY001424");
            direct_LeaderList.Add("LY001125");//柳慧敏
            direct_LeaderList.Add("LY001119");
            direct_LeaderList.Add("LY000006");
            var isEnterUser = await _sugarClient.AsTenant().QueryableWithAttr<OARelevance>()
               .Where(e => e.FirstId == user.Account)
              .WhereIF(request.OrgId == "LYTK", e => e.Key == "UserRole" && e.SecondId == "09ee2ffa-7463-4938-ae0b-1cb4e80c7c13")// 管理员角色
              .WhereIF(request.OrgId == "XRX", e => e.Key == "UserRole" && e.SecondId == "70cd4c73-3042-4038-a959-f41fff1a499f")// XRX项目审批领导
              .CountAsync();

            if (direct_LeaderList.Any(e => e.Contains(user.Account)))
            {
                if (isEnterUser <= 0)
                {
                    isEnterUser = 1;
                }

            }


            var top_ids = new List<string>();
            if (!string.IsNullOrWhiteSpace(request.managerNames))
            {
                top_ids = await _sugarClient.AsTenant().QueryableWithAttr<TaskMain>()
                   .Where(e => e.ParentId == "0" && e.ManagerNames.Contains(request.managerNames))
                   .Select(e => e.Id)
                   .ToListAsync();
            }


            RefAsync<int> totalNumber = 0;
            //request.limit = 100;
            var number = (request.page - 1) * request.limit;
            var returnList = new List<GetApproveTaskListResp>();
            var strData = new List<TaskMain>();
            var listLabel = new List<string>();
            listLabel.Add("工艺实验项目");
            listLabel.Add("工艺开发项目");


            if (isEnterUser > 0)  
            {
                //if (user.Id == "LY000231")//袁豪 即是负责人 又是管理负责人 自己又是自己的直属上级！
                //{
                    strData = await _sugarClient.Queryable<TaskMain>()
                    .Where(e =>   e.TaskStatus == ProjectStatus.已完成待部门领导审核 || e.TaskStatus == ProjectStatus.已完成)//OLD
                    .Where(e =>   e.IsDelete == false)
                    .WhereIF(!string.IsNullOrWhiteSpace(request.Search), e => e.TaskName.Contains(request.Search))
                    .WhereIF(!string.IsNullOrWhiteSpace(request.key), e => e.TaskName.Contains(request.key))
                    .WhereIF(top_ids.Count > 0 && !string.IsNullOrWhiteSpace(request.managerNames), e => top_ids.Contains(e.ProjectId))
                    .WhereIF(top_ids.Count == 0 && !string.IsNullOrWhiteSpace(request.managerNames), e => e.Id == "0")
                    //.WhereIF(!string.IsNullOrWhiteSpace(request.OrgId), e => e.OrgId == request.OrgId) //LYTK和XRX都要看
                    //.WhereIF(isParentFlagIds.Count > 0, e => isParentFlagIds.Contains(e.ProjectId)) //直属上级逻辑
                    .OrderByDescending(e => e.SubTime)
                    //.OrderBy(e => e.ProjectId)
                    //.Mapper(item ,cache) =>{) 
                    //.Take(100)
                    //.Select(e => new TaskMain()
                    //{

                    //})
                    .ToPageListAsync(request.page, request.limit, totalNumber);
     

            }

            var top_id_list = strData.Select(e => e.ProjectId).Distinct().ToList();

            var topProjectList = await _sugarClient.Queryable<TaskMain>().Where(e => top_id_list.Contains(e.Id) && e.ParentId == "0" && e.IsDelete == false)
                //.Select(e=> new TaskMain() { 
                
                //})

                .ToListAsync();

            Dictionary<string, string> keyValuePairs = new Dictionary<string, string>();
            foreach (var item in strData)
            {
                #region 查询递归顶级节点
                if (string.IsNullOrWhiteSpace(item.ParentId) || item.ParentId == "0")
                {
                    continue;
                }

                var newItem = item.MapTo<GetApproveTaskListResp>();
                var node_Id = item.Id;

                    var topTask = topProjectList.FirstOrDefault(e => e.Id == item.ProjectId);

                    if (topTask != null)
                    {
                        if (!keyValuePairs.ContainsKey(topTask.Id))
                        {
                            keyValuePairs.Add(topTask.Id, topTask.TaskName);
                        }

                        
                        newItem.TopTaskName = topTask?.TaskName;
                        newItem.TaskLabel = topTask?.TaskLabel; //直接用顶级的LABEL
                        newItem.ManagerNames = topTask.ManagerNames;
                        newItem.Bak3 = topTask.Bak3;

                        //if (newItem.ProjectId == "f5a9e7b1-2d20-4143-bb4c-dbd71276f827")
                        //{

                        //}

                        if (!string.IsNullOrWhiteSpace(topTask.TaskLabel))
                        {
                            if (topTask.TaskLabel == "MOS研发项目" || topTask.TaskLabel == "二极管研发项目")
                            {
                                    //取最新汇报的人
                                    newItem.OwnerNames = topTask.OwnerNames;
                            }

                            if (listLabel.Contains(topTask.TaskLabel))  //工艺的
                            {
                                newItem.ApprovalName = topTask.ManagerNames; //管理负责人
                                //if (user.Id == "BJ000058" || user.Id == "LY000150" || user.Id == "LY000148")  //工艺的 || user.Id == "LY000006"
                                //{
                                //if (!topTask.ManagerList.Contains(user.Account))  //    工艺的项目审核是管理负责人审核完就算审核完成
                                //{
                                //    continue;
                                //}
                                //}
                                if (newItem.Progress >=100) //2026年7月29日16:15:32 
                                {
                                    continue;
                                }
                            }
                            else
                            {
                                if (newItem.TaskStatus == "已完成(待部门领导审核)")
                                {
                                    newItem.ApprovalName = topTask.Bak3;  //直属上级
                                }
                                else if ((newItem.TaskStatus == "已完成"))
                                {
                                    newItem.ApprovalName = topTask.ManagerNames; //管理负责人
                                }
                            }


                        }



                    }
                    else
                    {
                        continue;
                    }


              //}


            if (!string.IsNullOrWhiteSpace(newItem.TopTaskName))
                {

                    returnList.Add(newItem);
                }


                #endregion

            }

            result.data = returnList;//.OrderBy(e=>e.ProjectId).ToList();
            result.count = totalNumber; //returnList.Count; //totalNumber;//await objs.CountAsync();

            if (request.limit <= 50)
            {
                if (returnList.Count < totalNumber)
                {
                    result.count = returnList.Count;
                }
            }


            return result;
        }


        /// <summary>
        /// 获取所有已处理的任务
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public async Task<TableData> GetAllProcessedTask(QueryTaskMainListReq request)
        {
            var user = _auth.GetCurrentUser().User;
            var cuNames = user.Name;
            var result = new TableData();

            if (string.IsNullOrWhiteSpace(request.OrgId))
            {
                throw new Exception("组织ID为空指针异常");
            }

            var direct_LeaderList = new List<string>(); //可查用户
            direct_LeaderList.Add("LY001430");
            direct_LeaderList.Add("LY001431");
            direct_LeaderList.Add("LY000275");
            direct_LeaderList.Add("LY001424");
            direct_LeaderList.Add("LY001125");//柳慧敏
            direct_LeaderList.Add("LY001119");
            direct_LeaderList.Add("LY000006");
            direct_LeaderList.Add("LY000004");
            var isEnterUser = 0;
            if (direct_LeaderList.Any(e => e.Contains(user.Account)))
            {
                if (isEnterUser <= 0)
                {
                    isEnterUser = 1;
                }

            }
            if (isEnterUser == 0)
            {
                throw new Exception("无权限查看");
            }

            RefAsync<int> totalNumber = 0;
            //request.limit = 300;
            //var number = (request.page - 1) * request.limit;
            var returnList = new List<GetAllProcessedTaskResp>();
            var strData = new List<TaskLog>();

            // 时间区间（默认本月）
            var now = DateTime.Now;
            var startTime = new DateTime(now.Year, now.Month, 1);
            var endTime = startTime.AddMonths(1).AddSeconds(-1);

            var approval_id = string.Empty;
            if (!string.IsNullOrWhiteSpace(request.approvalName))
            {
                 approval_id = await _sugarClient.AsTenant().QueryableWithAttr<User>()
                                    .Where(e => e.Name.Contains(request.approvalName)).Select(e => e.Id).FirstAsync();
            }
    
            var query = _sugarClient.Queryable<TaskLog>()
            .LeftJoin<TaskMain>((log, task) => log.TaskId == task.Id)
            .LeftJoin<TaskMain>((log, task, project) => log.ProjectId == project.Id)
             //.Where(log => log.CreateTime >= startTime && log.CreateTime <= endTime && (log.LogType == "审批" || log.LogType == "驳回"))
            .Where(log => (log.LogType == "审批" || log.LogType =="驳回"))// 审批这里好像就是表示  审核通过的意思 || 审批通过
            .Where((log, task, project) => task.IsDelete == false && project.IsDelete == false)
            .WhereIF(!string.IsNullOrWhiteSpace(request.project_name), (log, task, project)=>project.TaskName.Contains(request.project_name))
            .WhereIF(!string.IsNullOrWhiteSpace(request.task_name), (log, task, project) => task.TaskName.Contains(request.task_name))
            .WhereIF(!string.IsNullOrWhiteSpace(request.managerNames), (log, task, project) => project.ManagerNames.Contains(request.managerNames))
            .WhereIF(!string.IsNullOrWhiteSpace(request.ownerNames), (log, task, project) => project.OwnerNames.Contains(request.ownerNames))
            .WhereIF(!string.IsNullOrWhiteSpace(request.directSuperior), (log, task, project) => project.Bak3.Contains(request.directSuperior))
            .WhereIF(!string.IsNullOrWhiteSpace(request.logContent), (log, task, project) => log.LogType == request.logContent)
              .WhereIF(!string.IsNullOrWhiteSpace(approval_id), (log, task, project) => log.CreateUser == approval_id)
       .OrderByDescending((log,task,project) =>log.CreateTime)
         
            .Select((log, task, project) => new GetAllProcessedTaskResp
            {
                Id = log.Id,
                ProjectId = log.ProjectId,
                TaskId = log.TaskId,
                LogContent = log.LogType,

                CreateTime = log.CreateTime, //审批时间
                CreateUser = log.CreateUser, //审批人
                // 当前任务名称
                TaskName = SqlFunc.IsNull(task.TaskName, ""),
                // 顶层项目名称
                TopTaskName = SqlFunc.IsNull(project.TaskName, ""),
                ownerNames = project.OwnerNames,
                managerNames = project.ManagerNames,
                StartTime = task.PlanStartTime,
                bak3 = project.Bak3,
                subTime = task.SubTime,
                EndTime = task.PlanEndTime // 这里的时间要跟gantt一致
            })
            //.OrderBy("log.CreateTime DESC")
            //.OrderByDescending((log) => log.CreateTime)  //这里没用
            .Mapper((item, cache) =>
            {
                //item.EndTime = item
                //if (item.subTime == null)
                //{
                //    item.subTime = item.CreateTime; //无上报时间 取审核时间
                //}
                var userData = cache.Get(list =>
                {
                    var ids = list.Select(e => e.CreateUser).Distinct().ToList();
                    return _sugarClient.AsTenant().QueryableWithAttr<User>()
                                    .Where(x => ids.Contains(x.Id))
                                    .Select(x => new User() { 
                                     Id = x.Id,Name=x.Name
                                    }).ToList();

                });
                if (item.LogContent == "审批")
                {
                    item.LogContent = "审核通过";//item.LogType;
                }


                var itemUser = userData.FirstOrDefault(u => u.Id == item.CreateUser);
                if (itemUser != null)
                {
                    item.ApprovalName = itemUser.Name;
                }
                else
                {
                    item.ApprovalName = item.CreateUser;
                }
            
            });


           var sstr = query.ToSqlString();
            //returnList = await query.Take(300).ToListAsync();
            returnList = await query.ToPageListAsync(request.page, request.limit, totalNumber);


            result.data = returnList;
            result.count = totalNumber; //totalNumber;//await objs.CountAsync();
            return result;
        }

        /// <summary>
        ///   个人 || 研发组|| PIE组 ||  工艺组   2026年7月27日10:05:16  已处理
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public async Task<TableData> GetPerfectProcessedTask(QueryTaskMainListReq request)
        {
            var user = _auth.GetCurrentUser().User;
            var cuNames = user.Name;
            var result = new TableData();

            if (string.IsNullOrWhiteSpace(request.OrgId))
            {
                throw new Exception("组织ID为空指针异常");
            }

            var direct_LeaderList = new List<string>(); //可查用户
            direct_LeaderList.Add("LY000260");
            direct_LeaderList.Add("LY000259");
            direct_LeaderList.Add("LY000806");
            direct_LeaderList.Add("LY000994");
            direct_LeaderList.Add("BJ000019");
            direct_LeaderList.Add("BJ000058");
            direct_LeaderList.Add("LY000006");
            direct_LeaderList.Add("LY000004");

            var isEnterUser = 0;
            var PIE_child_Id_List = new List<string>();
            var RESEARCH_child_Id_List = new List<string>();
            if (direct_LeaderList.Any(e => e.Contains(user.Account)))
            {
                #region 研发组负责人 对应的组员ID .

                //if (direct_LeaderList.Any(e => e.Contains(user.ParentId)))
                //{

                //}
                #endregion
                //if (isEnterUser <= 0)
                //{
                    isEnterUser = 1;
                //}
            }

            if (user.Id == "BJ000058" || user.Id == "BJ000019")
            {
                PIE_child_Id_List = await _sugarClient.AsTenant().QueryableWithAttr<User>()
                    .Where(e => e.ParentId == user.Id).Select(e => e.Id).ToListAsync();
            }
            else if (user.Id == "LY000260" || user.Id == "LY000259" || user.Id == "LY000806")
            {
                RESEARCH_child_Id_List = await _sugarClient.AsTenant().QueryableWithAttr<User>()
                 .Where(e => e.ParentId == user.Id && e.Status == 0).Select(e => e.Id).ToListAsync();

                RESEARCH_child_Id_List.Add(user.Id);
            }
                //if (isEnterUser == 0)
                //{
                //    throw new Exception("只查看自己的 --已处理的任务");
                //}

                RefAsync<int> totalNumber = 0;
            //request.limit = 300;
            //var number = (request.page - 1) * request.limit;
            var returnList = new List<GetAllProcessedTaskResp>();
            var strData = new List<TaskLog>();

            // 时间区间（默认本月）
            var now = DateTime.Now;
            var startTime = new DateTime(now.Year, now.Month, 1);
            var endTime = startTime.AddMonths(1).AddSeconds(-1);

            var approval_id = string.Empty;
            if (!string.IsNullOrWhiteSpace(request.approvalName))
            {
                approval_id = await _sugarClient.AsTenant().QueryableWithAttr<User>()
                                   .Where(e => e.Name.Contains(request.approvalName)).Select(e => e.Id).FirstAsync();
            }

            var query = _sugarClient.Queryable<TaskLog>()
            // 关联当前任务信息
            .LeftJoin<TaskMain>((log, task) => log.TaskId == task.Id)
            // 关联顶层项目信息（projectId对应taskmain顶层项目id）
            .LeftJoin<TaskMain>((log, task, project) => log.ProjectId == project.Id)
            .Where(log => (log.LogType == "审批" || log.LogType == "驳回"))// 审批这里好像就是表示  审核通过的意思 || 审批通过
            .Where((log, task, project) => task.IsDelete == false && project.IsDelete == false)
            .WhereIF(isEnterUser == 0, (log, task, project) => log.CreateUser.Contains(user.Id)) //表示当前用户自己审核的 已处理任务
            .WhereIF(PIE_child_Id_List.Count> 0, (log, task, project) => PIE_child_Id_List.Contains(log.CreateUser)) //PIE主管可查下面组员的所有处理数据
            .WhereIF(RESEARCH_child_Id_List.Count > 0, (log, task, project) => RESEARCH_child_Id_List.Contains(log.CreateUser))
            .WhereIF(!string.IsNullOrWhiteSpace(request.project_name), (log, task, project) => project.TaskName.Contains(request.project_name))
            .WhereIF(!string.IsNullOrWhiteSpace(request.task_name), (log, task, project) => task.TaskName.Contains(request.task_name))
            .WhereIF(!string.IsNullOrWhiteSpace(request.managerNames), (log, task, project) => project.ManagerNames.Contains(request.managerNames))
            .WhereIF(!string.IsNullOrWhiteSpace(request.ownerNames), (log, task, project) => project.OwnerNames.Contains(request.ownerNames))
            .WhereIF(!string.IsNullOrWhiteSpace(request.directSuperior), (log, task, project) => project.Bak3.Contains(request.directSuperior))
            .WhereIF(!string.IsNullOrWhiteSpace(request.logContent), (log, task, project) => log.LogType == request.logContent)
            .WhereIF(!string.IsNullOrWhiteSpace(approval_id), (log, task, project) => log.CreateUser == approval_id)
             //.OrderByDescending((log) => log.CreateTime)  这里没用
             .OrderBy("log.CreateTime DESC")
            .Select((log, task, project) => new GetAllProcessedTaskResp
            {
                Id = log.Id,
                ProjectId = log.ProjectId,
                TaskId = log.TaskId,
                LogContent = log.LogType,

                CreateTime = log.CreateTime, //审批时间
                CreateUser = log.CreateUser, //审批人
                // 当前任务名称
                TaskName = SqlFunc.IsNull(task.TaskName, ""),
                // 顶层项目名称
                TopTaskName = SqlFunc.IsNull(project.TaskName, ""),
                ownerNames = project.OwnerNames,
                managerNames = project.ManagerNames,
                StartTime = task.PlanStartTime,
                bak3 = project.Bak3,
                subTime = task.SubTime,
                EndTime = task.PlanEndTime // 这里的时间要跟gantt一致
            })
            .Mapper((item, cache) =>
            {
                //item.EndTime = item
                //if (item.subTime == null)
                //{
                //    item.subTime = item.CreateTime; //无上报时间 取审核时间
                //}
                var userData = cache.Get(list =>
                {
                    var ids = list.Select(e => e.CreateUser).Distinct().ToList();
                    return _sugarClient.AsTenant().QueryableWithAttr<User>()
                                    .Where(x => ids.Contains(x.Id))
                                    .Select(x => new User()
                                    {
                                        Id = x.Id,
                                        Name = x.Name
                                    }).ToList();

                });
                if (item.LogContent == "审批")
                {
                    item.LogContent = "审核通过";//item.LogType;
                }
                //else
                //{
                //    item.LogContent = item.LogType;
                //}

                var itemUser = userData.FirstOrDefault(u => u.Id == item.CreateUser);
                if (itemUser != null)
                {
                    item.ApprovalName = itemUser.Name;
                }
                else
                {
                    item.ApprovalName = item.CreateUser;
                }

            });

            //returnList = await query.Take(300).ToListAsync();
            returnList = await query.ToPageListAsync(request.page, request.limit, totalNumber);


            result.data = returnList;
            result.count = totalNumber; //totalNumber;//await objs.CountAsync();
            return result;
        }
        #endregion

        #region  工时汇总  2025年12月29日  马志远
        /// <summary>
        /// 统计工时：分别按负责人和项目分组，返回项目名称、负责人名称、工时总和
        /// </summary>
        public async Task<List<WorkingHoursSummaryResp>> GetWorkingHoursSummaryAsync(QueryTaskLogListReq request)
        {
            var query1 = _sugarClient.AsTenant().QueryableWithAttr<TaskDetails>();
            if (request.StartTime.HasValue)
                query1 = query1.Where(td => td.CreateTime >= request.StartTime.Value);
            if (request.EndTime.HasValue)
                query1 = query1.Where(td => td.CreateTime < request.EndTime.Value); // .AddDays(1 )

            var list1 = await query1
                .Select(td => new
                {
                    td.ProjectId,
                    td.CreateUser,
                    td.WorkingHoursOfToday,
                    td.DataFrom
                }).ToListAsync();

            var allList = list1
                .Where(x => !string.IsNullOrEmpty(x.ProjectId) && !string.IsNullOrEmpty(x.CreateUser))
                .ToList();

            var summaryList = allList
                .GroupBy(x => new { x.ProjectId, x.CreateUser, x.DataFrom })
                .Select(g => new
                {
                    ProjectId = g.Key.ProjectId,
                    CreateUser = g.Key.CreateUser,
                    DataFrom = g.Key.DataFrom,
                    TotalWorkingHours = g.Sum(x => x.WorkingHoursOfToday)
                }).ToList();

            // 获取所有涉及的项目和用户
            var projectIds = summaryList.Select(x => x.ProjectId).Distinct().ToList();
            var userIds = summaryList.Select(x => x.CreateUser).Distinct().ToList();

            var index = 0;
            var taskMainList = await _sugarClient.AsTenant().QueryableWithAttr<TaskMain>()
                .Where(x=>x.IsDelete ==false) //  // 还有可能是这里的问题  && x.OrgId != "ERP" ，财务需要ERP的项目
                .Where(x => projectIds.Contains(x.Id) && x.Id != null)
                .Select(x => new TaskMain
                {
                    Id = x.Id,
                    TaskName = x.TaskName,
                    Sort =x.Sort,
                    ProjectInfo = x.ProjectInfo
                })
                .Mapper((item , cache) =>
                {
                    index++;

                    var projectNo = string.Empty;
                    if (!string.IsNullOrWhiteSpace(item.ProjectInfo))
                    {
                        try
                        {
                            var info = JsonConvert.DeserializeObject<ProjectInfoJson>(item.ProjectInfo);
                            projectNo = info?.ProjectNo ?? "";
                        }
                        catch
                        {
                            projectNo = "";
                        }
                    }
                    item.TaskName = $"{index}.{item.TaskName}."+ projectNo;


                    item.Sort = index;
                })
                .ToListAsync();

            var projectNameDict = taskMainList.ToDictionary(x => x.Id, x => x.TaskName ?? "");
            var projectNoDict = new Dictionary<string, string>();
            foreach (var item in taskMainList)
            {
                var projectNo = string.Empty;
                if (!string.IsNullOrWhiteSpace(item.ProjectInfo))
                {
                    try
                    {
                        var info = JsonConvert.DeserializeObject<ProjectInfoJson>(item.ProjectInfo);
                        projectNo = info?.ProjectNo ?? "";
                    }
                    catch
                    {
                        projectNo = "";
                    }
                }
                projectNoDict[item.Id] = projectNo;
            }

            var userDict = await _sugarClient.AsTenant().QueryableWithAttr<User>()
                .Where(x => userIds.Contains(x.Id) && x.Id != null)
                //.Where(x => x.Status == 0)
                .ToDictionaryAsync(x => x.Id.ToUpper(), x => x.Name);

            // 组装结果
            var result = summaryList
                .Select(x => new WorkingHoursSummaryResp
                {
                    ProjectId = x.ProjectId,
                    ProjectName = projectNameDict.TryGetValue(x.ProjectId, out var pname) ? pname : "",
                    ProjectNo = projectNoDict.TryGetValue(x.ProjectId, out var pno) ? pno : "",
                    CreateUser = x.CreateUser, //.ToUpper(),
                    //2026年7月10日09:35:31 工号大小写问题 许辉
                    UserName = userDict.TryGetValue(x.CreateUser.ToUpper(), out var uname) ? (uname as string) ?? "" : "",  
                    DataFrom = GetDataFromText(x.DataFrom),
                    TotalWorkingHours = x.TotalWorkingHours
                })
                .Where(x => !string.IsNullOrWhiteSpace(x.ProjectName))
                //.OrderBy(x =>x.ProjectName)
                .ToList();

            //var test = result.Where(e => string.IsNullOrWhiteSpace(e.UserName)).ToList();
            return result;
        }


        /// <summary>
        /// 获取当前用户工时统计（X轴：日期，Y轴：项目）
        /// </summary>
        public async Task<List<UserWorkingHoursChartResp>> GetCurrentUserWorkingHours(QueryTaskLogListReq request)
        {
            var loginContext = _auth.GetCurrentUser();
            if (loginContext == null)
                throw new CommonException("登录已过期", Define.INVALID_TOKEN);

            var userId = loginContext.User.Id;

            var query1 = _sugarClient.AsTenant().QueryableWithAttr<TaskDetails>()
                .Where(td => td.CreateUser == userId);
            if (request.StartTime.HasValue)
                query1 = query1.Where(td => td.CreateTime >= request.StartTime.Value);
            if (request.EndTime.HasValue)
                query1 = query1.Where(td => td.CreateTime < request.EndTime.Value);//.AddDays(1) ,解决个人工时统计不对问题。

            var list1 = await query1
                .Select(td => new
                {
                    Date = SqlFunc.ToDate(td.CreateTime).ToString("yyyy-MM-dd"),
                    td.ProjectId,
                    td.WorkingHoursOfToday,
                    td.DataFrom
                }).ToListAsync();

            var allList = list1
                .Where(x => !string.IsNullOrEmpty(x.ProjectId) && !string.IsNullOrEmpty(x.Date))
                .ToList();

            var summaryList = allList
                .GroupBy(x => new { x.Date, x.ProjectId, x.DataFrom })
                .Select(g => new
                {
                    Date = g.Key.Date,
                    ProjectId = g.Key.ProjectId,
                    DataFrom = g.Key.DataFrom,
                    TotalWorkingHours = g.Sum(x => x.WorkingHoursOfToday)
                }).ToList();

            // 获取项目名称
            var index = 0;
            var projectIds = summaryList.Select(x => x.ProjectId).Distinct().ToList();
            var projectDict = await _sugarClient.AsTenant().QueryableWithAttr<TaskMain>()
                .Where(x => projectIds.Contains(x.Id) && x.Id != null && x.OrgId != "LYTK" && x.IsDelete == false)
                .Mapper((item, cache) =>
                {
                    index++;
                    item.TaskName = index + "." + item.TaskName;
                })
                .ToDictionaryAsync(x => x.Id, x => x.TaskName);

            // 组装结果
            var result = summaryList
                .Select(x => new UserWorkingHoursChartResp
                {
                    Date = x.Date,
                    ProjectId = x.ProjectId,
                    ProjectName = projectDict.TryGetValue(x.ProjectId, out var pname) ? (pname as string) ?? "" : "",
                    DataFrom = GetDataFromText(x.DataFrom),
                    TotalWorkingHours = x.TotalWorkingHours
                })
                .Where(x => !string.IsNullOrWhiteSpace(x.ProjectName))
                .OrderBy(x => x.Date)
                .ThenBy(x => x.ProjectName)
                .ToList();

            return result;
        }


        private static string GetDataFromText(int dataFrom)
        {
            return dataFrom switch
            {
                1 => "OA工时汇报",
                2 => "OA加班单",
                _ => "PLM工作汇报"
            };
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        /// <exception cref="CommonException"></exception>
        public async Task<NewWorkHourRes> GetNewPerson(QueryTaskLogListReq request)
        {
            var loginContext = _auth.GetCurrentUser();
            if (loginContext == null)
                throw new CommonException("登录已过期", Define.INVALID_TOKEN);

            var userId = loginContext.User.Id;

            var json_str = "{\"result\":[{\"opno\":\"LY001392\",\"opname\":\"范军亮\",\"optype\":\"光刻\",\"departmentname\":\"工艺部\"}," +
                "{\"opno\":\"LY001138\",\"opname\":\"包焱\",\"optype\":\"金属\",\"departmentname\":\"工艺部\"},{\"opno\":\"LY000948\",\"opname\":\"彭永乐\"," +
                "\"optype\":\"干刻\",\"departmentname\":\"工艺部\"},{\"opno\":\"LY000979\",\"opname\":\"青朋钰\",\"optype\":\"干刻\",\"departmentname\":\"工艺部\"},{\"opno\":\"LY001180\",\"opname\":\"张得建\",\"optype\":\"薄膜\",\"departmentname\":\"工艺部\"},{\"opno\":\"BJ000021\",\"opname\":\"张长沙\",\"optype\":\"薄膜\",\"departmentname\":\"工艺部\"},{\"opno\":\"LY001407\",\"opname\":\"黄森\",\"optype\":\"干刻\",\"departmentname\":\"工艺部\"},{\"opno\":\"BJ000116\",\"opname\":\"吴资星\",\"optype\":\"光刻\",\"departmentname\":\"工艺部\"},{\"opno\":\"LY000970\",\"opname\":\"陈宁\",\"optype\":\"薄膜\",\"departmentname\":\"工艺部\"},{\"opno\":\"LY000086\",\"opname\":\"吴继\",\"optype\":\"光刻\",\"departmentname\":\"工艺部\"},{\"opno\":\"LY000155\",\"opname\":\"段江\",\"optype\":\"注入\",\"departmentname\":\"工艺部\"},{\"opno\":\"LY001436\",\"opname\":\"陈奇\",\"optype\":\"划片\",\"departmentname\":\"工艺部\"},{\"opno\":\"LY001494\",\"opname\":\"张子炀\",\"optype\":\"划片\",\"departmentname\":\"工艺部\"},{\"opno\":\"LY001504\",\"opname\":\"姜涛\",\"optype\":\"划片\",\"departmentname\":\"工艺部\"},{\"opno\":\"LY001521\",\"opname\":\"李建兵\",\"optype\":\"薄膜\",\"departmentname\":\"工艺部\"},{\"opno\":\"LY000153\",\"opname\":\"明平凯\",\"optype\":\"干刻\",\"departmentname\":\"工艺部\"},{\"opno\":\"BJ000017\",\"opname\":\"郝冉峰\",\"optype\":\"湿法\",\"departmentname\":\"工艺部\"},{\"opno\":\"LY000144\",\"opname\":\"罗俊\",\"optype\":\"光刻\",\"departmentname\":\"工艺部\"},{\"opno\":\"LY000145\",\"opname\":\"李冰\",\"optype\":\"光刻\",\"departmentname\":\"工艺部\"},{\"opno\":\"BJ000018\",\"opname\":\"张鹏\",\"optype\":\"减薄\",\"departmentname\":\"工艺部\"},{\"opno\":\"LY000079\",\"opname\":\"李全\",\"optype\":\"湿法\",\"departmentname\":\"工艺部\"},{\"opno\":\"LY000076\",\"opname\":\"韩建国\",\"optype\":\"湿法\",\"departmentname\":\"工艺部\"},{\"opno\":\"BJ000027\",\"opname\":\"王静\",\"optype\":\"划片\",\"departmentname\":\"工艺部\"},{\"opno\":\"LY000083\",\"opname\":\"向佳林\",\"optype\":\"金属\",\"departmentname\":\"工艺部\"},{\"opno\":\"LY000148\",\"opname\":\"周海\",\"optype\":\"薄膜\",\"departmentname\":\"工艺部\"},{\"opno\":\"BJ000020\",\"opname\":\"马荣杰\",\"optype\":\"注入\",\"departmentname\":\"工艺部\"},{\"opno\":\"BJ000016\",\"opname\":\"高怡瑞\",\"optype\":\"注入\",\"departmentname\":\"工艺部\"},{\"opno\":\"LY000149\",\"opname\":\"樊海冰\",\"optype\":\"干刻\",\"departmentname\":\"工艺部\"},{\"opno\":\"LY001118\",\"opname\":\"曾邵宇\",\"optype\":\"光刻\",\"departmentname\":\"工艺部\"},{\"opno\":\"LY001063\",\"opname\":\"曹乃元\",\"optype\":\"金属\",\"departmentname\":\"工艺部\"},{\"opno\":\"LY001380\",\"opname\":\"张港城\",\"optype\":\"减薄、划片\",\"departmentname\":\"工艺部\"},{\"opno\":\"LY001332\",\"opname\":\"翟来宾\",\"optype\":\"光刻\",\"departmentname\":\"工艺部\"},{\"opno\":\"LY001421\",\"opname\":\"聂敏\",\"optype\":\"减薄、划片\",\"departmentname\":\"工艺部\"},{\"opno\":\"LY001428\",\"opname\":\"邓贤杰\",\"optype\":\"光刻\",\"departmentname\":\"工艺部\"},{\"opno\":\"LY001529\",\"opname\":\"曹勇\",\"optype\":\"湿法\",\"departmentname\":\"工艺部\"},{\"opno\":\"LY001552\",\"opname\":\"肖武\",\"optype\":\"薄膜\",\"departmentname\":\"工艺部\"},{\"opno\":\"LY000159\",\"opname\":\"雷雯博\",\"optype\":\"应用测试中心\",\"departmentname\":\"应用测试中心\"},{\"opno\":\"LY000161\",\"opname\":\"唐琼妃\",\"optype\":\"应用测试中心\",\"departmentname\":\"应用测试中心\"},{\"opno\":\"LY000162\",\"opname\":\"袁润湘\",\"optype\":\"应用测试中心\",\"departmentname\":\"应用测试中心\"},{\"opno\":\"LY000744\",\"opname\":\"谭仡泽\",\"optype\":\"应用测试中心\",\"departmentname\":\"应用测试中心\"},{\"opno\":\"LY001418\",\"opname\":\"黄廷皓\",\"optype\":\"应用测试中心\",\"departmentname\":\"应用测试中心\"},{\"opno\":\"LY000354\",\"opname\":\"周梦晴\",\"optype\":\"应用测试中心\",\"departmentname\":\"应用测试中心\"},{\"opno\":\"LY000180\",\"opname\":\"曹文庆\",\"optype\":\"应用测试中心\",\"departmentname\":\"应用测试中心\"},{\"opno\":\"LY000179\",\"opname\":\"朱瑞哲\",\"optype\":\"应用测试中心\",\"departmentname\":\"应用测试中心\"},{\"opno\":\"LY000743\",\"opname\":\"周艳\",\"optype\":\"应用测试中心\",\"departmentname\":\"应用测试中心\"},{\"opno\":\"LY001417\",\"opname\":\"黄鹏\",\"optype\":\"应用测试中心\",\"departmentname\":\"应用测试中心\"},{\"opno\":\"LY001410\",\"opname\":\"陈加明\",\"optype\":\"应用测试中心\",\"departmentname\":\"应用测试中心\"},{\"opno\":\"XR000093\",\"opname\":\"罗忠俭\",\"optype\":\"电源研发组\",\"departmentname\":\"电源研发组\"},{\"opno\":\"XR000092\",\"opname\":\"丁睿之\",\"optype\":\"电源研发组\",\"departmentname\":\"电源研发组\"},{\"opno\":\"XR000086\",\"opname\":\"李益宏\",\"optype\":\"电源研发组\",\"departmentname\":\"电源研发组\"},{\"opno\":\"XR000009\",\"opname\":\"宋怀佳\",\"optype\":\"电源研发组\",\"departmentname\":\"电源研发组\"},{\"opno\":\"XR000015\",\"opname\":\"谭辉\",\"optype\":\"电源研发组\",\"departmentname\":\"电源研发组\"},{\"opno\":\"LY000239\",\"opname\":\"张澍\",\"optype\":\"电源研发组\",\"departmentname\":\"电源研发组\"},{\"opno\":\"LY000231\",\"opname\":\"袁豪\",\"optype\":\"电源研发组\",\"departmentname\":\"电源研发组\"},{\"opno\":\"XR000084\",\"opname\":\"杨淮\",\"optype\":\"电源研发组\",\"departmentname\":\"电源研发组\"},{\"opno\":\"XR000088\",\"opname\":\"王家辉\",\"optype\":\"电源研发组\",\"departmentname\":\"电源研发组\"},{\"opno\":\"XR000083\",\"opname\":\"张威\",\"optype\":\"电源研发组\",\"departmentname\":\"电源研发组\"},{\"opno\":\"XR000089\",\"opname\":\"邱理\",\"optype\":\"电源研发组\",\"departmentname\":\"电源研发组\"},{\"opno\":\"XR000091\",\"opname\":\"王梦马\",\"optype\":\"电源研发组\",\"departmentname\":\"电源研发组\"},{\"opno\":\"XR000060\",\"opname\":\"张冰文\",\"optype\":\"电源研发组\",\"departmentname\":\"电源研发组\"},{\"opno\":\"XR000066\",\"opname\":\"潘传超\",\"optype\":\"电源研发组\",\"departmentname\":\"电源研发组\"},{\"opno\":\"XR000067\",\"opname\":\"谭丹\",\"optype\":\"电源研发组\",\"departmentname\":\"电源研发组\"},{\"opno\":\"XR000073\",\"opname\":\"谭晶晶\",\"optype\":\"电源研发组\",\"departmentname\":\"电源研发组\"},{\"opno\":\"XR000074\",\"opname\":\"李紫良\",\"optype\":\"电源研发组\",\"departmentname\":\"电源研发组\"},{\"opno\":\"LY000230\",\"opname\":\"高波\",\"optype\":\"电源研发组\",\"departmentname\":\"电源研发组\"},{\"opno\":\"LY000236\",\"opname\":\"温日中\",\"optype\":\"电源研发组\",\"departmentname\":\"电源研发组\"},{\"opno\":\"XR000048\",\"opname\":\"刘智超\",\"optype\":\"电源研发组\",\"departmentname\":\"电源研发组\"},{\"opno\":\"XR000070\",\"opname\":\"肖雷\",\"optype\":\"电源研发组\",\"departmentname\":\"电源研发组\"},{\"opno\":\"XR000080\",\"opname\":\"毛洁\",\"optype\":\"电源研发组\",\"departmentname\":\"电源研发组\"},{\"opno\":\"XR000081\",\"opname\":\"彭炬桂\",\"optype\":\"电源研发组\",\"departmentname\":\"电源研发组\"},{\"opno\":\"XR000097\",\"opname\":\"柳浪\",\"optype\":\"电源研发组\",\"departmentname\":\"电源研发组\"},{\"opno\":\"XR000095\",\"opname\":\"张盛明\",\"optype\":\"电源研发组\",\"departmentname\":\"电源研发组\"},{\"opno\":\"XR000098\",\"opname\":\"宋义军\",\"optype\":\"电源研发组\",\"departmentname\":\"电源研发组\"},{\"opno\":\"XR000096\",\"opname\":\"叶志高\",\"optype\":\"电源研发组\",\"departmentname\":\"电源研发组\"},{\"opno\":\"LY001433\",\"opname\":\"郭佳俊\",\"optype\":\"PIE\",\"departmentname\":\"工艺整合部\"},{\"opno\":\"LY001459\",\"opname\":\"顾毓甫\",\"optype\":\"PIE\",\"departmentname\":\"工艺整合部\"},{\"opno\":\"LY001398\",\"opname\":\"蒋文萱\",\"optype\":\"PIE\",\"departmentname\":\"工艺整合部\"},{\"opno\":\"LY001089\",\"opname\":\"雷贤颖\",\"optype\":\"PIE\",\"departmentname\":\"工艺整合部\"},{\"opno\":\"LY001425\",\"opname\":\"许辉\",\"optype\":\"PIE\",\"departmentname\":\"工艺整合部\"},{\"opno\":\"LY001432\",\"opname\":\"方景琪\",\"optype\":\"PIE\",\"departmentname\":\"工艺整合部\"},{\"opno\":\"LY001112\",\"opname\":\"阳佩\",\"optype\":\"PIE\",\"departmentname\":\"工艺整合部\"},{\"opno\":\"LY001098\",\"opname\":\"刘宇航\",\"optype\":\"PIE\",\"departmentname\":\"工艺整合部\"},{\"opno\":\"BJ000333\",\"opname\":\"李昀佶3\",\"optype\":\"PIE\",\"departmentname\":\"工艺整合部\"},{\"opno\":\"LY001505\",\"opname\":\"陈洪思\",\"optype\":\"PIE\",\"departmentname\":\"工艺整合部\"},{\"opno\":\"BJ000058\",\"opname\":\"艾斯\",\"optype\":\"PIE\",\"departmentname\":\"工艺整合部\"},{\"opno\":\"LY000751\",\"opname\":\"吴志远\",\"optype\":\"PIE\",\"departmentname\":\"工艺整合部\"},{\"opno\":\"LY000282\",\"opname\":\"赵小龙\",\"optype\":\"PIE\",\"departmentname\":\"工艺整合部\"},{\"opno\":\"LY001435\",\"opname\":\"王晓蕊\",\"optype\":\"PIE\",\"departmentname\":\"工艺整合部\"},{\"opno\":\"LY000806\",\"opname\":\"谢进\",\"optype\":\"三组极光HVC人员\",\"departmentname\":\"研发\"},{\"opno\":\"LY001022\",\"opname\":\"蔡稀雅\",\"optype\":\"三组极光HVC人员\",\"departmentname\":\"研发\"},{\"opno\":\"BJ000137\",\"opname\":\"卢晓曼\",\"optype\":\"二组人员\",\"departmentname\":\"研发\"},{\"opno\":\"LY001011\",\"opname\":\"孔超\",\"optype\":\"三组人员\",\"departmentname\":\"研发\"},{\"opno\":\"LY000909\",\"opname\":\"高意\",\"optype\":\"二组人员\",\"departmentname\":\"研发\"},{\"opno\":\"LY000960\",\"opname\":\"张帮会\",\"optype\":\"三组极光HVC人员\",\"departmentname\":\"研发\"},{\"opno\":\"LY001007\",\"opname\":\"李州\",\"optype\":\"二组人员\",\"departmentname\":\"研发\"},{\"opno\":\"LY001132\",\"opname\":\"杨达琛\",\"optype\":\"三组极光HVC人员\",\"departmentname\":\"研发\"},{\"opno\":\"LY001095\",\"opname\":\"陈柏炜\",\"optype\":\"二组人员\",\"departmentname\":\"研发\"},{\"opno\":\"LY001152\",\"opname\":\"宋佳\",\"optype\":\"二组人员\",\"departmentname\":\"研发\"},{\"opno\":\"LY001254\",\"opname\":\"刘钰娴\",\"optype\":\"一组极光人员\",\"departmentname\":\"研发\"},{\"opno\":\"LY001427\",\"opname\":\"谭中柱\",\"optype\":\"一组极光人员\",\"departmentname\":\"研发\"},{\"opno\":\"LY001437\",\"opname\":\"黄煌\",\"optype\":\"一组SIF人员\",\"departmentname\":\"研发\"},{\"opno\":\"LY001439\",\"opname\":\"王菲斐\",\"optype\":\"一组极光人员\",\"departmentname\":\"研发\"},{\"opno\":\"LY001441\",\"opname\":\"黄援媛\",\"optype\":\"三组人员\",\"departmentname\":\"研发\"},{\"opno\":\"LY001442\",\"opname\":\"魏绵泽\",\"optype\":\"一组SIF人员\",\"departmentname\":\"研发\"},{\"opno\":\"BJ000135\",\"opname\":\"屈珉敏\",\"optype\":\"一组SIF人员\",\"departmentname\":\"研发\"},{\"opno\":\"LY000953\",\"opname\":\"张者燕\",\"optype\":\"三组人员\",\"departmentname\":\"研发\"},{\"opno\":\"LY000955\",\"opname\":\"夏一枫\",\"optype\":\"三组人员\",\"departmentname\":\"研发\"},{\"opno\":\"LY001438\",\"opname\":\"涂杉杉\",\"optype\":\"一组极光人员\",\"departmentname\":\"研发\"},{\"opno\":\"LY000260\",\"opname\":\"何佳\",\"optype\":\"一组极光人员\",\"departmentname\":\"研发\"},{\"opno\":\"LY001449\",\"opname\":\"杨晓东\",\"optype\":\"二组人员\",\"departmentname\":\"研发\"},{\"opno\":\"LY001450\",\"opname\":\"胡衡\",\"optype\":\"三组人员\",\"departmentname\":\"研发\"},{\"opno\":\"LY001139\",\"opname\":\"胡子杰\",\"optype\":\"一组极光人员\",\"departmentname\":\"研发\"},{\"opno\":\"LY001333\",\"opname\":\"高康\",\"optype\":\"一组极光人员\",\"departmentname\":\"研发\"},{\"opno\":\"LY001411\",\"opname\":\"刘阳\",\"optype\":\"二组人员\",\"departmentname\":\"研发\"},{\"opno\":\"LY000754\",\"opname\":\"张荣荣\",\"optype\":\"二组人员\",\"departmentname\":\"研发\"},{\"opno\":\"LY001467\",\"opname\":\"钱欢\",\"optype\":\"三组人员\",\"departmentname\":\"研发\"},{\"opno\":\"BJ000144\",\"opname\":\"李紫倩\",\"optype\":\"一组极光人员\",\"departmentname\":\"研发\"},{\"opno\":\"LY000259\",\"opname\":\"单体玮\",\"optype\":\"二组人员\",\"departmentname\":\"研发\"},{\"opno\":\"LY000258\",\"opname\":\"黄果然\",\"optype\":\"一组极光人员\",\"departmentname\":\"研发\"},{\"opno\":\"LY000750\",\"opname\":\"龚柄炳\",\"optype\":\"三组人员\",\"departmentname\":\"研发\"},{\"opno\":\"LY000944\",\"opname\":\"陈嘉轩\",\"optype\":\"三组人员\",\"departmentname\":\"研发\"},{\"opno\":\"LY000952\",\"opname\":\"李志芳\",\"optype\":\"一组SIF人员\",\"departmentname\":\"研发\"},{\"opno\":\"LY001141\",\"opname\":\"赵昊喆\",\"optype\":\"三组人员\",\"departmentname\":\"研发\"},{\"opno\":\"LY000905\",\"opname\":\"黄昭踊\",\"optype\":\"二组人员\",\"departmentname\":\"研发\"},{\"opno\":\"LY000994\",\"opname\":\"杨绍明\",\"optype\":\"二组人员\",\"departmentname\":\"研发\"},{\"opno\":\"LY001440\",\"opname\":\"张高雷\",\"optype\":\"二组人员\",\"departmentname\":\"研发\"}]}"
;
            var str_list = JsonConvert.DeserializeObject<RootItem>(json_str);

            var returnObj = new NewWorkHourRes();
            var list_RETURN = new List<NewPersonOne>();
            var list_RETURN_Two = new List<MockWorkHourRecord>();

            foreach (var item in str_list.result)
            {
                var one_item = new NewPersonOne()
                {
                    groupName = item.departmentname+"-"+item.optype,
                    memberId = item.opno,
                    memberName = item.opname

                };
                list_RETURN.Add(one_item);
            }

            var startDate = request.StartDate?.Date ?? DateTime.Today.AddDays(-160);
            var endDate = request.EndDate?.Date ?? DateTime.Today;
            var endDateExclusive = endDate.AddDays(1);
            var list = await _sugarClient.Queryable<TaskDetails>()
                .LeftJoin<TaskMain>((a, b) => a.ProjectId == b.Id)
                .Where((a, b) =>
                               //a.CreateUser == targetJobNo &&
                               a.CreateTime >= startDate
                              && a.CreateTime < endDateExclusive
                              && (b.IsDelete == null || b.IsDelete == false))
                .OrderByDescending((a, b) => a.CreateTime)
                .Select((a, b) => new TodayWorkDto
                {
                    Id = a.Id,
                    ProjectId = a.ProjectId,
                    //FilePath = a.FilePath,
                    CreateTime = a.CreateTime,
                    TaskName = b.TaskName,
                    WorkingHoursOfToday = a.WorkingHoursOfToday,
                    TodaySummary = a.TodaySummary,
                    OwnerNames = a.CreateUser,
                    DataFrom = a.DataFrom
                })
                .Mapper((item, cache) =>
                {
                    if (item.OwnerNames != "00000000-0000-0000-0000-000000000000")
                    {
                        var newObj = new MockWorkHourRecord()
                        {
                            dataFrom = item.TodaySummary,
                            statDate = item.CreateTime.ToString("yyyy-MM-dd"),
                            memberId = item.OwnerNames,
                            totalWorkingHours = item.WorkingHoursOfToday
                        };

                        list_RETURN_Two.Add(newObj);
                    }

                })
                .ToListAsync();



            //list_RETURN.Add(one);
            //list_RETURN.Add(one1);
            //list_RETURN.Add(one2);
            //list_RETURN.Add(one3);
            // 组装结果
            //var result = summaryList
            //    .Select(x => new UserWorkingHoursChartResp
            //    {
            //        Date = x.Date,
            //        ProjectId = x.ProjectId,
            //        ProjectName = projectDict.TryGetValue(x.ProjectId, out var pname) ? (pname as string) ?? "" : "",
            //        DataFrom = GetDataFromText(x.DataFrom),
            //        TotalWorkingHours = x.TotalWorkingHours
            //    })
            //    .Where(x => !string.IsNullOrWhiteSpace(x.ProjectName))
            //    .OrderBy(x => x.Date)
            //    .ThenBy(x => x.ProjectName)
            //    .ToList();

            returnObj.listPerson = list_RETURN;

            list_RETURN_Two.Add(new MockWorkHourRecord()
            {
                memberId = "LY001392",
                dataFrom ="测试1212",

                totalWorkingHours = 6,
                statDate = DateTime.Now.AddDays(-29).ToString("yyyy-MM-dd")
            });
            list_RETURN_Two.Add(new MockWorkHourRecord()
            {
                memberId = "LY001392",
                dataFrom = "AAAAAAAAAA",

                totalWorkingHours = 7,
                statDate = DateTime.Now.AddDays(-28).ToString("yyyy-MM-dd")
            });
            list_RETURN_Two.Add(new MockWorkHourRecord()
            {
                memberId = "BJ000116",
                dataFrom = "CCCCCCCC",

                totalWorkingHours = 2,
                statDate = DateTime.Now.AddDays(-28).ToString("yyyy-MM-dd")
            });
            list_RETURN_Two.Add(new MockWorkHourRecord()
            {
                memberId = "BJ000116",
                dataFrom = "CCCCCCCC",

                totalWorkingHours = 2,
                statDate = DateTime.Now.AddDays(-20).ToString("yyyy-MM-dd")
            });
            returnObj.listHours = list_RETURN_Two;
            return returnObj;
        }
        #endregion


        #region MES接口:设备负责人
        /// <summary>
        /// 
        /// </summary>
        /// <returns></returns>
        public async Task<List<TblopbasisDto>> LoadEquipmentOwnerList(QueryTaskLogListReq request)
        {
            var result = new List<TblopbasisDto>();
            var uniqueSet = new HashSet<string>();
            try
            {
                var mesDb = _sugarClient.AsTenant().GetConnection("MES");
                var sql = string.Empty;
                if (request.DepartmentType == 0) //工艺的全部队伍 和 研发的全部队伍都共用一个API
                {
                     sql = @"select OPTNAME,USERNAME,USERNO from  MESPROD.TBLUSRUSERBASIS where DEPARTMENTNO='05' AND OPTNAME IS NOT NULL  and ISSUESTATE=2 ";
                }
                else if(request.DepartmentType == 1)
                {
                     sql = @" select DESCRIPTION,username,userno from  MESPROD.TBLUSRUSERBASIS where DEPARTMENTNO='10' AND DESCRIPTION IS NOT NULL  and ISSUESTATE=2 ";
                }
                else if (request.DepartmentType == 2)
                {
                    //sql = @" select TaskLabel as DESCRIPTION,TaskName as username from taskmain where   OrgId='LYTK' AND TaskLabel LIKE '%研发%' and IsDelete!=1 and Id=ProjectId  ";
                }

                var listLabel = new List<string>();

                if (request.OrgId =="XRX")
                {
                    sql = @" SELECT '电源研发组' AS DESCRIPTION, a.USERNAME, a.USERNO, b.DEPARTMENTNAME
                        FROM MESPROD.TBLUSRUSERBASIS a
                        LEFT JOIN MESPROD.TBLUSRDEPARTMENTBASIS b ON a.DEPARTMENTNO = b.DEPARTMENTNO
                        WHERE a.DEPARTMENTNO = '20'
                        AND a.ISSUESTATE = 2" ;
                }


                if (request.DepartmentType != 2)
                {
                    var projectList = await _sugarClient.AsTenant().QueryableWithAttr<TaskMain>()
                    .Where(x => x.ParentId == "0" && x.IsDelete == false)
                    //.Where(x => x.OrgId != "ERP")
                    .ToListAsync();

                    var rawList = await mesDb.Ado.SqlQueryAsync<EquipmentOwnerRawDto>(sql);

                    var dueList = await _taskProgectApp.GetProjectSatistics(new QueryProjectListReq()
                    {
                        AllDataFlag = request.DepartmentType == 1 ? "2" : "1",
                        OrgId = request.OrgId,// "LYTK"
                    });
                    List<GetTaskEditorListResp> this_OverDueList = dueList.data.OverDueList;

                    foreach (var item in rawList)
                    {
                        var key = $"{item.OPTNAME}|{item.USERNO}";
                        if (request.DepartmentType == 1) // 工艺 || 研发 全部队伍 区分
                        {
                            key = $"{item.DESCRIPTION}|{item.USERNO}";
                        }
                        //else if (request.DepartmentType == 2)
                        //{

                        //}

                        if (!uniqueSet.Contains(key))
                        {
                            uniqueSet.Add(key);

                            var taskCountForUser = projectList.Where(x => x.OwnerList.Contains(item.USERNO)).Count();

                            var isOverItem = this_OverDueList.Where(e => e.OwnerNames.Contains(item.USERNAME)).FirstOrDefault();

                            result.Add(new TblopbasisDto
                            {
                                OPTYPE = request.DepartmentType == 0 ? item.OPTNAME : item.DESCRIPTION,
                                OPNAME = item.USERNAME,
                                TaskCountForUser = taskCountForUser,
                                //DESCRIPTION = item.DESCRIPTION ,
                                OPNO = item.USERNO,
                                DESCRIPTION = isOverItem == null ? "" : "overDue"

                            });
                        }
                    }
                }
                else //项目类型列表
                {
                    var list_productNo = new List<string>();
                    //var list_productNo_NEW = new List<string>();
                    var new_Data = await _sugarClient.AsTenant().QueryableWithAttr<TaskMain>()
                                .Where(e => e.ParentId == "0" && e.OrgId == "LYTK" && e.IsDelete == false)
                                .Where(e => e.TaskLabel.Contains("MOS") || e.TaskLabel.Contains("二极管"))
                                //.Where(e => !string.IsNullOrWhiteSpace(e.product_type))
                                .WhereIF(request.isOld ==false , e => !string.IsNullOrWhiteSpace(e.product_type))
                                 //.WhereIF(request.isOld == true, e => !string.IsNullOrWhiteSpace(e.product_type))
                                .Select(e => new TaskMain()
                                {
                                    Id = e.Id,
                                    TaskLabel = e.TaskLabel,
                                    ProductNos = e.ProductNos,
                                    ChipMakingList = e.ChipMakingList,
                                    product_type = e.product_type,
                                    current_level = e.current_level,
                                    voltage_level = e.voltage_level,
                                    TaskName = e.TaskName
                                })
                                .Mapper((item ,cache) =>
                                {
                                    if (item.TaskLabel == "MOS研发项目")
                                    {
                                        item.TaskLabel = "MOS";
                                    }
                                    else if (item.TaskLabel == "二极管研发项目")
                                    {
                                        item.TaskLabel = "二极管";
                                    }

                                    if (!string.IsNullOrWhiteSpace(item.ProductNos))
                                    {
                                        var strArray = item.ProductNos.Split(',');
                                        foreach (var itemstrArray in strArray)
                                        {
                                            list_productNo.Add(itemstrArray);
                                        }
                                    }
                                })
                                .ToListAsync();

                    var green_DATA = await _sugarClient.AsTenant().QueryableWithAttr<TaskMain_Green>()
                                        .Where(e => e.IsDelete == false)
                                             .Where(e => !string.IsNullOrWhiteSpace(e.TaskLabel))
                                        .Where(e => !string.IsNullOrWhiteSpace(e.product_type))
                                         .Where(e => !string.IsNullOrWhiteSpace(e.current_level))
                                       .Where(e => !string.IsNullOrWhiteSpace(e.voltage_level))
                                        .Mapper((item, cache) =>
                                        {
                                            if (item.TaskLabel == "MOS研发项目")
                                            {
                                                item.TaskLabel = "MOS";
                                            }
                                            else if (item.TaskLabel == "二极管研发项目")
                                            {
                                                item.TaskLabel = "二极管";
                                            }

                                            if (!string.IsNullOrWhiteSpace(item.ProductNos))
                                            {
                                                var strArray = item.ProductNos.Split(',');
                                                foreach (var itemstrArray in strArray)
                                                {
                                                    list_productNo.Add(itemstrArray);
                                                }
                                            }
                                        })
                                        .ToListAsync();


                    // 1. 严格控制边界：如果列表为空，或者超过 1000 条，直接拦截不执行 SQL
                    if (list_productNo == null || !list_productNo.Any() || list_productNo.Count > 1000)
                    {
                        throw new CommonException("严格控制边界：如果列表为空，或者超过 1000 条，直接拦截不执行 SQL", Define.INVALID_TOKEN);
                    }

                    // 2. 构造参数化占位符 (生成: :p0, :p1, :p2...)
                    var paramNames = list_productNo.Select((val, index) => $":p{index}").ToList();
                    string inClause = string.Join(", ", paramNames);

                    var mes_sql = $@" 		SELECT
	a.LOTNO,
    a.STATUS,
-- 	b.CREATEDATE,
	b.CREATOR,
	f.PRODUCTNO
	FROM
		MESPROD.TBLWIPLOTSTATE a
		LEFT JOIN MESPROD.TBLWIPLOTBASIS b ON a.ORGLOTNO = b.BASELOTNO
		LEFT JOIN MESPROD.TBLPRDPRODUCTBASIS f ON f.PRODUCTNO = b.PRODUCTNO 
		AND f.PRODUCTVERSION = b.PRODUCTVERSION
-- 		LEFT JOIN TBLUSRUSERBASIS c ON b.CREATOR = c.userno
-- 		LEFT JOIN TBLOPBASIS d ON a.opno = d.opno 
	WHERE  	b.CREATOR  is not null 
		AND f.PRODUCTNO IN ({inClause})   -- JGSY-YF 
                    "; //WHERE     b.PRODUCTNO IN (@)

                    // 4. 将 C# 的数据值绑定到 SugarParameter 数组中（防止 SQL 注入）
                    var sugarParams = list_productNo.Select((val, index) => new SugarParameter($":p{index}", val)).ToArray();



                    // 5. 使用 SqlSugar 执行原生的参数化 SQL
                    var orace_Data = await mesDb.Ado.SqlQueryAsync<TBLWIPLOTBASIS>(mes_sql, sugarParams);
                    foreach (TaskMain item in new_Data)
                    {
                        var key = $"Test" + item.TaskLabel+item.TaskName;// $"{item.OPTNAME}|{item.USERNO}";

                        if (!uniqueSet.Contains(key))
                        {
                            uniqueSet.Add(key);

                            if (!string.IsNullOrWhiteSpace(item.ProductNos))
                                //if (!string.IsNullOrWhiteSpace(item.ChipMakingList))
                            {
                                var test_Ar = item.ProductNos.Split(',');

                                foreach (var itemNew in test_Ar)
                                {
                                    //if (itemNew == "A012")
                                    //{

                                    //}

                                    // 项目只绑定了单产品
                                    var isOk = orace_Data.Where(e =>
                                    //e.CREATOR == item.ChipMakingList && 
                                    e.PRODUCTNO == itemNew).Count();
                                    var yellowFlag = 0;
                                    if (isOk > 5)
                                    {
                                        var number_list = new List<int>();
                                        number_list.Add(0);
                                        number_list.Add(1);
                                        number_list.Add(2);
                                        number_list.Add(3);
                                        number_list.Add(4);
                                        List<TBLWIPLOTBASIS> is_Yellow_test = orace_Data.Where(e =>
                                        //e.CREATOR == item.ChipMakingList &&
                                        e.PRODUCTNO == itemNew
                                        && number_list.Contains(e.STATUS)).ToList();//.Count();
                                        if (is_Yellow_test.Count == 0)
                                        {
                                            yellowFlag = 10001;
                                        }
                                    }

                                    if (!string.IsNullOrWhiteSpace(item.current_level))
                                    {
                                        item.current_level = string.Concat(item.current_level.Where(char.IsDigit));
                                    }
                                
                                    //if (item.current_level == "6mΩ")
                                    //{

                                    //}
                                    var nodeObj = new TblopbasisDto
                                    {
                                        product_type = item.product_type,
                                        voltage_level = item.voltage_level,
                                        //current_level = item.current_level,
                                        current_level = item.TaskLabel == "MOS" ? item.current_level + "mΩ" : item.current_level + "A",
                                        OPTYPE = item.TaskLabel,
                                        OPNAME = request.isOld == true ? item.TaskName + $"({isOk})" : itemNew + $"({isOk})",
                                        TaskCountForUser = yellowFlag > 0 ? yellowFlag: isOk, // isOk >5 ? yellowFlag:isOk
                                        OPNO = item.Id,
                                        DESCRIPTION = isOk > 0 ? "" : "overDue"

                                    };
                                    result.Add(nodeObj);
                                } 
                            }

                        }
                    }

                    var ss = 1;

                    foreach (TaskMain_Green item in green_DATA)
                    {
                        if (!string.IsNullOrWhiteSpace(item.current_level))
                        {
                            item.current_level = string.Concat(item.current_level.Where(char.IsDigit));
                        }


                        if (item.current_level == "120") //6mΩ
                        {

                        }
                        var isOk = orace_Data.Where(e =>
                        //e.CREATOR == item.ChipMakingList &&
                        e.PRODUCTNO == item.ProductNos).Count();
                        var nodeObj = new TblopbasisDto
                        {
                            product_type = item.product_type,
                            voltage_level = item.voltage_level,
                            current_level = item.TaskLabel == "MOS"? item.current_level+ "mΩ" : item.current_level + "A",
                            OPTYPE = item.TaskLabel,
                            OPNAME = request.isOld == true ? item.TaskName + $"({0})" : item.ProductNos + $"({isOk})",
                            TaskCountForUser = 9999,
                            OPNO = item.Id,
                            DESCRIPTION = isOk > 0 ? "" : "overDue"

                        };
                        if (item.TaskStatus == "已完成历史项目")
                        {
                            nodeObj.TaskCountForUser = 10000; //页面显示深蓝色
                        }
                        result.Add(nodeObj);
                    }
                }


            }
            catch(Exception ex)
            {
                var str = ex.Message;
            }

            ////使用模拟数据
            //result.Add(new TblopbasisDto { OPTYPE = "设备A", OPNAME = "张三", OPNO = "Z001" });
            //result.Add(new TblopbasisDto { OPTYPE = "设备A", OPNAME = "张四", OPNO = "Z002" });
            //result.Add(new TblopbasisDto { OPTYPE = "设备B", OPNAME = "李四", OPNO = "L002" });
            //result.Add(new TblopbasisDto { OPTYPE = "设备C", OPNAME = "王五", OPNO = "W003" });
            //result.Add(new TblopbasisDto { OPTYPE = "设备D", OPNAME = "赵六", OPNO = "Z003" });

            return result;
        }

        private class EquipmentOwnerRawDto
        {
            public string OPTNAME { get; set; }
            public string USERNAME { get; set; }
            public string DESCRIPTION { get; set; }

            
            public string USERNO { get; set; }
        }




        #endregion

        /// <summary>
        /// 
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public async Task<List<LotNoListResp>> GetUserOpNameList(QueryTaskLogListReq request)
        {
            var mesDb = _sugarClient.AsTenant().GetConnection("MES");

            var getProjectData = await _sugarClient.AsTenant().QueryableWithAttr<TaskMain>()
                .Where(e => e.Id == request.ProjectId).Select(e=> new TaskMain() { 
                 ProductNos = e.ProductNos,
                 ChipMakingList = e.ChipMakingList
                }).FirstAsync();

            if (getProjectData == null)
            {
               var check_Two =  await _sugarClient.AsTenant().QueryableWithAttr<TaskMain_Green>()
               .Where(e => e.Id == request.ProjectId).Select(e => new TaskMain_Green()
               {
                   ProductNos = e.ProductNos,
                   ChipMakingList = e.ChipMakingList
               }).FirstAsync();
                if (check_Two == null)
                {
                    throw new CommonException("顶级项目数据为空", Define.INVALID_TOKEN);
                }
                getProjectData = new TaskMain();
                getProjectData.ProductNos = check_Two.ProductNos;
                getProjectData.ChipMakingList = check_Two.ChipMakingList;
            }

            var list_pro_nos = new List<string>();
            if (!string.IsNullOrWhiteSpace(getProjectData.ProductNos))
            {
                var itemSpacex = getProjectData.ProductNos.Split(',');
            ;
                foreach (var item in itemSpacex)
                {
                    list_pro_nos.Add(item);
                }
            }


            // 2. 构造参数化占位符 (生成: :p0, :p1, :p2...)
            var paramNames = list_pro_nos.Select((val, index) => $":p{index}").ToList();
            string inClause = string.Join(", ", paramNames);
            var productNo = getProjectData.ProductNos;
            var chipUser = getProjectData.ChipMakingList;
            var TSMC_SQL = $@"SELECT
	a.LOTNO,
	f.PRODUCTNAME,
	d.opname,
	b.inputqty,
CASE
		
		WHEN a.opno LIKE '%RW%' THEN
		a.SMALLSHORTNAME ELSE d.BIGSHORTNAME 
	END AS BIGSHORTNAME,
	c.username,
	b.CREATEDATE,
	a.STATUS,
-- 状态描述
CASE
		
		WHEN a.STATUS = 99 THEN
		'关闭' 
		WHEN a.STATUS IN ( 11, 12 ) THEN
		'入库' 
		WHEN a.STATUS = 0 THEN
		'闲置' 
		WHEN a.STATUS = 1 THEN
		'作业中' 
		WHEN a.STATUS = 2 THEN
		'等待' 
		WHEN a.STATUS = 3 THEN
		'HOLD' ELSE '未知状态' 
	END AS STATUS_DESC,
-- 已用天数：根据status判断计算方式
CASE
		
		WHEN a.STATUS IN ( 11, 12 ) THEN
		ROUND( NVL( a.ARRIVETIME - b.CREATEDATE, 0 ) ) ELSE ROUND( NVL( SYSDATE - b.CREATEDATE, 0 ) ) 
	END AS USED_DAYS,
-- 剩余天数：12周(84天) - 已用天数（允许负数）
	84 - (
	CASE
			
			WHEN a.STATUS IN ( 11, 12 ) THEN
			ROUND( NVL( a.ARRIVETIME - b.CREATEDATE, 0 ) ) ELSE ROUND( NVL( SYSDATE - b.CREATEDATE, 0 ) ) 
		END 
		) AS REMAINING_DAYS 
	FROM
		MESPROD.TBLWIPLOTSTATE a
		LEFT JOIN MESPROD.TBLWIPLOTBASIS b ON a.ORGLOTNO = b.BASELOTNO
		LEFT JOIN MESPROD.TBLPRDPRODUCTBASIS f ON f.PRODUCTNO = b.PRODUCTNO 
		AND f.PRODUCTVERSION = b.PRODUCTVERSION
		LEFT JOIN MESPROD.TBLUSRUSERBASIS c ON b.CREATOR = c.userno
		LEFT JOIN MESPROD.TBLOPBASIS d ON a.opno = d.opno 
	WHERE
		f.PRODUCTNO IN  ({inClause}) 

ORDER BY
	b.CREATEDATE DESC";

            // 	-- 	AND b.CREATOR IN ( @chipUser ) 
            //var list = await mesDb.Ado.SqlQueryAsync<LotNoListResp>(TSMC_SQL, new { productNo, chipUser }); //去掉流片负责人 2026年8月6日15:25:05 
            //var list = await mesDb.Ado.SqlQueryAsync<LotNoListResp>(TSMC_SQL, new { productNo });

            #region 多个
            var sugarParams = list_pro_nos.Select((val, index) => new SugarParameter($":p{index}", val)).ToArray();



            // 5. 使用 SqlSugar 执行原生的参数化 SQL
            var list = await mesDb.Ado.SqlQueryAsync<LotNoListResp>(TSMC_SQL, sugarParams);
            #endregion
            return list;

        }


        /// <summary>
        /// 
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public async Task<List<OPDetailResp>> GetUserOpDetailList(QueryTaskLogListReq request)
        {
            if (string.IsNullOrWhiteSpace(request.lotNo))
            {
                throw new CommonException("批号为空", Define.INVALID_TOKEN);
            }

            var mesDb = _sugarClient.AsTenant().GetConnection("MES");


            var lotno = request.lotNo;//string.Empty;

            var TSMC_SQL = @" SELECT
	            a.*,
	            b.EQUIPMENTNO,
	            c.opname 
            FROM
	            MESPROD.TBLWIPLOTLOG a
	            LEFT JOIN MESPROD.TBLWIPCONT_EQUIPMENT b ON a.LOTSERIAL = b.LOTSERIAL
	            LEFT JOIN MESPROD.TBLOPBASIS c ON c.opno = a.opno 
            WHERE
	            a.lotno = @lotno
            ORDER BY
	            a.LOTSERIAL";
            // 'LEEGT66-018NPD120M' 
            var list = await mesDb.Ado.SqlQueryAsync<OPDetailResp>(TSMC_SQL, new { lotno });
            var result = new List<OPDetailResp>();

            return list;
        }


        /// <summary>
        /// MOS电流等级
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public async Task<List<string>> GetCurrentLevel(QueryTaskLogListReq request)
        {

            var list = await _sugarClient.AsTenant().QueryableWithAttr<TaskMain>()
                        .Where(e => e.ParentId == "0" && !string.IsNullOrWhiteSpace(e.current_level) && e.IsDelete == false)
                        .Where(e => e.TaskLabel.Contains("MOS"))
                          .GroupBy(e => e.current_level)
                        .Select(e => e.current_level.Replace(" ", ""))
                        //.OrderBy(e =>e.current_level)
                        //.Mapper(item =>
                        //{
                        //    item = string.Concat(item.Where(char.IsDigit));

                        //})
                        .ToListAsync();

            var green_list = await _sugarClient.AsTenant().QueryableWithAttr<TaskMain_Green>()
            .Where(e => e.ParentId == "0" && !string.IsNullOrWhiteSpace(e.current_level) && e.IsDelete == false)
            .Where(e => e.TaskLabel.Contains("MOS"))
            .GroupBy(e => e.current_level)
            .Select(e => e.current_level.Replace(" ", ""))
            //.Select(e => string.Concat(e.current_level.Where(char.IsDigit))
            //.Mapper(item =>
            //{
            //    item = string.Concat(item.Where(char.IsDigit));

            //})
            .ToListAsync();
            var new_lsit = new List<string>();
            if (green_list.Count >0)
            {
                list.AddRange(green_list);
 
                foreach (var item in list)
                {
                    new_lsit.Add(string.Concat(item.Where(char.IsDigit))+ "mΩ");//统一后端自动加物理单位量，前端只是number
                }
                //list = list.Distinct().ToList();
                new_lsit = new_lsit.Distinct().ToList();
            }

            var sortList = new_lsit.OrderBy(item =>  // 从小到大 11mΩ	16mΩ	20mΩ	24mΩ	35mΩ	40mΩ	50mΩ	60

            {
                string numberStr = new string(item.Where(char.IsDigit).ToArray());

                //
                return int.TryParse(numberStr, out int result) ? result : 0;
            }).ToList();


            return sortList;
            
        }



        /// <summary>
        /// 二极管电流等级
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public async Task<List<string>> GetDiodeCurrentLevel(QueryTaskLogListReq request)
        {

            var originalList = await _sugarClient.AsTenant().QueryableWithAttr<TaskMain>()
                        .Where(e => e.ParentId == "0" && !string.IsNullOrWhiteSpace(e.current_level) && e.IsDelete == false)
                         .Where(e => e.TaskLabel.Contains("二极管"))
                          .GroupBy(e => e.current_level)
                        .Select(e => e.current_level.Replace(" ",""))

                        .ToListAsync();

            var green_list = await _sugarClient.AsTenant().QueryableWithAttr<TaskMain_Green>()
                .Where(e => e.ParentId == "0" && !string.IsNullOrWhiteSpace(e.current_level) && e.IsDelete == false)
                .Where(e => e.TaskLabel.Contains("二极管"))
                .GroupBy(e => e.current_level)
                .Select(e => e.current_level.Replace(" ", ""))
                .ToListAsync();


            var new_lsit = new List<string>();
            if (green_list.Count > 0 || originalList.Count > 0)
            {
                originalList.AddRange(green_list);

                originalList = originalList.Distinct().ToList();

                foreach (var item in originalList)
                {
                    new_lsit.Add(string.Concat(item.Where(char.IsDigit)) + "A");
                }
                //list = list.Distinct().ToList();
                new_lsit = new_lsit.Distinct().ToList();
            }

            var sortList = new_lsit.OrderBy(item =>
            {
                string numberStr = new string(item.Where(char.IsDigit).ToArray());

                //
                return int.TryParse(numberStr, out int result) ? result : 0;
            }).ToList();
            return sortList;
        }


        /// <summary>
        /// ERP-项目销售信息
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public async Task<TableData> GetProjectSalesInfoList(QueryProjectListReq request)
        {
            var user = _auth.GetCurrentUser().User;
            var isEnterUser = await _sugarClient.AsTenant().QueryableWithAttr<OARelevance>()
               .Where(e => e.FirstId == user.Account &&  e.Key == "UserRole" && e.SecondId == "09ee2ffa-7463-4938-ae0b-1cb4e80c7c13")
              //.WhereIF(request.OrgId == "LYTK", e => e.Key == "UserRole" && e.SecondId == "09ee2ffa-7463-4938-ae0b-1cb4e80c7c13")// 管理员角色
              .CountAsync();

            if (isEnterUser > 0)
            {
                RefAsync<int> totalNumber = 0;
                var erp_Db = _sugarClient.AsTenant().GetConnection("ERP");
                var list_PROJECT_NO = new List<string>();

                var project_DATA = await _sugarClient.AsTenant().QueryableWithAttr<TaskMain>()
                    .Where(x => x.IsDelete == false && x.ParentId == "0" && x.TaskLabel !="工艺开发项目" && x.TaskLabel != "工艺实验项目")
                     .WhereIF(!string.IsNullOrWhiteSpace(request.OrgId), x => x.OrgId ==request.OrgId)
                    .WhereIF(!string.IsNullOrWhiteSpace(request.TaskName), x => x.TaskName.Contains(request.TaskName))
                     .WhereIF(!string.IsNullOrWhiteSpace(request.TaskLabel), x => x.TaskLabel.Contains(request.TaskLabel))
                    .WhereIF(!string.IsNullOrWhiteSpace(request.Owner), x => x.OwnerNames.Contains(request.Owner))
                    .WhereIF(!string.IsNullOrWhiteSpace(request.ManagerNames), x => x.ManagerNames.Contains(request.ManagerNames))
                    .Select(x => new TaskMain()
                    {
                        Id = x.Id,
                        TaskName = x.TaskName,
                        OwnerNames = x.OwnerNames,
                        ManagerNames = x.ManagerNames,
                        TaskLabel = x.TaskLabel,
                        ProjectInfo = x.ProjectInfo, //从这里面取出项目编号
                    })
                    .Mapper((item, cache) =>
                    {
                        if (!string.IsNullOrWhiteSpace(item.ProjectInfo))
                        {
                            var info = JsonConvert.DeserializeObject<ProjectInfoJson>(item.ProjectInfo);

                            if (info != null)
                            {
                                if (!string.IsNullOrWhiteSpace(info.ProjectNo))
                                {
                                    //if (info.ProjectNo == "LGM20240701") // 	碳化硅MOSFET G2M140120D7
                                    //{
                                    //list_PROJECT_NO.Add(info.ProjectNo);
                                    string SQLSERVER_SQL = @" SELECT SUM
	                                        ( A.FNOTAXAMOUNT ) 
                                        FROM
	                                        t_AR_receivableEntry A
	                                        LEFT JOIN T_AR_RECEIVABLEENTRY_O b ON a.FENTRYID= b.FENTRYID
	                                        LEFT JOIN PUZH_t_Project c ON a.F_PYBU_PROJECT= c.FID
	                                        LEFT JOIN T_PRD_MOENTRY d ON b.FLOT_TEXT= d.FLOT_TEXT 
                                        WHERE  1=1
	                                        ";  //

                                    List<SugarParameter> pars = new List<SugarParameter>();
                                    SQLSERVER_SQL += " AND c.FNUMBER= @FNUMBER ";
                                    pars.Add(new SugarParameter("@FNUMBER", info.ProjectNo));


                                    var this_result = erp_Db.Ado.SqlQuery<decimal>(SQLSERVER_SQL, pars);
                                    if (this_result.Count > 0)
                                    {
                                        item.Bak2 = this_result[0].ToString();
                                        item.Progress = Convert.ToDecimal(this_result[0]);
                                    }
                                    else
                                    {

                                        item.Bak2 = string.Empty;
                                    }
                                    //}

                                    //_sugarClient.AsTenant()


                                }
                            }

                        }

                    })
                    //.ToPageListAsync(request.page, request.limit, totalNumber);
                    .ToPageListAsync(request.page, 200, totalNumber);


                return new TableData
                {
                    data = project_DATA.OrderByDescending(e=>e.Progress).ToList(),
                    count = totalNumber
                };
            }
            else
            {
                return new TableData
                {
                    data = new List<string>(),
                    count = 0
                };
            }   

        }


        /// <summary>
        /// 根据项目编号查询ERP项目销售明细 2026年7月23日10:37:24 
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public async Task<TableData> GetProjectSalesDetail(QueryProjectListReq request)
        {
   
            if (string.IsNullOrWhiteSpace(request.ProjectNo))
            {
                throw new CommonException("项目编号为空", Define.INVALID_TOKEN);
            }
            var user = _auth.GetCurrentUser().User;
            var isEnterUser = await _sugarClient.AsTenant().QueryableWithAttr<OARelevance>()
               .Where(e => e.FirstId == user.Account && e.Key == "UserRole" && e.SecondId == "09ee2ffa-7463-4938-ae0b-1cb4e80c7c13")
              //.WhereIF(request.OrgId == "LYTK", e => e.Key == "UserRole" && e.SecondId == "09ee2ffa-7463-4938-ae0b-1cb4e80c7c13")// 管理员角色
              .CountAsync();
            //RefAsync<int> totalNumber = 0;

            if (isEnterUser > 0)
            {
                var erp_Db = _sugarClient.AsTenant().GetConnection("ERP");

                string SQLSERVER_SQL = @" 	
                SELECT TOP 999
	                A.FNOTAXAMOUNT,
	                a.FORDERNUMBER,
	                a.FBUYIVQTY,
	                b.FLOT_TEXT,
	                d.F_PYBU_SCPH,
	                d.F_PYBU_YSPH 
                FROM
	                t_AR_receivableEntry A
	                LEFT JOIN T_AR_RECEIVABLEENTRY_O b ON a.FENTRYID= b.FENTRYID
	                LEFT JOIN PUZH_t_Project c ON a.F_PYBU_PROJECT= c.FID
	                LEFT JOIN T_PRD_MOENTRY d ON b.FLOT_TEXT= d.FLOT_TEXT 
                WHERE  1=1  ";  //

                List<SugarParameter> pars = new List<SugarParameter>();
                SQLSERVER_SQL += " AND c.FNUMBER= @FNUMBER "; // c.FNUMBER= 'LGD20211201'

                //SQLSERVER_SQL += " ORDER BY A.FNOTAXAMOUNT desc  "; //分页必须依赖？
                pars.Add(new SugarParameter("@FNUMBER", request.ProjectNo));


                var list_Sale_Detail_DATA = await erp_Db.Ado.SqlQueryAsync<dynamic>(SQLSERVER_SQL, pars);
                //var list_Sale_Detail_DATA = await erp_Db.Ado.getlon
                return new TableData
                {
                    data = list_Sale_Detail_DATA,
                    count = list_Sale_Detail_DATA.Count
                };

            }


            return new TableData
            {
                data = new List<string>(),
                count = 0
            };
        }


        /// <summary>
        /// 
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public async Task<TableData> BatchImportData(QueryProjectListReq request)
        {



            return new TableData
            {
                data = new List<string>(),
                count = 0
            };
        }


    }

}