using Kingdee.BOS;
using Kingdee.BOS.App.Data;
using Kingdee.BOS.Core;
using Kingdee.BOS.Core.Bill;
using Kingdee.BOS.Core.DependencyRules;
using Kingdee.BOS.Core.DynamicForm;
using Kingdee.BOS.Core.DynamicForm.PlugIn;
using Kingdee.BOS.Core.DynamicForm.PlugIn.Args;
using Kingdee.BOS.Core.Validation;
using Kingdee.BOS.Orm.DataEntity;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using Zd.WMS.PGY.Core;
using Zd.WMS.PGY.Dto;
using Zd.WMS.PGY.Dto.WMS;
using Zd.WMS.PGY.Model.WMS;
using Zd.WMS.PGY.Service.Base;
using Zd.WMS.PGY.Service.WMS;
using Zd.WMS.PGY.Util;

namespace Zd.WMS.PGY.WMS.App.ServicePlugIn.STKInStockRecordPlugIn
{
    [Description("采购入库记录 保存插件")]
    public class Save : AbstractOperationServicePlugIn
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
                STKInStockRecord stkInStockRecord = new STKInStockRecord(extendedDataEntity.DataEntity, this.Context);

                if (stkInStockRecord == null || stkInStockRecord.STKInStockRecordEntityList.Count() == 0)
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
        /// 结束操作事务，生成ERP入库单/调拨单并更新条码及目标单信息
        /// </summary>
        /// <param name="e">结束操作事务事件参数</param>
        public override void EndOperationTransaction(EndOperationTransactionArgs e)
        {
            BarcodeService barcodeService = new BarcodeService(this.Context);
            BillTypeService billTypeService = new BillTypeService(this.Context);
            BillStatusConfigService billStatusConfigService = new BillStatusConfigService(this.Context);

            foreach (DynamicObject dynamicObject in e.DataEntitys)
            {
                STKInStockRecord stkInStockRecord = new STKInStockRecord(dynamicObject, this.Context);

                //修改Context中的用户信息
                if (stkInStockRecord.OperatorId > 0 && stkInStockRecord.OperatorId != this.Context.UserId)
                {
                    this.Context.UserId = stkInStockRecord.OperatorId;
                }

                string errMessage = string.Empty;

                List<string> updateSqlList = new List<string>();
                List<string> updateParentBarcodeDetailSqlList = new List<string>();
                 List<BarcodeDataDto> barcodeDataDtoList = new List<BarcodeDataDto>();

                List<DynamicObject> targetBillDynamicObjectList = new List<DynamicObject>();

                List<BillTypeData> billTypeDataList = new List<BillTypeData>();

                //取目标单的单据类型
                if (stkInStockRecord.STKInStockRecordEntityList != null && stkInStockRecord.STKInStockRecordEntityList.Count() > 0)
                {
                    foreach (STKInStockRecordEntity stkInStockEntity in stkInStockRecord.STKInStockRecordEntityList)
                    {
                        BillTypeData billTypeData = new BillTypeData();
                        billTypeData.SourceBillFormId = stkInStockEntity.ERPSourceBillType;
                        billTypeData.SourceBillId = stkInStockEntity.ERPSourceBillId;
                        billTypeData.SourceBillTypeId = string.Empty;

                        billTypeData.TargetBillFormId = FormConstants.STK_InStock;

                        billTypeData.RuleId = string.Empty;
                        billTypeData.TargetBillTypeId = string.Empty;

                        billTypeDataList.Add(billTypeData);
                    }
                }

                billTypeDataList = billTypeService.GetTargetBillTypeDataList(billTypeDataList);

                #region 处理源单类型是 采购订单/收料通知单 的 数据行

                var stkInStockRecordEntityListGroupByERPSourceBillTypeAndERPSourceBillId = stkInStockRecord.STKInStockRecordEntityList
                    .Where(t => t.MaterialId > 0
                                && t.OutStockId == 0
                                && !string.IsNullOrWhiteSpace(t.ERPSourceBillType)
                                && (t.ERPSourceBillType.Equals(STKInStockERPSourceBillTypeEnum.采购订单, StringComparison.OrdinalIgnoreCase)
                                    || t.ERPSourceBillType.Equals(STKInStockERPSourceBillTypeEnum.收料通知单, StringComparison.OrdinalIgnoreCase))
                                && t.ERPSourceBillId > 0
                                && t.ERPSourceEntryId > 0
                                && string.IsNullOrWhiteSpace(t.ERPTargetBillType)
                                && t.ERPTargetBillId == 0
                                && t.ERPTargetEntryId == 0
                                && t.BarcodeType.Equals(BarcodeTypeEnum.物料码, StringComparison.OrdinalIgnoreCase)).ToList()
                    .GroupBy
                            (
                                p => new
                                {
                                    ERPSourceBillType = p.ERPSourceBillType,
                                    ERPSourceBillId = p.ERPSourceBillId,
                                    OwnerTypeId = p.OwnerTypeId,
                                    OwnerId = p.OwnerId,
                                }
                             ).ToList()
                     .Select(t => (new
                     {
                         GbyData = t.Key
                     })).Distinct().ToList();

                if (stkInStockRecordEntityListGroupByERPSourceBillTypeAndERPSourceBillId != null
                    && stkInStockRecordEntityListGroupByERPSourceBillTypeAndERPSourceBillId.Count() > 0)
                {
                    string erpTargetFormId = FormConstants.STK_InStock;

                    ERPBillInfoDto erpTargetBillInfo = new ERPBillInfoDto();
                    erpTargetBillInfo.GetInfo(erpTargetFormId);

                    foreach (var data in stkInStockRecordEntityListGroupByERPSourceBillTypeAndERPSourceBillId)
                    {
                        string erpSourceBillType = data.GbyData.ERPSourceBillType;
                        long erpSourceBillId = data.GbyData.ERPSourceBillId;
                        string ownerTypeId = data.GbyData.OwnerTypeId;
                        long ownerId = data.GbyData.OwnerId;

                        //取当前ERP源单类型 + ERP源单内码下所有行的数据
                        List<STKInStockRecordEntity> stkInStockRecordEntityListByERPSourceBillTypeAndERPSourceBillId = stkInStockRecord.STKInStockRecordEntityList
                            .Where(t => t.MaterialId > 0
                                        && t.OutStockId == 0
                                        && t.ERPSourceBillType.Equals(erpSourceBillType, StringComparison.OrdinalIgnoreCase)
                                        && t.ERPSourceBillId == erpSourceBillId
                                        && t.ERPSourceEntryId > 0
                                        && string.IsNullOrWhiteSpace(t.ERPTargetBillType)
                                        && t.ERPTargetBillId == 0
                                        && t.ERPTargetEntryId == 0
                                        && t.BarcodeType.Equals(BarcodeTypeEnum.物料码, StringComparison.OrdinalIgnoreCase)
                                        && t.OwnerTypeId.Equals(ownerTypeId, StringComparison.OrdinalIgnoreCase)
                                        && t.OwnerId == ownerId).ToList()
                            .OrderBy(t => t.Id).ToList();

                        if (stkInStockRecordEntityListByERPSourceBillTypeAndERPSourceBillId != null && stkInStockRecordEntityListByERPSourceBillTypeAndERPSourceBillId.Count() > 0)
                        {
                            List<MESToERPBillSetDto> mesToERPBillSetDtoList = new List<MESToERPBillSetDto>();

                            //生成目标单，并自动审核
                            if (erpSourceBillType.Equals(STKInStockERPSourceBillTypeEnum.采购订单, StringComparison.OrdinalIgnoreCase)
                                || erpSourceBillType.Equals(STKInStockERPSourceBillTypeEnum.收料通知单, StringComparison.OrdinalIgnoreCase))
                            {
                                string erpTargetBillTypeId = string.Empty;

                                if (billTypeDataList != null && billTypeDataList.Count() > 0)
                                {
                                    BillTypeData billTypeDataFind = billTypeDataList
                                        .Find(t => t.SourceBillFormId.Equals(erpSourceBillType, StringComparison.OrdinalIgnoreCase)
                                        && t.SourceBillId == erpSourceBillId
                                        && t.TargetBillFormId.Equals(erpTargetFormId, StringComparison.OrdinalIgnoreCase));

                                    if (billTypeDataFind != null)
                                    {
                                        erpTargetBillTypeId = billTypeDataFind.TargetBillTypeId;
                                    }
                                }

                                var stkInStockRecordEntityGroupListByDetail = stkInStockRecordEntityListByERPSourceBillTypeAndERPSourceBillId
                                    .GroupBy
                                            (
                                                p => new
                                                {
                                                    ERPSourceBillType = p.ERPSourceBillType,
                                                    ERPSourceBillId = p.ERPSourceBillId,
                                                    ERPSourceEntryId = p.ERPSourceEntryId,
                                                    MaterialId = p.MaterialId,
                                                    UnitId = p.UnitId,
                                                    AuxUnitId = p.AuxUnitId,
                                                    LotText = p.LotText,
                                                    AuxPropId = p.AuxPropId,
                                                    InStockId = p.InStockId,
                                                    InStockLocId = p.InStockLocId,
                                                    ProduceDate = p.ProduceDate,
                                                    ExpiryDate = p.ExpiryDate,
                                                    StockStatusId = p.StockStatusId,
                                                    OwnerTypeId = p.OwnerTypeId,
                                                    OwnerId = p.OwnerId,
                                                    KeeperTypeId = p.KeeperTypeId,
                                                    KeeperId = p.KeeperId,
                                                    BomId = p.BomId,
                                                    MtoNo = p.MtoNo
                                                }
                                             ).ToList()
                                     .Select(t => (new
                                     {
                                         GbyData = t.Key,
                                         SumQty = t.Sum(p => p.Qty),
                                         SumAuxQty = t.Sum(p => p.AuxQty)
                                     })).Distinct().ToList();

                                stkInStockRecordEntityGroupListByDetail.ForEach(t =>
                                {
                                    if (t.GbyData.MaterialId > 0)
                                    {
                                        MESToERPBillSetDto mesToERPBillSetDto = new MESToERPBillSetDto();
                                        mesToERPBillSetDto.ERPSourceBillFormId = t.GbyData.ERPSourceBillType;
                                        mesToERPBillSetDto.ERPSourceBillId = t.GbyData.ERPSourceBillId;
                                        mesToERPBillSetDto.ERPSourceEntryId = t.GbyData.ERPSourceEntryId;
                                        mesToERPBillSetDto.ERPTargetBillFormId = erpTargetFormId;
                                        mesToERPBillSetDto.MaterialId = t.GbyData.MaterialId;
                                        mesToERPBillSetDto.UnitId = t.GbyData.UnitId;
                                        mesToERPBillSetDto.AuxPropId = t.GbyData.AuxPropId;
                                        mesToERPBillSetDto.LotText = t.GbyData.LotText;
                                        mesToERPBillSetDto.StockId = t.GbyData.InStockId;
                                        mesToERPBillSetDto.StockLocId = t.GbyData.InStockLocId;
                                        mesToERPBillSetDto.StockId2 = 0;
                                        mesToERPBillSetDto.StockLocId2 = 0;
                                        mesToERPBillSetDto.ProduceDate = t.GbyData.ProduceDate;
                                        mesToERPBillSetDto.ExpiryDate = t.GbyData.ExpiryDate;
                                        mesToERPBillSetDto.StockStatusId = t.GbyData.StockStatusId;
                                        mesToERPBillSetDto.OwnerTypeId = t.GbyData.OwnerTypeId;
                                        mesToERPBillSetDto.OwnerId = t.GbyData.OwnerId;
                                        mesToERPBillSetDto.KeeperTypeId = t.GbyData.KeeperTypeId;
                                        mesToERPBillSetDto.KeeperId = t.GbyData.KeeperId;
                                        mesToERPBillSetDto.BomId = t.GbyData.BomId;
                                        mesToERPBillSetDto.MtoNo = t.GbyData.MtoNo;
                                        mesToERPBillSetDto.MustQty = t.SumQty;
                                        mesToERPBillSetDto.Qty = t.SumQty;
                                        mesToERPBillSetDto.AuxQty = t.SumAuxQty;

                                        mesToERPBillSetDtoList.Add(mesToERPBillSetDto);
                                    }
                                });

                                if (mesToERPBillSetDtoList != null && mesToERPBillSetDtoList.Count() > 0)
                                {
                                    IBillView billView = BillViewHelper.CreateBillView(this.Context, erpTargetFormId, erpTargetBillTypeId);

                                    if (!string.IsNullOrWhiteSpace(ownerTypeId))
                                    {
                                        //单据头货主类型
                                        billView.Model.SetValue("FOwnerTypeIdHead", ownerTypeId, 0);
                                        billView.InvokeFieldUpdateService("FOwnerTypeIdHead", 0);
                                        billView.RuleContainer.RaiseDataChanged("FOwnerTypeIdHead", billView.Model.DataObject, new BOSActionExecuteContext(billView));
                                    }

                                    if (ownerId > 0)
                                    {
                                        //单据头货主
                                        billView.Model.SetItemValueByID("FOwnerIdHead", ownerId, 0);
                                        billView.InvokeFieldUpdateService("FOwnerIdHead", 0);
                                        billView.RuleContainer.RaiseDataChanged("FOwnerIdHead", billView.Model.DataObject, new BOSActionExecuteContext(billView));
                                    }


                                    MESToERPBillSet mesToERPBillSet = new MESToERPBillSet(this.Context);

                                    billView = mesToERPBillSet.InOrOutStockSetByDtoList(billView, erpTargetBillInfo, mesToERPBillSetDtoList);

                                    if (billView == null
                                        || billView.Model.DataObject.GetPropertyValue<DynamicObjectCollection>(erpTargetBillInfo.Entity_Entry) == null
                                        || billView.Model.DataObject.GetPropertyValue<DynamicObjectCollection>(erpTargetBillInfo.Entity_Entry).Count() == 0)
                                    {
                                        throw new KDBusinessException("", "需要生成的ERP出入库单据的单据体为空，原因为：ERP源单数据与条码信息中存在不相符的数据，请检查后重新尝试！");
                                    }

                                    targetBillDynamicObjectList.Add(billView.Model.DataObject);
                                }
                            }
                        }
                    }

                    if (targetBillDynamicObjectList != null && targetBillDynamicObjectList.Count() > 0)
                    {
                        IOperationResult erpTargetBillResult = billStatusConfigService.DoBillOperationByConfig(0, 0, erpTargetFormId, targetBillDynamicObjectList);
                        erpTargetBillResult.CheckResult();

                        List<DynamicObject> erpTargetBillDynamicObjectList = erpTargetBillResult.SuccessDataEnity.Select(t => t).ToList();

                        //根据生成的目标单，更新记录单据体行的目标单信息
                        if (erpTargetBillDynamicObjectList != null && erpTargetBillDynamicObjectList.Count() > 0)
                        {
                            foreach (DynamicObject erpTargetBillDynamicObject in erpTargetBillDynamicObjectList)
                            {
                                long erpTargetBillId = erpTargetBillDynamicObject.GetPropertyValue<long>("Id");
                                string erpTargetBillNo = erpTargetBillDynamicObject.GetPropertyValue<string>(erpTargetBillInfo.Entity_BillNo);

                                List<DynamicObject> targetBillEntityDatas = erpTargetBillDynamicObject.GetPropertyValue<DynamicObjectCollection>(erpTargetBillInfo.Entity_Entry).ToList();

                                foreach (DynamicObject targetBillEntityData in targetBillEntityDatas)
                                {
                                    long targetBillEntryId = targetBillEntityData.GetPropertyValue<long>("ID");
                                    string targetBillEntityDataERPSourceBillType = targetBillEntityData.GetPropertyValue<string>("SRCBILLTYPEID");

                                    //取单据体下关联关系的子单据体
                                    DynamicObjectCollection targetBillEntityLinkDatas = targetBillEntityData.GetPropertyValue<DynamicObjectCollection>("FInStockEntry_Link");

                                    if (!string.IsNullOrWhiteSpace(targetBillEntityDataERPSourceBillType) && targetBillEntityLinkDatas != null && targetBillEntityLinkDatas.Count() > 0)
                                    {
                                        foreach (DynamicObject targetBillEntityLinkData in targetBillEntityLinkDatas)
                                        {
                                            long targetBillEntityDataERPSourceBillId = targetBillEntityLinkData.GetPropertyValue<long>("SBillId");
                                            long targetBillEntityDataERPSourceEntryId = targetBillEntityLinkData.GetPropertyValue<long>("SId");

                                            List<STKInStockRecordEntity> matchedSTKInStockRecordEntityList = stkInStockRecord.STKInStockRecordEntityList
                                                .Where(t => t.MaterialId > 0
                                                            && t.OutStockId == 0
                                                            && !string.IsNullOrWhiteSpace(t.ERPSourceBillType)
                                                            && t.ERPSourceBillType.Equals(targetBillEntityDataERPSourceBillType, StringComparison.OrdinalIgnoreCase)
                                                            && t.ERPSourceBillId == targetBillEntityDataERPSourceBillId
                                                            && t.ERPSourceEntryId == targetBillEntityDataERPSourceEntryId
                                                            && string.IsNullOrWhiteSpace(t.ERPTargetBillType)
                                                            && t.ERPTargetBillId == 0
                                                            && t.ERPTargetEntryId == 0
                                                            && t.BarcodeType.Equals(BarcodeTypeEnum.物料码, StringComparison.OrdinalIgnoreCase)).ToList();

                                            if (matchedSTKInStockRecordEntityList != null && matchedSTKInStockRecordEntityList.Count() > 0)
                                            {
                                                foreach (STKInStockRecordEntity matchedSTKInStockRecordEntity in matchedSTKInStockRecordEntityList)
                                                {
                                                    //内存中更新行信息
                                                    matchedSTKInStockRecordEntity.ERPTargetBillType = erpTargetFormId;

                                                    matchedSTKInStockRecordEntity.ERPTargetBillNo = erpTargetBillNo;

                                                    matchedSTKInStockRecordEntity.ERPTargetBillId = erpTargetBillId;

                                                    matchedSTKInStockRecordEntity.ERPTargetEntryId = targetBillEntryId;
                                                }
                                            }
                                            else
                                            {
                                                throw new KDBusinessException("", "生成ERP单据行出错，请检查后重新尝试！");
                                            }
                                        }
                                    }
                                }
                            }
                        }
                        else
                        {
                            throw new KDBusinessException("", "未正常生成ERP单据，请检查后重新尝试！");
                        }
                    }
                }
                #endregion

                #region 处理原仓库 > 0 且 （原仓库 != 入库仓库 || 原仓位 != 入库仓位） 的数据

                var stkInStockRecordEntityGroupListAllAlreadyInStockByOwner = stkInStockRecord.STKInStockRecordEntityList
                    .Where(t => t.MaterialId > 0
                                && t.OutStockId > 0
                                && t.InStockId > 0
                                //&& !t.ERPSourceBillType.Equals(STKInStockERPSourceBillTypeEnum.采购入库单, StringComparison.OrdinalIgnoreCase)
                                && string.IsNullOrWhiteSpace(t.ERPTargetBillType)
                                && t.ERPTargetBillId == 0
                                && t.ERPTargetEntryId == 0
                                && (t.OutStockId != t.InStockId
                                    || t.OutStockLocId != t.InStockLocId)
                                && t.BarcodeType.Equals(BarcodeTypeEnum.物料码, StringComparison.OrdinalIgnoreCase))
                    .ToList()
                    .GroupBy
                            (
                                p => new
                                {
                                    OwnerTypeId = p.OwnerTypeId,
                                    OwnerId = p.OwnerId,
                                }
                             ).ToList()
                     .Select(t => (new
                     {
                         GbyData = t.Key
                     })).Distinct().ToList();

                if (stkInStockRecordEntityGroupListAllAlreadyInStockByOwner != null
                    && stkInStockRecordEntityGroupListAllAlreadyInStockByOwner.Count() > 0)
                {
                    foreach (var data in stkInStockRecordEntityGroupListAllAlreadyInStockByOwner)
                    {
                        string ownerTypeId = data.GbyData.OwnerTypeId;
                        long ownerId = data.GbyData.OwnerId;

                        List<STKInStockRecordEntity> stkInStockRecordEntityListToTransferDirectByOwner = stkInStockRecord.STKInStockRecordEntityList
                            .Where(t => t.MaterialId > 0
                                        && t.OutStockId > 0
                                        && t.InStockId > 0
                                        && !t.ERPSourceBillType.Equals(STKInStockERPSourceBillTypeEnum.采购入库单, StringComparison.OrdinalIgnoreCase)
                                        && string.IsNullOrWhiteSpace(t.ERPTargetBillType)
                                        && t.ERPTargetBillId == 0
                                        && t.ERPTargetEntryId == 0
                                        && (t.OutStockId != t.InStockId
                                            || t.OutStockLocId != t.InStockLocId)
                                        && t.BarcodeType.Equals(BarcodeTypeEnum.物料码, StringComparison.OrdinalIgnoreCase)
                                        && t.OwnerTypeId.Equals(ownerTypeId, StringComparison.OrdinalIgnoreCase)
                                        && t.OwnerId == ownerId)
                            .ToList();

                        if (stkInStockRecordEntityListToTransferDirectByOwner != null
                            && stkInStockRecordEntityListToTransferDirectByOwner.Count() > 0)
                        {
                            string erpTargetFormId = FormConstants.STK_TransferDirect;

                            ERPBillInfoDto erpTargetBillInfo = new ERPBillInfoDto();
                            erpTargetBillInfo.GetInfo(erpTargetFormId);

                            var stkInStockRecordEntityGroupListToTransferDirectByOwner = stkInStockRecordEntityListToTransferDirectByOwner
                                .GroupBy
                                        (
                                            p => new
                                            {
                                                ERPSourceBillType = p.ERPSourceBillType,
                                                ERPSourceBillId = p.ERPSourceBillId,
                                                ERPSourceEntryId = p.ERPSourceEntryId,
                                                MaterialId = p.MaterialId,
                                                UnitId = p.UnitId,
                                                AuxUnitId = p.AuxUnitId,
                                                LotText = p.LotText,
                                                AuxPropId = p.AuxPropId,
                                                OutStockId = p.OutStockId,
                                                OutStockLocId = p.OutStockLocId,
                                                InStockId = p.InStockId,
                                                InStockLocId = p.InStockLocId,
                                                ProduceDate = p.ProduceDate,
                                                ExpiryDate = p.ExpiryDate,
                                                StockStatusId = p.StockStatusId,
                                                OwnerTypeId = p.OwnerTypeId,
                                                OwnerId = p.OwnerId,
                                                KeeperTypeId = p.KeeperTypeId,
                                                KeeperId = p.KeeperId,
                                                StockStatusId2 = p.StockStatusId,
                                                OwnerTypeId2 = p.OwnerTypeId,
                                                OwnerId2 = p.OwnerId,
                                                KeeperTypeId2 = p.KeeperTypeId,
                                                KeeperId2 = p.KeeperId,
                                                BomId = p.BomId,
                                                MtoNo = p.MtoNo
                                            }
                                         ).ToList()
                                 .Select(t => (new
                                 {
                                     GbyData = t.Key,
                                     SumQty = t.Sum(p => p.Qty),
                                     SumAuxQty = t.Sum(p => p.AuxQty)
                                 })).Distinct().ToList();

                            List<MESToERPBillSetDto> mesToERPBillSetDtoListByPRDInStock = new List<MESToERPBillSetDto>();

                            stkInStockRecordEntityGroupListToTransferDirectByOwner.ForEach(t =>
                            {
                                if (t.GbyData.MaterialId > 0)
                                {
                                    MESToERPBillSetDto mesToERPBillSetDto = new MESToERPBillSetDto();
                                    mesToERPBillSetDto.ERPSourceBillFormId = string.Empty;
                                    mesToERPBillSetDto.ERPSourceBillId = 0;
                                    mesToERPBillSetDto.ERPSourceBillNo = string.Empty;
                                    mesToERPBillSetDto.ERPSourceEntryId = 0;
                                    mesToERPBillSetDto.ERPTargetBillFormId = erpTargetFormId;
                                    mesToERPBillSetDto.MaterialId = t.GbyData.MaterialId;
                                    mesToERPBillSetDto.UnitId = t.GbyData.UnitId;
                                    mesToERPBillSetDto.AuxUnitId = t.GbyData.AuxUnitId;
                                    mesToERPBillSetDto.AuxPropId = t.GbyData.AuxPropId;
                                    mesToERPBillSetDto.LotText = t.GbyData.LotText;
                                    mesToERPBillSetDto.StockId = t.GbyData.OutStockId;
                                    mesToERPBillSetDto.StockLocId = t.GbyData.OutStockLocId;
                                    mesToERPBillSetDto.StockId2 = t.GbyData.InStockId;
                                    mesToERPBillSetDto.StockLocId2 = t.GbyData.InStockLocId;
                                    mesToERPBillSetDto.ProduceDate = t.GbyData.ProduceDate;
                                    mesToERPBillSetDto.ExpiryDate = t.GbyData.ExpiryDate;
                                    mesToERPBillSetDto.StockStatusId = t.GbyData.StockStatusId;
                                    mesToERPBillSetDto.OwnerTypeId = t.GbyData.OwnerTypeId;
                                    mesToERPBillSetDto.OwnerId = t.GbyData.OwnerId;
                                    mesToERPBillSetDto.KeeperTypeId = t.GbyData.KeeperTypeId;
                                    mesToERPBillSetDto.KeeperId = t.GbyData.KeeperId;
                                    mesToERPBillSetDto.StockStatusId2 = t.GbyData.StockStatusId;
                                    mesToERPBillSetDto.OwnerTypeId2 = t.GbyData.OwnerTypeId;
                                    mesToERPBillSetDto.OwnerId2 = t.GbyData.OwnerId;
                                    mesToERPBillSetDto.KeeperTypeId2 = t.GbyData.KeeperTypeId;
                                    mesToERPBillSetDto.KeeperId2 = t.GbyData.KeeperId;
                                    mesToERPBillSetDto.BomId = t.GbyData.BomId;
                                    mesToERPBillSetDto.MtoNo = t.GbyData.MtoNo;
                                    mesToERPBillSetDto.MustQty = t.SumQty;
                                    mesToERPBillSetDto.Qty = t.SumQty;
                                    mesToERPBillSetDto.AuxQty = t.SumAuxQty;

                                    mesToERPBillSetDtoListByPRDInStock.Add(mesToERPBillSetDto);
                                }
                            });

                            if (mesToERPBillSetDtoListByPRDInStock != null && mesToERPBillSetDtoListByPRDInStock.Count() > 0)
                            {
                                IBillView billView = BillViewHelper.CreateBillView(this.Context, erpTargetFormId);

                                if (!string.IsNullOrWhiteSpace(ownerTypeId))
                                {
                                    //单据头调出货主类型
                                    billView.Model.SetValue("FOwnerTypeOutIdHead", ownerTypeId, 0);
                                    billView.InvokeFieldUpdateService("FOwnerTypeOutIdHead", 0);
                                    billView.RuleContainer.RaiseDataChanged("FOwnerTypeOutIdHead", billView.Model.DataObject, new BOSActionExecuteContext(billView));

                                    //单据头调入货主类型
                                    billView.Model.SetValue("FOwnerTypeIdHead", ownerTypeId, 0);
                                    billView.InvokeFieldUpdateService("FOwnerTypeIdHead", 0);
                                    billView.RuleContainer.RaiseDataChanged("FOwnerTypeIdHead", billView.Model.DataObject, new BOSActionExecuteContext(billView));
                                }

                                if (ownerId > 0)
                                {
                                    //单据头调出货主
                                    billView.Model.SetItemValueByID("FOwnerOutIdHead", ownerId, 0);
                                    billView.InvokeFieldUpdateService("FOwnerOutIdHead", 0);
                                    billView.RuleContainer.RaiseDataChanged("FOwnerOutIdHead", billView.Model.DataObject, new BOSActionExecuteContext(billView));

                                    //单据头调入货主
                                    billView.Model.SetItemValueByID("FOwnerIdHead", ownerId, 0);
                                    billView.InvokeFieldUpdateService("FOwnerIdHead", 0);
                                    billView.RuleContainer.RaiseDataChanged("FOwnerIdHead", billView.Model.DataObject, new BOSActionExecuteContext(billView));
                                }


                                MESToERPBillSet mesToERPBillSet = new MESToERPBillSet(this.Context);

                                billView = mesToERPBillSet.TransferSetByDtoList(billView, erpTargetBillInfo, mesToERPBillSetDtoListByPRDInStock);

                                if (billView == null
                                    || billView.Model.DataObject.GetPropertyValue<DynamicObjectCollection>(erpTargetBillInfo.Entity_Entry) == null
                                    || billView.Model.DataObject.GetPropertyValue<DynamicObjectCollection>(erpTargetBillInfo.Entity_Entry).Count() == 0)
                                {
                                    throw new KDBusinessException("", "需要生成的ERP出入库单据的单据体为空，原因为：ERP源单数据与条码信息中存在不相符的数据，请检查后重新尝试！");
                                }

                                IOperationResult erpTargetBillResult = billStatusConfigService.DoBillOperationByConfig(0, 0, erpTargetFormId, billView.Model.DataObject);
                                erpTargetBillResult.CheckResult();

                                long erpTargetBillId = erpTargetBillResult.SuccessDataEnity.FirstOrDefault().GetPropertyValue<long>("ID");
                                string erpTargetBillNo = erpTargetBillResult.SuccessDataEnity.FirstOrDefault().GetPropertyValue<string>(erpTargetBillInfo.Entity_BillNo);

                                //根据生成的目标单，更新记录单据体行的目标单信息
                                if (erpTargetBillId > 0)
                                {
                                    List<STKInStockRecordEntity> haveMaterialIdSTKInStockRecordEntityListAlreadyInStock = stkInStockRecordEntityListToTransferDirectByOwner
                                        .Where(t => t.MaterialId > 0).ToList();

                                    if (haveMaterialIdSTKInStockRecordEntityListAlreadyInStock != null && haveMaterialIdSTKInStockRecordEntityListAlreadyInStock.Count() > 0)
                                    {
                                        //更新单据体字段

                                        List<DynamicObject> targetBillEntityDatas = billView.Model.DataObject.GetPropertyValue<DynamicObjectCollection>(erpTargetBillInfo.Entity_Entry).ToList();

                                        foreach (DynamicObject targetBillEntityData in targetBillEntityDatas)
                                        {
                                            long targetBillEntryId = targetBillEntityData.GetPropertyValue<long>("ID");

                                            List<STKInStockRecordEntity> matchedSTKInStockRecordEntityList = haveMaterialIdSTKInStockRecordEntityListAlreadyInStock
                                                .Where(t => targetBillEntityData.GetPropertyValue<long>(erpTargetBillInfo.Entity_Material + "_Id") == t.MaterialId
                                                                   && targetBillEntityData.GetPropertyValue<long>(erpTargetBillInfo.Entity_Unit + "_Id") == t.UnitId
                                                                   && targetBillEntityData.GetPropertyValue<long>(erpTargetBillInfo.Entity_Stock + "_Id") == t.OutStockId
                                                                   && targetBillEntityData.GetPropertyValue<long>(erpTargetBillInfo.Entity_StockLoc + "_Id") == t.OutStockLocId
                                                                   && targetBillEntityData.GetPropertyValue<long>(erpTargetBillInfo.Entity_Stock2 + "_Id") == t.InStockId
                                                                   && targetBillEntityData.GetPropertyValue<long>(erpTargetBillInfo.Entity_StockLoc2 + "_Id") == t.InStockLocId
                                                                   && targetBillEntityData.GetPropertyValue<long>(erpTargetBillInfo.Entity_AuxProp + "_Id") == t.AuxPropId
                                                                   && (
                                                                           (string.IsNullOrWhiteSpace(targetBillEntityData.GetPropertyValue<string>(erpTargetBillInfo.Entity_Lot + "_Text"))
                                                                           || targetBillEntityData.GetPropertyValue<string>(erpTargetBillInfo.Entity_Lot + "_Text") == null)
                                                                           ? string.Empty : targetBillEntityData.GetPropertyValue<string>(erpTargetBillInfo.Entity_Lot + "_Text")
                                                                       ) ==
                                                                       (
                                                                           string.IsNullOrWhiteSpace(t.LotText)
                                                                           ? string.Empty : t.LotText
                                                                       )
                                                                   && (
                                                                           (targetBillEntityData.GetPropertyValue<DateTime?>(erpTargetBillInfo.Entity_ProduceDate) == null
                                                                             || !targetBillEntityData.GetPropertyValue<DateTime?>(erpTargetBillInfo.Entity_ProduceDate).HasValue
                                                                             || targetBillEntityData.GetPropertyValue<DateTime?>(erpTargetBillInfo.Entity_ProduceDate) == DateTime.MinValue)
                                                                            ? null : targetBillEntityData.GetPropertyValue<DateTime?>(erpTargetBillInfo.Entity_ProduceDate)
                                                                        ) ==
                                                                        (
                                                                            (t.ProduceDate == null
                                                                              || !t.ProduceDate.HasValue
                                                                              || t.ProduceDate == DateTime.MinValue)
                                                                             ? null : t.ProduceDate
                                                                        )
                                                                    && (
                                                                            (targetBillEntityData.GetPropertyValue<DateTime?>(erpTargetBillInfo.Entity_ExpiryDate) == null
                                                                              || !targetBillEntityData.GetPropertyValue<DateTime?>(erpTargetBillInfo.Entity_ExpiryDate).HasValue
                                                                              || targetBillEntityData.GetPropertyValue<DateTime?>(erpTargetBillInfo.Entity_ExpiryDate) == DateTime.MinValue)
                                                                            ? null : targetBillEntityData.GetPropertyValue<DateTime?>(erpTargetBillInfo.Entity_ExpiryDate)
                                                                        ) ==
                                                                        (
                                                                             (t.ExpiryDate == null
                                                                               || !t.ExpiryDate.HasValue
                                                                               || t.ExpiryDate == DateTime.MinValue)
                                                                              ? null : t.ExpiryDate
                                                                        )
                                                                    && targetBillEntityData.GetPropertyValue<long>(erpTargetBillInfo.Entity_StockStatusId + "_Id") == t.StockStatusId
                                                                    && (
                                                                            (string.IsNullOrWhiteSpace(targetBillEntityData.GetPropertyValue<string>(erpTargetBillInfo.Entity_OwnerTypeId))
                                                                            || targetBillEntityData.GetPropertyValue<string>(erpTargetBillInfo.Entity_OwnerTypeId) == null)
                                                                            ? string.Empty : targetBillEntityData.GetPropertyValue<string>(erpTargetBillInfo.Entity_OwnerTypeId)
                                                                        ) ==
                                                                        (
                                                                            string.IsNullOrWhiteSpace(t.OwnerTypeId)
                                                                            ? string.Empty : t.OwnerTypeId
                                                                        )
                                                                    && targetBillEntityData.GetPropertyValue<long>(erpTargetBillInfo.Entity_OwnerId + "_Id") == t.OwnerId
                                                                    && (
                                                                            (string.IsNullOrWhiteSpace(targetBillEntityData.GetPropertyValue<string>(erpTargetBillInfo.Entity_KeeperTypeId))
                                                                            || targetBillEntityData.GetPropertyValue<string>(erpTargetBillInfo.Entity_KeeperTypeId) == null)
                                                                            ? string.Empty : targetBillEntityData.GetPropertyValue<string>(erpTargetBillInfo.Entity_KeeperTypeId)
                                                                        ) ==
                                                                        (
                                                                            string.IsNullOrWhiteSpace(t.KeeperTypeId)
                                                                            ? string.Empty : t.KeeperTypeId
                                                                        )
                                                                    && targetBillEntityData.GetPropertyValue<long>(erpTargetBillInfo.Entity_KeeperId + "_Id") == t.KeeperId
                                                                    && targetBillEntityData.GetPropertyValue<long>(erpTargetBillInfo.Entity_StockStatusId2 + "_Id") == t.StockStatusId
                                                                    && (
                                                                            (string.IsNullOrWhiteSpace(targetBillEntityData.GetPropertyValue<string>(erpTargetBillInfo.Entity_OwnerTypeId2))
                                                                            || targetBillEntityData.GetPropertyValue<string>(erpTargetBillInfo.Entity_OwnerTypeId2) == null)
                                                                            ? string.Empty : targetBillEntityData.GetPropertyValue<string>(erpTargetBillInfo.Entity_OwnerTypeId2)
                                                                        ) ==
                                                                        (
                                                                            string.IsNullOrWhiteSpace(t.OwnerTypeId)
                                                                            ? string.Empty : t.OwnerTypeId
                                                                        )
                                                                    && targetBillEntityData.GetPropertyValue<long>(erpTargetBillInfo.Entity_OwnerId2 + "_Id") == t.OwnerId
                                                                    && (
                                                                            (string.IsNullOrWhiteSpace(targetBillEntityData.GetPropertyValue<string>(erpTargetBillInfo.Entity_KeeperTypeId2))
                                                                            || targetBillEntityData.GetPropertyValue<string>(erpTargetBillInfo.Entity_KeeperTypeId2) == null)
                                                                            ? string.Empty : targetBillEntityData.GetPropertyValue<string>(erpTargetBillInfo.Entity_KeeperTypeId2)
                                                                        ) ==
                                                                        (
                                                                            string.IsNullOrWhiteSpace(t.KeeperTypeId)
                                                                            ? string.Empty : t.KeeperTypeId
                                                                        )
                                                                    && targetBillEntityData.GetPropertyValue<long>(erpTargetBillInfo.Entity_KeeperId2 + "_Id") == t.KeeperId
                                                                    && targetBillEntityData.GetPropertyValue<long>(erpTargetBillInfo.Entity_BomId + "_Id") == t.BomId
                                                                    && (
                                                                            (string.IsNullOrWhiteSpace(targetBillEntityData.GetPropertyValue<string>(erpTargetBillInfo.Entity_MtoNo))
                                                                            || targetBillEntityData.GetPropertyValue<string>(erpTargetBillInfo.Entity_MtoNo) == null)
                                                                            ? string.Empty : targetBillEntityData.GetPropertyValue<string>(erpTargetBillInfo.Entity_MtoNo)
                                                                        ) ==
                                                                        (
                                                                            string.IsNullOrWhiteSpace(t.MtoNo)
                                                                            ? string.Empty : t.MtoNo
                                                                        )).ToList();

                                            if (matchedSTKInStockRecordEntityList != null && matchedSTKInStockRecordEntityList.Count() > 0)
                                            {
                                                foreach (STKInStockRecordEntity matchedSTKInStockRecordEntity in matchedSTKInStockRecordEntityList)
                                                {
                                                    //内存中更新行信息
                                                    matchedSTKInStockRecordEntity.ERPTargetBillType = erpTargetFormId;

                                                    matchedSTKInStockRecordEntity.ERPTargetBillNo = erpTargetBillNo;

                                                    matchedSTKInStockRecordEntity.ERPTargetBillId = erpTargetBillId;

                                                    matchedSTKInStockRecordEntity.ERPTargetEntryId = targetBillEntryId;
                                                }
                                            }
                                            else
                                            {
                                                throw new KDBusinessException("", "生成ERP单据行出错，请检查后重新尝试！");
                                            }
                                        }
                                    }
                                }
                                else
                                {
                                    throw new KDBusinessException("", "未正常生成ERP单据，请检查后重新尝试！");
                                }
                            }
                        }
                    }
                }

                #endregion

                if (!string.IsNullOrWhiteSpace(errMessage))
                {
                    throw new KDBusinessException("", errMessage);
                }

                List<STKInStockRecordEntity> noERPTargetBillIdEntityList = stkInStockRecord.STKInStockRecordEntityList
                    .Where(t => t.BarcodeType.Equals(BarcodeTypeEnum.物料码, StringComparison.OrdinalIgnoreCase)
                                && t.MaterialId > 0
                                && t.ERPTargetBillId == 0
                                && (
                                      (t.OutStockId > 0
                                        && t.InStockId > 0
                                        && (t.OutStockId != t.InStockId
                                            || t.OutStockLocId != t.InStockLocId))
                                      || (t.OutStockId > 0 && t.InStockId == 0)
                                      || (t.OutStockId == 0 && t.InStockId > 0)
                                    )
                           ).ToList();

                if (noERPTargetBillIdEntityList != null && noERPTargetBillIdEntityList.Count() > 0)
                {
                    List<Barcode> noERPTargetBillMaterialBarcodeList = barcodeService.LoadByIdList(noERPTargetBillIdEntityList.Select(t => t.BarcodeId).ToList());

                    if (noERPTargetBillMaterialBarcodeList != null && noERPTargetBillMaterialBarcodeList.Count() > 0)
                    {
                        throw new KDBusinessException("", string.Format($@"物料条码 ：{string.Join(",", noERPTargetBillMaterialBarcodeList.Select(t => t.Number))} 未正常生成ERP单据，请检查后重新尝试！"));
                    }
                }

                #region 提交更新

                if (updateSqlList != null && updateSqlList.Count() > 0)
                {
                    DBUtils.ExecuteBatch(this.Context, updateSqlList, updateSqlList.Count());
                }

                if (updateParentBarcodeDetailSqlList != null && updateParentBarcodeDetailSqlList.Count() > 0)
                {
                    DBUtils.ExecuteBatch(this.Context, updateParentBarcodeDetailSqlList, updateParentBarcodeDetailSqlList.Count());
                }

                //if (needToSaveNewBarcodeDetailList != null && needToSaveNewBarcodeDetailList.Count() > 0)
                //{
                //    //IOperationResult operationResult = barcodeDetailRepo.SaveAndAudit(needToSaveNewBarcodeDetailList.Select(t => t.DynamicObject).ToArray());
                //    //operationResult.CheckResult();

                //    barcodeDetailRepo.SaveDataOnly(needToSaveNewBarcodeDetailList.Select(t => t.DynamicObject).ToArray());
                //}

                //if (needToBatchCreateBarcodeDetailDtoList != null && needToBatchCreateBarcodeDetailDtoList.Count() > 0)
                //{
                //    BatchCreateHelper<BatchCreateBarcodeDetailDto>.BatchCreateByList(this.Context, TableConstants.MES_BarcodeDetail, needToBatchCreateBarcodeDetailDtoList);
                //}

                //if (barcodeDataDtoList != null && barcodeDataDtoList.Count() > 0)
                //{
                //    barcodeDetailDomainService.MoveBarcodeTransacation(barcodeDataDtoList);
                //}

                //if (lockDataGroupList != null && lockDataGroupList.Count() > 0)
                //{
                //    barcodeDomainService.ClearBarcodeLockInfo(lockDataGroupList);
                //}

                #endregion
            }
        }
    }
}
