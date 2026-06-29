using Kingdee.BOS;
using Kingdee.BOS.ServiceFacade.KDServiceFx;
using System;
using System.Collections.Generic;
using Zd.WMS.PGY.Core;
using Zd.WMS.PGY.Dto;
using Zd.WMS.PGY.Dto.BOS;
using Zd.WMS.PGY.Model.BOS.OEM;
using Zd.WMS.PGY.Model.BOS.SC;
using Zd.WMS.PGY.Service.BOS;

namespace Zd.WMS.PGY.WebApi.BOS
{
    /// <summary>
    /// 销售出库单
    /// </summary>
    public class SaleOutStockApi : BaseApi
    {
        Context _Context;
        public SaleOutStockApi(KDServiceContext context) : base(context)
        {
            this._Context = context.Session.AppContext;
        }

        public HttpResult GetSaleOutStockListByQuery(SaleOutStockInput input)
        {
            HttpResult httpResult = new HttpResult();
            SaleOutStockService service = new SaleOutStockService(this._Context);
            try
            {
                if (!(input.OrgId > 0))
                {
                    httpResult.success = false;
                    httpResult.message = "业务组织不能为空！";
                    return httpResult;
                }

                if (string.IsNullOrWhiteSpace(input.BillNo ))
                {
                    httpResult.success = false;
                    httpResult.message = "单据编号不能为空！";
                    return httpResult;
                }

                httpResult.success = true;
                httpResult.data = service.GetSaleOutStockOutputList(input);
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
