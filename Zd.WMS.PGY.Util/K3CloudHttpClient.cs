using System.Collections.Generic;
using Newtonsoft.Json;
using System;

namespace Zd.WMS.PGY.Util
{
    /// <summary>
    /// K3CloudHttpClient操作类
    /// </summary>
    public class K3CloudHttpClient
    {
        /// <summary>
        /// 服务器地址
        /// </summary>
        private string _BaseUrl = string.Empty;
        /// <summary>
        /// 服务器地址
        /// </summary>
        public string BaseUrl
        {
            get { return this._BaseUrl; }
            set { this._BaseUrl = value; }
        }

        /// <summary>
        /// 通信终端标识
        /// </summary>
        private string _ClientId = string.Empty;
        /// <summary>
        /// 通信终端标识
        /// </summary>
        public string ClientId
        {
            get { return this._ClientId; }
            set { this._ClientId = value; }
        }


        /// <summary>
        /// 
        /// </summary>
        /// <param name="baseUrl">服务器地址</param>
        /// <param name="clientId">通信终端标识</param>
        public K3CloudHttpClient(string baseUrl = "", string clientId = "")
        {
            this._BaseUrl = baseUrl;
            this._ClientId = clientId;
        }


        private string GetFullUrl(string baseUrl, string subUrl)
        {
            if (!baseUrl.StartsWith("http://")
                && !baseUrl.StartsWith("https://"))
            {
                baseUrl = $"http://{baseUrl}";
            }

            baseUrl += baseUrl.EndsWith("/") ? string.Empty : "/";

            return $"{baseUrl}{subUrl}";
        }


        /// <summary>
        /// 获取数据中心列表
        /// </summary>
        /// <returns>查询结果</returns>
        public virtual K3CloudHttpResult GetDataCenterList()
        {
            return this.GetDataCenterList(this._BaseUrl);
        }

        /// <summary>
        /// 获取数据中心列表
        /// </summary>
        /// <param name="baseUrl">服务器地址</param>
        /// <returns>查询结果</returns>
        public virtual K3CloudHttpResult GetDataCenterList(string baseUrl)
        {
            K3CloudHttpResult result = new K3CloudHttpResult();

            if (string.IsNullOrWhiteSpace(baseUrl))
            {
                result.message = "服务器地址不能为空！";
                return result;
            }

            baseUrl = this.GetFullUrl(baseUrl, "Kingdee.BOS.ServiceFacade.ServicesStub.Account.AccountService.GetDataCenterList.common.kdsvc");

            result.data = HttpClientHelper.Instance(this._ClientId).HttpGetSync<List<K3CloudDataCenter>>(baseUrl);
            result.success = result.data != null;

            return result;
        }

        /// <summary>
        /// 登录验证
        /// </summary>
        /// <param name="dataCenterId">数据中心标识</param>
        /// <param name="userName">用户名</param>
        /// <param name="password">密码</param>
        /// <returns>登录结果</returns>
        public virtual K3CloudHttpResult Login(string dataCenterId, string userName, string password)
        {
            return this.Login(this._BaseUrl, dataCenterId, userName, password);
        }

        /// <summary>
        /// 登录验证
        /// </summary>
        /// <param name="baseUrl">服务器地址</param>
        /// <param name="dataCenterId">数据中心标识</param>
        /// <param name="userName">用户名</param>
        /// <param name="password">密码</param>
        /// <returns>登录结果</returns>
        public virtual K3CloudHttpResult Login(string baseUrl, string dataCenterId, string userName, string password)
        {
            K3CloudHttpResult result = new K3CloudHttpResult();

            if (string.IsNullOrWhiteSpace(baseUrl))
            {
                result.message = "服务器地址不能为空！";
                return result;
            }

            if (string.IsNullOrWhiteSpace(dataCenterId))
            {
                result.message = "数据中心不能为空！";
                return result;
            }

            if (string.IsNullOrWhiteSpace(userName))
            {
                result.message = "用户信息不能为空！";
                return result;
            }

            if (string.IsNullOrWhiteSpace(password))
            {
                result.message = "密码信息不能为空！";
                return result;
            }

            baseUrl = this.GetFullUrl(baseUrl, "Kingdee.BOS.WebApi.ServicesStub.AuthService.ValidateUser.common.kdsvc");
            string requestJson = "{\"format\":1,\"useragent\":\"ApiClient\",\"rid\":\"24248ebd-2a3b-dbec-ef5d-bb127570a8d5\",\"parameters\":\"[\\\"" + dataCenterId + "\\\",\\\"" + userName + "\\\",\\\"" + password + "\\\",2052]\", \"timestamp\":\"Thu Dec 19 2019 19:12:26 GMT+0800 (中国标准时间)\", \"v\":\"1.0\"}";

            string responseJson = HttpClientHelper.Instance(this._ClientId).HttpPostSync(baseUrl, requestJson);

            //检查JSON字符串信息
            if (string.IsNullOrWhiteSpace(responseJson))
            {
                result.message = "JSON字符串不能为空！";
                return result;
            }

            responseJson = responseJson.Replace("\r", "").Replace("\n", "");

            if (!JsonHelper.IsJsonString(responseJson))
            {
                //记录日志
                OperationLogger.WriteLog($@"
                    接口：{baseUrl};
                    参数：{requestJson}; 
                    返回结果：{responseJson}");

                result.success = false;
                result.message = $@"返回的结果不是可识别的JSON字符串！
                接口：{baseUrl};
                参数：{requestJson}; 
                返回结果：{responseJson}";

                return result;
            }

            //将JSON字符串解析成DynamicJson对象 
            LoginContextDto loginContext = JsonConvert.DeserializeObject<LoginContextDto>(responseJson);
            //检查DynamicJson对象
            if (loginContext == null)
            {
                result.message = "JSON字符串解析失败！";
                return result;
            }

            //获取接收信息
            result.success = loginContext.IsSuccessByAPI;
            result.message = loginContext.Message ?? string.Empty;

            if (result.success)
            {
                result.data = new K3CloudUserData
                {
                    UserId = loginContext.Context.UserId,
                    UserName = loginContext.Context.UserName
                };
            }

            return result;
        }

        /// <summary>
        /// 发送POST请求
        /// </summary>
        /// <param name="subUrl">接口地址</param>
        /// <param name="content">请求内容</param>
        /// <returns>通信结果</returns>
        public virtual K3CloudHttpResult Post(string subUrl, string content)
        {
            return this.Post(this._BaseUrl, subUrl, content);
        }

        /// <summary>
        /// 发送POST请求
        /// </summary>
        /// <param name="baseUrl">服务器地址</param>
        /// <param name="subUrl">接口地址</param>
        /// <param name="content">请求内容</param>
        /// <returns>通信结果</returns>
        public virtual K3CloudHttpResult Post(string baseUrl, string subUrl, string content)
        {
            K3CloudHttpResult result = new K3CloudHttpResult();

            if (string.IsNullOrWhiteSpace(baseUrl))
            {
                result.message = "服务器地址不能为空！";
                return result;
            }

            if (string.IsNullOrWhiteSpace(subUrl))
            {
                result.message = "接口地址不能为空！";
                return result;
            }

            baseUrl = this.GetFullUrl(baseUrl, subUrl);

            return HttpClientHelper.Instance(this._ClientId).HttpPostSync<K3CloudHttpResult>(baseUrl, content);
        }

        /// <summary>
        /// 发送POST请求（泛型返回）
        /// </summary>
        /// <typeparam name="T">数据泛型类型</typeparam>
        /// <param name="subUrl">接口地址</param>
        /// <param name="content">请求内容</param>
        /// <returns>通信结果</returns>
        public virtual K3CloudHttpResult Post<T>(string subUrl, string content)
        {
            return this.Post<T>(this._BaseUrl, subUrl, content);
        }

        /// <summary>
        /// 发送POST请求（泛型返回）
        /// </summary>
        /// <typeparam name="T">数据泛型类型</typeparam>
        /// <param name="baseUrl">服务器地址</param>
        /// <param name="subUrl">接口地址</param>
        /// <param name="content">请求内容</param>
        /// <returns>通信结果</returns>
        public virtual K3CloudHttpResult Post<T>(string baseUrl, string subUrl, string content)
        {
            K3CloudHttpResult result = new K3CloudHttpResult();

            if (string.IsNullOrWhiteSpace(baseUrl))
            {
                result.message = "服务器地址不能为空！";
                return result;
            }

            if (string.IsNullOrWhiteSpace(subUrl))
            {
                result.message = "接口地址不能为空！";
                return result;
            }

            baseUrl = this.GetFullUrl(baseUrl, subUrl);

            string responseJson = HttpClientHelper.Instance(this._ClientId).HttpPostSync(baseUrl, content);

            //检查JSON字符串信息
            if (string.IsNullOrEmpty(responseJson))
            {
                result.message = "JSON字符串不能为空！";
                return result;
            }

            responseJson = responseJson.Replace("\r", "").Replace("\n", "");

            if (!JsonHelper.IsJsonString(responseJson))
            {
                //记录日志
                OperationLogger.WriteLog($@"
                    接口：{baseUrl};
                    参数：{content}; 
                    返回结果：{responseJson}");

                result.success = false;
                result.message = $@"返回的结果不是可识别的JSON字符串！
                接口：{baseUrl};
                参数：{content}; 
                返回结果：{responseJson}";

                return result;
            }

            //将JSON字符串解析成DynamicJson对象 
            var dynamicJson = DynamicJson.Parse(responseJson);

            //检查DynamicJson对象
            if (dynamicJson == null)
            {
                result.message = "JSON字符串解析失败！";
                return result;
            }

            if (!dynamicJson.success())
            {
                if (dynamicJson.message())
                {
                    result.message = dynamicJson.message;
                }
                else
                {
                    result.message = responseJson;
                }
                return result;
            }

            //获取接收信息
            result.success = dynamicJson.success;
            result.message = dynamicJson.message;

            if (dynamicJson.interaction())
            {
                result.interaction = dynamicJson.interaction;
            }

            if (dynamicJson.interactionFormId())
            {
                result.interactionFormId = dynamicJson.interactionFormId;
            }

            if (dynamicJson.data != null)
            {
                try
                {
                    result.data = JsonConvert.DeserializeObject<T>(dynamicJson.data.ToString());
                }
                catch
                {
                    result.data = dynamicJson.data;
                }
            }

            return result;
        }

        /// <summary>
        /// 发送POST请求（指定类型返回）
        /// </summary>
        /// <param name="subUrl">接口地址</param>
        /// <param name="content">请求内容</param>
        /// <param name="type">返回数据类型</param>
        /// <returns>通信结果</returns>
        public virtual K3CloudHttpResult Post(string subUrl, string content, Type type)
        {
            return this.Post(this._BaseUrl, subUrl, content, type);
        }

        /// <summary>
        /// 发送POST请求（指定类型返回）
        /// </summary>
        /// <param name="baseUrl">服务器地址</param>
        /// <param name="subUrl">接口地址</param>
        /// <param name="content">请求内容</param>
        /// <param name="type">返回数据类型</param>
        /// <returns>通信结果</returns>
        public virtual K3CloudHttpResult Post(string baseUrl, string subUrl, string content, Type type)
        {
            K3CloudHttpResult result = new K3CloudHttpResult();

            if (string.IsNullOrWhiteSpace(baseUrl))
            {
                result.message = "服务器地址不能为空！";
                return result;
            }

            if (string.IsNullOrWhiteSpace(subUrl))
            {
                result.message = "接口地址不能为空！";
                return result;
            }

            baseUrl = this.GetFullUrl(baseUrl, subUrl);

            string responseJson = HttpClientHelper.Instance(this._ClientId).HttpPostSync(baseUrl, content);

            //检查JSON字符串信息
            if (string.IsNullOrEmpty(responseJson))
            {
                result.message = "JSON字符串不能为空！";
                return result;
            }

            responseJson = responseJson.Replace("\r", "").Replace("\n", "");

            if (!JsonHelper.IsJsonString(responseJson))
            {
                //记录日志
                OperationLogger.WriteLog($@"
                    接口：{baseUrl};
                    参数：{content}; 
                    返回结果：{responseJson}");

                result.success = false;
                result.message = $@"返回的结果不是可识别的JSON字符串！
                接口：{baseUrl};
                参数：{content}; 
                返回结果：{responseJson}";

                return result;
            }

            //将JSON字符串解析成DynamicJson对象 
            var dynamicJson = DynamicJson.Parse(responseJson);

            //检查DynamicJson对象
            if (dynamicJson == null)
            {
                result.message = "JSON字符串解析失败！";
                return result;
            }

            if (!dynamicJson.success())
            {
                if (dynamicJson.message())
                {
                    result.message = dynamicJson.message;
                }
                else
                {
                    result.message = responseJson;
                }
                return result;
            }

            //获取接收信息
            result.success = dynamicJson.success;
            result.message = dynamicJson.message;

            if(dynamicJson.interaction())
            {
                result.interaction = dynamicJson.interaction;
            }

            if (dynamicJson.interactionFormId())
            {
                result.interactionFormId = dynamicJson.interactionFormId;
            }

            if (dynamicJson.data != null && type != null)
            {
                result.data = JsonConvert.DeserializeObject(dynamicJson.data.ToString(), type);
            }

            return result;
        }
    }

    /// <summary>
    /// 用户信息
    /// </summary>
    public class K3CloudUserData
    {
        /// <summary>
        /// 用户内码
        /// </summary>
        public virtual long UserId { get; set; } = 0;

        /// <summary>
        /// 用户名称
        /// </summary>
        public virtual string UserName { get; set; } = string.Empty;
    }

    /// <summary>
    /// 数据中心信息
    /// </summary>
    /// <summary>
    /// 数据中心信息
    /// </summary>
    public class K3CloudDataCenter
    {
        /// <summary>
        /// 数据中心内码
        /// </summary>
        public virtual string Id { get; set; } = string.Empty;
        /// <summary>
        /// 数据中心编码
        /// </summary>
        public virtual string Number { get; set; } = string.Empty;
        /// <summary>
        /// 数据中心名称
        /// </summary>
        public virtual string Name { get; set; } = string.Empty;
    }

    /// <summary>
    /// 通信结果信息
    /// </summary>
    /// <summary>
    /// 通信结果信息
    /// </summary>
    public class K3CloudHttpResult
    {
        /// <summary>
        /// 是否成功
        /// </summary>
        public virtual bool success { get; set; } = false;
        /// <summary>
        /// 状态码
        /// </summary>
        public virtual int code { get; set; } = 0;
        /// <summary>
        /// 返回数据
        /// </summary>
        public virtual object data { get; set; } = null;
        /// <summary>
        /// 消息
        /// </summary>
        public virtual string message { get; set; } = string.Empty;


        /// <summary>
        /// 是否需要交互确认
        /// </summary>
        public virtual bool interaction { get; set; } = false;

        /// <summary>
        /// 交互确认的关键字，用户选择继续时，回传给接口
        /// </summary>
        public virtual string interactionFormId { get; set; } = string.Empty;
    }
}