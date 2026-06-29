using Kingdee.BOS.ServiceFacade.KDServiceFx;
using System;
using Zd.WMS.PGY.Core;
using Zd.WMS.PGY.Dto;
using Zd.WMS.PGY.Dto.WMS;
using Zd.WMS.PGY.Service.WMS;

namespace Zd.WMS.PGY.WebApi.WMS
{
    /// <summary>
    /// 直接调拨 WebApi
    /// </summary>
    public class TransferDirectApi : BaseApi
    {
        public TransferDirectApi(KDServiceContext context) : base(context)
        {
        }

        /// <summary>
        /// 直接调拨
        /// </summary>
        /// <param name="input"></param>
        /// <returns></returns>
        public HttpResult TransferDirectReport(TransferDirectInput input)
        {
            HttpResult httpResult = new HttpResult();
            try
            {
                httpResult = new TransferDirectService(this.KDContext.Session.AppContext).AddTransferDirectTransaction(input);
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
