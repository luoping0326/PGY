using Kingdee.BOS.ServiceFacade.KDServiceFx;
using System;
using Zd.WMS.PGY.Core;
using Zd.WMS.PGY.Dto;
using Zd.WMS.PGY.Dto.WMS;
using Zd.WMS.PGY.Service.WMS;

namespace Zd.WMS.PGY.WebApi.WMS
{
    /// <summary>
    /// 拣货任务 WebApi
    /// </summary>
    public class PickTaskApi : BaseApi
    {
        public PickTaskApi(KDServiceContext context) : base(context)
        {
        }

        /// <summary>
        /// 拣货任务
        /// </summary>
        /// <param name="input"></param>
        /// <returns></returns>
        public HttpResult PickTaskReport(PickTaskInput input)
        {
            HttpResult httpResult = new HttpResult();
            try
            {
                httpResult = new PickTaskService(this.KDContext.Session.AppContext).AddPickTaskTransaction(input);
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
