using Kingdee.BOS.ServiceFacade.KDServiceFx;
using System;
using Zd.WMS.PGY.Core;
using Zd.WMS.PGY.Dto;
using Zd.WMS.PGY.Dto.WMS;
using Zd.WMS.PGY.Service.WMS;

namespace Zd.WMS.PGY.WebApi.WMS
{
    /// <summary>
    /// 到货通知 WebApi
    /// </summary>
    public class ArrivalNoticeApi : BaseApi
    {
        public ArrivalNoticeApi(KDServiceContext context) : base(context)
        {
        }

        /// <summary>
        /// 到货通知
        /// </summary>
        /// <param name="input"></param>
        /// <returns></returns>
        public HttpResult ArrivalNoticeReport(ArrivalNoticeInput input)
        {
            HttpResult httpResult = new HttpResult();
            try
            {
                httpResult = new ArrivalNoticeService(this.KDContext.Session.AppContext).AddArrivalNoticeTransaction(input);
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
