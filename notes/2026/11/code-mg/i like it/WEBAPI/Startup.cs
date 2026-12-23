using Autofac;
using IdentityServer4.AccessTokenValidation;
using Infrastructure;
using Infrastructure.Extensions.AutofacManager;
using Infrastructure.Helpers;
using Infrastructure.Middleware;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.DataProtection;
using Microsoft.AspNetCore.Http.Features;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Server.IISIntegration;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.FileProviders;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Logging;
using Microsoft.IdentityModel.Protocols;
using Microsoft.IdentityModel.Protocols.OpenIdConnect;
using Microsoft.IdentityModel.Tokens;
using Microsoft.OpenApi.Models;
using Newtonsoft.Json;
using OfficeOpenXml;
using OpenAuth.App;
using OpenAuth.App.HostedService;
using OpenAuth.Repository;
using OpenAuth.WebApi.Model;
using SqlSugar;
using Swashbuckle.AspNetCore.SwaggerUI;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Reflection;
using System.Text;
using System.Threading.Tasks;

namespace OpenAuth.WebApi
{
    public class Startup
    {
        public IHostEnvironment Environment { get; }
        public IConfiguration Configuration { get; }

        public Startup(IConfiguration configuration, IHostEnvironment environment)
        {
            Configuration = configuration;
            Environment = environment;
        }


        // This method gets called by the runtime. Use this method to add services to the container.
        public void ConfigureServices(IServiceCollection services)
        {
            ExcelPackage.License.SetNonCommercialPersonal("LHX");
            //
            services.Configure<FormOptions>(options =>
            {
                //
                options.MultipartBodyLengthLimit =  419430400 ;// 1024 * 1024 * 400;

                //
                options.ValueLengthLimit = 419430400;// int.MaxValue; // 单个表单字段的最大长度
                options.MultipartHeadersLengthLimit =10485760 ;//1024 * 1024 * 10; //多部分请求头的最大长度(10MB)
            });

            services.AddSingleton<BatchOfficeConverter>();

            var loggerFactory = LoggerFactory.Create(builder => { builder.AddLog4Net(); }); //在startup中需要强制创建log4net
            ILogger logger = loggerFactory.CreateLogger<Startup>();
    
            var identityServer =
                ((ConfigurationSection) Configuration.GetSection("AppSetting:IdentityServerUrl")).Value;
            if (!string.IsNullOrEmpty(identityServer))
            {
                services.AddAuthorization();

                //services.AddAuthorization(options =>
                //{
                //    options.AddPolicy("WindowsOnly", policy =>
                //    {
                //        policy.RequireAuthenticatedUser();
                //        //policy.AddAuthenticationSchemes("Negotiate");
                //    });
                //});
                //services.AddAuthentication(IISDefaults.AuthenticationScheme);

                services
                    .AddAuthentication(options =>
                    {
                        options.DefaultAuthenticateScheme = "Bearer";
                        options.DefaultChallengeScheme = "Bearer";
                    })
               //.AddAuthentication("Bearer")  // 版本是否要升级到.net 6 ,这个项目怕升级出问题
               .AddJwtBearer("Bearer", options =>  //那么这个是否还有必要？
               {

                   options.Authority = identityServer; // 必须与颁发者一致
                   options.RequireHttpsMetadata = false;
                   options.Audience = "api1";  // 共用一个
                   options.TokenValidationParameters = new TokenValidationParameters
                   {
                       ValidateAudience = false,
                       ValidateIssuerSigningKey = false,
                       RequireSignedTokens = false,
                       ValidateLifetime = true, //是否禁用有效生命周期  可以禁用 也不可以不禁
                                                // 指定 NameClaimType，确保 Identity.Name 能正确赋值
                       NameClaimType = "name", // 如果你的 token 里是 "sub"，可改为 "sub"
                                               //ValidAudiences = new[] { "api1" },
                                               //ValidateIssuer = true,
                                               //ValidateLifetime = true,
                                               //ClockSkew = TimeSpan.Zero
                   };
                   // 添加事件日志，辅助排查 token 解析失败原因
                   options.Events = new JwtBearerEvents
                   {
                       // 如果在请求处理过程中抛出异常，则调用此方法。除非被抑制，否则异常将在此事件后重新抛出。
                       //OnAuthenticationFailed = context => //暂时注释调
                       //{
                       //    var logger = context.HttpContext.RequestServices.GetRequiredService<ILogger<Startup>>();
                       //    logger.LogError(context.Exception, "JWT认证失败: {Message}", context.Exception.Message);
                       //    logger.LogError(context.Exception, "失败用户: {Message}", context.Exception.Message+"_"+context.Principal.Identity.Name);
                       //    return Task.CompletedTask;
                       //},
                       OnTokenValidated = context =>
                       {
                           var logger = context.HttpContext.RequestServices.GetRequiredService<ILogger<Startup>>();
                           var ssObj = context.Principal.Identity;
                           logger.LogInformation("JWT认证成功，用户: {Name}", context.Principal.Identity.Name);

                           return Task.CompletedTask; //.net 6的项目也可以
                       }
                   };
               });
               //.AddNegotiate();
            }
            #region Furion Jwt 
            //// 配置 JWT 验证
            //var one_Issuer = ((ConfigurationSection)Configuration.GetSection("JWT:Issuer")).Value;
            //var one_SigningKey = ((ConfigurationSection)Configuration.GetSection("JWT:SigningKey")).Value;
            //// 启用 Furion 框架
            ////services.AddInject();

            //services.AddAuthentication(JwtBearerDefaults.AuthenticationScheme)
            //    .AddJwtBearer(options =>
            //    {
            //        options.TokenValidationParameters = new TokenValidationParameters
            //        {
            //            ValidateIssuer = true,   // 是否验证Issuer
            //            ValidateAudience = true, // 是否验证Audience
            //            ValidateLifetime = true, // 是否验证过期时间
            //            ValidateIssuerSigningKey = true, // 是否验证SecurityKey
            //            ValidIssuer = one_Issuer,//"furion-app",      // 签发者
            //            ValidAudience = "furion-client", // 受众
            //            IssuerSigningKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes("your_super_secret_key_123456")) // 签名秘钥
            //        };
            //    });

            //services.AddAuthorization();
            #endregion
            // 添加MiniProfiler服务
            services.AddMiniProfiler(options =>
            {
                // 设定访问分析结果URL的路由基地址
                options.RouteBasePath = "/profiler";

                options.ColorScheme = StackExchange.Profiling.ColorScheme.Auto;
                options.PopupRenderPosition = StackExchange.Profiling.RenderPosition.BottomLeft;
                options.PopupShowTimeWithChildren = true;
                options.PopupShowTrivial = true;
                options.SqlFormatter = new StackExchange.Profiling.SqlFormatters.InlineFormatter();
                //  options.IgnoredPaths.Add("/swagger/");
            }).AddEntityFramework(); //显示SQL语句及耗时

            #region 添加swagger
            //添加swagger
            services.AddSwaggerGen(option =>
            {
                foreach (var controller in GetControllers())
                {
                    var groupname = GetSwaggerGroupName(controller);

                    option.SwaggerDoc(groupname, new OpenApiInfo
                    {
                        Version = "v1",
                        Title = groupname,
                        Description = "by yubaolee"
                    });
                }

                logger.LogInformation($"api doc basepath:{AppContext.BaseDirectory}");
                foreach (var name in Directory.GetFiles(AppContext.BaseDirectory, "*.*",
                             SearchOption.AllDirectories).Where(f => Path.GetExtension(f).ToLower() == ".xml"))
                {
                    option.IncludeXmlComments(name, includeControllerXmlComments: true);
                    // logger.LogInformation($"find api file{name}");
                }

                option.OperationFilter<GlobalHttpHeaderOperationFilter>(); // 添加httpHeader参数

            }); 
            #endregion
            services.Configure<AppSetting>(Configuration.GetSection("AppSetting"));
            services.AddControllers(option => { option.Filters.Add<OpenAuthFilter>(); })
                .ConfigureApiBehaviorOptions(options =>
                {
                    // 禁用自动模态验证
                    // options.SuppressModelStateInvalidFilter = true;

                    //启动WebAPI自动模态验证，处理返回值
                    options.InvalidModelStateResponseFactory = context =>
                    {
                        var problems = new CustomBadRequest(context);

                        return new BadRequestObjectResult(problems);
                    };
                }).AddNewtonsoftJson(options =>
                {
                    //忽略循环引用
                    options.SerializerSettings.ReferenceLoopHandling = ReferenceLoopHandling.Ignore;
                    //不使用驼峰样式的key
                    //options.SerializerSettings.ContractResolver = new DefaultContractResolver();    
                    options.SerializerSettings.DateFormatString = "yyyy-MM-dd HH:mm:ss";
                });
            services.AddMemoryCache();
            services.AddCors();
//          todo:如果正式 环境请用下面的方式限制随意访问跨域
//            var origins = new []
//            {
//                "http://localhost:1803",
//                "http://localhost:52789"
//            };
//            if (Environment.IsProduction())
//            {
//                origins = new []
//                {
//                    "http://demo.openauth.net.cn:1803",
//                    "http://demo.openauth.net.cn:52789"
//                };
//            }
//            services.AddCors(option=>option.AddPolicy("cors", policy =>
//                policy.AllowAnyHeader().AllowAnyMethod().AllowCredentials().WithOrigins(origins)));

            //在startup里面只能通过这种方式获取到appsettings里面的值，不能用IOptions😰
            var dbtypes = ((ConfigurationSection) Configuration.GetSection("AppSetting:DbTypes")).GetChildren()
                .ToDictionary(x => x.Key, x => x.Value);
            var connectionString = Configuration.GetConnectionString("OpenAuthDBContext");
            logger.LogInformation($"系统配置的数据库类型：{JsonHelper.Instance.Serialize(dbtypes)}，连接字符串：{connectionString}");
            services.AddDbContext<OpenAuthDBContext>();
            services.AddDbContext<OpenAuthDBContextOA>();

            services.AddHttpClient();
            services.AddHttpClient<HttpHelper>(); // new  0807 用来调用OA的接口

            services.AddDataProtection().PersistKeysToFileSystem(new DirectoryInfo(Configuration["DataProtection"]));

            //var sqlsugarTypes = UtilMethods.EnumToDictionary<SqlSugar.DbType>();
            //var dbType = sqlsugarTypes.FirstOrDefault(it =>
            //    dbtypes.ToDictionary(u => u.Key, v => v.Value.ToLower()).ContainsValue(it.Key));

            //services.AddScoped<ISqlSugarClient>(s =>
            //{
            //    var sqlSugar = new SqlSugarClient(new ConnectionConfig()
            //    {
            //        DbType = dbType.Value,
            //        ConnectionString = connectionString,
            //        IsAutoCloseConnection = true,
            //        MoreSettings = new ConnMoreSettings()
            //        {
            //            PgSqlIsAutoToLower = false,//增删查改支持驼峰表
            //            PgSqlIsAutoToLowerCodeFirst = false, // 建表建驼峰表。5.1.3.30 
            //            IsAutoToUpper = false //禁用自动转成大写表
            //        }
            //    }, db => { db.Aop.OnLogExecuting = (sql, pars) => { logger.LogInformation(sql); }; });
            //    return sqlSugar;
            //});
            #region SqlSugar,各查各的库
            var sqlsugarTypes = UtilMethods.EnumToDictionary<SqlSugar.DbType>();
            var dbType = sqlsugarTypes.FirstOrDefault(it =>
                dbtypes.ToDictionary(u => u.Key, v => v.Value.ToLower()).ContainsValue(it.Key));

            services.AddScoped<ISqlSugarClient>(s =>
            {
                var listConnectionConfig = new List<ConnectionConfig>();
                var PLM_DB = new ConnectionConfig()
                {
                    ConfigId = "PLM",
                    DbType = dbType.Value,
                    //DbType = DbType.MySql,
                    ConnectionString = connectionString,
                    IsAutoCloseConnection = true,

                    MoreSettings = new ConnMoreSettings()
                    {
                        PgSqlIsAutoToLower = false,//增删查改支持驼峰表
                        PgSqlIsAutoToLowerCodeFirst = false, // 建表建驼峰表。5.1.3.30 
                        IsAutoToUpper = false //禁用自动转成大写表
                    }
                };
                listConnectionConfig.Add(PLM_DB);

                var OA_DB = new ConnectionConfig()
                {
                    ConfigId = "OA",
                    DbType = dbType.Value,
                    //DbType = DbType.MySql,
                    //DbLinkName = "public",//重点
                    //ConnectionString = Configuration.GetConnectionString("OpenAuthDBContextOA") + "searchpath=public",//重点
                    ConnectionString = Configuration.GetConnectionString("OpenAuthDBContextOA"),
                    IsAutoCloseConnection = true,
                    MoreSettings = new ConnMoreSettings()
                    {
                        PgSqlIsAutoToLower = false,//增删查改支持驼峰表
                        PgSqlIsAutoToLowerCodeFirst = false, // 建表建驼峰表。5.1.3.30 
                        IsAutoToUpper = false //禁用自动转成大写表
                    }
                };
                listConnectionConfig.Add(OA_DB);

                var MES_DB = new ConnectionConfig()
                {
                    ConfigId = "MES",
                    DbType = DbType.Oracle,
                    ConnectionString = Configuration.GetConnectionString("OpenAuthDBContextMES"),
                    IsAutoCloseConnection = true,
                    MoreSettings = new ConnMoreSettings()
                    {
                        IsAutoToUpper = true, // 是否自动转大写
                    }
                };

                listConnectionConfig.Add(MES_DB);

                var SQLSERVER_DB = new ConnectionConfig() //2026年7月22日19:09:46 
                {
                    ConfigId = "ERP",
                    DbType = DbType.SqlServer,
                    ConnectionString = Configuration.GetConnectionString("TK_DB_SqlServer_ERP"),
                    IsAutoCloseConnection = true,
                    MoreSettings = new ConnMoreSettings()
                    {
                        IsAutoToUpper = true, // 是否自动转大写
                    }
                };

                listConnectionConfig.Add(SQLSERVER_DB);
                var sqlSugar = new SqlSugarClient(listConnectionConfig, db =>
                {
                    db.Aop.OnLogExecuting = (sql, pars) =>
                    {
                        #if DEBUG
                        // 逻辑...... 条件编译
                        logger.LogInformation("执行的sql:" + UtilMethods.GetNativeSql(sql, pars)); //参考SqlSugarCore源码的写法

                        Console.WriteLine("最终执行的SQL:" + sql);
                        Console.WriteLine("参数：" + string.Join(",", pars.Select(p => $"{p.ParameterName}={p.Value}")));
                        #endif



                        //Console.WriteLine(UtilMethods.GetNativeSql(sql, pars));
                    };
                    //db.Aop.OnLogExecuting = (sql, pars) =>
                    //{

                    //    logger.LogInformation(sql);
                    //};
                }

                );
                return sqlSugar;
            });
            #endregion


            //设置定时启动的任务
            services.AddHostedService<QuartzService>();
        }

        public void ConfigureContainer(ContainerBuilder builder)
        {
            AutofacExt.InitAutofac(builder);
        }

        // This method gets called by the runtime. Use this method to configure the HTTP request pipeline.
        public void Configure(IApplicationBuilder app, IHostEnvironment env, ILoggerFactory loggerFactory)
        {
            loggerFactory.AddLog4Net();

            if (env.IsDevelopment())
            {
                app.UseDeveloperExceptionPage();
            }

            app.UseMiniProfiler();

            //可以访问根目录下面的静态文件
            var staticfile = new StaticFileOptions
            {
                FileProvider = new PhysicalFileProvider(AppContext.BaseDirectory),
                OnPrepareResponse = (ctx) =>
                {
                    //可以在这里为静态文件添加其他http头信息，默认添加跨域信息
                    ctx.Context.Response.Headers["Access-Control-Allow-Origin"] = "*";
                }
            };
            app.UseStaticFiles(staticfile);

            //app.UseInject();   // 启用 Furion 中间件

            //todo:测试可以允许任意跨域，正式环境要加权限
            app.UseCors(builder => builder.AllowAnyOrigin()
                .AllowAnyMethod()
                .AllowAnyHeader());

            app.UseRouting();
            app.UseAuthentication(); // 启用认证
             
            app.UseAuthorization(); // 启用授权

            // 启用日志追踪记录和异常友好提示
            app.UseLogMiddleware();

            //app.UseEndpoints(endpoints => { endpoints.MapControllers().RequireAuthorization(); });// NEW 0806 1715
            app.UseEndpoints(endpoints => { endpoints.MapControllers(); });// 注释掉看看会不会再出现偶发的401

            //配置ServiceProvider
            AutofacContainerModule.ConfigServiceProvider(app.ApplicationServices);


            app.UseSwagger();

            // Enable middleware to serve swagger-ui (HTML, JS, CSS, etc.), 
            // specifying the Swagger JSON endpoint.
            app.UseSwaggerUI(c =>
            {
                c.IndexStream = () =>
                    IntrospectionExtensions.GetTypeInfo(GetType()).Assembly
                        .GetManifestResourceStream("OpenAuth.WebApi.index.html");

                foreach (var controller in GetControllers())
                {
                    var groupname = GetSwaggerGroupName(controller);

                    c.SwaggerEndpoint($"/swagger/{groupname}/swagger.json", groupname);
                }

                c.DocExpansion(DocExpansion.List); //默认展开列表
                c.OAuthClientId("OpenAuth.WebApi"); //oauth客户端名称
                c.OAuthAppName("开源版webapi认证"); // 描述
            });
        }

        /// <summary>
        /// 获取控制器对应的swagger分组值
        /// </summary>
        private string GetSwaggerGroupName(Type controller)
        {
            var groupname = controller.Name.Replace("Controller", "");
            var apisetting = controller.GetCustomAttribute(typeof(ApiExplorerSettingsAttribute));
            if (apisetting != null)
            {
                groupname = ((ApiExplorerSettingsAttribute) apisetting).GroupName;
            }

            return groupname;
        }

        /// <summary>
        /// 获取所有的控制器
        /// </summary>
        private List<Type> GetControllers()
        {
            Assembly asm = Assembly.GetExecutingAssembly();

            var controlleractionlist = asm.GetTypes()
                .Where(type => typeof(ControllerBase).IsAssignableFrom(type))
                .OrderBy(x => x.Name).ToList();
            return controlleractionlist;
        }
    }
}