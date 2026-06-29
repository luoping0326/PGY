using Kingdee.BOS.ServiceFacade.KDServiceFx;
using System;
using System.Linq;
using Zd.WMS.PGY.Core;
using Zd.WMS.PGY.Dto;
using Zd.WMS.PGY.Dto.BOS;
using Zd.WMS.PGY.Model.BOS.SC;
using Zd.WMS.PGY.Service.Base;
using Zd.WMS.PGY.Service.BOS;

namespace Zd.WMS.PGY.WebApi.BOS
{
    /// <summary>
    /// 仓库接口
    /// </summary>
    public class StockApi : BaseApi
    {
        public StockApi(KDServiceContext context) : base(context)
        {
        }


        /// <summary>
        /// 根据库位编码获取仓库/仓位信息
        /// </summary>
        /// <param name="number"></param>
        /// <returns></returns>
        public HttpResult GetStockInfoByNumber(long orgId,string number)
        {
            HttpResult httpResult = new HttpResult();

            try
            {
                if (string.IsNullOrWhiteSpace(number))
                {
                    httpResult.success = false;
                    httpResult.message = "库位码不能为空！";
                    return httpResult;
                }

                if (number.StartsWith(BarcodePrefix.仓库))
                {
                    number = number.Substring(2);

                    string[] array = number.Split(',');

                    if(array.Length < 2)
                    {
                        httpResult.success = false;
                        httpResult.message = "仓库码格式不正确！";
                        return httpResult;
                    }

                    long stockOrgId = long.Parse(array[0]);

                    if (stockOrgId != orgId)
                    {
                        httpResult.success = false;
                        httpResult.message = "当前组织与仓库组织不一致！";
                        return httpResult;
                    }

                    string stockNumber = array[1];

                    StockService stockService = new StockService(this.KDContext.Session.AppContext);
                    Stock stock = stockService.LoadByOrgIdAndStockNumber(stockOrgId, stockNumber);

                    if (!(stock != null && stock.Id > 0))
                    {
                        httpResult.success = false;
                        httpResult.message = "获取仓库信息失败！";
                        return httpResult;
                    }

                    httpResult.success = true;
                    httpResult.message = string.Empty;
                    httpResult.data = stockService.ConvertStockToOutputDto(stock);

                }
                else if (number.StartsWith(BarcodePrefix.仓位))
                {
                    number = number.Substring(2);

                    string[] array = number.Split(',');

                    if (array.Length < 4)
                    {
                        httpResult.success = false;
                        httpResult.message = "仓库码格式不正确！";
                        return httpResult;
                    }

                    long stockOrgId = long.Parse(array[0]);


                    if (stockOrgId != orgId)
                    {
                        httpResult.success = false;
                        httpResult.message = "当前组织与仓位组织不一致！";
                        return httpResult;
                    }

                    string stockNumber = array[1];
                    string stockFlexNumber = array[2];
                    string stockLocNumber = array[3];

                    StockLocService stockLocService = new StockLocService(this.KDContext.Session.AppContext);
                    StockService stockService = new StockService(this.KDContext.Session.AppContext);

                    StockLocValue stockLocValue = stockLocService.GetStockLocValueByOrgIdAndStockNumberAndStockLocNumber(stockOrgId, stockNumber, stockLocNumber);

                    if (stockLocValue == null)
                    {
                        httpResult.success = false;
                        httpResult.message = "获取仓位信息失败！";
                        return httpResult;
                    }

                    Stock stock = stockService.LoadById(stockLocValue.StockId);

                    if (!(stock != null && stock.Id > 0))
                    {
                        httpResult.success = false;
                        httpResult.message = "获取仓库信息失败！";
                        return httpResult;
                    }

                    httpResult.data = new StockAndStockLocValOutput
                    {
                        StockId = stockLocValue.StockId,
                        StockNumber = stockLocValue.StockNumber,
                        StockName = stockLocValue.StockName,

                        StockLocId = stockLocValue.StockLocId,
                        StockLocNumber = stockLocValue.StockLocNumber,
                        StockLocName = stockLocValue.StockLocNumber,

                        StockStatusId = stock.DefStockStatusId,
                        StockStatusNumber = stock.DefStockStatusNumber,
                        StockStatusName = stock.DefStockStatusName,

                        StockDescription = stockLocValue.StockLocId > 0 ? stockLocValue.StockLocDescription : stockLocValue.StockName
                    };

                    httpResult.success = true;
                    httpResult.message = string.Empty;
                }
                else
                {
                    httpResult.success = false;
                    httpResult.message = "库位码格式不正确！";
                    return httpResult;
                }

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

            return httpResult;
        }

    }
}