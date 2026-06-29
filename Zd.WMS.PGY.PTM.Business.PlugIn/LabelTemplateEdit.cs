using Kingdee.BOS.Core.Bill.PlugIn;
using Kingdee.BOS.Core.DynamicForm.PlugIn.Args;
using Kingdee.BOS.Core.DynamicForm.PlugIn.ControlModel;
using Kingdee.BOS.Core.DynamicForm;
using Kingdee.BOS.JSON;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using Zd.WMS.PGY.Model.PTM;
using Zd.WMS.PGY.Core;
using Zd.WMS.PGY.Service.PTM;

namespace Zd.WMS.PGY.PTM.Business.PlugIn
{
    [Description("标签模板 表单插件")]
    public class LabelTemplateEdit : AbstractBillPlugIn
    {

        /// <summary>
        /// 绑定数据后，初始化文件上传控件和打印模板
        /// </summary>
        /// <param name="e">事件参数</param>
        public override void AfterBindData(EventArgs e)
        {
            LabelTemplate labelTemplate = new LabelTemplate(this.Model.DataObject, this.Context);

            Control uploadControl = this.View.GetControl("FFileUpload");

            labelTemplate.SetFileServerUrl(uploadControl);

            string documentStatus = labelTemplate.DocumentStatus;

            if (documentStatus == DocumentStatusEnum.已审核)
            {
                this.View.GetControl("FFileUpLoad").Enabled = false;
            }
            else
            {
                this.View.GetControl("FFileUpLoad").Enabled = true;
            }

            this.BindPrintModel();
        }

        /// <summary>
        /// 自定义事件处理，文件上传后的回调处理
        /// </summary>
        /// <param name="e">自定义事件参数</param>
        public override void CustomEvents(CustomEventsArgs e)
        {

            LabelTemplate labelTemplate = new LabelTemplate(this.Model.DataObject, this.Context);

            if (e.Key.Equals("FFileUpLoad", StringComparison.OrdinalIgnoreCase))
            {
                this.View.GetControl("FFileUpload").SetCustomPropertyValue("NeedCallback", true);
                this.View.GetControl("FFileUpload").SetCustomPropertyValue("IsRequesting", false);

                if (e.EventName.Equals("FileChanged", StringComparison.OrdinalIgnoreCase))
                {// 文件上传完毕
                    JSONObject uploadInfo = KDObjectConverter.DeserializeObject<JSONObject>(e.EventArgs);

                    JSONObject json = labelTemplate.UpdateBillField(uploadInfo);

                    if (json != null && json.Count() > 0)
                    {
                        this.View.Model.SetValue("FMouldFile", json["Name"]);
                        this.View.Model.SetValue("FFileId", json["FileId"]);

                        this.View.UpdateView("FMouldFile");
                        this.View.UpdateView("FFileId");
                    }

                }
            }
        }

        /// <summary>
        /// 按钮点击事件，处理文件下载操作
        /// </summary>
        /// <param name="e">按钮点击事件参数</param>
        public override void ButtonClick(ButtonClickEventArgs e)
        {
            LabelTemplate labelTemplate = new LabelTemplate(this.Model.DataObject, this.Context);

            if (e.Key.Equals("FDownLoadLink", StringComparison.OrdinalIgnoreCase))
            {
                string fileId = labelTemplate.GetPropertyValue<string>("FileId");

                if (!string.IsNullOrEmpty(fileId))
                {
                    DynamicFormShowParameter showParam = labelTemplate.OpenDownloadWindow();
                    this.View.ShowForm(showParam);
                    e.Cancel = true;
                }
                else
                {
                    this.View.ShowErrMessage("错误：不存在文件，无法下载！");
                    return;
                }
            }
        }

        /// <summary>
        /// 数据改变事件，刷新打印模板下拉列表
        /// </summary>
        /// <param name="e">数据改变事件参数</param>
        public override void DataChanged(DataChangedEventArgs e)
        {

            if (e.Field.Key.Equals("FSourceBill", StringComparison.OrdinalIgnoreCase))
            {
                this.BindPrintModel();
            }
        }

        /// <summary>
        /// 绑定打印模板下拉列表数据
        /// </summary>
        private void BindPrintModel()
        {
            LabelTemplate labelTemplate = new LabelTemplate(this.Model.DataObject, this.Context);
            LabelTemplateService labelTemplateService = new LabelTemplateService(this.Context);

            string sourceBill = labelTemplate.SourceBill;
            string printModel = labelTemplate.PrintModel;

            List<Kingdee.BOS.Core.Metadata.EnumItem> item = labelTemplateService.GetPrintModelList(sourceBill);

            this.View.GetFieldEditor<ComboFieldEditor>("FPrintModel", 0).SetComboItems(item);

            if (item != null && item.Count() > 0)
            {
                if (!string.IsNullOrEmpty(printModel))
                {
                    this.View.Model.SetValue("FPrintModel", printModel);
                }

                if (string.IsNullOrEmpty(labelTemplate.PrintModel))
                {
                    this.View.Model.SetValue("FPrintModel", item[0].Value);
                }
            }

            this.View.UpdateView("FPrintModel");
        }
    }
}
