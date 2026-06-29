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
    /// 拣货通知 WebApi
    /// </summary>
    public class PickNoticeApi : BaseApi
    {
        public PickNoticeApi(KDServiceContext context) : base(context)
        {
        }

        /// <summary>
        /// 创建拣货通知
        /// </summary>
        /// <remarks>当 input 为 null 或发生内部异常时，方法捕获异常并将错误信息写入返回的 HttpResult，不会向调用方抛出异常。</remarks>
        /// <param name="input">用于创建拣货通知的输入数据，包含条码信息及相关参数。</param>
        /// <returns>表示操作结果的 HttpResult。成功时 success 为 true，data 包含创建的条码事务对象；失败时 success 为 false，data 为 null，message 包含错误信息。</returns>
        public HttpResult CreatePickNotice(PickNoticeInput input)
        {
            HttpResult httpResult = new HttpResult();

            try
            {
                if (input == null)
                {
                    throw new ValidateException("信息不能为空！");
                }

                PickNoticeService service = new PickNoticeService(this.KDContext.Session.AppContext);

                httpResult.success = true;
                httpResult.message = string.Empty;
                httpResult.data = service.CreatePickNoticeTransation(input);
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
