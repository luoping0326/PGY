using Kingdee.BOS.ServiceFacade.KDServiceFx;
using System;
using Zd.WMS.PGY.Core;
using Zd.WMS.PGY.Dto;
using Zd.WMS.PGY.Dto.WMS;
using Zd.WMS.PGY.Service.WMS;

namespace Zd.WMS.PGY.WebApi.WMS
{
    /// <summary>
    /// 生产补料申请 WebApi
    /// </summary>
    public class PRDFeedMtrlAppApi : BaseApi
    {
        public PRDFeedMtrlAppApi(KDServiceContext context) : base(context)
        {
        }

        /// <summary>
        /// 生产补料申请
        /// </summary>
        /// <param name="input"></param>
        /// <returns></returns>
        public HttpResult PRDFeedMtrlAppReport(PRDFeedMtrlAppInput input)
        {
            HttpResult httpResult = new HttpResult();
            try
            {
                httpResult = new PRDFeedMtrlAppService(this.KDContext.Session.AppContext).AddPRDFeedMtrlAppTransaction(input);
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
                    httpResult.data = null;
            }
            return httpResult;
        }
    }
}
