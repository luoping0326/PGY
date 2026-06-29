using Kingdee.BOS.ServiceFacade.KDServiceFx;
using System;
using Zd.WMS.PGY.Core;
using Zd.WMS.PGY.Dto;
using Zd.WMS.PGY.Dto.WMS;
using Zd.WMS.PGY.Service.WMS;

namespace Zd.WMS.PGY.WebApi.WMS
{
    /// <summary>
    /// 生产入库 WebApi
    /// </summary>
    public class PRDInStockApi : BaseApi
    {
        public PRDInStockApi(KDServiceContext context) : base(context)
        {
        }

        /// <summary>
        /// 生产入库
        /// </summary>
        /// <param name="input"></param>
        /// <returns></returns>
        public HttpResult PRDInStockReport(PRDInStockInput input)
        {
            HttpResult httpResult = new HttpResult();
            try
            {
                httpResult = new PRDInStockService(this.KDContext.Session.AppContext).AddPRDInStockTransaction(input);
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
