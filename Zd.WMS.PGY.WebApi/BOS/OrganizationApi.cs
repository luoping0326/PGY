using Kingdee.BOS.ServiceFacade.KDServiceFx;
using System;
using Zd.WMS.PGY.Dto;
using Zd.WMS.PGY.Core;
using Zd.WMS.PGY.Service.BOS;

namespace Zd.WMS.PGY.WebApi.BOS
{
    /// <summary>
    /// 组织机构
    /// </summary>
    public class OrganizationApi : BaseApi
    {
        public OrganizationApi(KDServiceContext context) : base(context)
        {
        }

        /// <summary>
        /// 根据用户内码获取组织机构信息集合
        /// </summary>
        /// <param name="userId"></param>
        /// <returns></returns>
        public HttpResult GetOrganizationListByUserId(long userId)
        {
            HttpResult httpResult = new HttpResult();

            try
            {
                if (userId == 0)
                {
                    throw new ValidateException("用户信息不能为空！");
                }

                OrganizationService organizationService = new OrganizationService(this.KDContext.Session.AppContext);

                httpResult.success = true;
                httpResult.message = string.Empty;
                httpResult.data = organizationService.GetOrganizationOutputListByUserId(userId);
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