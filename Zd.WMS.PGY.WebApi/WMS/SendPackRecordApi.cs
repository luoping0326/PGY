using Kingdee.BOS.ServiceFacade.KDServiceFx;
using System;
using Zd.WMS.PGY.Core;
using Zd.WMS.PGY.Dto;
using Zd.WMS.PGY.Dto.WMS;
using Zd.WMS.PGY.Service.WMS;

namespace Zd.WMS.PGY.WebApi.WMS
{
    /// <summary>
    /// 发货包装记录 WebApi
    /// </summary>
    public class SendPackRecordApi : BaseApi
    {
        public SendPackRecordApi(KDServiceContext context) : base(context)
        {
        }

        /// <summary>
        /// 发货包装记录
        /// </summary>
        /// <param name="input"></param>
        /// <returns></returns>
        public HttpResult SendPackRecordReport(SendPackRecordInput input)
        {
            HttpResult httpResult = new HttpResult();
            try
            {
                httpResult = new SendPackRecordService(this.KDContext.Session.AppContext).AddSendPackRecordTransaction(input);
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
