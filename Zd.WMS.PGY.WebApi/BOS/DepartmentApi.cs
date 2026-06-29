using Kingdee.BOS.ServiceFacade.KDServiceFx;
using System;
using Zd.WMS.PGY.Core;
using Zd.WMS.PGY.Dto;
using Zd.WMS.PGY.Service.BOS;

namespace Zd.WMS.PGY.WebApi.BOS
{
    /// <summary>
    /// 部门
    /// </summary>
    public class DepartmentApi : BaseApi
    {
        public DepartmentApi(KDServiceContext context) : base(context)
        {
        }


        /// <summary>
        /// 根据使用组织内码获取部门信息集合
        /// </summary>
        /// <param name="orgId"></param>
        /// <returns></returns>
        public HttpResult GetDepartmentListByOrgId(long orgId)
        {
            HttpResult httpResult = new HttpResult();

            try
            {
                if (!(orgId > 0))
                {
                    throw new ValidateException("组织机构信息不能为空！");
                }

                DepartmentService departmentService = new DepartmentService(this.KDContext.Session.AppContext);

                httpResult.success = true;
                httpResult.message = string.Empty;
                httpResult.data = departmentService.ConvertDepartmentToOutputDto(departmentService.LoadByUseOrgId(orgId));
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
        /// 根据使用组织内码获取生产部门信息集合
        /// </summary>
        /// <param name="orgId"></param>
        /// <returns></returns>
        public HttpResult GetProDepartmentListByOrgId(long orgId)
        {
            HttpResult httpResult = new HttpResult();

            try
            {
                if (!(orgId > 0))
                {
                    throw new ValidateException("组织机构信息不能为空！");
                }

                DepartmentService departmentService = new DepartmentService(this.KDContext.Session.AppContext);

                httpResult.success = true;
                httpResult.message = string.Empty;
                httpResult.data = departmentService.ConvertDepartmentToOutputDto(departmentService.LoadProByUseOrgId(orgId));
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