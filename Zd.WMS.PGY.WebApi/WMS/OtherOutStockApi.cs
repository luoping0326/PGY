using Kingdee.BOS.ServiceFacade.KDServiceFx;
using System;
using Zd.WMS.PGY.Core;
using Zd.WMS.PGY.Dto;
using Zd.WMS.PGY.Dto.WMS;
using Zd.WMS.PGY.Service.WMS;

namespace Zd.WMS.PGY.WebApi.WMS
{
    /// <summary>
    /// 其他出库 WebApi
    /// </summary>
    public class OtherOutStockApi : BaseApi
    {
        public OtherOutStockApi(KDServiceContext context) : base(context)
        {
        }

        /// <summary>
        /// 其他出库
        /// </summary>
        /// <param name="input"></param>
        /// <returns></returns>
        public HttpResult OtherOutStockReport(OtherOutStockInput input)
        {
            HttpResult httpResult = new HttpResult();
            try
            {
                httpResult = new OtherOutStockService(this.KDContext.Session.AppContext).AddOtherOutStockTransaction(input);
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
