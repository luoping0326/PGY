using Kingdee.BOS;
using Kingdee.BOS.App;
using Kingdee.BOS.App.Data;
using Kingdee.BOS.Core.Bill.PlugIn;
using Kingdee.BOS.Core.DynamicForm;
using Kingdee.BOS.Core.DynamicForm.PlugIn.Args;
using Kingdee.BOS.Core.DynamicForm.PlugIn.ControlModel;
using Kingdee.BOS.Orm.DataEntity;
using Kingdee.BOS.Util;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Transactions;
using Zd.WMS.PGY.Core;
using Zd.WMS.PGY.Model.BOS.BD;
using Zd.WMS.PGY.Model.WMS;
using Zd.WMS.PGY.Service.Base;
using Zd.WMS.PGY.Service.BOS;
using Zd.WMS.PGY.Service.WMS;

namespace Zd.WMS.PGY.WMS.Business.PlugIn
{
    /// <summary>
    /// 生产退料申请 表单插件
    /// </summary>
    [HotUpdate]
    [Description("生产退料申请 表单插件")]
    public class PRDReturnAppEdit : AbstractBillPlugIn
    {
        private static readonly string FormId = FormConstants.WMS_PRDReturnApp;
        private const string EntryEntityKey = "FEntity";

        #region 工具栏按钮常量

        private const string TB_RELEASE = "tbRelease";
        private const string TB_UNRELEASE = "tbUnRelease";
        private const string TB_SUSPEND = "tbSuspend";
        private const string TB_RESUME = "tbResume";
        private const string TB_CLOSE = "tbClose";
        private const string TB_UNCLOSE = "tbUnClose";
        private const string TB_END_EXECUTE = "tbEndExecute";
        private const string TB_UNEND_EXECUTE = "tbUnEndExecute";
        private const string TB_CREATE_BARCODE_BY_LINE = "tbCreateBarcodeByLine";
        private const string TB_MERGE_CREATE_BARCODE = "tbMergeCreateBarcode";

        #endregion

        #region 设置操作

        public override void AfterBindData(EventArgs e)
        {
            base.AfterBindData(e);

            try
            {
                this.SetToolBarButtonState();
                this.SetEntryToolBarButtonState();
            }
            catch (Exception ex)
            {
                this.View.ShowErrMessage("加载数据后处理异常：" + ex.Message);
            }
        }

        /// <summary>
        /// 是否已保存（单据头内码>0）
        /// </summary>
        private bool IsSaved
        {
            get { return (long)this.View.Model.DataObject["ID"] > 0; }
        }

        /// <summary>
        /// 当前业务状态
        /// </summary>
        private string CurrentStatus
        {
            get { return this.View.Model.GetValue("FStatus")?.ToString() ?? ""; }
        }

        /// <summary>
        /// 当前数据状态
        /// </summary>
        private string CurrentDocumentStatus
        {
            get { return this.View.Model.DataObject["DocumentStatus"]?.ToString() ?? ""; }
        }

        /// <summary>
        /// 根据业务状态和数据状态，控制工具栏按钮的可见性
        /// </summary>
        private void SetToolBarButtonState()
        {
            if (!this.IsSaved)
            {
                this.SetToolBarVisible(TB_RELEASE, false);
                this.SetToolBarVisible(TB_UNRELEASE, false);
                this.SetToolBarVisible(TB_SUSPEND, false);
                this.SetToolBarVisible(TB_RESUME, false);
                this.SetToolBarVisible(TB_CLOSE, false);
                this.SetToolBarVisible(TB_UNCLOSE, false);
                return;
            }

            bool isAudited = this.CurrentDocumentStatus.Equals(
                DocumentStatusEnum.已审核, StringComparison.OrdinalIgnoreCase);
            string status = this.CurrentStatus;
            string statusPlan = ((int)BillStatusEnum.计划).ToString();
            string statusIssued = ((int)BillStatusEnum.下达).ToString();
            string statusHang = ((int)BillStatusEnum.挂起).ToString();
            string statusClose = ((int)BillStatusEnum.关闭).ToString();

            //下达：审核状态 + 计划状态
            this.SetToolBarVisible(TB_RELEASE, isAudited && status == statusPlan);
            //反下达：审核状态 + 下达状态
            this.SetToolBarVisible(TB_UNRELEASE, isAudited && status == statusIssued);
            //挂起：审核状态 + 不是挂起也不是关闭
            this.SetToolBarVisible(TB_SUSPEND, isAudited && status != statusHang && status != statusClose);
            //反挂起：审核状态 + 挂起
            this.SetToolBarVisible(TB_RESUME, isAudited && status == statusHang);
            //关闭：审核状态 + 不是关闭
            this.SetToolBarVisible(TB_CLOSE, isAudited && status != statusClose);
            //反关闭：审核状态 + 关闭
            this.SetToolBarVisible(TB_UNCLOSE, isAudited && status == statusClose);
        }

        /// <summary>
        /// 根据所选行的完成类型，控制单据体工具栏按钮的可见性
        /// </summary>
        private void SetEntryToolBarButtonState()
        {
            if (!this.IsSaved)
            {
                this.SetToolBarVisible(TB_END_EXECUTE, false, EntryEntityKey);
                this.SetToolBarVisible(TB_UNEND_EXECUTE, false, EntryEntityKey);
                this.SetToolBarVisible(TB_CREATE_BARCODE_BY_LINE, false, EntryEntityKey);
                this.SetToolBarVisible(TB_MERGE_CREATE_BARCODE, false, EntryEntityKey);
                return;
            }

            int rowIndex = this.View.Model.GetEntryCurrentRowIndex(EntryEntityKey);
            bool hasSelection = rowIndex >= 0;

            if (!hasSelection)
            {
                this.SetToolBarVisible(TB_END_EXECUTE, false, EntryEntityKey);
                this.SetToolBarVisible(TB_UNEND_EXECUTE, false, EntryEntityKey);
                this.SetToolBarVisible(TB_CREATE_BARCODE_BY_LINE, true, EntryEntityKey);
                this.SetToolBarVisible(TB_MERGE_CREATE_BARCODE, true, EntryEntityKey);
                return;
            }

            string completeType = this.View.Model.GetValue("FCompleteType", rowIndex)?.ToString() ?? "";
            bool isCompleted = !string.IsNullOrWhiteSpace(completeType)
                && completeType != "0";

            //结束执行：未完成的行
            this.SetToolBarVisible(TB_END_EXECUTE, !isCompleted, EntryEntityKey);
            //反结束执行：已完成的行
            this.SetToolBarVisible(TB_UNEND_EXECUTE, isCompleted, EntryEntityKey);
            //按行生成条码：未完成的行
            this.SetToolBarVisible(TB_CREATE_BARCODE_BY_LINE, !isCompleted, EntryEntityKey);
            //合并生成条码：只要存在未完成行即可
            this.SetToolBarVisible(TB_MERGE_CREATE_BARCODE, true, EntryEntityKey);
        }

        /// <summary>
        /// 设置单据头工具栏按钮可见性
        /// </summary>
        private void SetToolBarVisible(string key, bool visible)
        {
            this.View.GetMainBarItem(key).Visible = visible;
        }

        /// <summary>
        /// 设置单据体工具栏按钮可见性
        /// </summary>
        private void SetToolBarVisible(string key, bool visible, string entryEntityKey)
        {
            var item = this.View.GetBarItem(entryEntityKey, key);
            if (item != null) item.Visible = visible;
        }

        #endregion

        #region 工具栏按钮点击事件

        public override void BarItemClick(BarItemClickEventArgs e)
        {
            base.BarItemClick(e);
        }

        public override void EntryBarItemClick(BarItemClickEventArgs e)
        {
            base.EntryBarItemClick(e);

            if (e.BarItemKey.Equals(TB_CREATE_BARCODE_BY_LINE, StringComparison.OrdinalIgnoreCase))
            {
                this.ExecuteCreateBarcodeByLine();
            }
            else if (e.BarItemKey.Equals(TB_MERGE_CREATE_BARCODE, StringComparison.OrdinalIgnoreCase))
            {
                this.ExecuteMergeCreateBarcode();
            }
            else if (e.BarItemKey.Equals("tbDeleteMaterialBarcode", StringComparison.OrdinalIgnoreCase))
            {
                this.ExecuteDeleteMaterialBarcode();
            }
            else if (e.BarItemKey.Equals("tbPrintMaterialBarcode", StringComparison.OrdinalIgnoreCase))
            {
                this.ExecutePrintMaterialBarcode();
            }
        }

        #endregion

        #region 业务状态操作（由挂操作插件处理）

        //工具栏按钮 tbRelease/tbUnRelease/tbSuspend/tbResume/tbClose/tbUnClose
        //通过表单元数据绑定到对应的服务操作插件（Instruct/UnInstruct/Suspend/CancelSuspend/CloseStatus/CancelCloseStatus），
        //由 AbstractOperationServicePlugIn 子类（Instruct.cs 等）处理验证和状态更新。

        #endregion

        #region 行操作（结束执行/反结束执行由服务操作插件处理）

        //工具栏按钮 tbEndExecute/tbUnEndExecute
        //通过表单元数据绑定到对应的服务操作插件（EndExecute/UnEndExecute），
        //由 AbstractOperationServicePlugIn 子类处理验证和状态更新。

        #endregion

        #region 生成条码

        /// <summary>
        /// 按行生成条码 - 打开动态表单
        /// </summary>
        private void ExecuteCreateBarcodeByLine()
        {
            int rowIndex = this.View.Model.GetEntryCurrentRowIndex(EntryEntityKey);
            if (rowIndex < 0)
            {
                this.View.ShowErrMessage("请选择需要生成条码的行！");
                return;
            }

            long billId = (long)this.View.Model.DataObject["ID"];
            if (billId <= 0)
            {
                this.View.ShowErrMessage("请先保存单据！");
                return;
            }

            DynamicObjectCollection entryData = (DynamicObjectCollection)this.View.Model.DataObject[EntryEntityKey];
            if (entryData == null || rowIndex >= entryData.Count)
            {
                this.View.ShowErrMessage("所选行数据无效！");
                return;
            }

            DynamicObject entryRow = entryData[rowIndex];
            long materialId = (long)entryRow["MaterialId_Id"];
            if (materialId <= 0)
            {
                this.View.ShowErrMessage("所选行物料信息无效！");
                return;
            }

            try
            {
                long orgId = this.View.Model.GetValue("FStockOrgId") as long? ?? 0;
                string billNo = this.View.Model.DataObject["BillNo"]?.ToString() ?? "";

                DynamicFormShowParameter showParam = new DynamicFormShowParameter();
                showParam.FormId = FormConstants.WMS_ReturnAppByRow;
                showParam.ParentPageId = this.View.PageId;
                showParam.OpenStyle.ShowType = ShowType.Modal;
                showParam.CustomComplexParams.Add("orgId", orgId);
                showParam.CustomComplexParams.Add("billId", billId);
                showParam.CustomComplexParams.Add("billNo", billNo);
                showParam.CustomComplexParams.Add("entryRow", entryRow);

                this.View.ShowForm(showParam, new Action<FormResult>((result) =>
                {
                    if (result != null && result.ReturnData != null)
                    {
                        List<DynamicObject> returnList = (List<DynamicObject>)result.ReturnData;
                        if (returnList != null && returnList.Count > 0)
                        {
                            DynamicObject[] saveResult = null;
                            using (KDTransactionScope transactionScope = new KDTransactionScope(TransactionScopeOption.Required))
                            {
                                try
                                {
                                    BarcodeService barcodeService = new BarcodeService(this.Context);
                                    saveResult = barcodeService.SaveDataOnly(returnList.ToArray());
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

                            if (saveResult != null)
                            {
                                this.View.Refresh();
                                this.View.ShowMessage($"按行生成条码成功，共生成 {returnList.Count} 个条码！");
                            }
                            else
                            {
                                this.View.Refresh();
                                this.View.ShowErrMessage("按行生成条码失败！");
                            }
                        }
                    }
                }));
            }
            catch (Exception ex)
            {
                this.View.ShowErrMessage("生成条码失败：" + ex.Message);
            }
        }

        /// <summary>
        /// 合并生成条码 - 打开动态表单
        /// </summary>
        private void ExecuteMergeCreateBarcode()
        {
            long billId = (long)this.View.Model.DataObject["ID"];
            if (billId <= 0)
            {
                this.View.ShowErrMessage("请先保存单据！");
                return;
            }

            DynamicObjectCollection entryData = (DynamicObjectCollection)this.View.Model.DataObject[EntryEntityKey];
            if (entryData == null || entryData.Count <= 0)
            {
                this.View.ShowErrMessage("单据体无数据，无法生成条码！");
                return;
            }

            try
            {
                long orgId = this.View.Model.GetValue("FStockOrgId") as long? ?? 0;
                string billNo = this.View.Model.DataObject["BillNo"]?.ToString() ?? "";
                List<DynamicObject> entryRowList = entryData.ToList();

                DynamicFormShowParameter showParam = new DynamicFormShowParameter();
                showParam.FormId = FormConstants.WMS_ReturnAppByMerge;
                showParam.ParentPageId = this.View.PageId;
                showParam.OpenStyle.ShowType = ShowType.Modal;
                showParam.CustomComplexParams.Add("orgId", orgId);
                showParam.CustomComplexParams.Add("billId", billId);
                showParam.CustomComplexParams.Add("billNo", billNo);
                showParam.CustomComplexParams.Add("entryRowList", entryRowList);

                this.View.ShowForm(showParam, new Action<FormResult>((result) =>
                {
                    if (result != null && result.ReturnData != null)
                    {
                        List<DynamicObject> returnList = (List<DynamicObject>)result.ReturnData;
                        if (returnList != null && returnList.Count > 0)
                        {
                            DynamicObject[] saveResult = null;
                            using (KDTransactionScope transactionScope = new KDTransactionScope(TransactionScopeOption.Required))
                            {
                                try
                                {
                                    BarcodeService barcodeService = new BarcodeService(this.Context);
                                    saveResult = barcodeService.SaveDataOnly(returnList.ToArray());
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

                            if (saveResult != null)
                            {
                                this.View.Refresh();
                                this.View.ShowMessage($"合并生成条码成功，共生成 {returnList.Count} 个条码！");
                            }
                            else
                            {
                                this.View.Refresh();
                                this.View.ShowErrMessage("合并生成条码失败！");
                            }
                        }
                    }
                }));
            }
            catch (Exception ex)
            {
                this.View.ShowErrMessage("合并生成条码失败：" + ex.Message);
            }
        }

        #endregion

        #region 删除/打印条码

        /// <summary>
        /// 删除物料条码
        /// </summary>
        private void ExecuteDeleteMaterialBarcode()
        {
            int rowIndex = this.View.Model.GetEntryCurrentRowIndex(EntryEntityKey);
            if (rowIndex < 0)
            {
                this.View.ShowErrMessage("请选择需要删除条码的行！");
                return;
            }

            long billId = (long)this.View.Model.DataObject["ID"];
            if (billId <= 0)
            {
                this.View.ShowErrMessage("请先保存单据！");
                return;
            }

            long entryId = this.View.Model.GetValue("FEntryId", rowIndex) as long? ?? 0;
            if (entryId <= 0)
            {
                this.View.ShowErrMessage("所选行内码无效！");
                return;
            }

            try
            {
                BarcodeService barcodeService = new BarcodeService(this.Context);
                List<Barcode> barcodes = barcodeService.LoadListBySource(
                    FormId, billId, new List<long> { entryId }, null);

                if (barcodes == null || barcodes.Count <= 0)
                {
                    this.View.ShowMessage("该行没有可删除的条码！");
                    return;
                }

                barcodeService.Delete(barcodes.Select(t => t.Id).ToArray());

                this.View.Refresh();
                this.View.ShowMessage($"成功删除 {barcodes.Count} 个条码！");
            }
            catch (Exception ex)
            {
                this.View.ShowErrMessage("删除条码失败：" + ex.Message);
            }
        }

        /// <summary>
        /// 打印物料条码
        /// </summary>
        private void ExecutePrintMaterialBarcode()
        {
            int rowIndex = this.View.Model.GetEntryCurrentRowIndex(EntryEntityKey);
            if (rowIndex < 0)
            {
                this.View.ShowErrMessage("请选择需要打印条码的行！");
                return;
            }

            long entryId = this.View.Model.GetValue("FEntryId", rowIndex) as long? ?? 0;
            if (entryId <= 0)
            {
                this.View.ShowErrMessage("所选行内码无效！");
                return;
            }

            try
            {
                BarcodeService barcodeService = new BarcodeService(this.Context);
                long billId = (long)this.View.Model.DataObject["ID"];
                List<Barcode> barcodes = barcodeService.LoadListBySource(
                    FormId, billId, new List<long> { entryId }, null);

                if (barcodes == null || barcodes.Count <= 0)
                {
                    this.View.ShowMessage("该行没有可打印的条码！");
                    return;
                }

                //TODO: 调用打印服务
                this.View.ShowMessage($"该行共有 {barcodes.Count} 个条码可供打印。");
            }
            catch (Exception ex)
            {
                this.View.ShowErrMessage("打印条码失败：" + ex.Message);
            }
        }

        #endregion

        #region 操作拦截

        public override void BeforeDoOperation(BeforeDoOperationEventArgs e)
        {
            PRDReturnApp returnDetail = new PRDReturnApp(this.Model.DataObject, this.Context);

            if (e.Operation.FormOperation.Operation.Equals("RowComplete", StringComparison.OrdinalIgnoreCase)
                || e.Operation.FormOperation.Operation.Equals("RowUnComplete", StringComparison.OrdinalIgnoreCase))
            {
                if (returnDetail.EntityList == null || returnDetail.EntityList.Count() == 0)
                {
                    this.View.ShowErrMessage("请先勾选有效的源单信息数据行！");
                    return;
                }

                List<long> selectEntryIds = new List<long>();

                List<PRDReturnAppEntity> checkedEntityList = returnDetail.EntityList.Where(t => t.IsChecked == true && t.Id > 0).ToList();

                if (checkedEntityList == null || checkedEntityList.Count() == 0)
                {
                    this.View.ShowErrMessage("请先勾选有效的源单信息数据行！");
                    return;
                }

                selectEntryIds = checkedEntityList.Select(t => t.Id).ToList();

                e.Option.SetVariableValue("returnDetailId", returnDetail.Id);
                e.Option.SetVariableValue("returnDetailEntryIdList", selectEntryIds);
            }
        }

        public override void AfterDoOperation(AfterDoOperationEventArgs e)
        {
            base.AfterDoOperation(e);

            string operationNumber = e.Operation.Operation.ToUpperInvariant();

            //操作完成后刷新工具栏按钮状态
            if (operationNumber.Equals("Save", StringComparison.OrdinalIgnoreCase)
                || operationNumber.Equals("Submit", StringComparison.OrdinalIgnoreCase)
                || operationNumber.Equals("Audit", StringComparison.OrdinalIgnoreCase)
                || operationNumber.Equals("UnAudit", StringComparison.OrdinalIgnoreCase)
                || operationNumber.Equals("Instruct", StringComparison.OrdinalIgnoreCase)
                || operationNumber.Equals("UnInstruct", StringComparison.OrdinalIgnoreCase)
                || operationNumber.Equals("Suspend", StringComparison.OrdinalIgnoreCase)
                || operationNumber.Equals("CancelSuspend", StringComparison.OrdinalIgnoreCase)
                || operationNumber.Equals("CloseStatus", StringComparison.OrdinalIgnoreCase)
                || operationNumber.Equals("CancelCloseStatus", StringComparison.OrdinalIgnoreCase)
                || operationNumber.Equals("RowComplete", StringComparison.OrdinalIgnoreCase)
                || operationNumber.Equals("RowUnComplete", StringComparison.OrdinalIgnoreCase))
            {
                this.SetToolBarButtonState();
                this.SetEntryToolBarButtonState();
            }
        }

        #endregion

        #region 行变更事件

        public override void DataChanged(DataChangedEventArgs e)
        {
            base.DataChanged(e);

            if (e.Field.Key != null && e.Field.Key.EndsWith(".FQty", StringComparison.OrdinalIgnoreCase)
                && e.Field.Key.StartsWith(EntryEntityKey + ".", StringComparison.OrdinalIgnoreCase))
            {
                //数量变更时更新可生成条码数量
                int rowIndex = this.View.Model.GetEntryCurrentRowIndex(EntryEntityKey);

                decimal qty = this.View.Model.GetValue("FQty", rowIndex) as decimal? ?? 0;
                decimal sumBarcodeQty = this.View.Model.GetValue("FSumBarcodeQty", rowIndex) as decimal? ?? 0;

                if (qty > 0)
                {
                    decimal canCreateQty = qty - sumBarcodeQty;
                    if (canCreateQty < 0) canCreateQty = 0;
                    this.View.Model.SetValue("FCanCreateBarcodeQty", canCreateQty, rowIndex);
                }
            }
        }

        #endregion
    }
}
