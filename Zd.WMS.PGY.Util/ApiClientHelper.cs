using Kingdee.BOS.Core.Metadata.BusinessService;
using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.IO;
using System.Net.Http;
using System.Net.Http.Headers;
using System.Runtime.Remoting.Messaging;
using System.Text;

namespace Zd.WMS.PGY.Util
{

    /// <summary>
    /// 一个简单的、同步的API调用助手类
    /// </summary>
    public static class ApiClientHelper
    {
        /// <summary>
        /// WebSite\\Bin文件路径
        /// </summary>
        private static readonly string _BasePath = string.Format("{0}bin\\", AppDomain.CurrentDomain.BaseDirectory);

        /// <summary>
        /// 同步发送一个POST请求
        /// </summary>
        /// <typeparam name="TRequest">请求体数据的类型</typeparam>
        /// <typeparam name="TResponse">期望的响应数据的类型</typeparam>
        /// <param name="url">API的完整URL</param>
        /// <param name="requestData">要发送的请求体对象</param>
        /// <returns>一个包含响应数据的ApiResponseResult对象</returns>
        public static ApiResponseResult<TResponse> Post<TRequest, TResponse>(
            string url,
            TRequest requestData)
        {
            var result = new ApiResponseResult<TResponse>();

            using (var httpClient = new HttpClient())
            {
                try
                {
                    ApiConfig config = ReadApiConfigFile();
                    url = config.ServerUrl + url;
                    //1.添加Bearer Token认证头
                    if (!string.IsNullOrWhiteSpace(config.ApiToken))
                    {
                        httpClient.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", config.ApiToken);
                    }

                    // 序列化配置
                    var requestSetting = new JsonSerializerSettings
                    {
                        ContractResolver = new Newtonsoft.Json.Serialization.CamelCasePropertyNamesContractResolver()
                    };

                    // 2. 序列化请求体对象为JSON字符串
                    string jsonBody = JsonConvert.SerializeObject(requestData);
                    var content = new StringContent(jsonBody, Encoding.UTF8, "application/json");

                    OperationLogger.WriteLog($"请求地址: {url}, 请求内容: {jsonBody}");
                    // 3. 发送同步POST请求
                    HttpResponseMessage response = httpClient.PostAsync(url, content).Result;

                    // 4. 读取响应内容
                    string responseBody = response.Content.ReadAsStringAsync().Result;
                    result.RawResponse = responseBody;
                    result.StatusCode = response.StatusCode;

                    // 5. 处理响应
                    if (response.IsSuccessStatusCode)
                    {
                        result.Success = true;
                        if (!string.IsNullOrEmpty(responseBody))
                        {
                            result.Data = JsonConvert.DeserializeObject<TResponse>(responseBody); 
                        }
                    }
                    else
                    {
                        result.Success = false;
                        OperationLogger.WriteLog($"API调用失败，状态码: {response.StatusCode}, 响应内容: {responseBody}");
                    }
                }
                catch (Exception ex)
                {
                    result.Success = false;
                    OperationLogger.WriteLog($"调用API时发生异常: {ex.Message}");
                }
            }

            return result;
        }

        /// <summary>
        /// 读取接口配置文件
        /// </summary>
        /// <returns></returns>
        public static ApiConfig ReadApiConfigFile()
        {
            string filePath = string.Format("{0}Api.json", _BasePath);

            if (!File.Exists(filePath))
            {
                throw new Exception("接口配置文件为空！");
            }

            return ReadApiConfigFile(filePath);
        }

        /// <summary>
        /// 读取接口配置文件
        /// </summary>
        /// <param name="filePath"></param>
        /// <returns></returns>
        public static ApiConfig ReadApiConfigFile(string filePath)
        {
            if (string.IsNullOrWhiteSpace(filePath))
            {
                throw new Exception("文件路径不能为空！");
            }

            if (!File.Exists(filePath))
            {
                throw new Exception("文件路径信息无效！");
            }

            string strValue = string.Empty;

            using (StreamReader streamReader = new StreamReader(filePath))
            {
                strValue = streamReader.ReadToEnd();
                streamReader.Close();
            }

            if (string.IsNullOrWhiteSpace(strValue))
            {
                throw new Exception("文件内容不能为空！");
            }

            ApiConfig apiConfig;
            try
            {
                apiConfig = JsonConvert.DeserializeObject<ApiConfig>(strValue);
            }
            catch
            {
                throw new Exception("文件内容格式错误！");
            }

            return apiConfig;
        }

    }

    /// <summary>
    /// API配置
    /// </summary>
    public class ApiConfig
    {
        /// <summary>
        /// 服务器地址
        /// </summary>
        public string ServerUrl { get; set; }
        /// <summary>
        /// API令牌
        /// </summary>
        public string ApiToken { get; set; }
    }


    /// <summary>
    /// 通用的API响应结果包装类
    /// </summary>
    /// <summary>
    /// 通用的API响应结果包装类
    /// </summary>
    public class ApiResponseResult<T>
    {
        /// <summary>
        /// 是否成功
        /// </summary>
        public bool Success { get; set; }
        /// <summary>
        /// 响应数据
        /// </summary>
        public T Data { get; set; }
        /// <summary>
        /// 错误消息
        /// </summary>
        public string ErrorMessage { get; set; }
        /// <summary>
        /// HTTP状态码
        /// </summary>
        public System.Net.HttpStatusCode StatusCode { get; set; }
        /// <summary>
        /// 原始响应字符串
        /// </summary>
        public string RawResponse { get; set; }
    }

    /// <summary>
    /// 结果数据包装类
    /// </summary>
    public class ResultData<T>
    {
        /// <summary>
        /// 数据
        /// </summary>
        public T Data { get; set; }
    }
}
