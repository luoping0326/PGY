using Kingdee.BOS.ServiceFacade.KDServiceFx;
using System;
using Zd.WMS.PGY.Core;
using Zd.WMS.PGY.Dto;
using Zd.WMS.PGY.Dto.WMS;
using Zd.WMS.PGY.Service.WMS;

namespace Zd.WMS.PGY.WebApi.WMS
{
    /// <summary>
    /// 生产补料记录 WebApi
    /// </summary>
    public class PRDFeedMtrlRecordApi : BaseApi
    {
        public PRDFeedMtrlRecordApi(KDServiceContext context) : base(context) { }

        /// <summary>
        /// 生产补料汇报
        /// </summary>
        /// <param name="input">生产补料输入数据</param>
        /// <returns>操作结果</returns>
        public HttpResult PRDFeedMtrlRecordReport(PRDFeedMtrlRecordInput input)
        {
            HttpResult httpResult = new HttpResult();
            try
            {
                httpResult = new PRDFeedMtrlRecordService(this.KDContext.Session.AppContext).AddPRDFeedMtrlRecordTransacation(input);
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
