using Kingdee.BOS.ServiceFacade.KDServiceFx;
using System;
using Zd.WMS.PGY.Core;
using Zd.WMS.PGY.Dto;
using Zd.WMS.PGY.Dto.WMS;
using Zd.WMS.PGY.Service.WMS;

namespace Zd.WMS.PGY.WebApi.WMS
{
    /// <summary>
    /// 到货包装记录 WebApi
    /// </summary>
    public class ArrPackRecordApi : BaseApi
    {
        public ArrPackRecordApi(KDServiceContext context) : base(context)
        {
        }

        /// <summary>
        /// 到货包装记录
        /// </summary>
        /// <param name="input"></param>
        /// <returns></returns>
        public HttpResult ArrPackRecordReport(ArrPackRecordInput input)
        {
            HttpResult httpResult = new HttpResult();
            try
            {
                httpResult = new ArrPackRecordService(this.KDContext.Session.AppContext).AddArrPackRecordTransaction(input);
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
