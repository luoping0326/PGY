using Kingdee.BOS.ServiceFacade.KDServiceFx;
using System;
using Zd.WMS.PGY.Core;
using Zd.WMS.PGY.Dto;
using Zd.WMS.PGY.Dto.WMS;
using Zd.WMS.PGY.Service.WMS;

namespace Zd.WMS.PGY.WebApi.WMS
{
    /// <summary>
    /// 销售出库 WebApi
    /// </summary>
    public class SaleOutStockApi : BaseApi
    {
        public SaleOutStockApi(KDServiceContext context) : base(context)
        {
        }

        /// <summary>
        /// 销售出库
        /// </summary>
        /// <param name="input"></param>
        /// <returns></returns>
        public HttpResult SaleOutStockReport(SaleOutStockInput input)
        {
            HttpResult httpResult = new HttpResult();
            try
            {
                httpResult = new SaleOutStockService(this.KDContext.Session.AppContext).AddSaleOutStockTransaction(input);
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
