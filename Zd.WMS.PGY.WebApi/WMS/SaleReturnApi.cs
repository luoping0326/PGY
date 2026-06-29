using Kingdee.BOS.ServiceFacade.KDServiceFx;
using System;
using Zd.WMS.PGY.Core;
using Zd.WMS.PGY.Dto;
using Zd.WMS.PGY.Dto.WMS;
using Zd.WMS.PGY.Service.WMS;

namespace Zd.WMS.PGY.WebApi.WMS
{
    /// <summary>
    /// 销售退货 WebApi
    /// </summary>
    public class SaleReturnApi : BaseApi
    {
        public SaleReturnApi(KDServiceContext context) : base(context)
        {
        }

        /// <summary>
        /// 销售退货
        /// </summary>
        /// <param name="input"></param>
        /// <returns></returns>
        public HttpResult SaleReturnReport(SaleReturnInput input)
        {
            HttpResult httpResult = new HttpResult();
            try
            {
                httpResult = new SaleReturnService(this.KDContext.Session.AppContext).AddSaleReturnTransaction(input);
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
