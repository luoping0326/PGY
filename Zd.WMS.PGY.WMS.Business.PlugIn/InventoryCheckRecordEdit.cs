using Kingdee.BOS;
using Kingdee.BOS.Core.Bill;
using Kingdee.BOS.Core.Bill.PlugIn;
using Kingdee.BOS.Core.DependencyRules;
using Kingdee.BOS.Core.DynamicForm;
using Kingdee.BOS.Core.DynamicForm.PlugIn.Args;
using Kingdee.BOS.Core.DynamicForm.PlugIn.ControlModel;
using Kingdee.BOS.Orm.DataEntity;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using Zd.WMS.PGY.Core;
using Zd.WMS.PGY.Dto;
using Zd.WMS.PGY.Model.WMS;
using Zd.WMS.PGY.Service.Base;
using Zd.WMS.PGY.Util;

namespace Zd.WMS.PGY.WMS.Business.PlugIn
{
    [Description("物料盘点记录 表单插件")]
    public class InventoryCheckRecordEdit : AbstractBillPlugIn
    {
        /// <summary>
        /// 单据数据绑定后，禁用已扫码盘点的条码行，控制生成盘盈/盘亏按钮状态
        /// </summary>
        public override void AfterBindData(EventArgs e)
        {
            base.AfterBindData(e);

            // 获取当前单据的盘点记录模型
            InventoryCheckRecord inventoryCheckRecord = new InventoryCheckRecord(this.Model.DataObject, this.Context);

            // 遍历条码明细，已扫码盘点的行设置为不可编辑
            if (inventoryCheckRecord.InventoryCheckRecordEntityList != null && inventoryCheckRecord.InventoryCheckRecordEntityList.Count() > 0)
            {
                foreach (InventoryCheckRecordEntity entity in inventoryCheckRecord.InventoryCheckRecordEntityList)
                {
                    if (entity.IsBarcodeCheck)
                    {
                        // 根据分录序号禁用对应控件
                        this.View.GetControl(entity.Seq.ToString()).Enabled = false;
                    }
                }
            }

            // 控制物料明细工具栏按钮状态
            bool hasMaterialEntity = inventoryCheckRecord.InventoryCheckRecordMaterialEntityList != null
                                     && inventoryCheckRecord.InventoryCheckRecordMaterialEntityList.Count() > 0;
            this.View.GetBarItem("FMaterialEntity", "tb_CreateSTK_StockCountGain").Enabled = hasMaterialEntity;
            this.View.GetBarItem("FMaterialEntity", "tb_CreateSTK_StockCountLoss").Enabled = hasMaterialEntity;
        }

        /// <summary>
        /// 工具栏按钮点击事件：生成盘盈单 / 生成盘亏单
        /// </summary>
        public override void AfterEntryBarItemClick(AfterBarItemClickEventArgs e)
        {
            InventoryCheckRecord inventoryCheckRecord = new InventoryCheckRecord(this.Model.DataObject, this.Context);

            if (e.BarItemKey.Equals("tb_CreateSTK_StockCountGain", StringComparison.OrdinalIgnoreCase))
            {
                this.CreateERPBill(inventoryCheckRecord, FormConstants.STK_StockCountGain);
            }

            if (e.BarItemKey.Equals("tb_CreateSTK_StockCountLoss", StringComparison.OrdinalIgnoreCase))
            {
                this.CreateERPBill(inventoryCheckRecord, FormConstants.STK_StockCountLoss);
            }
        }

        /// <summary>
        /// 生成 ERP 盘盈单/盘亏单（参照参考项目直接调用 BaseService 的方式）
        /// </summary>
        private void CreateERPBill(InventoryCheckRecord inventoryCheckRecord, string erpTargetFormId)
        {
            if (inventoryCheckRecord.InventoryCheckRecordMaterialEntityList == null
                || inventoryCheckRecord.InventoryCheckRecordMaterialEntityList.Count() == 0)
            {
                this.View.ShowErrMessage("物料明细无数据，无法生成！");
                return;
            }

            bool isGain = erpTargetFormId.Equals(FormConstants.STK_StockCountGain, StringComparison.OrdinalIgnoreCase);
            string billName = isGain ? "盘盈单" : "盘亏单";

            // 过滤可生成的行：盘盈需要 GeneralCheckQty > 0 且未生成过，盘亏同理
            List<InventoryCheckRecordMaterialEntity> canCreateList = inventoryCheckRecord.InventoryCheckRecordMaterialEntityList
                .Where(p => p.GeneralCheckQty > 0
                         && (isGain ? p.ERPStockCountGainId <= 0 : p.ERPStockCountLossId <= 0)).ToList();

            if (canCreateList == null || canCreateList.Count() == 0)
            {
                this.View.ShowErrMessage($"无可生成{billName}的物料行（需实盘数量 > 0 且未生成过{billName}）！");
                return;
            }

            // 按货主分组，每组生成一张单据
            var groupByOwner = canCreateList
                .GroupBy(p => new { p.OwnerTypeId, p.OwnerId })
                .ToList();

            foreach (var ownerGroup in groupByOwner)
            {
                string ownerTypeId = ownerGroup.Key.OwnerTypeId;
                long ownerId = ownerGroup.Key.OwnerId;
                List<InventoryCheckRecordMaterialEntity> matchedList = ownerGroup.ToList();

                // === 1. 构造 MESToERPBillSetDto 列表 ===
                List<MESToERPBillSetDto> dtoList = new List<MESToERPBillSetDto>();
                var grouped = matchedList
                    .GroupBy(p => new
                    {
                        p.MaterialId, p.UnitId, p.LotText,
                        p.StockId, p.StockLocId,
                        p.OwnerTypeId, p.OwnerId,
                        p.KeeperTypeId, p.KeeperId
                    })
                    .Select(g => new { Key = g.Key, SumQty = g.Sum(p => p.GeneralCheckQty) })
                    .ToList();

                foreach (var item in grouped)
                {
                    dtoList.Add(new MESToERPBillSetDto
                    {
                        ERPTargetBillFormId = erpTargetFormId,
                        MaterialId = item.Key.MaterialId,
                        UnitId = item.Key.UnitId,
                        LotText = item.Key.LotText ?? string.Empty,
                        StockId = item.Key.StockId,
                        StockLocId = item.Key.StockLocId,
                        OwnerTypeId = item.Key.OwnerTypeId ?? string.Empty,
                        OwnerId = item.Key.OwnerId,
                        KeeperTypeId = item.Key.KeeperTypeId ?? string.Empty,
                        KeeperId = item.Key.KeeperId,
                        MustQty = item.SumQty,
                        Qty = item.SumQty
                    });
                }

                // === 2. 创建目标单据 billView 并填充数据 ===
                ERPBillInfoDto billInfo = new ERPBillInfoDto();
                billInfo.GetInfo(erpTargetFormId);

                IBillView billView = BillViewHelper.CreateBillView(this.Context, erpTargetFormId);

                if (inventoryCheckRecord.OrgId > 0)
                {
                    billView.Model.SetItemValueByID(billInfo.ID_Org, inventoryCheckRecord.OrgId, 0);
                    billView.InvokeFieldUpdateService(billInfo.ID_Org, 0);
                    billView.RuleContainer.RaiseDataChanged(billInfo.ID_Org, billView.Model.DataObject, new BOSActionExecuteContext(billView));
                }

                if (!string.IsNullOrWhiteSpace(ownerTypeId))
                {
                    billView.Model.SetValue("FOwnerTypeIdHead", ownerTypeId, 0);
                    billView.InvokeFieldUpdateService("FOwnerTypeIdHead", 0);
                    billView.RuleContainer.RaiseDataChanged("FOwnerTypeIdHead", billView.Model.DataObject, new BOSActionExecuteContext(billView));
                }

                if (ownerId > 0)
                {
                    billView.Model.SetItemValueByID("FOwnerIdHead", ownerId, 0);
                    billView.InvokeFieldUpdateService("FOwnerIdHead", 0);
                    billView.RuleContainer.RaiseDataChanged("FOwnerIdHead", billView.Model.DataObject, new BOSActionExecuteContext(billView));
                }

                MESToERPBillSet mesToERPBillSet = new MESToERPBillSet(this.Context);
                billView = mesToERPBillSet.StockCountSetByDtoList(billView, billInfo, dtoList);

                if (billView == null
                    || billView.Model.DataObject.GetPropertyValue<DynamicObjectCollection>(billInfo.Entity_Entry) == null
                    || billView.Model.DataObject.GetPropertyValue<DynamicObjectCollection>(billInfo.Entity_Entry).Count() == 0)
                {
                    this.View.ShowErrMessage("未正常生成ERP单据，请检查后重新尝试！");
                    return;
                }

                // === 3. 直接调用 BaseService 保存并审核（参照参考项目直接调用 SaveAndAudit） ===
                BaseService erpService = new BaseService(this.Context, erpTargetFormId);

                IOperationResult saveOperation = erpService.SaveAndAudit(billView.Model.DataObject);

                if (saveOperation == null || !saveOperation.OperateResult())
                {
                    this.View.ShowErrMessage(saveOperation == null ? $"保存{billName}失败！" : saveOperation.ErrorMessage());
                    return;
                }

                long erpTargetBillId = saveOperation.SuccessDataEnity.FirstOrDefault().GetPropertyValue<long>("ID");
                string erpTargetBillNo = saveOperation.SuccessDataEnity.FirstOrDefault().GetPropertyValue<string>("BillNo");

                // === 4. 更新物料明细行信息 ===
                DynamicObjectCollection entryDatas = billView.Model.DataObject.GetPropertyValue<DynamicObjectCollection>(billInfo.Entity_Entry);

                foreach (InventoryCheckRecordMaterialEntity materialEntity in matchedList)
                {
                    if (isGain)
                    {
                        materialEntity.ERPStockCountGainId = erpTargetBillId;
                        materialEntity.ERPStockCountGainBillNo = erpTargetBillNo;

                        if (entryDatas != null)
                        {
                            DynamicObject matchedEntry = entryDatas.FirstOrDefault(row =>
                                row.GetPropertyValue<long>("MaterialId_Id") == materialEntity.MaterialId
                                && row.GetPropertyValue<long>("StockId_Id") == materialEntity.StockId
                                && row.GetPropertyValue<long>("StockLocId_Id") == materialEntity.StockLocId
                                && row.GetPropertyValue<long>("UnitID_Id") == materialEntity.UnitId);
                            if (matchedEntry != null)
                            {
                                materialEntity.ERPStockCountGainEntryId = matchedEntry.GetPropertyValue<long>("ID");
                            }
                        }
                    }
                    else
                    {
                        materialEntity.ERPStockCountLossId = erpTargetBillId;
                        materialEntity.ERPStockCountLossBillNo = erpTargetBillNo;

                        if (entryDatas != null)
                        {
                            DynamicObject matchedEntry = entryDatas.FirstOrDefault(row =>
                                row.GetPropertyValue<long>("MaterialId_Id") == materialEntity.MaterialId
                                && row.GetPropertyValue<long>("StockId_Id") == materialEntity.StockId
                                && row.GetPropertyValue<long>("StockLocId_Id") == materialEntity.StockLocId
                                && row.GetPropertyValue<long>("UnitID_Id") == materialEntity.UnitId);
                            if (matchedEntry != null)
                            {
                                materialEntity.ERPStockCountLossEntryId = matchedEntry.GetPropertyValue<long>("ID");
                            }
                        }
                    }
                }

                // 保存盘点记录（仅保存数据，不改变工作流状态）
                BaseService inventoryService = new BaseService(this.Context, FormConstants.WMS_InventoryCheck);
                inventoryService.SaveDataOnly(inventoryCheckRecord.DynamicObject);

                this.View.ShowMessage(string.Format("生成{0}成功，单号：{1}！", billName, erpTargetBillNo));
            }

            this.View.UpdateView("FMaterialEntity");
        }
    }
}
