// <copyright file="FlowInstancesController.cs" company="openauth.net.cn">
// Copyright (c) 2019 openauth.net.cn. All rights reserved.
// </copyright>
// <author>www.cnblogs.com/yubaolee</author>
// <date>2018-09-06</date>
// <summary>流程实例控制器</summary>

using Infrastructure;
using Infrastructure.Helpers;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Configuration;
using NetTaste;
using Newtonsoft.Json;
using NUnit.Framework.Interfaces;
using OpenAuth.App;
using OpenAuth.App.Request;
using OpenAuth.App.Response;
using OpenAuth.Repository.Domain;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace OpenAuth.WebApi.Controllers
{
    /// <summary>
    /// 流程实例
    /// </summary>
    [Route("api/[controller]/[action]")]
    [ApiController]
    [ApiExplorerSettings(GroupName = "流程实例_FlowInstances")]
    public class FlowInstancesController : ControllerBase
    {
        private readonly FlowInstanceApp _app;
        private readonly HttpHelper _httpHelper;
        private readonly IConfiguration _configuration;

        /// <summary>
        /// 
        /// </summary>
        /// <param name="app"></param>
        /// <param name="httpHelper"></param>
        public FlowInstancesController(
            FlowInstanceApp app,
            HttpHelper httpHelper,
            IConfiguration configuration)
        {
            _app = app;
            _httpHelper = httpHelper;
            _configuration = configuration;
        }

        #region 催审 0812  ,通过PLM包装一层 直接调用OA的审批接口
        /// <summary>
        /// 催审
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        [HttpPost]
        public async Task<Response> Urge(StartFlowInstanceReq request) // public Response Urge(StartFlowInstanceReq request)
        {
            var response = new Response();
            try
            {
                // 获取 Authorization Header
                //var authHeader = Request.Headers["Authorization"].FirstOrDefault();

                //// 解析 Bearer Token
                //if (!string.IsNullOrEmpty(authHeader) && authHeader.StartsWith("Bearer "))
                //{
                //var access_token = authHeader.Substring("Bearer ".Length).Trim();
                //var access_token = string.Empty;
                // 可以在此使用 token 做鉴权、日志记录等操作
                var url = _configuration.GetSection("AppSetting:OAApiUrl").Value + "/api/flowinstances/Urge";



                var getResponse = await _httpHelper.PostAsync(url, request, "");
                Console.WriteLine($"{DateTime.Now}===>OA催审接口返回结果:{getResponse}");
                response = JsonConvert.DeserializeObject<Infrastructure.Response>(getResponse);

                //}
                //else
                //{
                //    response.Code = 500;
                //    response.Message = "用户登录失效：access_token为空";
                //}

            }
            catch (Exception ex)
            {
                response.Code = 500;
                response.Message = ex.InnerException?.Message ?? ex.Message;
            }

            return response;
        }
        #endregion

        /// <summary>
        ///   PLM用到？ 
        /// </summary>
        /// <param name="id"></param>
        /// <returns></returns>
        [HttpGet]
        [AllowAnonymous]
        public async Task<Response<FlowVerificationResp>> Get(string id)
        {
            var result = new Response<FlowVerificationResp>();
            try
            {
                // 获取 Authorization Header
                //var authHeader = Request.Headers["Authorization"].FirstOrDefault();
                //// 解析 Bearer Token
                //if (!string.IsNullOrEmpty(authHeader) && authHeader.StartsWith("Bearer "))
                //{
                //    var access_token = authHeader.Substring("Bearer ".Length).Trim();

                //    // 可以在此使用 token 做鉴权、日志记录等操作
                //    var url = _configuration.GetSection("AppSetting:OAApiUrl").Value + "/api/flowinstances/get?id=" +id;

                //    //  认证失败，请提供认证信息   2025年11月24日11:23:19
                //    var getResponse = await _httpHelper.GetAsync(url, access_token);


                //    result = JsonConvert.DeserializeObject<Infrastructure.Response<FlowVerificationResp>>(getResponse);

                //}
                //else
                //{
                //    result.Code = 500;
                //    result.Message = "用户登录失效：access_token为空";
                //}
                result.Result = await _app.GetForVerification(id);
            }
            catch (Exception ex)
            {
                result.Code = 500;
                result.Message = ex.InnerException?.Message ?? ex.Message;
            }

            return result;
        }

        /// <summary>
        /// 获取一个流程实例的操作历史记录
        /// </summary>
        [HttpGet]
        public Response<List<FlowInstanceOperationHistory>> QueryHistories([FromQuery] QueryFlowInstanceHistoryReq request)
        {
            var result = new Response<List<FlowInstanceOperationHistory>>();
            try
            {
                result.Result = _app.QueryHistories(request);
            }
            catch (Exception ex)
            {
                result.Code = 500;
                result.Message = ex.InnerException?.Message ?? ex.Message;
            }

            return result;
        }


        /// <summary>创建一个新的流程实例</summary>
        /// <remarks> www.cnblogs.com/yubaolee, 2019-03-06. </remarks>
        [HttpPost]
        public Response Add([FromBody] AddFlowInstanceReq obj)
        {
            var result = new Response();
            try
            {
                _app.CreateInstance(obj);
            }
            catch (Exception ex)
            {
                result.Code = 500;
                result.Message = ex.InnerException?.Message ?? ex.Message;
            }

            return result;
        }

        /// <summary>召回流程</summary>
        /// <remarks> 召回后流程状态为【草稿】状态，可以再次发起流程。所有的流程节点状态还原，但保留审批记录 </remarks>
        [HttpPost]
        public async Task<Response> ReCall(RecallFlowInstanceReq obj) //    public Response ReCall(RecallFlowInstanceReq obj)
        {
            var result = new Response();  //召回 === 撤销
            try
            {
                //_app.ReCall(obj);
                //var authHeader = Request.Headers["Authorization"].FirstOrDefault();
                // 解析 Bearer Token
                //if (!string.IsNullOrEmpty(authHeader) && authHeader.StartsWith("Bearer "))
                //{
                //var access_token = authHeader.Substring("Bearer ".Length).Trim();

                // 可以在此使用 token 做鉴权、日志记录等操作
                var url = _configuration.GetSection("AppSetting:OAApiUrl").Value + "/api/flowinstances/ReCall";
                var getResponse = await _httpHelper.PostAsync(url, obj, "");
                Console.WriteLine($"{DateTime.Now}===>OA召回接口返回结果:{getResponse}");
                result = JsonConvert.DeserializeObject<Infrastructure.Response>(getResponse);

                //}
                //else
                //{
                //    result.Code = 500;
                //    result.Message = "用户登录失效：access_token为空";
                //}
            }
            catch (Exception ex)
            {
                result.Code = 500;
                result.Message = ex.InnerException?.Message ?? ex.Message;
            }

            return result;
        }

        /// <summary>启动流程</summary>
        /// <remarks> 通常是对状态为【草稿】的流程进行操作，进入运行状态 </remarks>
        [HttpPost]
        public async Task<Response> Start(StartFlowInstanceReq obj)  // public Response Start(StartFlowInstanceReq obj) 
        {
            var result = new Response();
            try
            {
                //_app.Start(obj);
                // 获取 Authorization Header
                //var authHeader = Request.Headers["Authorization"].FirstOrDefault();

                // 解析 Bearer Token
                //if (!string.IsNullOrEmpty(authHeader) && authHeader.StartsWith("Bearer "))
                //{
                //var access_token = authHeader.Substring("Bearer ".Length).Trim();

                // 可以在此使用 token 做鉴权、日志记录等操作
                var url = _configuration.GetSection("AppSetting:OAApiUrl").Value + "/api/flowinstances/Start";

                obj.NodeDesignates = await _app.GetNode(obj.FlowInstanceId);
                //2026年2月9日10:53:53  根据 - -，
                var getResponse = await _httpHelper.PostAsync(url, obj, string.Empty);
                Console.WriteLine($"{DateTime.Now}===>OA启动接口返回结果:{getResponse}");
                result = JsonConvert.DeserializeObject<Infrastructure.Response>(getResponse);

                //}
                //else
                //{
                //    result.Code = 500;
                //    result.Message = "用户登录失效：access_token为空";
                //}
            }
            catch (Exception ex)
            {
                result.Code = 500;
                result.Message = ex.InnerException?.Message ?? ex.Message;
            }

            return result;
        }

        /// <summary>
        /// 更新流程
        /// </summary>
        /// <para>更新时可以修改表单内容，可以修改流程基本信息，但不能更换表单模版</para>
        /// <returns></returns>
        [HttpPost]
        public Response Update(UpdateFlowInstanceReq obj)
        {
            var result = new Response();
            try
            {
                _app.Update(obj);

            }
            catch (Exception ex)
            {
                result.Code = 500;
                result.Message = ex.InnerException?.Message ?? ex.Message;
            }

            return result;
        }

        /// <summary>
        /// 流程节点审批
        /// </summary>
        /// <returns></returns>
        [HttpPost]
        public Response Verification(VerificationReq request)
        {
            var response = new Response();
            try
            {
                _app.Verification(request);

            }
            catch (Exception ex)
            {
                response.Code = 500;
                response.Message = ex.InnerException?.Message ?? ex.Message;
            }

            return response;
        }

        /// <summary>
        /// 加载列表
        /// </summary>
        [HttpGet]
        public async Task<TableData> Load([FromQuery] QueryFlowInstanceListReq request)
        {
            return await _app.Load(request);
        }

        [HttpPost]
        public Response Delete([FromBody] string[] ids)
        {
            var result = new Response();
            try
            {
                _app.Delete(ids);

            }
            catch (Exception ex)
            {
                result.Code = 500;
                result.Message = ex.InnerException?.Message ?? ex.Message;
            }

            return result;
        }


    }
}