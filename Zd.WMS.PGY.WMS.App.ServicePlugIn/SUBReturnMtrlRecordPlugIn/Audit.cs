using Kingdee.BOS;
using Kingdee.BOS.Core;
using Kingdee.BOS.Core.Bill;
using Kingdee.BOS.Core.DependencyRules;
using Kingdee.BOS.Core.DynamicForm;
using Kingdee.BOS.Core.DynamicForm.PlugIn;
using Kingdee.BOS.Core.DynamicForm.PlugIn.Args;
using Kingdee.BOS.Core.Validation;
using Kingdee.BOS.Orm.DataEntity;
using Kingdee.BOS.Util;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using Zd.WMS.PGY.Core;
using Zd.WMS.PGY.Dto;
using Zd.WMS.PGY.Dto.WMS;
using Zd.WMS.PGY.Model.WMS;
using Zd.WMS.PGY.Service.Base;
using Zd.WMS.PGY.Util;

namespace Zd.WMS.PGY.WMS.App.ServicePlugIn.SUBReturnMtrlRecordPlugIn
{
    [HotUpdate]
    [Description("委外退料记录 审核插件")]
    public class Audit : AbstractOperationServicePlugIn
    {
        /// <summary>
        /// 准备属性，获取所有元素键
        /// </summary>
        /// <param name="e">准备属性事件参数</param>
        public override void OnPreparePropertys(PreparePropertysEventArgs e)
        {
            ElementsHelper.OnPreparePropertysGetAllElementsKey(this.BusinessInfo, e);
        }

        /// <summary>
        /// 执行操作事务前校验明细信息
        /// </summary>
        /// <param name="e">执行操作事务前事件参数</param>
        public override void BeforeExecuteOperationTransaction(BeforeExecuteOperationTransaction e)
        {
            foreach (ExtendedDataEntity extendedDataEntity in e.SelectedRows)
            {
                SUBReturnMtrlRecord record = new SUBReturnMtrlRecord(extendedDataEntity.DataEntity, this.Context);
                if (record == null || record.SUBReturnMtrlRecordEntityList.Count() == 0)
                {
                    this.OperationResult.ValidationErrors.Add(new ValidationErrorInfo("", "1", 0, 0, "0", "明细信息不能为空！", "失败", ErrorLevel.Error));
                }
            }
            if (this.OperationResult.ValidationErrors.Count() > 0)
            {
                e.Cancel = true;
            }
        }

        /// <summary>
        /// 结束操作事务，生成ERP委外退料单并更新目标单信息
        /// </summary>
        /// <param name="e">结束操作事务事件参数</param>
        public override void EndOperationTransaction(EndOperationTransactionArgs e)
        {
            BillTypeService billTypeService = new BillTypeService(this.Context);
            BillStatusConfigService billStatusConfigService = new BillStatusConfigService(this.Context);

            foreach (DynamicObject dynamicObject in e.DataEntitys)
            {
                SUBReturnMtrlRecord record = new SUBReturnMtrlRecord(dynamicObject, this.Context);

                if (record.OperatorId > 0 && record.OperatorId != this.Context.UserId)
                {
                    this.Context.UserId = record.OperatorId;
                }

                string erpTargetFormId = FormConstants.SUB_ReturnMtrl;
                ERPBillInfoDto erpTargetBillInfo = new ERPBillInfoDto();
                erpTargetBillInfo.GetInfo(erpTargetFormId);

                List<BillTypeData> billTypeDataList = new List<BillTypeData>();
                if (record.SUBReturnMtrlRecordEntityList != null && record.SUBReturnMtrlRecordEntityList.Count() > 0)
                {
                    foreach (var entity in record.SUBReturnMtrlRecordEntityList)
                    {
                        if (!string.IsNullOrWhiteSpace(entity.ERPSourceBillType) && entity.ERPSourceBillId > 0)
                        {
                            BillTypeData billTypeData = new BillTypeData
                            {
                                SourceBillFormId = entity.ERPSourceBillType,
                                SourceBillId = entity.ERPSourceBillId,
                                SourceBillTypeId = string.Empty,
                                TargetBillFormId = erpTargetFormId,
                                RuleId = string.Empty,
                                TargetBillTypeId = string.Empty
                            };
                            billTypeDataList.Add(billTypeData);
                        }
                    }
                }
                billTypeDataList = billTypeService.GetTargetBillTypeDataList(billTypeDataList);

                var groupedEntries = record.SUBReturnMtrlRecordEntityList
                    .Where(t => t.MaterialId > 0
                                && !string.IsNullOrWhiteSpace(t.ERPSourceBillType)
                                && t.ERPSourceBillId > 0
                                && t.ERPSourceEntryId > 0
                                && string.IsNullOrWhiteSpace(t.ERPTargetBillType)
                                && t.ERPTargetBillId == 0
                                && t.ERPTargetEntryId == 0)
                    .GroupBy(p => new { p.ERPSourceBillType, p.ERPSourceBillId, p.OwnerTypeId, p.OwnerId })
                    .Select(g => g.Key)
                    .Distinct().ToList();

                foreach (var group in groupedEntries)
                {
                    var entriesForGroup = record.SUBReturnMtrlRecordEntityList
                        .Where(t => t.MaterialId > 0
                                    && t.ERPSourceBillType.Equals(group.ERPSourceBillType, StringComparison.OrdinalIgnoreCase)
                                    && t.ERPSourceBillId == group.ERPSourceBillId
                                    && t.ERPSourceEntryId > 0
                                    && string.IsNullOrWhiteSpace(t.ERPTargetBillType)
                                    && t.ERPTargetBillId == 0
                                    && t.ERPTargetEntryId == 0
                                    && t.OwnerTypeId.Equals(group.OwnerTypeId, StringComparison.OrdinalIgnoreCase)
                                    && t.OwnerId == group.OwnerId)
                        .OrderBy(t => t.Id).ToList();

                    if (entriesForGroup == null || entriesForGroup.Count == 0)
                    {
                        continue;
                    }

                    var detailGroups = entriesForGroup
                        .GroupBy(p => new
                        {
                            p.ERPSourceBillType, p.ERPSourceBillId, p.ERPSourceEntryId,
                            p.MaterialId, p.UnitId, p.AuxUnitId, p.LotText, p.AuxPropId,
                            p.InStockId, p.InStockLocId, p.ProduceDate, p.ExpiryDate,
                            p.StockStatusId, p.OwnerTypeId, p.OwnerId, p.KeeperTypeId, p.KeeperId,
                            p.BomId, p.MtoNo
                        })
                        .Select(t => new { GbyData = t.Key, SumQty = t.Sum(p => p.Qty), SumAuxQty = t.Sum(p => p.AuxQty) })
                        .ToList();

                    List<MESToERPBillSetDto> dtoList = new List<MESToERPBillSetDto>();
                    detailGroups.ForEach(t =>
                    {
                        if (t.GbyData.MaterialId > 0)
                        {
                            MESToERPBillSetDto dto = new MESToERPBillSetDto
                            {
                                ERPSourceBillFormId = t.GbyData.ERPSourceBillType,
                                ERPSourceBillId = t.GbyData.ERPSourceBillId,
                                ERPSourceEntryId = t.GbyData.ERPSourceEntryId,
                                ERPTargetBillFormId = erpTargetFormId,
                                MaterialId = t.GbyData.MaterialId,
                                UnitId = t.GbyData.UnitId,
                                AuxUnitId = t.GbyData.AuxUnitId,
                                AuxPropId = t.GbyData.AuxPropId,
                                LotText = t.GbyData.LotText ?? string.Empty,
                                StockId = t.GbyData.InStockId,
                                StockLocId = t.GbyData.InStockLocId,
                                StockId2 = 0, StockLocId2 = 0,
                                ProduceDate = t.GbyData.ProduceDate,
                                ExpiryDate = t.GbyData.ExpiryDate,
                                StockStatusId = t.GbyData.StockStatusId,
                                OwnerTypeId = t.GbyData.OwnerTypeId ?? string.Empty,
                                OwnerId = t.GbyData.OwnerId,
                                KeeperTypeId = t.GbyData.KeeperTypeId ?? string.Empty,
                                KeeperId = t.GbyData.KeeperId,
                                BomId = t.GbyData.BomId,
                                MtoNo = t.GbyData.MtoNo ?? string.Empty,
                                MustQty = t.SumQty,
                                Qty = t.SumQty,
                                AuxQty = t.SumAuxQty
                            };
                            dtoList.Add(dto);
                        }
                    });

                    if (dtoList == null || dtoList.Count == 0)
                    {
                        continue;
                    }

                    string erpTargetBillTypeId = string.Empty;
                    if (billTypeDataList != null && billTypeDataList.Count > 0)
                    {
                        var found = billTypeDataList.Find(t =>
                            t.SourceBillFormId.Equals(group.ERPSourceBillType, StringComparison.OrdinalIgnoreCase)
                            && t.SourceBillId == group.ERPSourceBillId
                            && t.TargetBillFormId.Equals(erpTargetFormId, StringComparison.OrdinalIgnoreCase));
                        if (found != null)
                        {
                            erpTargetBillTypeId = found.TargetBillTypeId;
                        }
                    }

                    IBillView billView = BillViewHelper.CreateBillView(this.Context, erpTargetFormId, erpTargetBillTypeId);

                    if (!string.IsNullOrWhiteSpace(group.OwnerTypeId))
                    {
                        billView.Model.SetValue("FOwnerTypeId0", group.OwnerTypeId, 0);
                        billView.InvokeFieldUpdateService("FOwnerTypeId0", 0);
                        billView.RuleContainer.RaiseDataChanged("FOwnerTypeId0", billView.Model.DataObject, new BOSActionExecuteContext(billView));
                    }
                    if (group.OwnerId > 0)
                    {
                        billView.Model.SetItemValueByID("FOwnerId0", group.OwnerId, 0);
                        billView.InvokeFieldUpdateService("FOwnerId0", 0);
                        billView.RuleContainer.RaiseDataChanged("FOwnerId0", billView.Model.DataObject, new BOSActionExecuteContext(billView));
                    }

                    MESToERPBillSet mesToERPBillSet = new MESToERPBillSet(this.Context);
                    billView = mesToERPBillSet.InOrOutStockSetByDtoList(billView, erpTargetBillInfo, dtoList, "", "");

                    if (billView == null
                        || billView.Model.DataObject.GetPropertyValue<DynamicObjectCollection>(erpTargetBillInfo.Entity_Entry) == null
                        || billView.Model.DataObject.GetPropertyValue<DynamicObjectCollection>(erpTargetBillInfo.Entity_Entry).Count() == 0)
                    {
                        throw new KDBusinessException("", "需要生成的ERP单据的单据体为空，请检查源单数据与条码信息是否相符！");
                    }

                    IOperationResult erpTargetBillResult = billStatusConfigService.DoBillOperationByConfig(0, 0, erpTargetFormId, billView.Model.DataObject);
                    erpTargetBillResult.CheckResult();

                    long erpTargetBillId = erpTargetBillResult.SuccessDataEnity.FirstOrDefault().GetPropertyValue<long>("ID");
                    string erpTargetBillNo = erpTargetBillResult.SuccessDataEnity.FirstOrDefault().GetPropertyValue<string>(erpTargetBillInfo.Entity_BillNo);

                    if (erpTargetBillId > 0)
                    {
                        List<DynamicObject> targetBillEntityDatas = billView.Model.DataObject
                            .GetPropertyValue<DynamicObjectCollection>(erpTargetBillInfo.Entity_Entry).ToList();

                        foreach (DynamicObject targetBillEntityData in targetBillEntityDatas)
                        {
                            long targetBillEntryId = targetBillEntityData.GetPropertyValue<long>("ID");

                            List<SUBReturnMtrlRecordEntity> matched = entriesForGroup
                                .Where(t => targetBillEntityData.GetPropertyValue<long>(erpTargetBillInfo.Entity_Material + "_Id") == t.MaterialId
                                    && targetBillEntityData.GetPropertyValue<long>(erpTargetBillInfo.Entity_Unit + "_Id") == t.UnitId
                                    && targetBillEntityData.GetPropertyValue<long>(erpTargetBillInfo.Entity_Stock + "_Id") == t.InStockId
                                    && targetBillEntityData.GetPropertyValue<long>(erpTargetBillInfo.Entity_StockLoc + "_Id") == t.InStockLocId
                                    && targetBillEntityData.GetPropertyValue<long>(erpTargetBillInfo.Entity_AuxProp + "_Id") == t.AuxPropId
                                    && ((string.IsNullOrWhiteSpace(targetBillEntityData.GetPropertyValue<string>(erpTargetBillInfo.Entity_Lot + "_Text")) ? string.Empty : targetBillEntityData.GetPropertyValue<string>(erpTargetBillInfo.Entity_Lot + "_Text")) == (string.IsNullOrWhiteSpace(t.LotText) ? string.Empty : t.LotText))
                                    && targetBillEntityData.GetPropertyValue<long>(erpTargetBillInfo.Entity_StockStatusId + "_Id") == t.StockStatusId)
                                .ToList();

                            if (matched != null && matched.Count > 0)
                            {
                                foreach (var entity in matched)
                                {
                                    entity.ERPTargetBillType = erpTargetFormId;
                                    entity.ERPTargetBillNo = erpTargetBillNo;
                                    entity.ERPTargetBillId = erpTargetBillId;
                                    entity.ERPTargetEntryId = targetBillEntryId;
                                }
                            }
                        }
                    }
                }
            }
        }
    }
}
