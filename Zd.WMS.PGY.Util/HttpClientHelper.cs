using System.Collections.Generic;
using System.Net.Http.Headers;
using System.Threading.Tasks;
using System.Net.Http;
using Newtonsoft.Json;
using System.Net;
using System;

namespace Zd.WMS.PGY.Util
{
    /// <summary>
    /// HttpClient操作类
    /// </summary>
    public sealed class HttpClientHelper
    {
        /// <summary>
        /// HttpClient操作类实例互斥对象
        /// </summary>
        private static readonly object _HttpClientHelperLock = new object();
        /// <summary>
        /// HttpClient操作类实例信息集合
        /// </summary>
        private static readonly List<HttpClientHelper> _HttpClientHelperList = new List<HttpClientHelper>();

        /// <summary>
        /// 获取HttpClient操作类实例信息
        /// </summary>
        /// <param name="clientId">通信终端标识</param>
        /// <returns></returns>
        public static HttpClientHelper Instance(string clientId = "")
        {
            HttpClientHelper httpClientHelper = null;

            lock (_HttpClientHelperLock)
            {
                DateTime dateTime = DateTime.Now;

                for (int index = _HttpClientHelperList.Count - 1; index >= 0; index--)
                {
                    if (!_HttpClientHelperList[index].ClientId.Equals(clientId, StringComparison.OrdinalIgnoreCase) 
                        && DateTimeHelper.DateDiff(_HttpClientHelperList[index]._LastInvokedTime, dateTime).TotalHours >= 24)
                    {
                        _HttpClientHelperList[index].Disopse();
                        _HttpClientHelperList.RemoveAt(index);
                    }
                }

                httpClientHelper = _HttpClientHelperList.Find(p => p.ClientId.Equals(clientId, StringComparison.OrdinalIgnoreCase));

                if (httpClientHelper == null)
                {
                    httpClientHelper = new HttpClientHelper();

                    _HttpClientHelperList.Add(httpClientHelper);
                }
            }

            return httpClientHelper;
        }


        /// <summary>
        /// HttpClient对象
        /// </summary>
        private HttpClient _HttpClient = null;

        /// <summary>
        /// 通信终端标识
        /// </summary>
        private readonly string _ClientId = string.Empty;
        /// <summary>
        /// 通信终端标识
        /// </summary>
        public string ClientId
        {
            get { return this._ClientId; }
        }

        /// <summary>
        /// 上次调用时间
        /// </summary>
        private DateTime _LastInvokedTime = DateTime.Now;
        /// <summary>
        /// 上次调用时间
        /// </summary>
        public DateTime LastInvokedTime
        {
            get { return this._LastInvokedTime; }
        }


        /// <summary>
        /// 私有构造函数，初始化HttpClient操作类
        /// </summary>
        /// <param name="clientId">通信终端标识</param>
        private HttpClientHelper(string clientId = "")
        {
            this._ClientId = clientId;

            this._HttpClient = new HttpClient();

            MediaTypeWithQualityHeaderValue mediaTypeWithQualityHeaderValue = new MediaTypeWithQualityHeaderValue("application/json");

            if (!_HttpClient.DefaultRequestHeaders.Accept.Contains(mediaTypeWithQualityHeaderValue))
            {
                this._HttpClient.DefaultRequestHeaders.Accept.Add(mediaTypeWithQualityHeaderValue);
            }
        }


        /// <summary>
        /// 发送同步GET请求
        /// </summary>
        /// <param name="url">请求地址</param>
        /// <returns>响应内容</returns>
        public string HttpGetSync(string url)
        {
            return this.HttpGetSync(url, out _);
        }

        /// <summary>
        /// 发送同步GET请求
        /// </summary>
        /// <param name="url">请求地址</param>
        /// <param name="statusCode">HTTP状态码</param>
        /// <returns>响应内容</returns>
        public string HttpGetSync(string url, out string statusCode)
        {
            string result = string.Empty;

            if (url.StartsWith("https", true, null))
            {
                ServicePointManager.SecurityProtocol = SecurityProtocolType.Tls;
            }

            this._LastInvokedTime = DateTime.Now;

            //异步Get
            HttpResponseMessage httpResponseMessage = this._HttpClient.GetAsync(url).Result;

            //输出Http响应状态码
            statusCode = httpResponseMessage.StatusCode.ToString();

            //确保Http响应成功
            if (httpResponseMessage.IsSuccessStatusCode)
            {
                //异步读取json
                result = httpResponseMessage.Content.ReadAsStringAsync().Result;
            }

            return result;
        }

        /// <summary>
        /// 发送同步GET请求并返回指定类型
        /// </summary>
        /// <typeparam name="T">返回数据类型</typeparam>
        /// <param name="url">请求地址</param>
        /// <returns>指定类型的数据</returns>
        public T HttpGetSync<T>(string url) where T : class, new()
        {
            return this.HttpGetSync<T>(url, out _);
        }

        /// <summary>
        /// 发送同步GET请求并返回指定类型
        /// </summary>
        /// <typeparam name="T">返回数据类型</typeparam>
        /// <param name="url">请求地址</param>
        /// <param name="statusCode">HTTP状态码</param>
        /// <returns>指定类型的数据</returns>
        public T HttpGetSync<T>(string url, out string statusCode) where T : class, new()
        {
            T result = default;

            //异步读取json
            string resultData = this.HttpGetSync(url, out statusCode);

            if (!string.IsNullOrEmpty(resultData))
            {
                string resultJson = JsonConvert.DeserializeObject(resultData).ToString();

                result = JsonConvert.DeserializeObject<T>(resultJson);
            }

            return result;
        }

        /// <summary>
        /// 发送异步GET请求
        /// </summary>
        /// <param name="url">请求地址</param>
        /// <returns>响应内容</returns>
        public async Task<string> HttpGetAsync(string url)
        {
            string result = string.Empty;

            if (url.StartsWith("https", true, null))
            {
                ServicePointManager.SecurityProtocol = SecurityProtocolType.Tls;
            }

            this._LastInvokedTime = DateTime.Now;

            //异步Get
            HttpResponseMessage httpResponseMessage = await this._HttpClient.GetAsync(url);

            //确保Http响应成功
            if (httpResponseMessage.IsSuccessStatusCode)
            {
                //异步读取json
                result = await httpResponseMessage.Content.ReadAsStringAsync();
            }

            return result;
        }

        /// <summary>
        /// 发送异步GET请求并返回指定类型
        /// </summary>
        /// <typeparam name="T">返回数据类型</typeparam>
        /// <param name="url">请求地址</param>
        /// <returns>指定类型的数据</returns>
        public async Task<T> HttpGetAsync<T>(string url) where T : class, new()
        {
            T result = default;

            //异步读取json
            string resultData = await this.HttpGetAsync(url);

            if (!string.IsNullOrEmpty(resultData))
            {
                string resultJson = JsonConvert.DeserializeObject(resultData).ToString();

                result = JsonConvert.DeserializeObject<T>(resultJson);
            }

            return result;
        }


        /// <summary>
        /// 发送同步POST请求
        /// </summary>
        /// <param name="url">请求地址</param>
        /// <param name="content">请求内容</param>
        /// <returns>响应内容</returns>
        public string HttpPostSync(string url, string content)
        {
            return this.HttpPostSync(url, content, out _);
        }

        /// <summary>
        /// 发送同步POST请求
        /// </summary>
        /// <param name="url">请求地址</param>
        /// <param name="content">请求内容</param>
        /// <param name="statusCode">HTTP状态码</param>
        /// <returns>响应内容</returns>
        public string HttpPostSync(string url, string content, out string statusCode)
        {
            string result = string.Empty;

            if (url.StartsWith("https", true, null))
            {
                ServicePointManager.SecurityProtocol = SecurityProtocolType.Tls;
            }

            //设置Http的正文
            HttpContent httpContent = new StringContent(content);

            //设置Http的内容标头
            httpContent.Headers.ContentType = new MediaTypeHeaderValue("application/json")
            {
                //设置Http的内容标头的字符
                CharSet = "utf-8"
            };

            this._LastInvokedTime = DateTime.Now;

            //异步Post
            HttpResponseMessage httpResponseMessage = this._HttpClient.PostAsync(url, httpContent).Result;

            //输出Http响应状态码
            statusCode = httpResponseMessage.StatusCode.ToString();

            //确保Http响应成功
            if (httpResponseMessage.IsSuccessStatusCode)
            {
                //异步读取json
                result = httpResponseMessage.Content.ReadAsStringAsync().Result;
            }

            return result;
        }

        /// <summary>
        /// 发送同步POST请求并返回指定类型
        /// </summary>
        /// <typeparam name="T">返回数据类型</typeparam>
        /// <param name="url">请求地址</param>
        /// <param name="content">请求内容</param>
        /// <returns>指定类型的数据</returns>
        public T HttpPostSync<T>(string url, string content) where T : class, new()
        {
            return this.HttpPostSync<T>(url, content, out _);
        }

        /// <summary>
        /// 发送同步POST请求并返回指定类型
        /// </summary>
        /// <typeparam name="T">返回数据类型</typeparam>
        /// <param name="url">请求地址</param>
        /// <param name="content">请求内容</param>
        /// <param name="statusCode">HTTP状态码</param>
        /// <returns>指定类型的数据</returns>
        public T HttpPostSync<T>(string url, string content, out string statusCode) where T : class, new()
        {
            T result = default;

            //异步读取json
            string resultData = this.HttpPostSync(url, content, out statusCode);

            if (!string.IsNullOrEmpty(resultData))
            {
                string resultJson = JsonConvert.DeserializeObject(resultData).ToString();

                result = JsonConvert.DeserializeObject<T>(resultJson);
            }

            return result;
        }

        /// <summary>
        /// 发送异步POST请求
        /// </summary>
        /// <param name="url">请求地址</param>
        /// <param name="content">请求内容</param>
        /// <returns>响应内容</returns>
        public async Task<string> HttpPostAsync(string url, string content)
        {
            string result = string.Empty;

            if (url.ToLower().StartsWith("https"))
            {
                ServicePointManager.SecurityProtocol = SecurityProtocolType.Tls;
            }

            //设置Http的正文
            HttpContent httpContent = new StringContent(content);

            //设置Http的内容标头
            httpContent.Headers.ContentType = new MediaTypeHeaderValue("application/json")
            {
                //设置Http的内容标头的字符
                CharSet = "utf-8"
            };

            this._LastInvokedTime = DateTime.Now;

            //异步Post
            HttpResponseMessage httpResponseMessage = await this._HttpClient.PostAsync(url, httpContent);

            //确保Http响应成功
            if (httpResponseMessage.IsSuccessStatusCode)
            {
                //异步读取json
                result = await httpResponseMessage.Content.ReadAsStringAsync();
            }

            return result;
        }

        /// <summary>
        /// 发送异步POST请求（指定ContentType）
        /// </summary>
        /// <param name="url">请求地址</param>
        /// <param name="content">请求内容</param>
        /// <param name="contentType">内容类型</param>
        /// <returns>响应内容</returns>
        public async Task<string> HttpPostAsync(string url, string content, string contentType)
        {
            string result = string.Empty;

            if (url.ToLower().StartsWith("https"))
            {
                ServicePointManager.SecurityProtocol = SecurityProtocolType.Tls;
            }

            //设置Http的正文
            HttpContent httpContent = new StringContent(content);

            //设置Http的内容标头
            httpContent.Headers.ContentType = new MediaTypeHeaderValue(contentType)
            {
                //设置Http的内容标头的字符
                CharSet = "utf-8"
            };

            this._LastInvokedTime = DateTime.Now;

            //异步Post
            HttpResponseMessage httpResponseMessage = await this._HttpClient.PostAsync(url, httpContent);

            //确保Http响应成功
            if (httpResponseMessage.IsSuccessStatusCode)
            {
                //异步读取json
                result = await httpResponseMessage.Content.ReadAsStringAsync();
            }

            return result;
        }

        /// <summary>
        /// 发送异步POST请求并返回指定类型
        /// </summary>
        /// <typeparam name="T">返回数据类型</typeparam>
        /// <param name="url">请求地址</param>
        /// <param name="content">请求内容</param>
        /// <returns>指定类型的数据</returns>
        public async Task<T> HttpPostAsync<T>(string url, string content) where T : class, new()
        {
            T result = default;

            //异步读取json
            string resultData = await this.HttpPostAsync(url, content);

            if (!string.IsNullOrEmpty(resultData))
            {
                string resultJson = JsonConvert.DeserializeObject(resultData).ToString();

                result = JsonConvert.DeserializeObject<T>(resultJson);
            }

            return result;
        }

        /// <summary>
        /// 发送异步POST请求并返回指定类型（指定ContentType）
        /// </summary>
        /// <typeparam name="T">返回数据类型</typeparam>
        /// <param name="url">请求地址</param>
        /// <param name="content">请求内容</param>
        /// <param name="contentType">内容类型</param>
        /// <returns>指定类型的数据</returns>
        public async Task<T> HttpPostAsync<T>(string url, string content, string contentType) where T : class, new()
        {
            T result = default;

            //异步读取json
            string resultData = await this.HttpPostAsync(url, content, contentType);

            if (!string.IsNullOrEmpty(resultData))
            {
                string resultJson = JsonConvert.DeserializeObject(resultData).ToString();

                result = JsonConvert.DeserializeObject<T>(resultJson);
            }

            return result;
        }


        /// <summary>
        /// 发送同步PUT请求
        /// </summary>
        /// <param name="url">请求地址</param>
        /// <param name="content">请求内容</param>
        /// <returns>响应内容</returns>
        public string HttpPutSync(string url, string content)
        {
            return this.HttpPutSync(url, content, out _);
        }

        /// <summary>
        /// 发送同步PUT请求
        /// </summary>
        /// <param name="url">请求地址</param>
        /// <param name="content">请求内容</param>
        /// <param name="statusCode">HTTP状态码</param>
        /// <returns>响应内容</returns>
        public string HttpPutSync(string url, string content, out string statusCode)
        {
            string result = string.Empty;

            if (url.StartsWith("https", true, null))
            {
                ServicePointManager.SecurityProtocol = SecurityProtocolType.Tls;
            }

            //设置Http的正文
            HttpContent httpContent = new StringContent(content);

            //设置Http的内容标头
            httpContent.Headers.ContentType = new MediaTypeHeaderValue("application/json")
            {
                //设置Http的内容标头的字符
                CharSet = "utf-8"
            };

            this._LastInvokedTime = DateTime.Now;

            //异步Post
            HttpResponseMessage httpResponseMessage = this._HttpClient.PutAsync(url, httpContent).Result;

            //输出Http响应状态码
            statusCode = httpResponseMessage.StatusCode.ToString();

            //确保Http响应成功
            if (httpResponseMessage.IsSuccessStatusCode)
            {
                //异步读取json
                result = httpResponseMessage.Content.ReadAsStringAsync().Result;
            }

            return result;
        }

        /// <summary>
        /// 发送同步PUT请求并返回指定类型
        /// </summary>
        /// <typeparam name="T">返回数据类型</typeparam>
        /// <param name="url">请求地址</param>
        /// <param name="content">请求内容</param>
        /// <returns>指定类型的数据</returns>
        public T HttpPutSync<T>(string url, string content) where T : class, new()
        {
            return this.HttpPutSync<T>(url, content, out _);
        }

        /// <summary>
        /// 发送同步PUT请求并返回指定类型
        /// </summary>
        /// <typeparam name="T">返回数据类型</typeparam>
        /// <param name="url">请求地址</param>
        /// <param name="content">请求内容</param>
        /// <param name="statusCode">HTTP状态码</param>
        /// <returns>指定类型的数据</returns>
        public T HttpPutSync<T>(string url, string content, out string statusCode) where T : class, new()
        {
            T result = default;

            //异步读取json
            string resultData = this.HttpPutSync(url, content, out statusCode);

            if (!string.IsNullOrEmpty(resultData))
            {
                string resultJson = JsonConvert.DeserializeObject(resultData).ToString();

                result = JsonConvert.DeserializeObject<T>(resultJson);
            }

            return result;
        }

        /// <summary>
        /// 发送异步PUT请求
        /// </summary>
        /// <param name="url">请求地址</param>
        /// <param name="content">请求内容</param>
        /// <returns>响应内容</returns>
        public async Task<string> HttpPutAsync(string url, string content)
        {
            string result = string.Empty;

            if (url.ToLower().StartsWith("https"))
            {
                ServicePointManager.SecurityProtocol = SecurityProtocolType.Tls;
            }

            //设置Http的正文
            HttpContent httpContent = new StringContent(content);

            //设置Http的内容标头
            httpContent.Headers.ContentType = new MediaTypeHeaderValue("application/json")
            {
                //设置Http的内容标头的字符
                CharSet = "utf-8"
            };

            this._LastInvokedTime = DateTime.Now;

            //异步Post
            HttpResponseMessage httpResponseMessage = await this._HttpClient.PutAsync(url, httpContent);

            //确保Http响应成功
            if (httpResponseMessage.IsSuccessStatusCode)
            {
                //异步读取json
                result = await httpResponseMessage.Content.ReadAsStringAsync();
            }

            return result;
        }

        /// <summary>
        /// 发送异步PUT请求并返回指定类型
        /// </summary>
        /// <typeparam name="T">返回数据类型</typeparam>
        /// <param name="url">请求地址</param>
        /// <param name="content">请求内容</param>
        /// <returns>指定类型的数据</returns>
        public async Task<T> HttpPutAsync<T>(string url, string content) where T : class, new()
        {
            T result = default;

            //异步读取json
            string resultData = await this.HttpPutAsync(url, content);

            if (!string.IsNullOrEmpty(resultData))
            {
                string resultJson = JsonConvert.DeserializeObject(resultData).ToString();

                result = JsonConvert.DeserializeObject<T>(resultJson);
            }

            return result;
        }


        /// <summary>
        /// 发送同步DELETE请求
        /// </summary>
        /// <param name="url">请求地址</param>
        /// <returns>响应内容</returns>
        public string HttpDeleteSync(string url)
        {
            return this.HttpDeleteSync(url, out _);
        }

        /// <summary>
        /// 发送同步DELETE请求
        /// </summary>
        /// <param name="url">请求地址</param>
        /// <param name="statusCode">HTTP状态码</param>
        /// <returns>响应内容</returns>
        public string HttpDeleteSync(string url, out string statusCode)
        {
            string result = string.Empty;

            if (url.StartsWith("https", true, null))
            {
                ServicePointManager.SecurityProtocol = SecurityProtocolType.Tls;
            }

            this._LastInvokedTime = DateTime.Now;

            //异步Get
            HttpResponseMessage httpResponseMessage = this._HttpClient.DeleteAsync(url).Result;

            //输出Http响应状态码
            statusCode = httpResponseMessage.StatusCode.ToString();

            //确保Http响应成功
            if (httpResponseMessage.IsSuccessStatusCode)
            {
                //异步读取json
                result = httpResponseMessage.Content.ReadAsStringAsync().Result;
            }

            return result;
        }

        /// <summary>
        /// 发送同步DELETE请求并返回指定类型
        /// </summary>
        /// <typeparam name="T">返回数据类型</typeparam>
        /// <param name="url">请求地址</param>
        /// <returns>指定类型的数据</returns>
        public T HttpDeleteSync<T>(string url) where T : class, new()
        {
            return this.HttpDeleteSync<T>(url, out _);
        }

        /// <summary>
        /// 发送同步DELETE请求并返回指定类型
        /// </summary>
        /// <typeparam name="T">返回数据类型</typeparam>
        /// <param name="url">请求地址</param>
        /// <param name="statusCode">HTTP状态码</param>
        /// <returns>指定类型的数据</returns>
        public T HttpDeleteSync<T>(string url, out string statusCode) where T : class, new()
        {
            T result = default;

            //异步读取json
            string resultData = this.HttpDeleteSync(url, out statusCode);

            if (!string.IsNullOrEmpty(resultData))
            {
                string resultJson = JsonConvert.DeserializeObject(resultData).ToString();

                result = JsonConvert.DeserializeObject<T>(resultJson);
            }

            return result;
        }

        /// <summary>
        /// 发送异步DELETE请求
        /// </summary>
        /// <param name="url">请求地址</param>
        /// <returns>响应内容</returns>
        public async Task<string> HttpDeleteAsync(string url)
        {
            string result = string.Empty;

            if (url.StartsWith("https", true, null))
            {
                ServicePointManager.SecurityProtocol = SecurityProtocolType.Tls;
            }

            this._LastInvokedTime = DateTime.Now;

            //异步Get
            HttpResponseMessage httpResponseMessage = await this._HttpClient.DeleteAsync(url);

            //确保Http响应成功
            if (httpResponseMessage.IsSuccessStatusCode)
            {
                //异步读取json
                result = await httpResponseMessage.Content.ReadAsStringAsync();
            }

            return result;
        }

        /// <summary>
        /// 发送异步DELETE请求并返回指定类型
        /// </summary>
        /// <typeparam name="T">返回数据类型</typeparam>
        /// <param name="url">请求地址</param>
        /// <returns>指定类型的数据</returns>
        public async Task<T> HttpDeleteAsync<T>(string url) where T : class, new()
        {
            T result = default;

            //异步读取json
            string resultData = await this.HttpDeleteAsync(url);

            if (!string.IsNullOrEmpty(resultData))
            {
                string resultJson = JsonConvert.DeserializeObject(resultData).ToString();

                result = JsonConvert.DeserializeObject<T>(resultJson);
            }

            return result;
        }


        /// <summary>
        /// 释放资源
        /// </summary>
        private void Disopse()
        {
            try
            {
                if (this._HttpClient != null)
                {
                    this._HttpClient.Dispose();
                    this._HttpClient = null;
                }
            }
            catch
            { }
        }
    }
}