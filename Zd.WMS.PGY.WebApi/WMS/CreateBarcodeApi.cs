using Kingdee.BOS.ServiceFacade.KDServiceFx;
using System;
using Zd.WMS.PGY.Core;
using Zd.WMS.PGY.Dto;
using Zd.WMS.PGY.Dto.WMS;
using Zd.WMS.PGY.Service.WMS;

namespace Zd.WMS.PGY.WebApi.WMS
{
    /// <summary>
    /// 生成条码 WebApi
    /// </summary>
    public class CreateBarcodeApi : BaseApi
    {
        public CreateBarcodeApi(KDServiceContext context) : base(context)
        {
        }

        /// <summary>
        /// 生成条码
        /// </summary>
        /// <param name="input"></param>
        /// <returns></returns>
        public HttpResult CreateBarcodeReport(CreateBarcodeInput input)
        {
            HttpResult httpResult = new HttpResult();
            try
            {
                httpResult = new CreateBarcodeService(this.KDContext.Session.AppContext).AddCreateBarcodeTransaction(input);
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
