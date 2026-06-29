using Kingdee.BOS.ServiceFacade.KDServiceFx;
using System;
using Zd.WMS.PGY.Core;
using Zd.WMS.PGY.Dto;
using Zd.WMS.PGY.Dto.WMS;
using Zd.WMS.PGY.Service.WMS;

namespace Zd.WMS.PGY.WebApi.WMS
{
    /// <summary>
    /// 生产领料记录 WebApi
    /// </summary>
    public class PRDPickMtrlApi : BaseApi
    {
        public PRDPickMtrlApi(KDServiceContext context) : base(context) { }

        /// <summary>
        /// 生产领料汇报
        /// </summary>
        /// <param name="input">生产领料输入数据</param>
        /// <returns>操作结果</returns>
        public HttpResult PRDPickMtrlReport(PRDPickMtrlInput input)
        {
            HttpResult httpResult = new HttpResult();
            try
            {
                httpResult = new PRDPickMtrlService(this.KDContext.Session.AppContext).AddPRDPickMtrlTransacation(input);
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
