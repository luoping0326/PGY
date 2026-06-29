using Kingdee.BOS.ServiceFacade.KDServiceFx;
using System;
using Zd.WMS.PGY.Core;
using Zd.WMS.PGY.Dto;
using Zd.WMS.PGY.Dto.WMS;
using Zd.WMS.PGY.Model.WMS;
using Zd.WMS.PGY.Service.WMS;
using Zd.WMS.PGY.Service.Base;

namespace Zd.WMS.PGY.WebApi.WMS
{
    /// <summary>
    /// 采购退料记录 WebApi
    /// </summary>
    public class PURMRBRecordApi : BaseApi
    {
        public PURMRBRecordApi(KDServiceContext context) : base(context)
        {
        }

        /// <summary>
        /// 采购退料汇报
        /// </summary>
        /// <param name="input"></param>
        /// <returns></returns>
        public HttpResult PURMRBRecordReport(PURMRBRecordInput input)
        {
            HttpResult httpResult = new HttpResult();

            try
            {
                httpResult = new PURMRBRecordService(this.KDContext.Session.AppContext).AddPURMRBRecordTransacation(input);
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
                {
                    httpResult.data = null;
                }
            }

            return httpResult;
        }
    }
}
