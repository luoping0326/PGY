using Kingdee.BOS;
using Kingdee.BOS.App;
using Kingdee.BOS.Core.DynamicForm;
using Kingdee.BOS.Core.DynamicForm.PlugIn;
using Kingdee.BOS.Core.DynamicForm.PlugIn.Args;
using Kingdee.BOS.Orm.DataEntity;
using Kingdee.BOS.ServiceHelper;
using Kingdee.BOS.Util;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using Zd.WMS.PGY.Core;
using Zd.WMS.PGY.Model.WMS;
using Zd.WMS.PGY.Service.WMS;
using Zd.WMS.PGY.Util;

namespace Zd.WMS.PGY.WMS.Business.PlugIn
{
    [HotUpdate]
    [Description("生产退料申请合并生成条码 动态表单插件")]
    public class ReturnAppByMergeEdit : AbstractDynamicFormPlugIn
    {
        private const string EntryEntityKey = "FEntity";

        public override void AfterBindData(EventArgs e)
        {
            List<DynamicObject> entryRowList = this.Model.OpenParameter.GetCustomParameter("entryRowList") as List<DynamicObject>;
            if (entryRowList == null || entryRowList.Count == 0) return;

            long billId = (long)this.Model.OpenParameter.GetCustomParameter("billId");
            BarcodeService barcodeService = new BarcodeService(this.Context);

            foreach (DynamicObject entryRow in entryRowList)
            {
                long entryId = entryRow.GetPropertyValue<long>("ID");
                long materialId = entryRow.GetPropertyValue<long>("MaterialId_Id");
                if (materialId <= 0) continue;

                long unitId = entryRow.GetPropertyValue<long>("UnitId_Id");
                long auxPropId = entryRow.GetPropertyValue<long>("AuxPropId_Id");
                string lotText = entryRow.GetPropertyValue<string>("Lot_Text") ?? "";
                long stockId = entryRow.GetPropertyValue<long>("StockId_Id");
                long stockLocId = entryRow.GetPropertyValue<long>("StockLocId_Id");
                string ownerTypeId = entryRow.GetPropertyValue<string>("OwnerTypeId") ?? "";
                long ownerId = entryRow.GetPropertyValue<long>("OwnerId_Id");
                string keeperTypeId = entryRow.GetPropertyValue<string>("KeeperTypeId") ?? "";
                long keeperId = entryRow.GetPropertyValue<long>("KeeperId_Id");
                decimal mustQty = entryRow.GetPropertyValue<decimal>("MustQty");

                List<Barcode> existingBarcodes = barcodeService.LoadListBySource(
                    FormConstants.WMS_PRDReturnApp, billId, new List<long> { entryId }, null);
                decimal sumExistingQty = existingBarcodes != null ? existingBarcodes.Sum(t => t.OrgQty) : 0;
                decimal canCreateQty = mustQty - sumExistingQty;
                if (canCreateQty <= 0) continue;

                int rowIndex = this.View.Model.GetEntryRowCount(EntryEntityKey);
                this.View.Model.CreateNewEntryRow(EntryEntityKey);
                this.View.Model.SetValue("FMaterialId", materialId, rowIndex);
                this.View.Model.SetValue("FUnitId", unitId, rowIndex);
                this.View.Model.SetValue("FLotText", lotText, rowIndex);
                this.View.Model.SetValue("FAuxPropId", auxPropId, rowIndex);
                this.View.Model.SetValue("FStockId", stockId, rowIndex);
                this.View.Model.SetValue("FStockLocId", stockLocId, rowIndex);
                this.View.Model.SetValue("FOwnerTypeId", ownerTypeId, rowIndex);
                this.View.Model.SetValue("FOwnerId", ownerId, rowIndex);
                this.View.Model.SetValue("FKeeperTypeId", keeperTypeId, rowIndex);
                this.View.Model.SetValue("FKeeperId", keeperId, rowIndex);
                this.View.Model.SetValue("FEntryId", entryId, rowIndex);
                this.View.Model.SetValue("FCanCreateBarcodeQty", canCreateQty, rowIndex);
                this.View.Model.SetValue("FQty", canCreateQty, rowIndex);
            }

            this.View.Model.SetValue("FEachQty", 1);
        }

        public override void ButtonClick(ButtonClickEventArgs e)
        {
            if (e.Key.Equals("FConfirm", StringComparison.OrdinalIgnoreCase))
            {
                ExecuteConfirm();
            }
            else if (e.Key.Equals("FCancel", StringComparison.OrdinalIgnoreCase))
            {
                this.View.Close();
            }
        }

        private void ExecuteConfirm()
        {
            long orgId = (long)this.Model.OpenParameter.GetCustomParameter("orgId");
            long billId = (long)this.Model.OpenParameter.GetCustomParameter("billId");
            string billNo = (string)this.Model.OpenParameter.GetCustomParameter("billNo");

            decimal headerEachQty = this.View.Model.DataObject.GetPropertyValue<decimal>("FEachQty");
            if (headerEachQty <= 0)
            {
                this.View.ShowErrMessage("条码规格（数量/条码）不能小于等于0！");
                return;
            }

            int rowCount = this.View.Model.GetEntryRowCount(EntryEntityKey);
            if (rowCount <= 0)
            {
                this.View.ShowMessage("无可生成的条码数据！");
                return;
            }

            BarcodeService barcodeService = new BarcodeService(this.Context);
            List<DynamicObject> allNewBarcodes = new List<DynamicObject>();

            for (int rowIndex = 0; rowIndex < rowCount; rowIndex++)
            {
                long materialId = this.View.Model.GetValue("FMaterialId", rowIndex) as long? ?? 0;
                if (materialId <= 0) continue;

                long unitId = this.View.Model.GetValue("FUnitId", rowIndex) as long? ?? 0;
                long auxPropId = this.View.Model.GetValue("FAuxPropId", rowIndex) as long? ?? 0;
                string lotText = this.View.Model.GetValue("FLotText", rowIndex)?.ToString() ?? "";
                long stockId = this.View.Model.GetValue("FStockId", rowIndex) as long? ?? 0;
                long stockLocId = this.View.Model.GetValue("FStockLocId", rowIndex) as long? ?? 0;
                string ownerTypeId = this.View.Model.GetValue("FOwnerTypeId", rowIndex)?.ToString() ?? "";
                long ownerId = this.View.Model.GetValue("FOwnerId", rowIndex) as long? ?? 0;
                string keeperTypeId = this.View.Model.GetValue("FKeeperTypeId", rowIndex)?.ToString() ?? "";
                long keeperId = this.View.Model.GetValue("FKeeperId", rowIndex) as long? ?? 0;
                long entryId = this.View.Model.GetValue("FEntryId", rowIndex) as long? ?? 0;
                decimal canCreateQty = this.View.Model.GetValue("FCanCreateBarcodeQty", rowIndex) as decimal? ?? 0;
                decimal qty = this.View.Model.GetValue("FQty", rowIndex) as decimal? ?? 0;

                if (qty <= 0) continue;

                int barcodeCount = Convert.ToInt32(Math.Ceiling(qty / headerEachQty));
                if (barcodeCount <= 0) continue;
                if (barcodeCount > 10000)
                {
                    this.View.ShowErrMessage("单次生成条码数量不能超过10000个！");
                    return;
                }

                List<long> barcodeIdList = DBServiceHelper.GetSequenceInt64(
                    this.Context, TableConstants.BaseData_SeedTable, barcodeCount).ToList();

                for (int i = 0; i < barcodeCount; i++)
                {
                    Barcode newBarcode = barcodeService.CreateBarcode();
                    newBarcode.Id = barcodeIdList[i];
                    newBarcode.Number = string.Empty;
                    newBarcode.CreateOrgId = orgId;
                    newBarcode.UseOrgId = orgId;
                    newBarcode.CurOrgId = orgId;
                    newBarcode.MaterialId = materialId;
                    newBarcode.UnitId = unitId;
                    newBarcode.AuxPropId = auxPropId;
                    newBarcode.LotText = lotText;
                    newBarcode.StockId = stockId;
                    newBarcode.StockLocId = stockLocId;
                    newBarcode.OwnerTypeId = ownerTypeId;
                    newBarcode.OwnerId = ownerId;
                    newBarcode.KeeperTypeId = keeperTypeId;
                    newBarcode.KeeperId = keeperId;

                    decimal currQty = (i < barcodeCount - 1)
                        ? headerEachQty
                        : (qty - headerEachQty * (barcodeCount - 1));
                    newBarcode.OrgQty = currQty;
                    newBarcode.Qty = currQty;
                    newBarcode.InventoryQty = 0;
                    newBarcode.InStockQty = 0;
                    newBarcode.InStockAuxQty = 0;
                    newBarcode.OutStockQty = 0;
                    newBarcode.ReturnQty = 0;
                    newBarcode.Status = BarcodeStatusEnum.生成;
                    newBarcode.SourceBillId = billId;
                    newBarcode.SourceBillEntryId = entryId;
                    newBarcode.SourceBillType = FormConstants.WMS_PRDReturnApp;
                    newBarcode.SourceBillNo = billNo;
                    newBarcode.DocumentStatus = DocumentStatusEnum.已审核;
                    newBarcode.ForbidStatus = ForbidStatusEnum.否;
                    newBarcode.CreatorId = this.Context.UserId;
                    newBarcode.CreateDate = DateTime.Now;
                    newBarcode.ModifierId = this.Context.UserId;
                    newBarcode.ModifyDate = DateTime.Now;
                    newBarcode.ApproverId = this.Context.UserId;
                    newBarcode.ApproveDate = DateTime.Now;

                    allNewBarcodes.Add(newBarcode.DynamicObject);
                }
            }

            if (allNewBarcodes.Count <= 0)
            {
                this.View.ShowMessage("无可生成的条码数据！");
                return;
            }

            List<string> barcodeNumbers = BusinessDataServiceHelper.BatchGetBillNo(
                this.Context, barcodeService.BusinessInfo, allNewBarcodes.ToArray()).ToList();
            for (int i = 0; i < allNewBarcodes.Count; i++)
            {
                allNewBarcodes[i].SetPropertyValue("Number", barcodeNumbers[i]);
            }

            this.View.ReturnToParentWindow(new FormResult(allNewBarcodes));
            this.View.Close();
        }
    }
}
