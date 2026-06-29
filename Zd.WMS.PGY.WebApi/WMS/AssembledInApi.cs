using Kingdee.BOS.ServiceFacade.KDServiceFx;
using System;
using Zd.WMS.PGY.Core;
using Zd.WMS.PGY.Dto;
using Zd.WMS.PGY.Dto.WMS;
using Zd.WMS.PGY.Service.WMS;

namespace Zd.WMS.PGY.WebApi.WMS
{
    /// <summary>
    /// 组装入库 WebApi
    /// </summary>
    public class AssembledInApi : BaseApi
    {
        public AssembledInApi(KDServiceContext context) : base(context)
        {
        }

        /// <summary>
        /// 组装入库
        /// </summary>
        /// <param name="input"></param>
        /// <returns></returns>
        public HttpResult AssembledInReport(AssembledInInput input)
        {
            HttpResult httpResult = new HttpResult();
            try
            {
                httpResult = new AssembledInService(this.KDContext.Session.AppContext).AddAssembledInTransaction(input);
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
