using Kingdee.BOS.ServiceFacade.KDServiceFx;
using System;
using Zd.WMS.PGY.Core;
using Zd.WMS.PGY.Dto;
using Zd.WMS.PGY.Dto.WMS;
using Zd.WMS.PGY.Service.WMS;

namespace Zd.WMS.PGY.WebApi.WMS
{
    /// <summary>
    /// 盘点记录 WebApi
    /// </summary>
    public class InventoryCheckRecordApi : BaseApi
    {
        public InventoryCheckRecordApi(KDServiceContext context) : base(context)
        {
        }

        /// <summary>
        /// 创建盘点记录（WebApi 入口）
        /// </summary>
        /// <param name="input">盘点记录入参</param>
        /// <returns>操作结果</returns>
        public HttpResult InventoryCheckRecordReport(InventoryCheckRecordInput input)
        {
            HttpResult httpResult = new HttpResult();

            try
            {
                // 调用服务层执行新增盘点记录（含保存+审核事务）
                httpResult = new InventoryCheckRecordService(this.KDContext.Session.AppContext).AddInventoryCheckRecordTransacation(input);
            }
            catch (ValidateException ex)
            {
                // 业务校验异常
                httpResult.success = false;
                httpResult.message = ex.Message;
            }
            catch (Exception ex)
            {
                // 系统异常
                httpResult.success = false;
                httpResult.message = ex.ToString();
            }
            finally
            {
                // 失败时清空返回数据
                if (!httpResult.success)
                {
                    httpResult.data = null;
                }
            }

            return httpResult;
        }
    }
}
