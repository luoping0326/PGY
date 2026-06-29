using Kingdee.BOS.ServiceFacade.KDServiceFx;
using System;
using Zd.WMS.PGY.Core;
using Zd.WMS.PGY.Dto;
using Zd.WMS.PGY.Dto.WMS;
using Zd.WMS.PGY.Service.WMS;

namespace Zd.WMS.PGY.WebApi.WMS
{
    /// <summary>
    /// 调拨出库 WebApi
    /// </summary>
    public class TransOutApi : BaseApi
    {
        public TransOutApi(KDServiceContext context) : base(context)
        {
        }

        /// <summary>
        /// 调拨出库
        /// </summary>
        /// <param name="input"></param>
        /// <returns></returns>
        public HttpResult TransOutReport(TransOutInput input)
        {
            HttpResult httpResult = new HttpResult();
            try
            {
                httpResult = new TransOutService(this.KDContext.Session.AppContext).AddTransOutTransaction(input);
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
