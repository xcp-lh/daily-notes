using OpenAuth.App.Interface;
using OpenAuth.App.Mes.Request;
using OpenAuth.App.Mes.Response;
using OpenAuth.App.Request;
using OpenAuth.App.Response;
using OpenAuth.Repository;
using OpenAuth.Repository.Domain;
using OpenAuth.Repository.Interface;
using SqlSugar;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace OpenAuth.App.Mes
{
    public class ProductReportApp : BaseStringApp<TaskMain, OpenAuthDBContext>
    {


        //protected ISqlSugarClient _sugarClient;

        //public ProductReportApp(
        //     IAuth auth,
        //    ISqlSugarClient sugarClient) : base(unitWork, repository, auth)
        //{
        //    _sugarClient = sugarClient;
        //}


        protected ISqlSugarClient _sugarClient;
        public ProductReportApp(
            IUnitWork<OpenAuthDBContext> unitWork,

            ISqlSugarClient sugarClient,
            IRepository<TaskMain, OpenAuthDBContext> repository,
            IAuth auth) : base(unitWork, repository, auth)
        {
            _sugarClient = sugarClient;
        }

        #region MES的纯ORACLE SQL 语句
        public async Task<TableData> GetHomeDashboard(ProductReportReq request)
        {
            var user = _auth.GetCurrentUser().User;

            // ex1:R5D002120TA
            // ex2:R3M060120T,YF-R3M060120T-光刻验版实验
            var returnObj = new ProductReportResp();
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
                //.WhereIF(string.IsNullOrWhiteSpace(request.ProductNos) , e=>e.par)
                //.Where(e => e.OwnerList.Contains(user.Id) &&e.ParentId =="0") // Only 个人产品报表
                .Mapper((item, cache) =>
                {
                    if (!string.IsNullOrWhiteSpace(item.ProductNos))
                    {
                        productNos = item.ProductNos.Split(',');
                    }
                }
                )
                .FirstAsync();

            //if (rootData == null)
            //{
            //    throw new Exception("当前用户无负责的MES产品数据");
            //}
            if (string.IsNullOrWhiteSpace(request.ProductNos))
            {
                throw new Exception("产品编号为NULL");
            }
            productNos = request.ProductNos.Split(','); // 现在的方式是：前端直接把它给传递过来了。

            var mesDb = _sugarClient.AsTenant().GetConnection("MES");
            #region  芯片投入数量  （需要产品编号参数  单个还是多个呢？）
            var mes_SQL = @"	SELECT SUM(a.INPUTQTY) AS 芯片投入数量 
FROM MESPROD.TBLWIPLOTBASIS a LEFT JOIN MESPROD.TBLPRDPRODUCTBASIS b ON a.PRODUCTNO = b.PRODUCTNO where a.PRODUCTNO in (@productNos) and a.LOTSTATE in (99,1,0)  ";



            #region 芯片产品数量 (也是需要产品编号)

            var twoSQL = @" SELECT SUM(a.INPUTQTY) AS 芯片产出数量
                FROM MESPROD.TBLWIPLOTBASIS a  
                LEFT JOIN MESPROD.TBLPRDPRODUCTBASIS b ON a.PRODUCTNO = b.PRODUCTNO where a.PRODUCTNO in (@productNos) and a.LOTSTATE=99 ";
            #endregion


            #region 产出数量,平均良率, 也是需要产品编号

            var Average_Yiled_SQL = @" SELECT
	            SUM( c.ATTRIBVALUE ) AS ProductQuantity,
	            SUM( c.ATTRIBVALUE ) / SUM( f.DEFAULTVALUE ) AS AvgYieldRate 
            FROM
	            MESPROD.TBLWIPCONT_COMPONENTATTRIB c
	            LEFT JOIN MESPROD.TBLWIPLOTLOG a ON c.LOTSERIAL = a.LOTSERIAL
	            LEFT JOIN MESPROD.TBLWIPLOTBASIS d ON d.BASELOTNO = a.LOTNO
	            LEFT JOIN MESPROD.TBLOPBASIS b ON a.opno = b.opno
	            LEFT JOIN MESPROD.TBLPRDPRODUCTPROPERTY f ON f.PRODUCTNO = d.PRODUCTNO 
            WHERE
	            d.PRODUCTNO in (@productNos) 
	            AND b.OPNAME LIKE '%入库%' 
	            AND ATTRIBNO = 'CGoodQty' 
	            AND f.PROPERTYNO = 'GrossDie' ";

            #endregion

            #region 流程总步数：  PROCESSNO哪里来？ 2026年3月9日18:25:44
            var Total_Number_of_steps_in_the_processSQL = @" SELECT
	                COUNT( * ) AS 流程总步数 
                FROM
	                MESPROD.TBLPRSNODERELATION a
	                LEFT JOIN MESPROD.TBLPRDPRODUCTPROCESS b ON a.PROCESSNO = b.PROCESSNO 
                WHERE
	                b.PRODUCTNO in (@productNos)
	                AND DEFAULTPROCESS =1  ";
                            #endregion


            #region 异常单数：
            var AbnomalSingularSQL = @" SELECT
	            COUNT( * ) AS 异常单数 
            FROM
	            MESPROD.TBLWIPERFBASIS A
	            LEFT JOIN MESPROD.TBLWIPLOTBASIS d ON d.BASELOTNO = a.BASELOTNO 
            WHERE
	            d.PRODUCTNO in (@productNos) 
	            AND A.ERFNO NOT LIKE '%CQ%'  ";
            #endregion


            #region 异常品步数/总步数： 产品编号  报错：Specified cast is not valid.  2026年3月9日19:04:36  暂未解决
            var AbnormalItemStepsSQL = @" 

SELECT 
       CAST(          Round(  (SELECT COUNT(*) 
                     FROM MESPROD.TBLWIPERFBASIS A 
                     LEFT JOIN MESPROD.TBLWIPLOTBASIS d ON d.BASELOTNO = a.BASELOTNO 
                     WHERE d.PRODUCTNO in (@productNos)  
                       AND A.ERFNO NOT LIKE '%CQ%' 
                       AND a.MCLASSNO NOT IN ('工艺开发', '工艺整合', '研发'))
                     /
                    (SELECT COUNT(*) 
                     FROM MESPROD.TBLWIPLOTLOG a  
                     LEFT JOIN MESPROD.TBLWIPLOTBASIS d ON d.BASELOTNO = a.LOTNO 
                     WHERE d.PRODUCTNO in (@productNos)    AND a.status = 1),5 ) AS NUMBER(18,5)) AS  异常品步数除以总步数
                FROM DUAL  ";
            #endregion

            #region 返工步数/总步数：产品编号
            var ReworkStepsSQL = @" 								
						SELECT 
              CAST(      ROUND((select COUNT(*) AS 返工步数  from MESPROD.TBLWIPLOTLOG a   left join  
            MESPROD.TBLWIPLOTBASIS d on d.BASELOTNO=a.LOTNO where d.PRODUCTNO in  (@productNos)  and opno  like '%RW%' and a.status=1
            )
                 /
                (SELECT COUNT(*) 
                 FROM MESPROD.TBLWIPLOTLOG a  
                 LEFT JOIN MESPROD.TBLWIPLOTBASIS d ON d.BASELOTNO = a.LOTNO 
                 WHERE d.PRODUCTNO in  (@productNos)  AND a.status = 1),5) AS NUMBER(18,5)) AS 返工步数除以总步数 
            FROM DUAL  ";
            #endregion


            #region 良率报表： 这个片号和批号应该不是同一个东西吧？ 所以它是下面的CP测试报告有什么区别？
            // ,
            //c.ATTRIBVALUE / f.DEFAULTVALUE AS Yield  // 这个小数点 保留很多数据 有问题
            var YieldReport = @" SELECT
	c.COMPONENTNO AS no,
 ROUND(c.ATTRIBVALUE / f.DEFAULTVALUE,2) AS Yield 
FROM
	MESPROD.TBLWIPCONT_COMPONENTATTRIB c
	LEFT JOIN MESPROD.TBLWIPLOTLOG a ON c.LOTSERIAL = a.LOTSERIAL
	LEFT JOIN MESPROD.TBLWIPLOTBASIS d ON d.BASELOTNO = a.LOTNO
	LEFT JOIN MESPROD.TBLOPBASIS b ON a.opno = b.opno
	LEFT JOIN MESPROD.TBLPRDPRODUCTPROPERTY f ON f.PRODUCTNO = d.PRODUCTNO 
WHERE
	d.PRODUCTNO = 'R1M1000170' 
	AND b.OPNAME LIKE '%入库%' 
	AND ATTRIBNO = 'CGoodQty' 
	AND f.PROPERTYNO = 'GrossDie'  ";


            #endregion
            #region 总流片步数： PROCESSNO哪里来？

            var TotalNumberOfTapeOutSteps = @" SELECT
	COUNT( * ) AS 总流片步数 
FROM
	MESPROD.TBLPRSNODERELATION a
	LEFT JOIN MESPROD.TBLPRDPRODUCTPROCESS b ON a.PROCESSNO = b.PROCESSNO 
WHERE
	b.PRODUCTNO IN  (@productNos) 
  ";
            #endregion
            var listReturn = new List<int>();
            if (productNos.Length > 0)
            {
                listReturn = await mesDb.Ado.SqlQueryAsync<int>(mes_SQL, new { productNos});
                returnObj.ChipInputQuantity = listReturn[0];

                var twoResult = await mesDb.Ado.SqlQueryAsync<int>(twoSQL, new { productNos });

                returnObj.ChipOutputQuantity = twoResult[0];

                // 平均良率和产出数量在一起   ，平均良率 保留小数点后两位 ，待会把SQL 放出去问问GPT 如何保留。。
                //var threeResult = await mesDb.Ado.SqlQueryAsync<ProductReportResp>(Average_Yiled_SQL, new { productNos });

                //returnObj.ProductQuantity = threeResult.
                //returnObj.AvgYieldRate = threeResult[1];

                var fourResult = await mesDb.Ado.SqlQueryAsync<int>(AbnomalSingularSQL, new { productNos });

                returnObj.AbnomalSingular = fourResult[0];//异常单数

                var fiveResult = await mesDb.Ado.SqlQueryAsync<double>(AbnormalItemStepsSQL, new { productNos });

                returnObj.FiveCount = fiveResult[0];


                var sixResult = await mesDb.Ado.SqlQueryAsync<decimal>(ReworkStepsSQL, new { productNos });

                returnObj.ReworkSteps = sixResult[0];

                var toProcessResult = await mesDb.Ado.SqlQueryAsync<int>(Total_Number_of_steps_in_the_processSQL, new { productNos });

                returnObj.TotalProcessSteps = toProcessResult[0];

                //var sevResult  = await mesDb.Ado.SqlQueryAsync<YieldReportDto>(YieldReport, new { productNos });
                var sevResult = await mesDb.Ado.SqlQueryAsync<YieldReportDto>(YieldReport);
                returnObj.ListYieldReport = sevResult;

                // 总流片步数
                var tapeResult =  await mesDb.Ado.SqlQueryAsync<int>(TotalNumberOfTapeOutSteps, new { productNos });

                returnObj.TotalTapeoutSteps = tapeResult[0];
                #endregion
            }

            #endregion
            #region 周均步数要求：PROCESSNO哪里来？
            var weekStepsReuired = @" SELECT COUNT(*) as 流程总步数 from MESPROD.TBLPRSNODERELATION WHERE PROCESSNO='LC-PDW-MS003'";
            #endregion

        

            #region 日均步数要求： PROCESSNO哪里来？
            var dailySteps = @" SELECT COUNT(*) as 流程总步数 from TBLPRSNODERELATION WHERE PROCESSNO='LC-PDW-MS003'  ";
            #endregion






            return new TableData { code = 200,data= returnObj };
        }

    }
}
