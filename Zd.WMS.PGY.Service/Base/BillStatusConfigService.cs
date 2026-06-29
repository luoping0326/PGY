using Kingdee.BOS;
using Kingdee.BOS.Core.DynamicForm;
using Kingdee.BOS.Core.Interaction;
using Kingdee.BOS.Orm;
using Kingdee.BOS.Orm.DataEntity;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using Zd.WMS.PGY.Core;
using Zd.WMS.PGY.Model.Base;
using Zd.WMS.PGY.Util;

namespace Zd.WMS.PGY.Service.Base
{
    /// <summary>
    /// 单据状态配置领域服务
    /// </summary>

    public class BillStatusConfigService : BaseService
    {
        private Context _Context;

        /// <summary>
        /// 构造函数
        /// </summary>
        /// <param name="context">上下文对象</param>
        public BillStatusConfigService(Context context) : base(context, FormConstants.WMS_BillStatusConfig)
        {
            this._Context = context;
        }

        /// <summary>
        /// 创建单据状态配置领域对象
        /// </summary>
        /// <returns>单据状态配置领域对象</returns>
        public virtual BillStatusConfig CreateBillStatusConfig()
        {
            return new BillStatusConfig(new DynamicObject(this.BusinessInfo.GetDynamicObjectType()), this.Context);
        }

        /// <summary>
        /// 根据主键加载单据状态配置
        /// </summary>
        /// <param name="pkId">主键内码</param>
        /// <returns>单据状态配置领域对象</returns>
        public virtual BillStatusConfig LoadById(long pkId)
        {
            if (pkId > 0)
            {
                DynamicObject dynamicObject = base.LoadSingle(pkId);

                if (dynamicObject != null)
                {
                    return new BillStatusConfig(dynamicObject, this.Context);
                }
            }

            return null;
        }

        /// <summary>
        /// 根据用户内码、员工内码获取单据状态配置信息集合
        /// </summary>
        /// <param name="operatorId">用户内码</param>
        /// <param name="employeeId">员工内码</param>
        /// <returns>单据状态配置信息集合</returns>
        public virtual List<BillStatusConfig> LoadByOperatorIdOrEmployeeId(long operatorId, long employeeId)
        {
            DynamicObject[] dynamicObjectCollection = base.LoadEffectiveBaseData($"FOperatorId = {operatorId} OR FEmployeeId = {employeeId} OR (FOperatorId = 0 AND FEmployeeId = 0)");

            if (dynamicObjectCollection != null && dynamicObjectCollection.Length > 0)
            {
                return InstanceHelper.BatchInstanceModel<BillStatusConfig>(dynamicObjectCollection, this.Context).OrderBy(p => p.Number).ToList();
            }

            return new List<BillStatusConfig>();
        }

        /// <summary>
        /// 根据用户、员工、单据类型（即单据FormId），对单据数据包调用不同的操作
        /// </summary>
        /// <param name="operatorId">用户内码</param>
        /// <param name="employeeId">员工内码</param>
        /// <param name="billFormId">单据标识</param>
        /// <param name="billDynamicObject">单据动态对象</param>
        /// <returns>操作结果</returns>
        public virtual IOperationResult DoBillOperationByConfig(long operatorId, long employeeId, string billFormId, DynamicObject billDynamicObject)
        {
            if (!(!string.IsNullOrWhiteSpace(billFormId) && billDynamicObject != null))
            {
                return null;
            }

            string billOperation = BillOperationEnum.审核;

            List<BillStatusConfig> billStatusConfigFind = new List<BillStatusConfig>();

            //根据用户或者员工取所有单据状态配置
            //再优先取 用户 + 员工 完全匹配的 单据状态配置
            //若无，则优先取 用户 = 0，员工 > 0 的 单据状态配置
            //若还是无，则取 用户 + 员工 = 0 的 单据状态配置
            List<BillStatusConfig> billStatusConfigList = this.LoadByOperatorIdOrEmployeeId(operatorId, employeeId);

            if (billStatusConfigList != null && billStatusConfigList.Count > 0)
            {
                billStatusConfigFind = billStatusConfigList.FindAll(t => t.OperatorId == operatorId && t.EmployeeId == employeeId);

                if (!(billStatusConfigFind != null && billStatusConfigFind.Count > 0) && employeeId > 0)
                {
                    billStatusConfigFind = billStatusConfigList.FindAll(t => t.EmployeeId == employeeId);
                }

                if (!(billStatusConfigFind != null && billStatusConfigFind.Count > 0) && operatorId > 0)
                {
                    billStatusConfigFind = billStatusConfigList.FindAll(t => t.OperatorId == operatorId && t.EmployeeId == 0);
                }

                if (!(billStatusConfigFind != null && billStatusConfigFind.Count > 0))
                {
                    billStatusConfigFind = billStatusConfigList.FindAll(t => t.OperatorId == 0 && t.EmployeeId == 0);
                }
            }

            if (billStatusConfigFind != null && billStatusConfigFind.Count > 0)
            {
                BillStatusConfigEntity billStatusConfigEntityFind = billStatusConfigFind.FirstOrDefault().BillStatusConfigEntityList.Find(t => t.BillType.Equals(billFormId, StringComparison.OrdinalIgnoreCase));

                if (billStatusConfigEntityFind != null)
                {
                    billOperation = billStatusConfigEntityFind.BillStatus;
                }
            }

            BaseService baseRepository = new BaseService(this._Context, billFormId);
            OperateOption operateOption = OperateOption.Create();
            operateOption.AddInteractionFlag(FormConstants.STK_InvCheckResult);
            operateOption.AddInteractionFlag(FormConstants.SAL_ExpectQtyCheckDetail);

            if (billOperation.Equals(BillOperationEnum.保存, StringComparison.OrdinalIgnoreCase))
            {
                return baseRepository.Save(billDynamicObject, operateOption);
            }
            else if (billOperation.Equals(BillOperationEnum.提交, StringComparison.OrdinalIgnoreCase))
            {
                return baseRepository.SaveAndSubmit(billDynamicObject, operateOption);
            }
            else if (billOperation.Equals(BillOperationEnum.审核, StringComparison.OrdinalIgnoreCase))
            {
                return baseRepository.SaveAndAudit(billDynamicObject, operateOption);
            }

            return null;
        }

        /// <summary>
        /// 根据用户、员工、单据类型（即单据FormId），对单据数据包列表调用不同的操作
        /// </summary>
        /// <param name="operatorId">用户内码</param>
        /// <param name="employeeId">员工内码</param>
        /// <param name="billFormId">单据标识</param>
        /// <param name="billDynamicObjectList">单据动态对象列表</param>
        /// <returns>操作结果</returns>
        public virtual IOperationResult DoBillOperationByConfig(long operatorId, long employeeId, string billFormId, List<DynamicObject> billDynamicObjectList)
        {
            if (!(!string.IsNullOrWhiteSpace(billFormId) && billDynamicObjectList != null && billDynamicObjectList.Count() > 0))
            {
                return null;
            }

            string billOperation = BillOperationEnum.审核;

            List<BillStatusConfig> billStatusConfigFind = new List<BillStatusConfig>();

            //根据用户或者员工取所有单据状态配置
            //再优先取 用户 + 员工 完全匹配的 单据状态配置
            //若无，则优先取 用户 = 0，员工 > 0 的 单据状态配置
            //若还是无，则取 用户 + 员工 = 0 的 单据状态配置
            List<BillStatusConfig> billStatusConfigList = this.LoadByOperatorIdOrEmployeeId(operatorId, employeeId);

            if (billStatusConfigList != null && billStatusConfigList.Count > 0)
            {
                billStatusConfigFind = billStatusConfigList.FindAll(t => t.OperatorId == operatorId && t.EmployeeId == employeeId);

                if (!(billStatusConfigFind != null && billStatusConfigFind.Count > 0) && employeeId > 0)
                {
                    billStatusConfigFind = billStatusConfigList.FindAll(t => t.EmployeeId == employeeId);
                }

                if (!(billStatusConfigFind != null && billStatusConfigFind.Count > 0) && operatorId > 0)
                {
                    billStatusConfigFind = billStatusConfigList.FindAll(t => t.OperatorId == operatorId && t.EmployeeId == 0);
                }

                if (!(billStatusConfigFind != null && billStatusConfigFind.Count > 0))
                {
                    billStatusConfigFind = billStatusConfigList.FindAll(t => t.OperatorId == 0 && t.EmployeeId == 0);
                }
            }

            if (billStatusConfigFind != null && billStatusConfigFind.Count > 0)
            {
                BillStatusConfigEntity billStatusConfigEntityFind = billStatusConfigFind.FirstOrDefault().BillStatusConfigEntityList.Find(t => t.BillType.Equals(billFormId, StringComparison.OrdinalIgnoreCase));

                if (billStatusConfigEntityFind != null)
                {
                    billOperation = billStatusConfigEntityFind.BillStatus;
                }
            }

            BaseService baseRepository = new BaseService(this._Context, billFormId);
            OperateOption operateOption = OperateOption.Create();
            operateOption.AddInteractionFlag(FormConstants.STK_InvCheckResult);
            operateOption.AddInteractionFlag(FormConstants.SAL_ExpectQtyCheckDetail);

            if (billOperation.Equals(BillOperationEnum.保存, StringComparison.OrdinalIgnoreCase))
            {
                return baseRepository.Save(billDynamicObjectList, operateOption);
            }
            else if (billOperation.Equals(BillOperationEnum.提交, StringComparison.OrdinalIgnoreCase))
            {
                return baseRepository.SaveAndSubmit(billDynamicObjectList.ToArray(), operateOption);
            }
            else if (billOperation.Equals(BillOperationEnum.审核, StringComparison.OrdinalIgnoreCase))
            {
                return baseRepository.SaveAndAudit(billDynamicObjectList.ToArray(), operateOption);
            }

            return null;
        }
    }
}