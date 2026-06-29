using Kingdee.BOS.ServiceFacade.KDServiceFx;
using System;
using Zd.WMS.PGY.Core;
using Zd.WMS.PGY.Dto;
using Zd.WMS.PGY.Dto.WMS;
using Zd.WMS.PGY.Service.WMS;

namespace Zd.WMS.PGY.WebApi.WMS
{
    /// <summary>
    /// 委外退料记录 WebApi
    /// </summary>
    public class SUBReturnMtrlRecordApi : BaseApi
    {
        public SUBReturnMtrlRecordApi(KDServiceContext context) : base(context) { }

        /// <summary>
        /// 委外退料汇报
        /// </summary>
        /// <param name="input">委外退料输入数据</param>
        /// <returns>操作结果</returns>
        public HttpResult SUBReturnMtrlRecordReport(SUBReturnMtrlRecordInput input)
        {
            HttpResult httpResult = new HttpResult();
            try
            {
                httpResult = new SUBReturnMtrlRecordService(this.KDContext.Session.AppContext).AddSUBReturnMtrlRecordTransacation(input);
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
