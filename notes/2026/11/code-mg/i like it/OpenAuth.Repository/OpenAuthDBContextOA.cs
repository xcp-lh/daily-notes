using Infrastructure;
using Microsoft.AspNetCore.Http;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Storage.ValueConversion;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;
using OpenAuth.Repository.Domain;
using OpenAuth.Repository.QueryObj;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace OpenAuth.Repository
{
    /// <summary>
    /// 
    /// </summary>
    public partial class OpenAuthDBContextOA : DbContext
    {
        private ILoggerFactory _LoggerFactory;
        private IHttpContextAccessor _httpContextAccessor;
        private IConfiguration _configuration;
        private IOptions<AppSetting> _appConfiguration;
        const string defaultThisContext = "OpenAuthDBContextOA";

        public OpenAuthDBContextOA(
            DbContextOptions<OpenAuthDBContextOA> options,
            ILoggerFactory loggerFactory,
            IHttpContextAccessor httpContextAccessor,
            IConfiguration configuration,
            IOptions<AppSetting> appConfiguration
            )
            : base(options)
        {
            _LoggerFactory = loggerFactory;
            _httpContextAccessor = httpContextAccessor;
            _configuration = configuration;
            _appConfiguration = appConfiguration;
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="optionsBuilder"></param>
        protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        {
            optionsBuilder.EnableSensitiveDataLogging(true); //允许打印参数
            optionsBuilder.UseLoggerFactory(_LoggerFactory);
            InitTenant(optionsBuilder);
            base.OnConfiguring(optionsBuilder);
        }

        /// <summary>
        /// 初始化多租户信息，根据租户id调整数据库
        /// </summary>
        /// <param name="optionsBuilder"></param>
        private void InitTenant(DbContextOptionsBuilder optionsBuilder)
        {
            //var tenantId = _httpContextAccessor.GetTenantId();
            //string connect = _configuration.GetConnectionString(tenantId); // 不用走这个框架的这个逻辑
            string connect = _configuration.GetConnectionString(defaultThisContext);
            if (string.IsNullOrEmpty(connect))
            {
                //throw new Exception($"未能找到租户{tenantId}对应的连接字符串信息OA");
                throw new Exception($"未能找到OA租户对应的连接字符串信息OA");
            }

            //这个地方如果用IOption，在单元测试的时候会获取不到AppSetting的值😅
            var dbtypes = _configuration.GetSection("AppSetting:DbTypes").GetChildren()
                .ToDictionary(x => x.Key, x => x.Value);

            //var dbType = dbtypes[tenantId];
            var dbType = dbtypes[defaultThisContext];
            if (dbType == Define.DBTYPE_SQLSERVER)
            {
                optionsBuilder.UseSqlServer(connect);
            }
            else if (dbType == Define.DBTYPE_MYSQL) //mysql
            {
                optionsBuilder.UseMySql(connect, new MySqlServerVersion(new Version(8, 0, 11)));
            }
            else if (dbType == Define.DBTYPE_PostgreSQL) //PostgreSQL  PGSQL
            {
                optionsBuilder.UseNpgsql(connect);
            }
            else
            {
                optionsBuilder.UseOracle(connect, options => options.UseOracleSQLCompatibility("11"));
            }
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="modelBuilder"></param>
        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.Entity<DataPrivilegeRule>()
                .HasKey(c => new { c.Id });
            modelBuilder.Entity<SysTableColumn>().HasNoKey();
            modelBuilder.Entity<QueryStringObj>().HasNoKey();

            //converting between PostgreSQL smallint and .NET Boolean types
            if (Database.ProviderName == "Npgsql.EntityFrameworkCore.PostgreSQL"
                || Database.ProviderName == "Oracle.EntityFrameworkCore")
            {
                var boolToSmallIntConverter = new ValueConverter<bool, short>(
                    v => v ? (short)1 : (short)0,
                    v => v != 0);
                foreach (var entityType in modelBuilder.Model.GetEntityTypes())
                {
                    foreach (var property in entityType.GetProperties())
                    {
                        if (property.ClrType == typeof(bool))
                        {
                            property.SetValueConverter(boolToSmallIntConverter);
                        }

                        //解决PostgreSQL时间戳问题
                        if (Database.ProviderName == "Npgsql.EntityFrameworkCore.PostgreSQL" &&
                            property.ClrType == typeof(DateTime))
                        {
                            property.SetValueConverter(new ValueConverter<DateTime, DateTime>(
                                v => v.ToUniversalTime(), v => DateTime.SpecifyKind(v, DateTimeKind.Utc)));
                        }
                    }
                }
            }
        }

        public virtual DbSet<Application> Applications { get; set; }
        public virtual DbSet<Category> Categories { get; set; }
        public virtual DbSet<CategoryType> CategoryTypes { get; set; }
        public virtual DbSet<FlowInstance> FlowInstances { get; set; }
        public virtual DbSet<FlowInstanceOperationHistory> FlowInstanceOperationHistorys { get; set; }
        public virtual DbSet<FlowInstanceTransitionHistory> FlowInstanceTransitionHistorys { get; set; }
        public virtual DbSet<FlowScheme> FlowSchemes { get; set; }
        public virtual DbSet<Form> Forms { get; set; }
        public virtual DbSet<Module> Modules { get; set; }
        public virtual DbSet<ModuleElement> ModuleElements { get; set; }
        public virtual DbSet<SysOrg> Orgs { get; set; }
        public virtual DbSet<Relevance> Relevances { get; set; }
        public virtual DbSet<Resource> Resources { get; set; }
        public virtual DbSet<Role> Roles { get; set; }
        public virtual DbSet<User> Users { get; set; }

        public virtual DbSet<UserTokens> UserTokens { get; set; }
        public virtual DbSet<UploadFile> UploadFiles { get; set; }
        public virtual DbSet<SysPrinterPlan> SysPrinterPlans { get; set; }
        public virtual DbSet<FrmLeaveReq> FrmLeaveReqs { get; set; }
        public virtual DbSet<SysLog> SysLogs { get; set; }
        public virtual DbSet<SysMessage> SysMessages { get; set; }
        public virtual DbSet<DataPrivilegeRule> DataPrivilegeRules { get; set; }

        public virtual DbSet<WmsInboundOrderDtbl> WmsInboundOrderDtbls { get; set; }
        public virtual DbSet<WmsInboundOrderTbl> WmsInboundOrderTbls { get; set; }
        public virtual DbSet<OpenJob> OpenJobs { get; set; }
        public virtual DbSet<BuilderTable> BuilderTables { get; set; }

        public virtual DbSet<BuilderTableColumn> BuilderTableColumns { get; set; }

        //非数据库表格
        public virtual DbSet<QueryStringObj> QueryStringObjs { get; set; }
        public virtual DbSet<SysTableColumn> SysTableColumns { get; set; }

        public virtual DbSet<Stock> Stocks { get; set; }


        //public virtual DbSet<UploadCheckruleFile> UploadCheckruleFiles { get; set; }
        //public virtual DbSet<UploadCheckruleFileDetail> UploadCheckruleFilesdetail { get; set; }
        //public virtual DbSet<Notice> Notices { get; set; }
        //public virtual DbSet<Formsystemfileupload> Formsystemfileuploads { get; set; }
        //public virtual DbSet<TXFileno> txfilenos { get; set; }
        //public virtual DbSet<SysFileDataModel> SysFileDataModels { get; set; }
        //public virtual DbSet<UploadFileLog> UploadFileLogs { get; set; }
        //public virtual DbSet<FileRemarkTable> FileRemarkTables { get; set; }
        //public virtual DbSet<ElearnFileData> ElearnFileDatas { get; set; }
        //public virtual DbSet<SysotherFileDataModel> SysotherFileDataModels { get; set; }
    }
}
