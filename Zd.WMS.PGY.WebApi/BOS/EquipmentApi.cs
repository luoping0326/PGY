using Kingdee.BOS;
using Kingdee.BOS.ServiceFacade.KDServiceFx;
using System;
using System.Collections.Generic;
using Zd.WMS.PGY.Core;
using Zd.WMS.PGY.Dto;
using Zd.WMS.PGY.Dto.BOS;
using Zd.WMS.PGY.Model.BOS.OEM;
using Zd.WMS.PGY.Service.BOS;

namespace Zd.WMS.PGY.WebApi.BOS
{
    /// <summary>
    /// 设备
    /// </summary>
    public class EquipmentApi : BaseApi
    {
        Context _Context;
        public EquipmentApi(KDServiceContext context) : base(context)
        {
            this._Context = context.Session.AppContext;
        }

        public HttpResult GetEquipmentByOrgIdAndNumber(long  orgId, string number)
        {
            HttpResult httpResult = new HttpResult();
            EquipmentService equipmentService = new EquipmentService(this._Context);
            try
            {
                if (!(orgId > 0))
                {
                    httpResult.success = false;
                    httpResult.message = "业务组织不能为空！";
                    return httpResult;
                }

                if (string.IsNullOrWhiteSpace(number))
                {
                    httpResult.success = false;
                    httpResult.message = "设备信息不能为空！";
                    return httpResult;
                }

                Equipment equipment = equipmentService.LoadByOrgIdAndNumber(orgId, number);

                if (!(equipment != null && equipment.Id > 0))
                {
                    httpResult.success = false;
                    httpResult.message = "获取设备信息失败！";
                    return httpResult;
                }

                httpResult.success = true;
                httpResult.data = equipmentService.ConvertEquipmentToOutputDto(equipment);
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

        public HttpResult GetEquipmentByDeptId(long deptId)
        {
            HttpResult httpResult = new HttpResult();
            EquipmentService equipmentService = new EquipmentService(this._Context);
            try
            {
                if (!(deptId > 0))
                {
                    httpResult.success = false;
                    httpResult.message = "车间不能为空！";
                    return httpResult;
                }
                List<Equipment> equipmentList = equipmentService.GetByDeptId(deptId);

                httpResult.success = true;
                httpResult.data = equipmentService.ConvertModelToOutputDto(equipmentList);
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

        public HttpResult GetEquipmentListByQuery(EquipmentQuery input)
        {
            HttpResult httpResult = new HttpResult();
            EquipmentService equipmentService = new EquipmentService(this._Context);
            try
            {
                if (!(input.OrgId > 0))
                {
                    httpResult.success = false;
                    httpResult.message = "业务组织不能为空！";
                    return httpResult;
                }
                List<Equipment> equipmentList = equipmentService.LoadListByQuery(input);

                httpResult.success = true;
                httpResult.data = equipmentService.ConvertModelToOutputDto(equipmentList);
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

        public HttpResult GetEquipmentListByProcessPlanSub(long processPlanSubId)
        {
            HttpResult httpResult = new HttpResult();
            EquipmentService equipmentService = new EquipmentService(this._Context);
            try
            {
                if (!(processPlanSubId > 0))
                {
                    httpResult.success = false;
                    httpResult.message = "工序计划明细行内码不能为空！";
                    return httpResult;
                }
                List<Equipment> equipmentList = equipmentService.LoadListByProcessPlanSub(processPlanSubId);

                httpResult.success = true;
                httpResult.data = equipmentService.ConvertModelToOutputDto(equipmentList);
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
