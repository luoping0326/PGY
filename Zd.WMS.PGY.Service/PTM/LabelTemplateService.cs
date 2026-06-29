
using Kingdee.BOS;
using Kingdee.BOS.Core.Metadata;
using Kingdee.BOS.Orm.DataEntity;
using Kingdee.BOS.ServiceHelper;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using Zd.WMS.PGY.Core;
using Zd.WMS.PGY.Dto;
using Zd.WMS.PGY.Dto.PTM;
using Zd.WMS.PGY.Model.PTM;
using Zd.WMS.PGY.Service.Base;
using Zd.WMS.PGY.Util;

namespace Zd.WMS.PGY.Service.PTM
{
    /// <summary> 
    /// 标签模板 
    /// </summary>  

    public class LabelTemplateService : BaseService
    {

        /// <summary>
        /// 构造函数
        /// </summary>
        /// <param name="context">上下文对象</param>
        public LabelTemplateService(Context context) : base(context, FormConstants.MES_LabelTemplate)
        {

        }

        /// <summary>
        /// 创建LabelTemplate
        /// </summary>
        /// <returns></returns>
        public virtual LabelTemplate CreateLabelTemplate()
        {
            return new LabelTemplate(new DynamicObject(this.BusinessInfo.GetDynamicObjectType()), this.Context);
        }

        /// <summary>
        /// 加载ById
        /// </summary>
        /// <param name="pkId">主键内码</param>
        /// <returns></returns>
        public virtual LabelTemplate LoadById(long pkId)
        {
            if (pkId > 0)
            {
                DynamicObject dynamicObject = base.LoadSingle(pkId);

                if (dynamicObject != null)
                {
                    return new LabelTemplate(dynamicObject, this.Context);
                }
            }

            return null;
        }

        /// <summary>
        /// 加载ByFileId
        /// </summary>
        /// <param name="fileId">fileId</param>
        /// <returns></returns>
        public virtual List<LabelTemplate> LoadByFileId(string fileId)
        {
            if (!string.IsNullOrEmpty(fileId))
            {
                DynamicObject[] dynamicObjectCollection = base.LoadEffectiveBaseData($"FFILEID = '{fileId}'", "FAPPROVEDATE DESC");

                if (dynamicObjectCollection != null && dynamicObjectCollection.Length > 0)
                {
                    return InstanceHelper.BatchInstanceModel<LabelTemplate>(dynamicObjectCollection, Context);
                }
            }

            return new List<LabelTemplate>();
        }

        /// <summary>
        /// 加载ByIdList
        /// </summary>
        /// <param name="pkIdList">pkIdList</param>
        /// <returns></returns>
        public virtual List<LabelTemplate> LoadByIdList(List<long> pkIdList)
        {
            if (pkIdList != null && pkIdList.Count > 0)
            {
                DynamicObject[] dynamicObjectCollection = LoadEffectiveBaseData($"FID IN ({string.Join(",", pkIdList)})", "FAPPROVEDATE DESC");

                if (dynamicObjectCollection != null && dynamicObjectCollection.Length > 0)
                {
                    return InstanceHelper.BatchInstanceModel<LabelTemplate>(dynamicObjectCollection, Context);
                }
            }

            return new List<LabelTemplate>();
        }

        /// <summary>
        /// 加载ByDetails
        /// </summary>
        /// <param name="modelType">modelType</param>
        /// <param name="sourceBill">sourceBill</param>
        /// <returns></returns>
        public virtual List<LabelTemplate> LoadByDetails(string modelType, string sourceBill)
        {
            if (!string.IsNullOrWhiteSpace(modelType) && !string.IsNullOrWhiteSpace(sourceBill))
            {
                DynamicObject[] dynamicObjectCollection = base.LoadEffectiveBaseData($"FMODELTYPE = '{modelType}' AND FSOURCEBILL = '{sourceBill}'");

                if (dynamicObjectCollection != null && dynamicObjectCollection.Length > 0)
                {
                    return InstanceHelper.BatchInstanceModel<LabelTemplate>(dynamicObjectCollection, Context);
                }
            }

            return new List<LabelTemplate>();
        }

        /// <summary>
        /// 加载ByDetails
        /// </summary>
        /// <param name="modelType">modelType</param>
        /// <param name="sourceBill">sourceBill</param>
        /// <param name="printModel">printModel</param>
        /// <returns></returns>
        public virtual List<LabelTemplate> LoadByDetails(string modelType, string sourceBill, string printModel)
        {
            if (!string.IsNullOrWhiteSpace(modelType) && !string.IsNullOrWhiteSpace(sourceBill) && !string.IsNullOrWhiteSpace(printModel))
            {
                DynamicObject[] dynamicObjectCollection = base.LoadByFilterString($"FMODELTYPE = '{modelType}' AND FSOURCEBILL = '{sourceBill}' AND FPRINTMODEL = '{printModel}' AND FDOCUMENTSTATUS != 'Z'");

                if (dynamicObjectCollection != null && dynamicObjectCollection.Length > 0)
                {
                    return InstanceHelper.BatchInstanceModel<LabelTemplate>(dynamicObjectCollection, Context);
                }
            }

            return new List<LabelTemplate>();
        }

        /// <summary>
        /// 为批量生成标签模板文件定义表(主表)
        /// </summary>
        /// <returns></returns>
        public virtual DataTable CreateTableForLabelTemplate()
        {
            DataTable dataTable = new DataTable
            {
                TableName = TableConstants.MES_LabelTemplate
            };

            var idCol = dataTable.Columns.Add("FID");
            idCol.DataType = typeof(long);

            var masterIdCol = dataTable.Columns.Add("FMasterId");
            masterIdCol.DataType = typeof(long);

            var createOrgIdCol = dataTable.Columns.Add("FCREATEORGID");
            createOrgIdCol.DataType = typeof(long);

            var useOrgIdCol = dataTable.Columns.Add("FUSEORGID");
            useOrgIdCol.DataType = typeof(long);

            var numberCol = dataTable.Columns.Add("FNUMBER");
            numberCol.DataType = typeof(string);

            var LabelTemplateCol = dataTable.Columns.Add("FLabelTemplate");
            LabelTemplateCol.DataType = typeof(string);

            var printerCol = dataTable.Columns.Add("FPRINTER");
            printerCol.DataType = typeof(string);

            var fileIdCol = dataTable.Columns.Add("FFILEID");
            fileIdCol.DataType = typeof(string);

            var documentStatusCol = dataTable.Columns.Add("FDOCUMENTSTATUS");
            documentStatusCol.DataType = typeof(string);

            var forbidStatusCol = dataTable.Columns.Add("FFORBIDSTATUS");
            forbidStatusCol.DataType = typeof(string);

            var creatorIdCol = dataTable.Columns.Add("FCREATORID");
            creatorIdCol.DataType = typeof(long);

            var creatorDateCol = dataTable.Columns.Add("FCREATEDATE");
            creatorDateCol.DataType = typeof(DateTime);

            var modifierIdCol = dataTable.Columns.Add("FMODIFIERID");
            modifierIdCol.DataType = typeof(long);

            var modifyDateCol = dataTable.Columns.Add("FMODIFYDATE");
            modifyDateCol.DataType = typeof(DateTime);

            var approverIdCol = dataTable.Columns.Add("FAPPROVERID");
            approverIdCol.DataType = typeof(long);

            var approveDateCol = dataTable.Columns.Add("FAPPROVEDATE");
            approveDateCol.DataType = typeof(DateTime);

            var sourceIdCol = dataTable.Columns.Add("FSOURCEID");
            sourceIdCol.DataType = typeof(string);

            var sourceBillCol = dataTable.Columns.Add("FSOURCEBILL");
            sourceBillCol.DataType = typeof(string);

            var printModelCol = dataTable.Columns.Add("FPRINTMODEL");
            printModelCol.DataType = typeof(string);

            var modelTypeCol = dataTable.Columns.Add("FMODELTYPE");
            modelTypeCol.DataType = typeof(string);

            return dataTable;
        }

        /// <summary>
        /// 为批量生成标签模板文件定义表(_L表)
        /// </summary>
        /// <returns></returns>
        public virtual DataTable CreateTableForLabelTemplateName()
        {
            DataTable dataTable = new DataTable
            {
                TableName = TableConstants.MES_LabelTemplate_L
            };

            var pkIdCol = dataTable.Columns.Add("FPKID");
            pkIdCol.DataType = typeof(long);

            var idCol = dataTable.Columns.Add("FID");
            idCol.DataType = typeof(long);

            var localIdCol = dataTable.Columns.Add("FLocaleID");
            localIdCol.DataType = typeof(long);

            var nameCol = dataTable.Columns.Add("FNAME");
            nameCol.DataType = typeof(string);

            var descriptionCol = dataTable.Columns.Add("FDESCRIPTION");
            descriptionCol.DataType = typeof(string);

            return dataTable;
        }

        /// <summary>
        /// 批量生成标签模板文件
        /// </summary>
        /// <param name="dynamicObjectCollection"></param>
        /// <param name="dataTable"></param>
        /// <returns></returns>
        public virtual long[] BatchCreateLabelTemplate(DynamicObjectCollection dynamicObjectCollection, DataTable dataTable)
        {
            long[] pkIds = DBServiceHelper.GetSequenceInt64(this.Context, TableConstants.MES_LabelTemplate, dynamicObjectCollection.Count()).ToArray();

            int index = 0;

            foreach (DynamicObject dynamicObject in dynamicObjectCollection)
            {
                DataRow dataRow = dataTable.NewRow();

                dataRow[0] = pkIds[index];
                dataRow[1] = pkIds[index];
                dataRow[2] = this.Context.CurrentOrganizationInfo.ID;
                dataRow[3] = this.Context.CurrentOrganizationInfo.ID;
                dataRow[4] = $"BQMB{pkIds[index].ToString().PadLeft(8, '0')}";
                dataRow[5] = dynamicObject.GetPropertyValue<string>("LabelTemplate");
                dataRow[6] = string.IsNullOrWhiteSpace(dynamicObject.GetPropertyValue<string>("Printer")) ? string.Empty : dynamicObject.GetPropertyValue<string>("Printer");
                dataRow[7] = dynamicObject.GetPropertyValue<string>("FileId");
                dataRow[8] = "A";
                dataRow[9] = "A";
                dataRow[10] = this.Context.UserId;
                dataRow[11] = DateTime.Today;
                dataRow[12] = this.Context.UserId;
                dataRow[13] = DateTime.Today;
                dataRow[14] = this.Context.UserId;
                dataRow[15] = DateTime.Today;
                dataRow[16] = string.Empty;
                dataRow[17] = string.Empty;
                dataRow[18] = string.Empty;
                dataRow[19] = string.IsNullOrWhiteSpace(dynamicObject.GetPropertyValue<string>("ModelType")) ? string.Empty : dynamicObject.GetPropertyValue<string>("ModelType");

                dataTable.Rows.Add(dataRow);

                index++;
            }

            return pkIds;
        }

        /// <summary>
        /// 批量生成标签模板文件(_L表)
        /// </summary>
        /// <param name="dynamicObjectCollection"></param>
        /// <param name="dataTable"></param>
        /// <param name="ids"></param>
        /// <returns></returns>
        public virtual long[] BatchCreateLabelTemplate_L(DynamicObjectCollection dynamicObjectCollection, DataTable dataTable, long[] ids)
        {
            long[] pkIds = DBServiceHelper.GetSequenceInt64(Context, TableConstants.MES_LabelTemplate_L, dynamicObjectCollection.Count()).ToArray();

            int index = 0;

            foreach (DynamicObject dynamicObject in dynamicObjectCollection)
            {
                DataRow dataRow = dataTable.NewRow();

                dataRow[0] = pkIds[index];
                dataRow[1] = ids[index];
                dataRow[2] = 2052;
                dataRow[3] = dynamicObject.GetPropertyValue<string>("LabelTemplate");
                dataRow[4] = string.Empty;

                dataTable.Rows.Add(dataRow);

                index++;
            }

            return pkIds;
        }

        /// <summary>
        /// 获取PrintModelList
        /// </summary>
        /// <param name="sourceBill">sourceBill</param>
        /// <returns></returns>
        public virtual List<EnumItem> GetPrintModelList(string sourceBill)
        {
            List<EnumItem> enumItemList = new List<EnumItem>();

            if (!string.IsNullOrWhiteSpace(sourceBill))
            {
                string strSql = $@"/*dialect*/
SELECT t1.FID,
       ISNULL(t2.FNAME, '') AS FNAME
FROM   T_META_OBJECTTYPE AS t1
       LEFT OUTER JOIN T_META_OBJECTTYPE_L AS t2
	     ON t1.FID = t2.FID
		    AND t2.FLOCALEID = 2052
WHERE  t1.FBASEOBJECTID = '{sourceBill}'";

                DynamicObjectCollection dynamicObjectCollection = DBServiceHelper.ExecuteDynamicObject(this.Context, strSql);

                if (dynamicObjectCollection != null && dynamicObjectCollection.Count > 0)
                {
                    foreach (DynamicObject dynamicObject in dynamicObjectCollection)
                    {
                        enumItemList.Add(new EnumItem
                        {
                            Value = dynamicObject.GetPropertyValue<string>("FID"),
                            Caption = new LocaleValue(dynamicObject.GetPropertyValue<string>("FNAME"))
                        });
                    }
                }
            }

            return enumItemList;
        }

        /// <summary>
        /// 根据标签模板内码获取标签模板信息
        /// </summary>
        /// <param name="labelTemplateId"></param>
        /// <returns></returns>
        public virtual LabelTemplateOutput GetLabelTemplateOutputById(long labelTemplateId)
        {
            if (labelTemplateId > 0)
            {
                LabelTemplate labelTemplate = this.LoadById(labelTemplateId);

                if (labelTemplate != null)
                {
                    return this.ConvertLabelTemplateToOutputDto(labelTemplate);
                }
            }

            return null;
        }

        /// <summary>
        /// 根据标签模板内码集合获取标签模板信息集合
        /// </summary>
        /// <param name="labelConfigIdList"></param>
        /// <returns></returns>
        public List<LabelTemplateOutput> GetLabelTemplateListByIdList(List<long> labelTemplateIdList)
        {
            return this.ConvertLabelTemplateListToOutputDtoList(this.LoadByIdList(labelTemplateIdList));
        }

        /// <summary>
        /// 转换LabelTemplateListToOutputDtoList
        /// </summary>
        /// <param name="labelTemplateList">labelTemplateList</param>
        /// <returns></returns>
        private List<LabelTemplateOutput> ConvertLabelTemplateListToOutputDtoList(List<LabelTemplate> labelTemplateList)
        {
            if (labelTemplateList != null && labelTemplateList.Count > 0)
            {
                return labelTemplateList.Select(p => this.ConvertLabelTemplateToOutputDto(p)).ToList();
            }

            return new List<LabelTemplateOutput>();
        }

        /// <summary>
        /// 根据标签配置内码集合获取标签配置信息集合
        /// </summary>
        /// <param name="labelConfigIdList"></param>
        /// <returns></returns>
        public List<LabelConfigOutput> LoadLabelConfigListByIdList(List<long> labelConfigIdList)
        {
            LabelConfigService service = new LabelConfigService(this.Context);
            return this.ConvertLabelConfigToOutputDto(service.LoadLabelConfigListByLabelConfigIdList(labelConfigIdList));
        }

        /// <summary>
        /// 获取标签配置信息转换为输出Dto
        /// </summary>
        /// <param name="labelConfig"></param>
        /// <returns></returns>
        private List<LabelConfigOutput> ConvertLabelConfigToOutputDto(List<LabelConfig> labelConfigList)
        {
            if (labelConfigList != null && labelConfigList.Count > 0)
            {
                return labelConfigList.Select(p => this.ConvertLabelConfigToOutputDto(p)).ToList();
            }

            return new List<LabelConfigOutput>();
        }

        /// <summary>
        /// 获取标签配置信息转换为输出Dto
        /// </summary>
        /// <param name="labelConfig"></param>
        /// <returns></returns>
        public virtual LabelConfigOutput ConvertLabelConfigToOutputDto(LabelConfig labelConfig)
        {
            if (labelConfig != null && labelConfig.LabelTemplateId > 0)
            {
                LabelTemplate labelTemplate = this.LoadById(labelConfig.LabelTemplateId);

                if (labelTemplate != null && labelTemplate.Id > 0)
                {
                    LabelConfigOutput labelConfigOutput = new LabelConfigOutput
                    {
                        LabelConfigId = labelConfig.Id,
                        LabelConfigNumber = labelConfig.Number,
                        LabelConfigName = labelConfig.Name,

                        LabelType = labelConfig.LabelType,
                        MaterialLevel = labelConfig.MaterialLevel,

                        LabelTemplateId = labelConfig.LabelTemplateId,
                        LabelTemplateNumber = labelConfig.LabelTemplateNumber,
                        LabelTemplateName = labelConfig.LabelTemplateName,

                        LabelSourceBill = labelTemplate.SourceBill,
                        TemplateType = labelTemplate.ModelType,

                        CustomerId = labelConfig.CustomerId,
                        CustomerNumber = labelConfig.CustomerNumber,
                        CustomerName = labelConfig.CustomerName,

                        PrinterTypeId = labelConfig.PrinterTypeId,
                        PrinterTypeNumber = labelConfig.PrinterTypeNumber,
                        PrinterTypeName = labelConfig.PrinterTypeName,

                        PrinterName = labelConfig.PrinterName,

                        PrintCount = labelConfig.PrintCount
                    };

                    if (labelTemplate.ModelType.Equals(LabelModelTypeEnum.K3Cloud, StringComparison.OrdinalIgnoreCase))
                    {
                        labelConfigOutput.TemplateId = labelTemplate.PrintModel;
                        labelConfigOutput.TemplateName = labelTemplate.PrintModel;
                    }
                    else
                    {
                        labelConfigOutput.TemplateId = labelTemplate.LabelTemplateId;
                        labelConfigOutput.TemplateName = labelTemplate.LabelTemplateName;
                    }

                    return labelConfigOutput;
                }
            }

            return new LabelConfigOutput();
        }

        /// <summary>
        /// 获取模板信息
        /// </summary>
        /// <param name="labelTemplate"></param>
        /// <returns></returns>
        private LabelTemplateOutput ConvertLabelTemplateToOutputDto(LabelTemplate labelTemplate)
        {
            LabelTemplateOutput labelTemplateOutput = new LabelTemplateOutput
            {
                LabelTemplateId = labelTemplate.Id,
                LabelTemplateNumber = labelTemplate.Number,
                LabelTemplateName = labelTemplate.Name
            };

            if (labelTemplate.ApproveDate.HasValue)
            {
                labelTemplateOutput.TimeStampValue = labelTemplate.ApproveDate.Value.ToString("yyyy-MM-dd HH:mm:ss.fff");
            }

            labelTemplateOutput.TemplateType = labelTemplate.ModelType;

            if (labelTemplate.ModelType.Equals(LabelModelTypeEnum.K3Cloud, StringComparison.OrdinalIgnoreCase))
            {
                ObjectTypeOutput objectTypeOutput = K3CloudPrintHelper.GetTemplateFileXml(this.Context, labelTemplate.PrintModel);

                if (objectTypeOutput != null)
                {
                    labelTemplateOutput.TemplateId = labelTemplate.PrintModel;
                    labelTemplateOutput.TemplateName = objectTypeOutput.Name;
                    labelTemplateOutput.TemplateXml = objectTypeOutput.KernelXml;
                }
            }
            else
            {
                labelTemplateOutput.TemplateId = labelTemplate.LabelTemplateId;
                labelTemplateOutput.TemplateName = labelTemplate.LabelTemplateName;
                //labelTemplateOutput.TemplateUrl = K3CloudFileHelper.GetDownloadFileUrl(this.Context, labelTemplate.LabelTemplateId);
            }

            return labelTemplateOutput;
        }

        /// <summary>
        /// 获取正在使用的最新标签模板文件信息集合
        /// </summary>
        /// <returns></returns>
        public virtual List<LabelTemplate> GetUsedNewestLabelTemplateList()
        {
            string strSql = $@"FID IN (SELECT t.FID
FROM   ((SELECT t.FID
         FROM   (SELECT t1.FID,
                        ROW_NUMBER() OVER (PARTITION BY t1.FSOURCEBILL, t1.FPRINTMODEL ORDER BY FAPPROVEDATE DESC) AS FROWNUMBER
                 FROM   MES_T_LabelTemplate AS t1
                 WHERE  t1.FMODELTYPE = '{LabelModelTypeEnum.K3Cloud}'
                        AND t1.FSOURCEBILL IS NOT NULL
                        AND t1.FSOURCEBILL <> ' '
                        AND t1.FPRINTMODEL IS NOT NULL
                        AND t1.FPRINTMODEL <> ' '
                        AND EXISTS(SELECT 1
                                   FROM   MES_T_LABELCONFIG AS t2
                                   WHERE  t1.FID = t2.FLabelTemplateID
                                          AND t2.FDOCUMENTSTATUS = '{DocumentStatusEnum.已审核}'
                                          AND t2.FFORBIDSTATUS = '{ForbidStatusEnum.否}')
                        AND t1.FDOCUMENTSTATUS = '{DocumentStatusEnum.已审核}'
                        AND t1.FFORBIDSTATUS = '{ForbidStatusEnum.否}') AS t
         WHERE  t.FROWNUMBER = 1)
        UNION
        (SELECT t.FID
         FROM   (SELECT t1.FID,
                        ROW_NUMBER() OVER (PARTITION BY t1.FFILEID ORDER BY FAPPROVEDATE DESC) AS FROWNUMBER
                 FROM   MES_T_LabelTemplate AS t1
                 WHERE  t1.FMODELTYPE <> '{LabelModelTypeEnum.K3Cloud}'
                        AND t1.FFILEID IS NOT NULL
                        AND t1.FFILEID <> ' '
                        AND EXISTS(SELECT 1
                                   FROM   MES_T_LABELCONFIG AS t2
                                   WHERE  t1.FID = t2.FLabelTemplateID
                                          AND t2.FDOCUMENTSTATUS = '{DocumentStatusEnum.已审核}'
                                          AND t2.FFORBIDSTATUS = '{ForbidStatusEnum.否}')
                        AND t1.FDOCUMENTSTATUS = '{DocumentStatusEnum.已审核}'
                        AND t1.FFORBIDSTATUS = '{ForbidStatusEnum.否}') AS t
         WHERE  t.FROWNUMBER = 1)) AS t)";

            DynamicObject[] dynamicObjectCollection = LoadEffectiveBaseData(strSql, "FMODELTYPE, FID ASC");

            if (dynamicObjectCollection != null && dynamicObjectCollection.Length > 0)
            {
                return InstanceHelper.BatchInstanceModel<LabelTemplate>(dynamicObjectCollection, Context);
            }

            return new List<LabelTemplate>();
        }
    }
}