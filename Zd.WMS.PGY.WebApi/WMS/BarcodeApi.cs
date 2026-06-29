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
    /// WMS 条码 WebApi
    /// </summary>
    public class BarcodeApi : BaseApi
    {
        public BarcodeApi(KDServiceContext context) : base(context)
        {
        }

        /// <summary>
        /// 根据内码查询条码信息
        /// </summary>
        /// <param name="id"></param>
        /// <returns></returns>
        public HttpResult GetBarcodeById(long id)
        {
            HttpResult httpResult = new HttpResult();

            try
            {
                if (!(id > 0))
                {
                    throw new ValidateException("条码内码不能为空！");
                }

                BarcodeService service = new BarcodeService(this.KDContext.Session.AppContext);

                Zd.WMS.PGY.Model.WMS.Barcode model = service.LoadById(id);

                if (model == null)
                {
                    throw new ValidateException("未能根据内码获取到条码信息！");
                }

                httpResult.success = true;
                httpResult.message = string.Empty;
                httpResult.data = service.ConvertModelToOutputDto(model);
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


        /// <summary>
        /// 根据编码查询条码信息
        /// </summary>
        /// <param name="id"></param>
        /// <returns></returns>
        public HttpResult GetBarcodeByNumber(long orgId, string number)
        {
            HttpResult httpResult = new HttpResult();

            try
            {
                if (!(orgId > 0))
                {
                    throw new ValidateException("组织不能为空！");
                }

                BarcodeService service = new BarcodeService(this.KDContext.Session.AppContext);

                Barcode model = service.LoadByNumber(orgId, number);

                if (model == null)
                {
                    throw new ValidateException("未能根据编码获取到条码信息！");
                }

                httpResult.success = true;
                httpResult.message = string.Empty;
                httpResult.data = service.ConvertModelToOutputDto(model);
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

        /// <summary>
        /// 创建条码（使用 BarcodeInput DTO 构建 DynamicObject 并保存）
        /// </summary>
        /// <param name="input">条码输入 DTO</param>
        /// <returns></returns>
        public HttpResult CreateBarcode(BarcodeInput input)
        {
            HttpResult httpResult = new HttpResult();

            try
            {
                if (input == null)
                {
                    throw new ValidateException("条码信息不能为空！");
                }

                BarcodeService service = new BarcodeService(this.KDContext.Session.AppContext);

                httpResult.success = true;
                httpResult.message = string.Empty;
                httpResult.data = service.CreateBarcodeTransacation(input);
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
