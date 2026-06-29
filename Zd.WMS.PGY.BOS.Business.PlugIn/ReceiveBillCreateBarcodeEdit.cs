using Kingdee.BOS.App;
using Kingdee.BOS.Contracts;
using Kingdee.BOS.Core.Bill.PlugIn;
using Kingdee.BOS.Core.CommonFilter.ConditionVariableAnalysis;
using Kingdee.BOS.Core.DynamicForm;
using Kingdee.BOS.Core.DynamicForm.PlugIn;
using Kingdee.BOS.Core.DynamicForm.PlugIn.Args;
using Kingdee.BOS.Core.List;
using Kingdee.BOS.Core.Metadata.EntityElement;
using Kingdee.BOS.Orm.DataEntity;
using Kingdee.BOS.ServiceHelper;
using Kingdee.BOS.ServiceHelper.BillCodeRule;
using Kingdee.BOS.Util;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using Zd.WMS.PGY.Core;
using Zd.WMS.PGY.Model.BOS.BD;
using Zd.WMS.PGY.Model.BOS.OEM;
using Zd.WMS.PGY.Model.BOS.SC;
using Zd.WMS.PGY.Model.MDL;
using Zd.WMS.PGY.Model.WMS;
using Zd.WMS.PGY.Service.Base;
using Zd.WMS.PGY.Service.BOS;
using Zd.WMS.PGY.Service.WMS;
using Zd.WMS.PGY.Util;

namespace Zd.WMS.PGY.BOS.Business.PlugIn
{
    [HotUpdate]
    [Description("收料通知单生成条码 动态表单插件")]
    public class ReceiveBillCreateBarcodeEdit : AbstractDynamicFormPlugIn
    {
        /// <summary>
        /// 绑定数据后，获取传入的源单参数
        /// </summary>
        /// <param name="e">事件参数</param>
        public override void AfterBindData(EventArgs e)
        {
            long orgId = (long)this.Model.OpenParameter.GetCustomParameter("orgId");
            long receiveBillId = (long)this.Model.OpenParameter.GetCustomParameter("receiveBillId");
            string receiveBillNo = (string)this.Model.OpenParameter.GetCustomParameter("receiveBillNo");
            PURReceiveBillEntity receiveBillEntity = this.Model.OpenParameter.GetCustomParameter("receiveBillEntity") as PURReceiveBillEntity;
        }


        /// <summary>
        /// 按钮点击事件，生成条码或取消操作
        /// </summary>
        /// <param name="e">按钮点击事件参数</param>
        public override void ButtonClick(ButtonClickEventArgs e)
        {
            if (e.Key.Equals("FConfirm", StringComparison.OrdinalIgnoreCase))
            {
                long orgId = (long)this.Model.OpenParameter.GetCustomParameter("orgId");
                long receiveBillId = (long)this.Model.OpenParameter.GetCustomParameter("receiveBillId");
                string receiveBillNo = (string)this.Model.OpenParameter.GetCustomParameter("receiveBillNo");
                PURReceiveBillEntity receiveBillEntity = this.Model.OpenParameter.GetCustomParameter("receiveBillEntity") as PURReceiveBillEntity;
                string lotText = this.View.Model.DataObject.GetPropertyValue<string>("LotText");
                long auxPropId = this.View.Model.DataObject.GetPropertyValue<long>("AuxPropId_Id");
                //条码规格
                decimal eachQty = this.View.Model.DataObject.GetPropertyValue<decimal>("EachQty");

                if (eachQty <= 0)
                {
                    this.View.ShowErrMessage(string.Format($@" 条码规格(数量/条码) 小于等于0 ，无法生成条码！"));
                    return;
                }

                List<DynamicObject> newMaterialBarcodeList = new List<DynamicObject>();
                decimal totalCanCreateBarcodeQty = receiveBillEntity.MustQty - receiveBillEntity.SumBarcodeQty;

                if (totalCanCreateBarcodeQty <= 0)
                {
                    this.View.ShowErrMessage(string.Format($@" 条码规格(数量/条码) 小于等于0 ，无法生成条码！"));
                    return;
                }

                BarcodeService barcodeService = new BarcodeService(this.Context);
                MaterialService materialService = new MaterialService(this.Context);
                //LotService lotService = new LotService(this.Context);


                if (receiveBillEntity.MaterialId > 0)
                {
                    Material material = materialService.LoadById(receiveBillEntity.MaterialId);

                    if (material != null)
                    {
                        bool isBatchManage = material.IsBatchManage;

                        if (isBatchManage && string.IsNullOrWhiteSpace(lotText))
                        {
                            this.View.ShowErrMessage(string.Format($@"物料启用了批号管理，批号不能为空！"));
                            return;
                        }

                        if (material.IsKFPeriod
                            && ((this.View.Model.DataObject.GetPropertyValue<DateTime?>("ProduceDate") == null || !this.View.Model.DataObject.GetPropertyValue<DateTime?>("ProduceDate").HasValue || this.View.Model.DataObject.GetPropertyValue<DateTime?>("ProduceDate") == DateTime.MinValue)
                                || (this.View.Model.DataObject.GetPropertyValue<DateTime?>("ExpiryDate") == null || !this.View.Model.DataObject.GetPropertyValue<DateTime?>("ExpiryDate").HasValue || this.View.Model.DataObject.GetPropertyValue<DateTime?>("ExpiryDate") == DateTime.MinValue)))
                        {
                            this.View.ShowErrMessage(string.Format($@"物料启用了保质期管理，生产日期 和 失效日期不能为空！"));
                            return;
                        }

                    }
                }
                //条码个数
                int materialBarcodeCount = Convert.ToInt32(Math.Ceiling(totalCanCreateBarcodeQty / eachQty));
                List<long> materialBarcodeIdList = DBServiceHelper.GetSequenceInt64(this.Context, TableConstants.BaseData_SeedTable, materialBarcodeCount).ToList();

                for (int i = 1; i <= materialBarcodeCount; i++)
                {
                    #region 生成新物料条码
                    Barcode newBarcode = barcodeService.CreateBarcode();

                    #region 基本信息
                    newBarcode.Id = materialBarcodeIdList[i - 1];
                    newBarcode.Number = string.Empty;
                    newBarcode.CreateOrgId = orgId;
                    newBarcode.UseOrgId = orgId;
                    newBarcode.CurOrgId = orgId;

                    newBarcode.OrgMaterialId = receiveBillEntity.MaterialId;

                    newBarcode.MaterialId = receiveBillEntity.MaterialId;
                    newBarcode.UnitId = receiveBillEntity.UnitId;
                    newBarcode.AuxPropId = auxPropId;
                    newBarcode.LotText = lotText;

                    decimal currBarcodeQty = 0;

                    if (i < materialBarcodeCount)
                    {
                        currBarcodeQty = totalCanCreateBarcodeQty > eachQty ? eachQty : totalCanCreateBarcodeQty;
                    }
                    else
                    {
                        currBarcodeQty = (totalCanCreateBarcodeQty - (eachQty * (materialBarcodeCount - 1))) < 0 ? 0 : totalCanCreateBarcodeQty - (eachQty * (materialBarcodeCount - 1));
                    }

                    newBarcode.OrgQty = currBarcodeQty;
                    newBarcode.Qty = currBarcodeQty;
                    newBarcode.InStockQty = 0;
                    newBarcode.InStockAuxQty = 0;
                    newBarcode.OutStockQty = 0;
                    newBarcode.ReturnQty = 0;
                    newBarcode.ReturnAuxQty = 0;
                    newBarcode.InventoryQty = 0;
                    newBarcode.Status = BarcodeStatusEnum.生成;

                    newBarcode.ProduceDate = this.View.Model.DataObject.GetPropertyValue<DateTime?>("ProduceDate");
                    newBarcode.ExpiryDate = this.View.Model.DataObject.GetPropertyValue<DateTime?>("ExpiryDate");

                    newBarcode.DocumentStatus = DocumentStatusEnum.已审核;
                    newBarcode.ForbidStatus = ForbidStatusEnum.否;
                    newBarcode.CreatorId = this.Context.UserId;
                    newBarcode.CreateDate = DateTime.Now;
                    newBarcode.ModifierId = this.Context.UserId;
                    newBarcode.ModifyDate = DateTime.Now;
                    newBarcode.ApproverId = this.Context.UserId;
                    newBarcode.ApproveDate = DateTime.Now;

                    newBarcode.SourceBillId = receiveBillId;
                    newBarcode.SourceBillEntryId = receiveBillEntity.Id;
                    newBarcode.SourceBillType = FormConstants.PUR_ReceiveBill;
                    newBarcode.SourceBillNo = receiveBillNo;

                    #endregion
                    newMaterialBarcodeList.Add(newBarcode.DynamicObject);
                    #endregion

                }
                //批量生成物料条码编码
                List<string> materialBarcodeNumbers = BusinessDataServiceHelper.BatchGetBillNo(this.Context,
                    ((BaseService)barcodeService).BusinessInfo, newMaterialBarcodeList.ToArray());

                for (int i = 0; i < newMaterialBarcodeList.Count(); i++)
                {
                    newMaterialBarcodeList[i].SetPropertyValue("Number", materialBarcodeNumbers[i]);
                }

                this.View.ReturnToParentWindow(new FormResult(newMaterialBarcodeList));
                this.View.Close();
            }

            if (e.Key.Equals("FCancel", StringComparison.OrdinalIgnoreCase))
            {
                this.View.Close();
            }
        }
    }
}
