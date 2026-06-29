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
using Zd.WMS.PGY.Service.WMS;
using Zd.WMS.PGY.Util;

namespace Zd.WMS.PGY.WMS.App.ServicePlugIn.STKInStockRecordPlugIn
{
    [HotUpdate]
    [Description("采购入库记录 审核插件")]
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
                STKInStockRecord stkInStockRecord = new STKInStockRecord(extendedDataEntity.DataEntity, this.Context);

                if (stkInStockRecord == null || stkInStockRecord.STKInStockRecordEntityList == null || !stkInStockRecord.STKInStockRecordEntityList.Any())
                {
                    this.OperationResult.ValidationErrors.Add(new ValidationErrorInfo("", "1", 0, 0, "0", "明细信息不能为空！", "失败", ErrorLevel.Error));
                }
            }

            if (this.OperationResult.ValidationErrors != null && this.OperationResult.ValidationErrors.Any())
            {
                e.Cancel = true;
            }
        }

        /// <summary>
        /// 处理源单类型为收料通知单的行，生成目标ERP入库单并审核，更新源记录行的目标单信息
        /// </summary>
        /// <param name="stkInStockRecord">采购入库记录</param>
        /// <param name="billTypeService">单据类型服务</param>
        /// <param name="billStatusConfigService">单据状态配置服务</param>
        /// <param name="billTypeDataList">单据类型数据列表</param>
        /// <param name="targetBillList">目标单据列表</param>
        private void ProcessSourceOrders(STKInStockRecord stkInStockRecord, BillTypeService billTypeService, BillStatusConfigService billStatusConfigService, List<BillTypeData> billTypeDataList, List<DynamicObject> targetBillList)
        {
            var recordEntityGroup = stkInStockRecord.STKInStockRecordEntityList
                .Where(t => t.MaterialId > 0
                            && t.OutStockId == 0
                            && !string.IsNullOrWhiteSpace(t.ERPSourceBillType)
                            && (t.ERPSourceBillType.Equals(STKInStockERPSourceBillTypeEnum.收料通知单, StringComparison.OrdinalIgnoreCase))
                            && t.ERPSourceBillId > 0
                            && t.ERPSourceEntryId > 0
                            && string.IsNullOrWhiteSpace(t.ERPTargetBillType)
                            && t.ERPTargetBillId == 0
                            && t.ERPTargetEntryId == 0).ToList()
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

            if (recordEntityGroup != null
                && recordEntityGroup.Count() > 0)
            {
                string erpTargetFormId = FormConstants.STK_InStock;

                ERPBillInfoDto erpTargetBillInfo = new ERPBillInfoDto();
                erpTargetBillInfo.GetInfo(erpTargetFormId);

                foreach (var data in recordEntityGroup)
                {
                    string erpSourceBillType = data.GbyData.ERPSourceBillType;
                    long erpSourceBillId = data.GbyData.ERPSourceBillId;
                    string ownerTypeId = data.GbyData.OwnerTypeId;
                    long ownerId = data.GbyData.OwnerId;

                    //取当前ERP源单类型 + ERP源单内码下所有行的数据
                    List<STKInStockRecordEntity> needOperateList = stkInStockRecord.STKInStockRecordEntityList
                        .Where(t => t.MaterialId > 0
                                    && t.OutStockId == 0
                                    && t.ERPSourceBillType.Equals(erpSourceBillType, StringComparison.OrdinalIgnoreCase)
                                    && t.ERPSourceBillId == erpSourceBillId
                                    && t.ERPSourceEntryId > 0
                                    && string.IsNullOrWhiteSpace(t.ERPTargetBillType)
                                    && t.ERPTargetBillId == 0
                                    && t.ERPTargetEntryId == 0
                                    && t.OwnerTypeId.Equals(ownerTypeId, StringComparison.OrdinalIgnoreCase)
                                    && t.OwnerId == ownerId).ToList()
                        .OrderBy(t => t.Id).ToList();

                    if (needOperateList != null && needOperateList.Count() > 0)
                    {
                        List<MESToERPBillSetDto> mesToERPBillSetDtoList = new List<MESToERPBillSetDto>();

                        //生成目标单，并自动审核
                        if ( erpSourceBillType.Equals(STKInStockERPSourceBillTypeEnum.收料通知单, StringComparison.OrdinalIgnoreCase))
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

                            var needOperateGroupList = needOperateList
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

                            needOperateGroupList.ForEach(t =>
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

                                targetBillList.Add(billView.Model.DataObject);
                            }
                        }
                    }
                }
                if (targetBillList != null && targetBillList.Count() > 0)
                {
                    IOperationResult erpTargetBillResult = billStatusConfigService.DoBillOperationByConfig(0, 0, erpTargetFormId, targetBillList);
                    erpTargetBillResult.CheckResult();

                    List<DynamicObject> targetList = erpTargetBillResult.SuccessDataEnity.Select(t => t).ToList();

                    //根据生成的目标单，更新记录单据体行的目标单信息
                    if (targetList != null && targetList.Count() > 0)
                    {
                        foreach (DynamicObject erpTarget in targetList)
                        {
                            long erpTargetBillId = erpTarget.GetPropertyValue<long>("Id");
                            string erpTargetBillNo = erpTarget.GetPropertyValue<string>(erpTargetBillInfo.Entity_BillNo);

                            List<DynamicObject> targetBillEntityDatas = erpTarget.GetPropertyValue<DynamicObjectCollection>(erpTargetBillInfo.Entity_Entry).ToList();

                            foreach (DynamicObject targetBillEntityData in targetBillEntityDatas)
                            {
                                long targetBillEntryId = targetBillEntityData.GetPropertyValue<long>("ID");
                                string targetBillEntityDataERPSourceBillType = targetBillEntityData.GetPropertyValue<string>("SRCBILLTYPEID");

                                //取单据体下关联关系的单据体
                                DynamicObjectCollection targetBillEntityLinkDatas = targetBillEntityData.GetPropertyValue<DynamicObjectCollection>("FInStockEntry_Link");

                                if (!string.IsNullOrWhiteSpace(targetBillEntityDataERPSourceBillType) && targetBillEntityLinkDatas != null && targetBillEntityLinkDatas.Count() > 0)
                                {
                                    foreach (DynamicObject targetBillEntityLinkData in targetBillEntityLinkDatas)
                                    {
                                        long sourceBillId = targetBillEntityLinkData.GetPropertyValue<long>("SBillId");
                                        long sourceEntryId = targetBillEntityLinkData.GetPropertyValue<long>("SId");

                                        List<STKInStockRecordEntity> matchedEntityList = stkInStockRecord.STKInStockRecordEntityList
                                            .Where(t => t.MaterialId > 0
                                                        && t.OutStockId == 0
                                                        && !string.IsNullOrWhiteSpace(t.ERPSourceBillType)
                                                        && t.ERPSourceBillType.Equals(targetBillEntityDataERPSourceBillType, StringComparison.OrdinalIgnoreCase)
                                                        && t.ERPSourceBillId == sourceBillId
                                                        && t.ERPSourceEntryId == sourceEntryId
                                                        && string.IsNullOrWhiteSpace(t.ERPTargetBillType)
                                                        && t.ERPTargetBillId == 0
                                                        && t.ERPTargetEntryId == 0).ToList();

                                        if (matchedEntityList != null && matchedEntityList.Count() > 0)
                                        {
                                            foreach (STKInStockRecordEntity matchedEntity in matchedEntityList)
                                            {
                                                //更新行信息
                                                matchedEntity.ERPTargetBillType = erpTargetFormId;
                                                matchedEntity.ERPTargetBillNo = erpTargetBillNo;
                                                matchedEntity.ERPTargetBillId = erpTargetBillId;
                                                matchedEntity.ERPTargetEntryId = targetBillEntryId;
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
        }


        /// <summary>
        /// 结束操作事务，生成ERP入库单并更新条码及目标单信息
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
                List<BarcodeDataDto> barcodeDataDtoList = new List<BarcodeDataDto>();
                Dictionary<long, Barcode> barcodeCache = new Dictionary<long, Barcode>();

                List<DynamicObject> targetBillList = new List<DynamicObject>();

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

                // 处理源单类型是 采购订单/收料通知单 的 数据行
                ProcessSourceOrders(stkInStockRecord, billTypeService, billStatusConfigService, billTypeDataList, targetBillList);

                #region 更新条码数量及状态、目标单信息

                List<STKInStockRecordEntity> stkInStockRecordEntityList = stkInStockRecord.STKInStockRecordEntityList.OrderBy(t => t.Seq).ToList();

                List<long> barcodeIdList = stkInStockRecordEntityList?.Where(t => t.BarcodeId > 0).Select(t => t.BarcodeId).Distinct().ToList();
                if (barcodeIdList != null && barcodeIdList.Count > 0)
                {
                    List<Barcode> barcodeList = barcodeService.LoadByIdList(barcodeIdList);
                    if (barcodeList != null)
                    {
                        foreach (Barcode barcode in barcodeList)
                        {
                            barcodeCache[barcode.Id] = barcode;
                        }
                    }
                }

                if (stkInStockRecordEntityList != null && stkInStockRecordEntityList.Count() > 0)
                {
                    foreach (STKInStockRecordEntity stkInStockRecordEntity in stkInStockRecordEntityList)
                    {
                        if (stkInStockRecordEntity.ERPTargetBillId > 0)
                        {
                            updateSqlList.Add(string.Format($@"/*dialect*/ 
UPDATE 
    {TableConstants.WMS_STKInStockEntry} 
SET 
    FERPTARGETBILLTYPE = '{stkInStockRecordEntity.ERPTargetBillType}' , 
    FERPTARGETBILLNO = '{stkInStockRecordEntity.ERPTargetBillNo}' , 
    FERPTARGETBILLID = {stkInStockRecordEntity.ERPTargetBillId} , 
    FERPTARGETENTRYID = {stkInStockRecordEntity.ERPTargetEntryId} 
WHERE 
    FID = {stkInStockRecord.Id} 
    AND FENTRYID = {stkInStockRecordEntity.Id} ;"));
                        }

                        if (stkInStockRecordEntity.BarcodeId > 0 && barcodeCache.TryGetValue(stkInStockRecordEntity.BarcodeId, out Barcode barcode))
                        {
                            barcode.Status = BarcodeStatusEnum.入库;
                            barcode.Qty = stkInStockRecordEntity.Qty;
                            barcode.InStockQty = stkInStockRecordEntity.Qty;
                            barcode.InventoryQty = stkInStockRecordEntity.Qty;

                            BarcodeEntity barcodeEntity = barcode.CreateBarcodeEntity();
                            barcodeEntity.Seq = (barcode.BarcodeEntityList.Count > 0 ? barcode.BarcodeEntityList.Max(p => p.Seq) : 0) + 1;
                            barcodeEntity.InOutStockBill = BarcodeERPSourceBillTypeEnum.采购入库单;
                            barcodeEntity.OperateTime = DateTime.Now;
                            barcodeEntity.BillNo = stkInStockRecord.BillNo;
                            barcodeEntity.InOrgId = stkInStockRecord.OrgId;
                            barcodeEntity.OutOrgId = stkInStockRecord.OrgId;
                            barcodeEntity.Qty = stkInStockRecordEntity.Qty;

                            barcode.BarcodeEntityList.Add(barcodeEntity);
                        }
                    }
                }
                #endregion

                if (!string.IsNullOrWhiteSpace(errMessage))
                {
                    throw new KDBusinessException("", errMessage);
                }

                List<STKInStockRecordEntity> noTargetList = stkInStockRecord.STKInStockRecordEntityList
                    .Where(t => t.MaterialId > 0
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

                if (noTargetList != null && noTargetList.Count() > 0)
                {
                    List<Barcode> noTargetBarcodeList = barcodeService.LoadByIdList(noTargetList.Select(t => t.BarcodeId).ToList());

                    if (noTargetBarcodeList != null && noTargetBarcodeList.Count() > 0)
                    {
                        throw new KDBusinessException("", string.Format($@"条码 ：{string.Join(",", noTargetBarcodeList.Select(t => t.Number))} 未正常生成ERP单据，请检查后重新尝试！"));
                    }
                }

                #region 提交更新

                if (updateSqlList != null && updateSqlList.Count() > 0)
                {
                    DBUtils.ExecuteBatch(this.Context, updateSqlList, updateSqlList.Count());
                }

                if (barcodeCache.Count > 0)
                {
                    barcodeService.SaveDataOnly(barcodeCache.Values.Select(p => p.DynamicObject).ToArray());
                }

                #endregion
            }
        }
    }
}
