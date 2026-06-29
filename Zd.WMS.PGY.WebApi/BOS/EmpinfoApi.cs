using Kingdee.BOS.ServiceFacade.KDServiceFx;
using System;
using Kingdee.BOS.WebApi.ServicesStub;
using System.Collections.Generic;
using System.Linq;
using Zd.WMS.PGY.Dto;
using Zd.WMS.PGY.Core;
using Zd.WMS.PGY.Service.BOS;
using Zd.WMS.PGY.Model.BOS.BD;
using Zd.WMS.PGY.Dto.BOS;

namespace Zd.WMS.PGY.WebApi.BOS
{
    /// <summary>
    /// 员工
    /// </summary>
    public class EmpinfoApi : BaseApi
    {
        public EmpinfoApi(KDServiceContext context) : base(context)
        {
        }

        /// <summary>
        /// 根据使用组织内码和编码获取员工信息
        /// </summary>
        /// <param name="orgId"></param>
        /// <param name="number"></param>
        /// <returns></returns>
        public HttpResult GetEmpinfoByOrgIdAndNumber(long orgId, string number)
        {
            HttpResult httpResult = new HttpResult();

            try
            {
                if (orgId == 0)
                {
                    throw new ValidateException("使用组织信息不能为空！");
                }

                if (string.IsNullOrWhiteSpace(number))
                {
                    throw new ValidateException("员工编号信息不能为空！");
                }

                EmpinfoService empinfoService = new EmpinfoService(this.KDContext.Session.AppContext);

                Empinfo empinfo = empinfoService.LoadByUseOrgIdAndNumber(orgId, number);

                if (!(empinfo != null && empinfo.Id > 0))
                {
                    throw new ValidateException($"获取员工：{number} 信息失败！");
                }

                httpResult.data = empinfoService.ConvertEmpinfoToOutputDto(empinfo);

                httpResult.success = true;
                httpResult.message = string.Empty;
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
        /// 根据工作组织内码和编码获取员工信息
        /// </summary>
        /// <param name="orgId"></param>
        /// <param name="number"></param>
        /// <returns></returns>
        public HttpResult GetEmpinfoByWorkOrgIdAndNumber(long orgId, string number)
        {
            HttpResult httpResult = new HttpResult();

            try
            {
                if (orgId == 0)
                {
                    throw new ValidateException("工作组织信息不能为空！");
                }

                if (string.IsNullOrWhiteSpace(number))
                {
                    throw new ValidateException("员工编号信息不能为空！");
                }

                EmpinfoService empinfoService = new EmpinfoService(this.KDContext.Session.AppContext);

                Empinfo empinfo = empinfoService.LoadByWorkOrgIdAndNumber(orgId, number);

                if (!(empinfo != null && empinfo.Id > 0))
                {
                    throw new ValidateException($"获取员工：{number} 信息失败！请检查员工任岗信息！");
                }

                httpResult.data = empinfoService.ConvertEmpinfoToOutputDto(empinfo);

                httpResult.success = true;
                httpResult.message = string.Empty;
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
        /// 根据员工内码获取相同岗位的员工列表信息
        /// </summary>
        /// <param name="orgId"></param>
        /// <param name="number"></param>
        /// <returns></returns>
        public HttpResult GetEmpinfoListByEmpId(long empId)
        {
            HttpResult httpResult = new HttpResult();

            try
            {
                if (empId == 0)
                {
                    throw new ValidateException("员工内码不能为空！");
                }

                EmpinfoService empinfoService = new EmpinfoService(this.KDContext.Session.AppContext);

                Empinfo empinfo = empinfoService.LoadById(empId);

                if (empinfo == null)
                {
                    throw new ValidateException("员工不存在！");
                }

                httpResult.data = empinfoService.ConvertEmpinfoToOutputDto(empinfoService.LoadEmpListByPostIdList(empinfo.PostEntityList.Select(p => p.PostId).ToList(), empinfo.UseOrgId));

                httpResult.success = true;
                httpResult.message = string.Empty;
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
        /// 根据查询信息获取员工信息集合
        /// </summary>
        /// <param name="resourceId"></param>
        /// <returns></returns>
        public HttpResult GetEmpinfoList(EmpinfoQuery query)
        {
            HttpResult httpResult = new HttpResult();

            try
            {
                if (query == null)
                {
                    throw new ValidateException("查询信息不能为空！");
                }

                if (!(query.OrgId > 0))
                {
                    throw new ValidateException("组织机构信息不能为空！");
                }

                EmpinfoService empinfoService = new EmpinfoService(this.KDContext.Session.AppContext);

                httpResult.success = true;
                httpResult.message = string.Empty;
                httpResult.data = empinfoService.ConvertEmpinfoToOutputDto(empinfoService.LoadByQueryDto(query));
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
        /// 根据资源内码获取员工信息集合
        /// </summary>
        /// <param name="resourceId"></param>
        /// <returns></returns>
        public HttpResult GetEmpinfoListByENGResourceId(long resourceId)
        {
            HttpResult httpResult = new HttpResult();

            try
            {
                if (!(resourceId > 0))
                {
                    throw new ValidateException("资源信息不能为空！");
                }

                EmpinfoService empinfoService = new EmpinfoService(this.KDContext.Session.AppContext);

                httpResult.success = true;
                httpResult.message = string.Empty;
                httpResult.data = empinfoService.ConvertEmpinfoToOutputDto(empinfoService.LoadByENGResourceId(resourceId));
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
        /// 根据工作中心内码获取员工信息集合
        /// </summary>
        /// <param name="workCenterId"></param>
        /// <returns></returns>
        public HttpResult GetEmpinfoListByENGWorkCenterId(long workCenterId)
        {
            HttpResult httpResult = new HttpResult();

            try
            {
                if (!(workCenterId > 0))
                {
                    throw new ValidateException("工作中心信息不能为空！");
                }

                EmpinfoService empinfoService = new EmpinfoService(this.KDContext.Session.AppContext);

                httpResult.success = true;
                httpResult.message = string.Empty;
                httpResult.data = empinfoService.ConvertEmpinfoToOutputDto(empinfoService.LoadByENGWorkCenterId(workCenterId));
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
        /// 员工登录
        /// </summary>
        /// <param name="input"></param>
        /// <returns></returns>
        public HttpResult EmpinfoLogin(EmpinfoLoginInput input)
        {
            HttpResult httpResult = new HttpResult();

            try
            {
                if (input == null)
                {
                    throw new ValidateException("登录信息不能为空！");
                }

                if (!(input.OrgId > 0))
                {
                    throw new ValidateException("组织机构信息不能为空！");
                }

                if (string.IsNullOrWhiteSpace(input.EmpinfoNumber))
                {
                    throw new ValidateException("员工编号信息不能为空！");
                }

                EmpinfoService empinfoService = new EmpinfoService(this.KDContext.Session.AppContext);

                Empinfo empinfo = empinfoService.LoadByUseOrgIdAndNumber(input.OrgId, input.EmpinfoNumber);

                if (!(empinfo != null && empinfo.Id > 0))
                {
                    throw new ValidateException($"获取编号：{input.EmpinfoNumber} 的员工信息失败！");
                }

                if (!empinfo.IsMES)
                {
                    throw new ValidateException($"该员工不是MES员工！");
                }

                if (empinfo.DeptId != input.DeptId)
                {
                    throw new ValidateException($"员工所在的部门与选择的部门不一致！");
                }

                if (!string.IsNullOrWhiteSpace(empinfo.Password))
                {
                    if (string.IsNullOrWhiteSpace(input.Password))
                    {
                        throw new ValidateException("登录密码不能为空！");
                    }

                    if (!empinfo.Password.Equals(input.Password, StringComparison.OrdinalIgnoreCase))
                    {
                        throw new ValidateException("登录密码信息错误！");
                    }
                }

                httpResult.success = true;
                httpResult.message = string.Empty;
                httpResult.data = empinfoService.ConvertEmpinfoToOutputDto(empinfo);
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
        /// 修改员工的登录密码信息
        /// </summary>
        /// <param name="input"></param>
        /// <returns></returns>
        public HttpResult UpdatePassword(EmpinfoPassword input)
        {
            HttpResult httpResult = new HttpResult();

            try
            {
                if (input == null)
                {
                    throw new ValidateException("登录密码信息不能为空！");
                }

                if (!(input.EmpinfoId > 0))
                {
                    throw new ValidateException("员工信息不能为空！");
                }

                EmpinfoService empinfoService = new EmpinfoService(this.KDContext.Session.AppContext);

                Empinfo empinfo = empinfoService.LoadById(input.EmpinfoId);

                if (!(empinfo != null && empinfo.Id > 0))
                {
                    throw new ValidateException($"获取员工：{input.EmpinfoName}({input.EmpinfoNumber}) 信息失败！");
                }

                if (!empinfo.Password.Equals(input.OldPassword, StringComparison.OrdinalIgnoreCase))
                {
                    throw new ValidateException($"员工：{input.EmpinfoName}({input.EmpinfoNumber}) 的旧登录密码：{input.OldPassword} 错误！");
                }

                httpResult.success = true;
                httpResult.message = string.Empty;
                httpResult.data = empinfoService.UpdatePassword(input.EmpinfoId, input.NewPassword);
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