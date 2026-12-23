using System;
using Autofac.Extensions.DependencyInjection;
using Infrastructure;
using Infrastructure.Helpers;
using Microsoft.AspNetCore.Hosting;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Logging;

namespace OpenAuth.WebApi
{
    public class Program
    {
        public static void Main(string[] args)
        {
            Console.Title = "PLM_ 项目管理系统控制台应用";
            Console.WriteLine($@"
               ____                                 _   _       _   _      _   
              / __ \                     /\        | | | |     | \ | |    | |  
             | |  | |_ __   ___ _ __    /  \  _   _| |_| |__   |  \| | ___| |_ 
             | |  | | '_ \ / _ \ '_ \  / /\ \| | | | __| '_ \  | . ` |/ _ \ __|
             | |__| | |_) |  __/ | | |/ ____ \ |_| | |_| | | |_| |\  |  __/ |_ 
              \____/| .__/ \___|_| |_/_/    \_\__,_|\__|_| |_(_)_| \_|\___|\__|
                    | |                                                        
                    |_|                                                        
            -------------------------------------------------------------------
            Author           :  yubaolee
            Repository       :  https://gitee.com/dotnetchina/OpenAuth.Net
            -------------------------------------------------------------------
            Start Time:{DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss")}");
            CreateHostBuilder(args).Build().Run();
        }

        public static IHostBuilder CreateHostBuilder(string[] args) =>
            Host.CreateDefaultBuilder(args)
                .ConfigureLogging((hostingContext, logging) =>
                {
                    logging.ClearProviders(); //去掉默认的日志
                    // logging.AddLog4Net();
                })
                .UseServiceProviderFactory(
                    new AutofacServiceProviderFactory()) //将默认ServiceProviderFactory指定为AutofacServiceProviderFactory
                .ConfigureWebHostDefaults(webBuilder =>
                {
                    var configuration = ConfigHelper.GetConfigRoot();
                    var httpHost = configuration["AppSetting:HttpHost"];

                    // 配置Kestrel服务器的最大请求体大小（核心：放开 400MB限制 ）
                    webBuilder.ConfigureKestrel(options =>
                    {
                        // 全局设置最大请求体大小为 400MB （可根据需求调整)
                        options.Limits.MaxRequestBodySize = 419430400;// 1024 * 1024 * 400;  // 1024 * 1024 * 400 = 419430400字节 ， 1字节=8比特（就是0或者 1）
                        // 可选 ：允许单个端点覆盖全局限制（如果需要精细化配置）
                        //options.AllowSynchronousIO = true;
                        // 延长连接超时，避免Kestrel主动关闭连接
                        options.Limits.KeepAliveTimeout = TimeSpan.FromMinutes(5);
                        options.Limits.RequestHeadersTimeout = TimeSpan.FromMinutes(5);
                    });


                    webBuilder.UseUrls(httpHost).UseStartup<Startup>();
                    Console.WriteLine($"启动成功，接口访问地址:{httpHost}/swagger/index.html");
                });
    }
}