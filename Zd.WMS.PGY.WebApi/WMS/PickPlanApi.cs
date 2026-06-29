using Kingdee.BOS.ServiceFacade.KDServiceFx;
using System;
using Zd.WMS.PGY.Core;
using Zd.WMS.PGY.Dto;
using Zd.WMS.PGY.Dto.WMS;
using Zd.WMS.PGY.Service.WMS;

namespace Zd.WMS.PGY.WebApi.WMS
{
    /// <summary>
    /// 拣货计划 WebApi
    /// </summary>
    public class PickPlanApi : BaseApi
    {
        public PickPlanApi(KDServiceContext context) : base(context)
        {
        }

        /// <summary>
        /// 拣货计划
        /// </summary>
        /// <param name="input"></param>
        /// <returns></returns>
        public HttpResult PickPlanReport(PickPlanInput input)
        {
            HttpResult httpResult = new HttpResult();
            try
            {
                httpResult = new PickPlanService(this.KDContext.Session.AppContext).AddPickPlanTransaction(input);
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
