using Kingdee.BOS.ServiceFacade.KDServiceFx;
using System;
using Zd.WMS.PGY.Core;
using Zd.WMS.PGY.Dto;
using Zd.WMS.PGY.Dto.WMS;
using Zd.WMS.PGY.Service.WMS;

namespace Zd.WMS.PGY.WebApi.WMS
{
    /// <summary>
    /// 拆卸出库 WebApi
    /// </summary>
    public class AssembledOutApi : BaseApi
    {
        public AssembledOutApi(KDServiceContext context) : base(context)
        {
        }

        /// <summary>
        /// 拆卸出库
        /// </summary>
        /// <param name="input"></param>
        /// <returns></returns>
        public HttpResult AssembledOutReport(AssembledOutInput input)
        {
            HttpResult httpResult = new HttpResult();
            try
            {
                httpResult = new AssembledOutService(this.KDContext.Session.AppContext).AddAssembledOutTransaction(input);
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
