using Kingdee.BOS.ServiceFacade.KDServiceFx;
using System;
using Zd.WMS.PGY.Core;
using Zd.WMS.PGY.Dto;
using Zd.WMS.PGY.Dto.BOS;
using Zd.WMS.PGY.Util;

namespace Zd.WMS.PGY.WebApi.BOS
{
    /// <summary>
    /// 用户
    /// </summary>
    public class UserApi : BaseApi
    {
        public UserApi(KDServiceContext context) : base(context)
        {
        }


        /// <summary>
        /// 用户登录
        /// </summary>
        /// <param name="input"></param>
        /// <returns></returns>
        public HttpResult UserLogin(UserLoginInput input)
        {
            HttpResult httpResult = new HttpResult();

            try
            {
                if (input == null)
                {
                    throw new ValidateException("登录信息不能为空！");
                }

                if (string.IsNullOrWhiteSpace(input.BaseUrl))
                {
                    throw new ValidateException("网站地址不能为空！");
                }

                if (string.IsNullOrWhiteSpace(input.DataCenterId))
                {
                    throw new ValidateException("数据中心不能为空！");
                }

                if (string.IsNullOrWhiteSpace(input.UserName))
                {
                    throw new ValidateException("用户名不能为空！");
                }

                if (string.IsNullOrWhiteSpace(input.Password))
                {
                    throw new ValidateException("密码不能为空！");
                }

                //用户登录
                K3CloudHttpClient k3CloudHttpClient = new K3CloudHttpClient(input.BaseUrl);

                K3CloudHttpResult k3CloudHttpResult = k3CloudHttpClient.Login(input.DataCenterId, input.UserName, input.Password);

                httpResult.data = k3CloudHttpResult.data;
                httpResult.success = k3CloudHttpResult.success;
                httpResult.message = k3CloudHttpResult.message;
            }
            catch (ValidateException ex)
            {
                httpResult.success = false;
                httpResult.message = ex.Message;
            }
            catch (Exception ex)
            {
                httpResult.success = false;
                httpResult.message = ex.ToString();
            }
            finally
            {
                if (!httpResult.success)
                {
                    httpResult.data = null;
                }
            }

            return httpResult;
        }
    }
}