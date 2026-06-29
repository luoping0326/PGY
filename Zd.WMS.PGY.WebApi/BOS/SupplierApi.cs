using Kingdee.BOS.ServiceFacade.KDServiceFx;
using System;
using Zd.WMS.PGY.Core;
using Zd.WMS.PGY.Dto;
using Zd.WMS.PGY.Service.BOS;

namespace Zd.WMS.PGY.WebApi.BOS
{
    /// <summary>
    /// 供应商
    /// </summary>
    public class SupplierApi : BaseApi
    {
        public  SupplierApi(KDServiceContext context) : base(context)
        {
        }


        /// <summary>
        /// 根据使用组织内码获取外协供应商信息集合
        /// </summary>
        /// <param name="orgId"></param>
        /// <returns></returns>
        public HttpResult GetSupplierListByOrgId(long orgId)
        {
            HttpResult httpResult = new HttpResult();

            try
            {
                if (!(orgId > 0))
                {
                    throw new ValidateException("组织机构信息不能为空！");
                }

                SupplierService supplierService = new SupplierService(this.KDContext.Session.AppContext);

                httpResult.success = true;
                httpResult.message = string.Empty;
                httpResult.data = supplierService.ConvertSupplierToOutputDto(supplierService.LoadByUseOrgId(orgId));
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