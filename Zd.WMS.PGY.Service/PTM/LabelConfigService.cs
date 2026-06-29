using Kingdee.BOS;
using Kingdee.BOS.Core.Metadata;
using Kingdee.BOS.Core.Metadata.FieldElement;
using Kingdee.BOS.Core.SqlBuilder;
using Kingdee.BOS.Orm.DataEntity;
using Kingdee.BOS.ServiceHelper;
using System;
using System.Collections.Generic;
using System.Linq;
using Zd.WMS.PGY.Core;
using Zd.WMS.PGY.Dto.PTM;
using Zd.WMS.PGY.Model.PTM;
using Zd.WMS.PGY.Service.Base;
using Zd.WMS.PGY.Util;

namespace Zd.WMS.PGY.Service.PTM
{
    /// <summary> 
    /// 标签配置 
    /// </summary>  

    public class LabelConfigService : BaseService
    {

        /// <summary>
        /// 构造函数
        /// </summary>
        /// <param name="context">上下文对象</param>
        public LabelConfigService(Context context) : base(context, FormConstants.MES_LabelConfig)
        {

        }

        /// <summary>
        /// 创建LabelConfig
        /// </summary>
        /// <returns></returns>
        public virtual LabelConfig CreateLabelConfig()
        {
            return new LabelConfig(new DynamicObject(this.BusinessInfo.GetDynamicObjectType()), this.Context);
        }

        /// <summary>
        /// 加载ById
        /// </summary>
        /// <param name="pkId">主键内码</param>
        /// <returns></returns>
        public virtual LabelConfig LoadById(long pkId)
        {
            if (pkId > 0)
            {
                DynamicObject dynamicObject = base.LoadSingle(pkId);

                if (dynamicObject != null)
                {
                    return new LabelConfig(dynamicObject, this.Context);
                }
            }

            return null;
        }

        /// <summary>
        /// 加载LabelConfigListByLabelType
        /// </summary>
        /// <param name="labelType">labelType</param>
        /// <returns></returns>
        public virtual List<LabelConfig> LoadLabelConfigListByLabelType(string labelType)
        {
            if (!string.IsNullOrEmpty(labelType))
            {
                DynamicObject[] dynamicObjectCollection = base.LoadEffectiveBaseData($"FLABELTYPE = '{labelType}'", "FAPPROVEDATE DESC");

                if (dynamicObjectCollection != null && dynamicObjectCollection.Length > 0)
                {
                    return InstanceHelper.BatchInstanceModel<LabelConfig>(dynamicObjectCollection, Context);
                }
            }

            return new List<LabelConfig>();
        }

        /// <summary>
        /// 加载LabelConfigListByLabelConfigIdList
        /// </summary>
        /// <param name="labelConfigIdList">labelConfigIdList</param>
        /// <returns></returns>
        public virtual List<LabelConfig> LoadLabelConfigListByLabelConfigIdList(List<long> labelConfigIdList)
        {
            if (labelConfigIdList != null && labelConfigIdList.Count > 0)
            {
                DynamicObject[] dynamicObjectCollection = base.LoadEffectiveBaseData($"FID IN ({string.Join(",", labelConfigIdList)})");

                if (dynamicObjectCollection != null && dynamicObjectCollection.Length > 0)
                {
                    return InstanceHelper.BatchInstanceModel<LabelConfig>(dynamicObjectCollection, this.Context).OrderBy(p => p.Id).ThenBy(p => p.Number).ToList();
                }
            }

            return new List<LabelConfig>();
        }

        /// <summary>
        /// 根据标签类型获取标签配置信息
        /// </summary>
        /// <param name="orgId"></param>
        /// <param name="labelType"></param>
        /// <param name="customerId"></param>
        /// <param name="materialLevel"></param>
        /// <returns></returns>
        public virtual LabelConfigOutput GetLabelConfigOutput(long orgId, string labelType, long customerId)
        {
            if (!string.IsNullOrWhiteSpace(labelType))
            {
                List<LabelConfig> labelConfigList = this.LoadLabelConfigListByLabelType(labelType);

                if (labelConfigList != null && labelConfigList.Count > 0)
                {
                    labelConfigList = labelConfigList.OrderByDescending(p => p.ApproveDate).ToList();

                    LabelConfig labelConfig = null;

                    if (customerId > 0)
                    {
                        labelConfig = labelConfigList.Find(p => p.UseOrgId == orgId && p.CustomerId == customerId);
                    }

                    if (!(labelConfig != null && labelConfig.Id > 0))
                    {
                        labelConfig = labelConfigList.Find(p => p.UseOrgId == orgId && p.CustomerId == 0);
                    }

                    return this.ConvertLabelConfigToOutputDto(labelConfig);
                }
            }

            return null;
        }

        /// <summary>
        ///  根据标签类型获取标签配置信息 列表
        /// </summary>
        /// <param name="orgId"></param>
        /// <param name="labelType"></param>
        /// <param name="customerId"></param>
        /// <returns></returns>
        public List<LabelConfigOutput> GetLabelConfigListOutputByLabelType(long orgId, string labelType, long customerId)
        {
            List<LabelConfig> labelList = new List<LabelConfig>();
            if (!string.IsNullOrWhiteSpace(labelType))
            {
                List<LabelConfig> labelConfigList = this.LoadLabelConfigListByLabelType(labelType);

                if (labelConfigList != null && labelConfigList.Count > 0)
                {
                    labelConfigList = labelConfigList.OrderByDescending(p => p.ApproveDate).ToList();

                    if (customerId > 0)
                    {
                        labelList = labelConfigList.FindAll(p => p.UseOrgId == orgId && p.CustomerId == customerId);
                    }

                    if (labelList == null || labelList.Count == 0)
                    {
                        labelList = labelConfigList.FindAll(p => p.UseOrgId == orgId && p.CustomerId == 0);
                    }

                    return this.ConvertLabelConfigToOutputDto(labelList);
                }
            }

            return new List<LabelConfigOutput>();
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
                LabelTemplateService labelTemplateService = new LabelTemplateService(this.Context);

                LabelTemplate labelTemplate = labelTemplateService.LoadById(labelConfig.LabelTemplateId);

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
        /// 获取标签K3Cloud套打数据
        /// </summary>
        /// <param name="labelSourceBill"></param>
        /// <param name="pkIdList"></param>
        /// <returns></returns>
        public virtual DynamicObject[] GetLabelPrintDataArrayByLabelSourceBillIdList(string labelSourceBill, List<long> pkIdList)
        {
            if (!string.IsNullOrEmpty(labelSourceBill) && pkIdList != null && pkIdList.Count > 0)
            {
                return this.GetDynamicObjectArray(labelSourceBill, $"FID IN ({string.Join(",", pkIdList)})");
            }

            return null;
        }

        /// <summary>
        /// 加载业务对象数据包(单据、基础资料)
        /// </summary>
        /// <param name="formId">业务对象唯一标识</param>
        /// <param name="filters">自定义过滤条件</param>
        /// <returns>返回DynamicObject[]动态数据包数组</returns>
        public virtual DynamicObject[] GetDynamicObjectArray(string formId, string filters = "")
        {
            FormMetadata formMetadata = MetaDataServiceHelper.Load(this.Context, formId) as FormMetadata;

            QueryBuilderParemeter queryBuilderParemeter = new QueryBuilderParemeter
            {
                FormId = formId,
                FilterClauseWihtKey = filters,
                BusinessInfo = formMetadata.BusinessInfo
            };

            DynamicObject[] dynamicObjects = BusinessDataServiceHelper.Load(this.Context, formMetadata.BusinessInfo.GetDynamicObjectType(), queryBuilderParemeter);

            if (dynamicObjects == null || dynamicObjects.Length == 0)
            {
                return dynamicObjects;
            }

            // 将枚举值改成枚举描述,if error not throw
            try
            {
                formMetadata.BusinessInfo.Elements?.Where(p => p.ElementType.Equals(DynamicObjectElementType.EnumObject))?.ToList().ForEach(element =>
                {
                    var comboField = element as ComboField;

                    string propertyName = comboField.PropertyName;

                    var enumItems = comboField.EnumObject["Items"] as DynamicObjectCollection;

                    if (comboField.EntityKey.ToUpper().Equals("FBILLHEAD"))
                    {
                        dynamicObjects.ToList().ForEach(dynamicObject =>
                        {
                            if (dynamicObject[propertyName] != null && !string.IsNullOrWhiteSpace(dynamicObject[propertyName].ToString()))
                            {
                                dynamicObject[propertyName] = comboField.GetEnumItemName(dynamicObject[propertyName]);
                            }
                        });
                    }
                    else
                    {
                        dynamicObjects.ToList().ForEach(dynamicObject =>
                        {
                            if (dynamicObject[comboField.EntityKey] != null)
                            {
                                var entityList = dynamicObject[comboField.EntityKey] as DynamicObjectCollection;
                                if (entityList != null)
                                {
                                    foreach (var entity in entityList)
                                    {
                                        if (!string.IsNullOrWhiteSpace(entity[propertyName].ToString()))
                                        {
                                            entity[propertyName] = comboField.GetEnumItemName(entity[propertyName]);
                                        }
                                    }
                                }
                            }
                        });
                    }

                });
            }
            catch (Exception)
            {
                //
            }

            return dynamicObjects;
        }

    }
}