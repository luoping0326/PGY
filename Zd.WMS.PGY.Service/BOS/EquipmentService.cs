using Kingdee.BOS;
using Kingdee.BOS.App.Data;
using Kingdee.BOS.Orm.DataEntity;
using System.Collections.Generic;
using System.Linq;
using System.Security.Cryptography;
using Zd.WMS.PGY.Core;
using Zd.WMS.PGY.Dto.BOS;
using Zd.WMS.PGY.Model.BOS.OEM;
using Zd.WMS.PGY.Service.Base;
using Zd.WMS.PGY.Util;

namespace Zd.WMS.PGY.Service.BOS
{

    public class EquipmentService : BaseService
    {

        /// <summary>
        /// 构造函数
        /// </summary>
        /// <param name="context">上下文对象</param>
        public EquipmentService(Context context) : base(context, FormConstants.MES_Equipment)
        {
        }

        /// <summary>
        /// 加载ById
        /// </summary>
        /// <param name="pkId">主键内码</param>
        /// <returns></returns>
        public Equipment LoadById(long pkId)
        {
            if (pkId > 0)
            {
                DynamicObject dynamicObject = base.LoadSingle(pkId);

                if (dynamicObject != null)
                {
                    return new Equipment(dynamicObject, this.Context);
                }
            }

            return null;
        }

        /// <summary>
        /// 加载ByIdList
        /// </summary>
        /// <param name="pkIdList">pkIdList</param>
        /// <returns></returns>
        public List<Equipment> LoadByIdList(List<long> pkIdList)
        {
            if (pkIdList != null && pkIdList.Count > 0)
            {
                DynamicObject[] dynamicObjectCollection = base.LoadByFilterString(string.Format("FID IN ({0})", string.Join(",", pkIdList)));

                if (dynamicObjectCollection != null && dynamicObjectCollection.Length > 0)
                {
                    return InstanceHelper.BatchInstanceModel<Equipment>(dynamicObjectCollection, this.Context);
                }
            }

            return new List<Equipment>();
        }

        /// <summary>
        /// 加载ListByQuery
        /// </summary>
        /// <param name="input">input</param>
        /// <returns></returns>
        public List<Equipment> LoadListByQuery(EquipmentQuery input)
        {
            string filter = $" FUSEORGID = {input.OrgId} ";

            if (input.DeptId != 0)
            {
                filter += $" FDEPTID = {input.DeptId} ";
            }

            DynamicObject[] dyanmicObjectCollection = base.LoadEffectiveBaseData(filter);

            if (dyanmicObjectCollection != null && dyanmicObjectCollection.Length > 0)
            {
                return InstanceHelper.BatchInstanceModel<Equipment>(dyanmicObjectCollection, Context);
            }
            return new List<Equipment>();
        }

        /// <summary>
        /// 根据工序计划的工序列表行ID查询设备列表信息
        /// </summary>
        /// <param name="processPlanSubId"></param>
        /// <returns></returns>
        public List<Equipment> LoadListByProcessPlanSub(long processPlanSubId)
        {
            string epSql = $@"/*dialect*/ select FPROCESSEPID FROM MES_ZD_ProcessEpSub WHERE FDETAILID={processPlanSubId}";
            DynamicObjectCollection epDatas = DBUtils.ExecuteDynamicObject(this.Context, epSql);

            if (epDatas != null && epDatas.Count > 0)
            {
                List<long> epIdList = epDatas.Select(p => p.GetPropertyValue<long>("FPROCESSEPID")).ToList();

                return LoadByIdList(epIdList);
            }
            return new List<Equipment>();
        }

        /// <summary>
        /// 加载ByOrgId
        /// </summary>
        /// <param name="orgId">orgId</param>
        /// <returns></returns>
        public List<Equipment> LoadByOrgId(long orgId)
        {
            if (orgId > 0)
            {
                DynamicObject[] dyanmicObjectCollection = base.LoadEffectiveBaseData($@"FUSEORGID = {orgId} ");

                if (dyanmicObjectCollection != null && dyanmicObjectCollection.Length > 0)
                {
                    return InstanceHelper.BatchInstanceModel<Equipment>(dyanmicObjectCollection, Context);
                }
            }

            return new List<Equipment>();
        }

        /// <summary>
        /// 加载ByOrgIdAndNumber
        /// </summary>
        /// <param name="orgId">orgId</param>
        /// <param name="number">number</param>
        /// <returns></returns>
        public Equipment LoadByOrgIdAndNumber(long orgId, string number)
        {
            if (orgId > 0 && !string.IsNullOrWhiteSpace(number))
            {
                DynamicObject[] dyanmicObjectCollection = base.LoadEffectiveBaseData(string.Format("FUSEORGID = {0} AND FNUMBER = '{1}'", orgId, number));

                if (dyanmicObjectCollection != null && dyanmicObjectCollection.Length > 0)
                {
                    return new Equipment(dyanmicObjectCollection[0], this.Context);
                }
            }

            return null;
        }

        /// <summary>
        /// 转换ModelToOutputDto
        /// </summary>
        /// <param name="equipmentList">equipmentList</param>
        /// <returns></returns>
        public List<EquipmentOutput> ConvertModelToOutputDto(List<Equipment> equipmentList)
        {
            if (equipmentList != null && equipmentList.Count > 0)
            {
                return equipmentList.Select(p => this.ConvertEquipmentToOutputDto(p)).ToList();
            }

            return new List<EquipmentOutput>();
        }

        /// <summary>
        /// 获取ByDeptId
        /// </summary>
        /// <param name="deptId">deptId</param>
        /// <returns></returns>
        public List<Equipment> GetByDeptId(long deptId)
        {
            if (deptId > 0)
            {
                DynamicObject[] dyanmicObjectCollection = base.LoadEffectiveBaseData(string.Format(" FDepartmentId = {0} ", deptId));

                if (dyanmicObjectCollection != null && dyanmicObjectCollection.Length > 0)
                {
                    return InstanceHelper.BatchInstanceModel<Equipment>(dyanmicObjectCollection, this.Context);
                }
            }

            return null;
        }

        /// <summary>
        /// 转换EquipmentToOutputDto
        /// </summary>
        /// <param name="equipment">equipment</param>
        /// <returns></returns>
        public virtual EquipmentOutput ConvertEquipmentToOutputDto(Equipment equipment)
        {
            if (equipment != null)
            {
                return new EquipmentOutput
                {
                    UseOrgId = equipment.UseOrgId,
                    UseOrgNumber = equipment.UseOrgNumber,
                    UseOrgName = equipment.UseOrgName,

                    EquipmentId = equipment.Id,
                    EquipmentNumber = equipment.Number,
                    EquipmentName = equipment.Name,

                    CurrentStatus = equipment.CurrentStatus,
                    CurrentStatusName = equipment.CurrentStatusName,

                    DeptId = equipment.DeptId,
                    DeptNumber = equipment.DeptNumber,
                    DeptName = equipment.DeptName,

                    EqumCategoryId = equipment.EqumCategoryId,
                    EqumCategoryNumber = equipment.EqumCategoryNumber,
                    EqumCategoryName = equipment.EqumCategoryName
                };
            }

            return null;
        }

    }
}
