using Kingdee.BOS.ServiceFacade.KDServiceFx;
using System;
using Zd.WMS.PGY.Core;
using Zd.WMS.PGY.Dto;
using Zd.WMS.PGY.Dto.WMS;
using Zd.WMS.PGY.Service.WMS;

namespace Zd.WMS.PGY.WebApi.WMS
{
    /// <summary>
    /// 委外补料记录 WebApi
    /// </summary>
    public class SUBFeedMtrlRecordApi : BaseApi
    {
        public SUBFeedMtrlRecordApi(KDServiceContext context) : base(context) { }

        /// <summary>
        /// 委外补料汇报
        /// </summary>
        /// <param name="input">委外补料输入数据</param>
        /// <returns>操作结果</returns>
        public HttpResult SUBFeedMtrlRecordReport(SUBFeedMtrlRecordInput input)
        {
            HttpResult httpResult = new HttpResult();
            try
            {
                httpResult = new SUBFeedMtrlRecordService(this.KDContext.Session.AppContext).AddSUBFeedMtrlRecordTransacation(input);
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
