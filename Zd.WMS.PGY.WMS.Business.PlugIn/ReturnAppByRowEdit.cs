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

namespace Zd.WMS.PGY.WMS.Business.PlugIn
{
    [HotUpdate]
    [Description("生产退料申请按行生成条码 动态表单插件")]
    public class ReturnAppByRowEdit : AbstractDynamicFormPlugIn
    {
        public override void AfterBindData(EventArgs e)
        {
            PRDReturnAppEntity entryRow = this.Model.OpenParameter.GetCustomParameter("entryRow") as PRDReturnAppEntity;
            if (entryRow == null) return;

            decimal canCreateQty = entryRow.CanCreateBarcodeQty;

            this.View.Model.SetValue("FMaterialId", entryRow.MaterialId);
            this.View.Model.SetValue("FUnitId", entryRow.UnitId);
            this.View.Model.SetValue("FLotText", entryRow.LotText ?? "");
            this.View.Model.SetValue("FAuxPropId", entryRow.AuxPropId);
            this.View.Model.SetValue("FStockId", entryRow.StockId);
            this.View.Model.SetValue("FStockLocId", entryRow.StockLocId);
            this.View.Model.SetValue("FOwnerTypeId", entryRow.OwnerTypeId ?? "");
            this.View.Model.SetValue("FOwnerId", entryRow.OwnerId);
            this.View.Model.SetValue("FKeeperTypeId", entryRow.KeeperTypeId ?? "");
            this.View.Model.SetValue("FKeeperId", entryRow.KeeperId);
            this.View.Model.SetValue("FQty", canCreateQty);
            this.View.Model.SetValue("FEachQty", canCreateQty);
            this.View.Model.SetValue("FCanCreateBarcodeQty", canCreateQty);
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
            PRDReturnAppEntity entryRow = this.Model.OpenParameter.GetCustomParameter("entryRow") as PRDReturnAppEntity;
            if (entryRow == null) return;

            decimal qty = Convert.ToDecimal(this.View.Model.DataObject["FQty"]);
            decimal eachQty = Convert.ToDecimal(this.View.Model.DataObject["FEachQty"]);

            if (eachQty <= 0)
            {
                this.View.ShowErrMessage("条码规格（数量/条码）不能小于等于0！");
                return;
            }

            if (qty <= 0)
            {
                this.View.ShowErrMessage("生成数量不能小于等于0！");
                return;
            }

            BarcodeService barcodeService = new BarcodeService(this.Context);

            int barcodeCount = Convert.ToInt32(Math.Ceiling(qty / eachQty));
            if (barcodeCount <= 0)
            {
                this.View.ShowMessage("无可生成的条码数据！");
                return;
            }

            List<long> barcodeIdList = DBServiceHelper.GetSequenceInt64(
                this.Context, TableConstants.BaseData_SeedTable, barcodeCount).ToList();

            List<DynamicObject> newBarcodes = new List<DynamicObject>();

            for (int i = 0; i < barcodeCount; i++)
            {
                Barcode newBarcode = barcodeService.CreateBarcode();
                newBarcode.Id = barcodeIdList[i];
                newBarcode.Number = string.Empty;
                newBarcode.CreateOrgId = orgId;
                newBarcode.UseOrgId = orgId;
                newBarcode.CurOrgId = orgId;
                newBarcode.MaterialId = entryRow.MaterialId;
                newBarcode.UnitId = entryRow.UnitId;
                newBarcode.AuxPropId = entryRow.AuxPropId;
                newBarcode.LotText = entryRow.LotText ?? "";
                newBarcode.StockId = entryRow.StockId;
                newBarcode.StockLocId = entryRow.StockLocId;
                newBarcode.OwnerTypeId = entryRow.OwnerTypeId ?? "";
                newBarcode.OwnerId = entryRow.OwnerId;
                newBarcode.KeeperTypeId = entryRow.KeeperTypeId ?? "";
                newBarcode.KeeperId = entryRow.KeeperId;

                decimal currQty = (i < barcodeCount - 1)
                    ? eachQty
                    : (qty - eachQty * (barcodeCount - 1));
                newBarcode.OrgQty = currQty;
                newBarcode.Qty = currQty;
                newBarcode.InventoryQty = 0;
                newBarcode.InStockQty = 0;
                newBarcode.InStockAuxQty = 0;
                newBarcode.OutStockQty = 0;
                newBarcode.ReturnQty = 0;
                newBarcode.Status = BarcodeStatusEnum.生成;
                newBarcode.SourceBillId = billId;
                newBarcode.SourceBillEntryId = entryRow.Id;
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

                newBarcodes.Add(newBarcode.DynamicObject);
            }

            List<string> barcodeNumbers = BusinessDataServiceHelper.BatchGetBillNo(
                this.Context, barcodeService.BusinessInfo, newBarcodes.ToArray()).ToList();
            for (int i = 0; i < newBarcodes.Count; i++)
            {
                newBarcodes[i]["Number"] = barcodeNumbers[i];
            }

            this.View.ReturnToParentWindow(new FormResult(newBarcodes));
            this.View.Close();
        }
    }
}
