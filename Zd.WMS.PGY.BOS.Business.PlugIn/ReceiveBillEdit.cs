using Kingdee.BOS;
using Kingdee.BOS.App;
using Kingdee.BOS.App.Data;
using Kingdee.BOS.Core.Bill.PlugIn;
using Kingdee.BOS.Core.DependencyRules;
using Kingdee.BOS.Core.DynamicForm;
using Kingdee.BOS.Core.DynamicForm.PlugIn.Args;
using Kingdee.BOS.Core.DynamicForm.PlugIn.ControlModel;
using Kingdee.BOS.JSON;
using Kingdee.BOS.Orm.DataEntity;
using Kingdee.BOS.ServiceHelper;
using Kingdee.BOS.ServiceHelper.BillCodeRule;
using Kingdee.BOS.Util;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Transactions;
using Zd.WMS.PGY.Core;
using Zd.WMS.PGY.Model.BOS.BD;
using Zd.WMS.PGY.Model.BOS.OEM;
using Zd.WMS.PGY.Model.BOS.SC;
using Zd.WMS.PGY.Model.MDL;
using Zd.WMS.PGY.Model.PTM;
using Zd.WMS.PGY.Model.WMS;
using Zd.WMS.PGY.Service.BOS;
using Zd.WMS.PGY.Service.PTM;
using Zd.WMS.PGY.Service.WMS;
using Zd.WMS.PGY.Util;

namespace Zd.WMS.PGY.BOS.Business.PlugIn
{
    [HotUpdate]
    [Description("收料通知单 表单插件")]
    public class ReceiveBillEdit : AbstractBillPlugIn
    {

        /// <summary>
        /// 绑定数据后，加载条码信息并更新界面
        /// </summary>
        /// <param name="e">事件参数</param>
        public override void AfterBindData(EventArgs e)
        {
            PURReceiveBill receiveBill = new PURReceiveBill(this.Model.DataObject, this.Context);

            List<string> entryElements = this.View.BillBusinessInfo.GetEntryEntity("FDetailEntity").Fields.Where(data => data.Entity != null && data.BusinessServiceType == 4).Select(field => field.Key).ToList();
            BarcodeService barcodeService = new BarcodeService(this.Context);
            this.View.Model.DeleteEntryData("FBarcodeEntity");

            if (receiveBill.PURReceiveEntityList != null && receiveBill.PURReceiveEntityList.Count() > 0)
            {
                var grid = this.View.GetControl<EntryGrid>("FDetailEntity");

                List<Barcode> barcodeList = barcodeService.LoadListBySource(FormConstants.PUR_ReceiveBill, receiveBill.Id, receiveBill.PURReceiveEntityList.Where(t => t.Id > 0).ToList()?.Select(t => t.Id).ToList(), null);

                foreach (PURReceiveBillEntity detailEntity in receiveBill.PURReceiveEntityList.OrderBy(t => t.Seq).ToList())
                {
                    decimal sumMaterialBarcodesQty = 0;

                    if (barcodeList != null && barcodeList.Count() > 0)
                    {
                        List<Barcode> barcodeDetailList = barcodeList.Where(t => t.SourceBillId == receiveBill.Id
                                                                            && t.SourceBillEntryId == detailEntity.Id
                                                                            && t.Id > 0).ToList();

                        if (barcodeDetailList != null && barcodeDetailList.Count() > 0)
                        {
                            sumMaterialBarcodesQty = barcodeDetailList.Sum(t => t.OrgQty);
                        }
                    }

                    this.View.Model.SetValue("FSumBarcodeQty", sumMaterialBarcodesQty, detailEntity.Seq - 1);
                    this.View.Model.SetValue("FCanCreateBarcodeQty", (detailEntity.MustQty - sumMaterialBarcodesQty) < 0 ? 0 : (detailEntity.MustQty - sumMaterialBarcodesQty), detailEntity.Seq - 1);

                    this.View.UpdateView("FSumBarcodeQty", detailEntity.Seq - 1);
                    this.View.UpdateView("FCanCreateBarcodeQty", detailEntity.Seq - 1);
                }
            }

        }

        /// <summary>
        /// 数据改变事件，根据勾选状态加载物料条码
        /// </summary>
        /// <param name="e">数据改变事件参数</param>
        public override void DataChanged(DataChangedEventArgs e)
        {
            PURReceiveBill receiveBill = new PURReceiveBill(this.Model.DataObject, this.Context);

            BarcodeService barcodeService = new BarcodeService(this.Context);
            LabelTemplateService labelTemplateService = new LabelTemplateService(this.Context);

            if (e.Field.Key.Equals("FIsChecked", StringComparison.OrdinalIgnoreCase))
            {
                this.View.Model.DeleteEntryData("FBarcodeEntity");

                List<PURReceiveBillEntity> receiveBillEntityList = receiveBill.PURReceiveEntityList.Where(t => t.IsChecked == true).ToList();

                if (receiveBillEntityList != null && receiveBillEntityList.Count() > 0)
                {
                    //加载行下所有已生成的条码
                    List<Barcode> barcodeList = barcodeService.LoadListBySource(FormConstants.PUR_ReceiveBill, receiveBill.Id, receiveBill.PURReceiveEntityList.Where(t => t.Id > 0).ToList()?.Select(t => t.Id).ToList(), null);
                    //物料条码单据体
                    if (barcodeList != null && barcodeList.Count() > 0)
                    {
                        List<LabelTemplate> labelTemplateList = labelTemplateService.LoadByDetails(LabelModelTypeEnum.K3Cloud, FormConstants.WMS_Barcode);

                        foreach (Barcode materialBarcode in barcodeList)
                        {
                            this.View.Model.CreateNewEntryRow("FBarcodeEntity");

                            int maxCount = this.View.Model.GetEntryRowCount("FBarcodeEntity");

                            this.View.Model.SetItemValueByID("FBarcodeId", materialBarcode.Id, maxCount - 1);

                            if (labelTemplateList != null && labelTemplateList.Count() > 0)
                            {
                                this.View.Model.SetItemValueByID("FLabelTemplateId", labelTemplateList.OrderByDescending(t => t.ApproveDate).ToList().FirstOrDefault().Id, maxCount - 1);
                            }

                            this.View.Model.SetValue("FPrintCount", 1, maxCount - 1);
                        }
                    }
                }

                this.View.UpdateView("FBarcodeEntity");
            }
        }

        /// <summary>
        /// 表单条目工具栏按钮点击事件，处理生成条码、删除条码、打印条码操作
        /// </summary>
        /// <param name="e">工具栏按钮点击事件参数</param>
        public override void EntryBarItemClick(BarItemClickEventArgs e)
        {
            PURReceiveBill receiveBill = new PURReceiveBill(this.Model.DataObject, this.Context);

            BarcodeService barcodeService = new BarcodeService(this.Context);
            MaterialService materialService = new MaterialService(this.Context);
            LabelTemplateService labelTemplateService = new LabelTemplateService(this.Context);

            //生成条码按钮
            if (e.BarItemKey.Equals("tbCreateBarcode", StringComparison.OrdinalIgnoreCase))
            {
                int checkedCurrectRowIndex = this.View.Model.GetEntryCurrentRowIndex("FDetailEntity");

                if (receiveBill.PURReceiveEntityList != null && receiveBill.PURReceiveEntityList.Count() > 0)
                {
                    PURReceiveBillEntity receiveBillEntity = receiveBill.PURReceiveEntityList.Where(t => t.Seq == checkedCurrectRowIndex + 1).FirstOrDefault();

                    //if (receiveBillEntity.MaterialId > 0)
                    //{
                    //    Material material = materialService.LoadById(receiveBillEntity.MaterialId);

                    //    if (material != null)
                    //    {
                    //        bool isBatchManage = material.IsBatchManage;

                    //        if (isBatchManage && string.IsNullOrWhiteSpace(receiveBillEntity.LotText))
                    //        {
                    //            this.View.ShowErrMessage($"物料启用了批号管理，批号不能为空！");
                    //            return;
                    //        }
                    //    }
                    //}


                    DynamicFormShowParameter showParam = new DynamicFormShowParameter();
                    showParam.FormId = FormConstants.WMS_ReceiveCreateBarcode;
                    showParam.ParentPageId = this.View.PageId;
                    showParam.OpenStyle.ShowType = ShowType.Modal;
                    showParam.CustomComplexParams.Add("orgId", receiveBill.StockOrgId);
                    showParam.CustomComplexParams.Add("receiveBillId", receiveBill.Id);
                    showParam.CustomComplexParams.Add("receiveBillNo", receiveBill.BillNo);
                    showParam.CustomComplexParams.Add("receiveBillEntity", receiveBillEntity);

                    this.View.ShowForm(showParam, new Action<FormResult>((result) =>
                    {
                        if (result != null && result.ReturnData != null)
                        {
                            List<DynamicObject> returnList = (List<DynamicObject>)result.ReturnData;

                            if (returnList != null && returnList.Count() > 0)
                            {
                                DynamicObject[] barcodeSaveDataOnlyResult = null;

                                using (KDTransactionScope transactionScope = new KDTransactionScope(TransactionScopeOption.Required))
                                {
                                    try
                                    {
                                        barcodeSaveDataOnlyResult = barcodeService.SaveDataOnly(returnList.ToArray());

                                        transactionScope.Complete();
                                    }
                                    catch (Exception ex)
                                    {
                                        this.View.ShowErrMessage(ex.ToString());
                                        return;
                                    }
                                    finally
                                    {
                                        transactionScope.Dispose();
                                    }
                                }

                                if (barcodeSaveDataOnlyResult != null)
                                {
                                    this.View.Refresh();

                                    this.View.ShowMessage("生成条码成功！");

                                    EntryGrid entryGrid = this.View.GetControl<EntryGrid>("FDetailEntity");
                                    entryGrid.SetFocusRowIndex(checkedCurrectRowIndex);
                                    this.View.Model.SetEntryCurrentRowIndex("FDetailEntity", checkedCurrectRowIndex);
                                }
                                else
                                {
                                    this.View.Refresh();

                                    this.View.ShowErrMessage("生成条码失败！");
                                }
                            }
                        }
                    })); //返回数据后刷新页面
                }
            }

            //删除条码按钮
            if (e.BarItemKey.Equals("tbDeleteBarcode", StringComparison.OrdinalIgnoreCase))
            {
                List<PURReceiveBillBarcode> barcodeEntityList = receiveBill.PURReceiveBarcodeList.Where(t=>t.IsChecked == true).ToList();

                if (barcodeEntityList == null || barcodeEntityList.Count() == 0)
                {
                    this.View.ShowErrMessage("请先勾选需要删除的物料条码数据行！");
                    return;
                }
                else
                {
                    DynamicObjectCollection toDeleteBarcodeList = barcodeService.GetMaterialBarcodeInfoByIdList(barcodeEntityList.Select(t => t.BarcodeId).ToList());

                    if (toDeleteBarcodeList != null && toDeleteBarcodeList.Count() > 0)
                    {
                        
                        string errMessage = string.Empty;

                        foreach (DynamicObject toDeleteBarcode in toDeleteBarcodeList)
                        {
                            if(toDeleteBarcode.GetPropertyValue<string>("FSTATUS") != BarcodeStatusEnum.生成)
                            {
                                errMessage += string.Format($@"物料条码 {toDeleteBarcode.GetPropertyValue<string>("FNUMBER")} 当前不是生成状态，不允许删除！\r\n");
                            }
                           
                        }

                        if (!string.IsNullOrWhiteSpace(errMessage))
                        {
                            this.View.ShowErrMessage(errMessage);
                            return;
                        }

                        using (KDTransactionScope transactionScope = new KDTransactionScope(TransactionScopeOption.Required))
                        {
                            try
                            {
                                barcodeService.DeleteByBarcodeList(toDeleteBarcodeList);

                                transactionScope.Complete();
                            }
                            catch (Exception ex)
                            {
                                throw new KDBusinessException("", string.Format($@"删除失败，失败原因：{ex.ToString()}"));
                            }
                            finally
                            {
                                transactionScope.Dispose();
                            }
                        }

                        this.View.Refresh();
                    }
                }
            }

            //打印条码
            if (e.BarItemKey.Equals("tbPrintBarcode", StringComparison.OrdinalIgnoreCase))
            {
                List<PURReceiveBillBarcode> barcodeEntityList = receiveBill.PURReceiveBarcodeList.Where(t => t.IsChecked == true).ToList();

                if (barcodeEntityList == null || barcodeEntityList.Count() == 0)
                {
                    this.View.ShowErrMessage("请先勾选需要打印的物料条码数据行！");
                    return;
                }

                List<PURReceiveBillBarcode> noLabelTemplateDataList = receiveBill.PURReceiveBarcodeList
                    .Where(t => t.IsChecked == true && t.BarcodeId > 0 && t.LabelTemplateId == 0).ToList();

                if (noLabelTemplateDataList != null && noLabelTemplateDataList.Count() > 0)
                {
                    this.View.ShowErrMessage("勾选的行中存在未设置标签模板的数据，请先设置标签模板！");
                    return;
                }

                var checkedBarcodTemplateDataGroup = receiveBill.PURReceiveBarcodeList
                    .Where(t => t.IsChecked == true
                    && t.BarcodeId > 0
                    && t.LabelTemplateId > 0).ToList()
                    .GroupBy
                            (
                                p => new
                                {
                                    LabelTemplateId = p.LabelTemplateId
                                }
                             ).ToList()
                     .Select(t => (new
                     {
                         GbyData = t.Key
                     })).Distinct().ToList();

                foreach (var checkedBarcodTemplateData in checkedBarcodTemplateDataGroup)
                {
                    long labelTemplateId = checkedBarcodTemplateData.GbyData.LabelTemplateId;

                    LabelTemplate labelTemplate = labelTemplateService.LoadById(labelTemplateId);

                    if (labelTemplate == null)
                    {
                        this.View.ShowErrMessage("勾选的行中存在标签模板无法获取的数据，请检查后重试！");
                        return;
                    }

                    string printModel = labelTemplate.PrintModel;

                    List<PURReceiveBillBarcode> checkedDetailList = receiveBill.PURReceiveBarcodeList
                    .Where(t => t.IsChecked == true
                                && t.BarcodeId > 0
                                && t.LabelTemplateId > 0
                                && t.LabelTemplateId == labelTemplateId).ToList();

                    List<string> materialBarcodeIds = new List<string>();

                    foreach (PURReceiveBillBarcode checkedDetail in checkedDetailList)
                    {
                        if (checkedDetail.PrintCount > 0)
                        {
                            for (int i = 0; i < checkedDetail.PrintCount; i++)
                            {
                                materialBarcodeIds.Add(checkedDetail.BarcodeId.ToString());
                            }
                        }
                    }

                    if (materialBarcodeIds != null && materialBarcodeIds.Count() > 0)
                    {
                        K3CloudPrintHelper.CallPrint(this.View, FormConstants.WMS_Barcode, materialBarcodeIds.ToArray(), printModel);
                    }
                }
            }

        }
    }
}
