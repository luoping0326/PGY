using Kingdee.BOS.Core.DynamicForm.PlugIn.ControlModel;
using Kingdee.BOS.Core.DynamicForm;
using System.Collections.Generic;
using Kingdee.BOS.Orm.DataEntity;
using Kingdee.BOS.ServiceHelper;
using Kingdee.BOS.JSON;
using Kingdee.BOS.Util;
using Kingdee.BOS;
using System.Linq;
using System;
using Zd.WMS.PGY.Model.Base;
using Zd.WMS.PGY.Core;

namespace Zd.WMS.PGY.Model.PTM
{
    /// <summary>
    /// 标签模板
    /// </summary>
    public class LabelTemplate : BaseData
    {
        public LabelTemplate(DynamicObject entity, Context context) : base(entity, context)
        {
        }


        /// <summary>
        /// 模板类型
        /// </summary>
        public string ModelType
        {
            get { return base.GetPropertyValue<string>("ModelType"); }
        }

        /// <summary>
        /// 来源单据
        /// </summary>
        public string SourceBill
        {
            get { return base.GetPropertyValue<string>("SourceBill"); }
        }

        /// <summary>
        /// 套打模板
        /// </summary>
        public string PrintModel
        {
            get { return base.GetPropertyValue<string>("PrintModel"); }
        }


        /// <summary>
        /// 模板文件ID
        /// </summary>
        public string FileId
        {
            get { return base.GetPropertyValue<string>("FileId"); }
            set { base.SetPropertyValue("FileId", value); }
        }

        /// <summary>
        /// 模板文件名称
        /// </summary>
        public string MouldFile
        {
            get { return base.GetPropertyValue<string>("MouldFile"); }
            set { base.SetPropertyValue("MouldFile", value); }
        }


        /// <summary>
        /// 模板文件内码
        /// </summary>
        public string LabelTemplateId
        {
            get { return base.GetPropertyValue<string>("FileId"); }
        }

        /// <summary>
        /// 模板文件名称
        /// </summary>
        public string LabelTemplateName
        {
            get { return base.GetPropertyValue<string>("MouldFile"); }
        }


        /// <summary>
        /// 设置文件存储路径为服务器自定义文件夹
        /// </summary>
        /// <param name="uploadControl"></param>
        public void SetFileServerUrl(Control uploadControl)
        {
            string fileServerUrl = BusinessDataServiceHelper.GetFileServerUrl(this.Context);

            if (!string.IsNullOrWhiteSpace(fileServerUrl))
            {
                uploadControl.SetCustomPropertyValue("ExDownLoadUrl", $"{fileServerUrl}download.aspx");
                uploadControl.SetCustomPropertyValue("ExtandUrl", $"{fileServerUrl}FileService.svc/upload2attachment/");
            }
        }

        /// <summary>
        /// 更新单据文件类型、文件路径
        /// </summary>
        /// <param name="uploadInfo"></param>
        public JSONObject UpdateBillField(JSONObject uploadInfo)
        {
            // 取文件上传参数，文件名
            JSONObject jsonObject = new JSONObject();

            if (uploadInfo != null)
            {
                JSONArray jsonArray = new JSONArray(uploadInfo["NewValue"].ToString());

                if (jsonArray != null && jsonArray.Count() > 0)
                {
                    string fileUrl = string.Empty;

                    // 取上传的文件名
                    string fileName = (jsonArray[jsonArray.Count() - 1] as Dictionary<string, object>)["FileName"].ToString();
                    string serverFileName = (jsonArray[jsonArray.Count() - 1] as Dictionary<string, object>)["ServerFileName"].ToString();

                    //解析文件类型
                    string[] fileNameList = fileName.Split('.');
                    string fileType = fileNameList[fileNameList.Count() - 1].ToLower();

                    string fileServerUrl = BusinessDataServiceHelper.GetFileServerUrl(this.Context);

                    if (!string.IsNullOrWhiteSpace(fileServerUrl) && !string.IsNullOrWhiteSpace(serverFileName))
                    {
                        // 调用文件服务的下载文件服务，生成一个url资源，用户点击此URL时时，可以下载文件
                        fileUrl = $"{fileServerUrl}download.aspx?fileId={serverFileName}&t={DateTime.Now.Ticks}&token={this.Context.UserToken}";
                    }

                    jsonObject.Add("Name", fileName);
                    jsonObject.Add("FileType", fileType);
                    jsonObject.Add("FileUrl", fileUrl);
                    jsonObject.Add("FileId", serverFileName);
                }
            }

            return jsonObject;
        }

        /// <summary>
        /// 获取文件名
        /// </summary>
        /// <param name="fileName"></param>
        /// <returns></returns>
        public string GetFullFileName(string fileName)
        {
            return PathUtils.GetPhysicalPath(@"FileUpLoadServices\UploadFiles", fileName);
        }

        /// <summary>
        /// 获取所有需要上传的单据文件名称、文件ID
        /// </summary>
        /// <param name="uploadInfo"></param>
        public List<string> GetAllFile(JSONObject uploadInfo)
        {
            // 取文件上传参数，文件名
            List<string> fileDetialList = new List<string>();

            if (uploadInfo != null)
            {
                JSONArray jsonArray = new JSONArray(uploadInfo["NewValue"].ToString());

                if (jsonArray != null && jsonArray.Count() > 0)
                {
                    for (int index = 0; index < jsonArray.Count(); index++)
                    {
                        string fileName = (jsonArray[index] as Dictionary<string, object>)["FileName"].ToString();
                        string serverFileName = (jsonArray[index] as Dictionary<string, object>)["ServerFileName"].ToString();

                        fileDetialList.Add($"{fileName},{serverFileName}");
                    }
                }
            }

            return fileDetialList;
        }

        /// <summary>
        /// 打开下载界面
        /// </summary>
        /// <returns></returns>
        public DynamicFormShowParameter OpenDownloadWindow()
        {
            DynamicFormShowParameter dynamicFormShowParameter = new DynamicFormShowParameter
            {
                FormId = FormConstants.BOS_FileDownLoad
            };

            dynamicFormShowParameter.OpenStyle.ShowType = ShowType.Modal;
            dynamicFormShowParameter.CustomParams.Add("linktext", "下载文件");
            dynamicFormShowParameter.CustomParams.Add("IsExportData", "true");
            dynamicFormShowParameter.CustomParams.Add("url", this.GetDownloadUrl());

            return dynamicFormShowParameter;
        }

        private string GetDownloadUrl()
        {
            string fileId = GetPropertyValue<string>("FileId");

            string fileServerUrl = BusinessDataServiceHelper.GetFileServerUrl(this.Context);

            if (!string.IsNullOrWhiteSpace(fileServerUrl) && !string.IsNullOrWhiteSpace(fileId))
            {
                // 调用文件服务的下载文件服务，生成一个url资源，用户点击此URL时时，可以下载文件
                return $"{fileServerUrl}download.aspx?fileId={fileId}&t={DateTime.Now.Ticks}&token={this.Context.UserToken}";
            }

            return string.Empty;
        }
    }
}