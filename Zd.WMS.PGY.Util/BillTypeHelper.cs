using Kingdee.BOS.Core.Metadata.ConvertElement;
using System.Collections.ObjectModel;
using System.Collections.Generic;
using Kingdee.BOS.Orm.DataEntity;
using Kingdee.BOS.ServiceHelper;
using Kingdee.BOS.Core.Metadata;
using Kingdee.BOS.Contracts;
using Kingdee.BOS.App;
using Kingdee.BOS;
using System.Linq;
using System;

namespace Zd.WMS.PGY.Util
{
    /// <summary>
    /// 单据类型
    /// </summary>
    public class BillTypeHelper
    {
        /// <summary>        
        /// 读取单据类型参数 
        /// </summary> 
        /// <param name="context">上下文</param>
        /// <param name="businessInfo">业务对象</param> 
        /// <param name="billTypeId">单据类型内码</param> 
        /// <param name="parameterName">单据类型参数的实体属性名</param> 
        /// <returns></returns> 
        public static object ReadBillTypeParameter(Context context, BusinessInfo businessInfo, string billTypeId, string parameterName)
        {
            // 获取单据类型参数的业务对象标识           
            string billTypeParaFormId = businessInfo.GetForm().BillTypePara;

            if (string.IsNullOrWhiteSpace(billTypeParaFormId))
            {
                billTypeParaFormId = "BOS_BILLTYPEPARAMODEL";
            }

            FormMetadata formMetadata = FormMetaDataCache.GetCachedFormMetaData(context, billTypeParaFormId);

            // 读取单据类型参数包           
            DynamicObject dynamicObject = BusinessDataServiceHelper.LoadBillTypePara(context, formMetadata.BusinessInfo, billTypeId);

            // 从单据类型参数包中获取某一个参数           
            if (dynamicObject != null && dynamicObject.DynamicObjectType.Properties.ContainsKey(parameterName))
            {
                return dynamicObject[parameterName];
            }

            return null;
        }

        /// <summary>        
        /// 保存单据类型参数       
        /// </summary>       
        /// <param name="context">上下文</param>        
        /// <param name="businessInfo">业务对象</param>   
        /// <param name="billTypeId">单据类型内码</param>    
        /// <param name="parameterName">单据类型参数的实体属性名</param>    
        /// <param name="parameterValue">单据类型参数值</param>      
        /// <returns></returns>        
        public static bool WriteBillTypeParameter(Context context, BusinessInfo businessInfo, string billTypeId, string parameterName, object parameterValue)
        {
            // 获取单据类型参数的业务对象标识         
            string billTypeParaFormId = businessInfo.GetForm().BillTypePara;

            if (string.IsNullOrWhiteSpace(billTypeParaFormId))
            {
                billTypeParaFormId = "BOS_BILLTYPEPARAMODEL";
            }

            FormMetadata formMetadata = FormMetaDataCache.GetCachedFormMetaData(context, billTypeParaFormId);

            // 读取单据类型参数包           
            DynamicObject dynamicObject = BusinessDataServiceHelper.LoadBillTypePara(context, formMetadata.BusinessInfo, billTypeId);

            // 从单据类型参数包中获取某一个参数         
            if (dynamicObject != null && dynamicObject.DynamicObjectType.Properties.Contains(parameterName))
            {
                dynamicObject[parameterName] = parameterValue;

                return BusinessDataServiceHelper.SaveBillTypePara(context, formMetadata.BusinessInfo, billTypeId, dynamicObject);
            }

            return false;
        }

        /// <summary>
        /// 获取转换规则中对应的目标单据的单据类型
        /// </summary>
        /// <param name="context"></param>
        /// <param name="businessInfo">源单的BusinessInfo</param>
        /// <param name="sourceBillTypeId"></param>
        /// <param name="targetFormId"></param>
        /// <returns></returns>
        public static string GetTargetBillTypeId(Context context, BusinessInfo businessInfo, string sourceBillTypeId, string targetFormId)
        {
            IConvertService convertService = ServiceHelper.GetService<IConvertService>();

            List<ConvertRuleElement> convertRuleElementList = convertService.GetConvertRules(context, businessInfo.GetForm().Id, targetFormId);

            if (!(convertRuleElementList != null && convertRuleElementList.Count > 0))
            {
                throw new Exception("未找到单据转换规则");
            }

            ConvertRuleElement convertRuleElement = convertRuleElementList.FirstOrDefault(t => t.IsDefault);

            if (convertRuleElement == null)
            {
                throw new Exception("未定义默认转换规则！");
            }

            //如果规则设置了目标单据类型，必须设置TargetBillTypeId
            Collection<ConvertPolicyElement> convertPolicyElementCollection = convertRuleElement.Policies;

            //单据类型映射
            ConvertPolicyElement convertPolicyElement = convertPolicyElementCollection.Where(p => p is BillTypeMapPolicyElement).FirstOrDefault();

            if (convertPolicyElement != null)
            {
                if (convertPolicyElement is BillTypeMapPolicyElement billTypeMapPolicyElement)
                {
                    Collection<BillTypeMapElement> billTypeMapElementCollection = billTypeMapPolicyElement.BillTypeMaps;

                    if (billTypeMapElementCollection != null)
                    {
                        foreach (BillTypeMapElement billTypeMapElement in billTypeMapElementCollection)
                        {
                            string sTypeId = billTypeMapElement.SourceBillTypeId == "(None)" ? "" : billTypeMapElement.SourceBillTypeId;
                            string tTypeId = billTypeMapElement.TargetBillTypeId == "(None)" ? "" : billTypeMapElement.TargetBillTypeId;

                            if (sTypeId == sourceBillTypeId || sTypeId == "(All)") //单据类型如果为全部，可以写(All)
                            {
                                return tTypeId;
                            }
                        }
                    }
                }
            }

            //源单单据类型在单据类型映射关系中找不到，则获取目标单据的默认单据类型
            return GetDefaultBillTypeId(context, convertRuleElement.TargetFormId);
        }

        /// <summary>
        /// 获取转换规则中对应的目标单据的单据类型
        /// </summary>
        /// <param name="context"></param>
        /// <param name="sourceFormId"></param>
        /// <param name="sourceBillTypeId"></param>
        /// <param name="targetFormId"></param>
        /// <param name="convertRuleId"></param>
        /// <returns></returns>
        /// <exception cref="Exception"></exception>
        public static string GetTargetBillTypeId(Context context, string sourceFormId, string sourceBillTypeId, string targetFormId, string convertRuleId = "")
        {
            IConvertService convertService = ServiceHelper.GetService<IConvertService>();

            List<ConvertRuleElement> convertRuleElementList = convertService.GetConvertRules(context, sourceFormId, targetFormId);

            if (!(convertRuleElementList != null && convertRuleElementList.Count > 0))
            {
                throw new Exception("未找到单据转换规则");
            }

            ConvertRuleElement convertRuleElement = null;

            if (string.IsNullOrWhiteSpace(convertRuleId))
            {
                convertRuleElement = convertRuleElementList.Where(r => r.Invisible == false && r.IsDefault == true).FirstOrDefault();

                if (convertRuleElement == null)
                {
                    convertRuleElement = convertRuleElementList.Where(r => r.IsDefault == true).FirstOrDefault();
                }
            }
            else
            {
                convertRuleElement = convertRuleElementList.Where(r => r.Id == convertRuleId).FirstOrDefault();
            }

            if (convertRuleElement == null)
            {
                convertRuleElement = convertRuleElementList.FirstOrDefault();
            }

            if (convertRuleElement == null)
            {
                throw new Exception("未找到单据转换规则");
            }

            //如果规则设置了目标单据类型，必须设置TargetBillTypeId
            Collection<ConvertPolicyElement> convertPolicyElementCollection = convertRuleElement.Policies;

            //单据类型映射
            ConvertPolicyElement convertPolicyElement = convertPolicyElementCollection.Where(p => p is BillTypeMapPolicyElement).FirstOrDefault();

            if (convertPolicyElement != null)
            {
                if (convertPolicyElement is BillTypeMapPolicyElement billTypeMapPolicyElement)
                {
                    Collection<BillTypeMapElement> billTypeMapElementCollection = billTypeMapPolicyElement.BillTypeMaps;

                    if (billTypeMapElementCollection != null)
                    {
                        foreach (BillTypeMapElement billTypeMapElement in billTypeMapElementCollection)
                        {
                            string sTypeId = billTypeMapElement.SourceBillTypeId == "(None)" ? "" : billTypeMapElement.SourceBillTypeId;
                            string tTypeId = billTypeMapElement.TargetBillTypeId == "(None)" ? "" : billTypeMapElement.TargetBillTypeId;

                            if (sTypeId == sourceBillTypeId || sTypeId == "(All)") //单据类型如果为全部，可以写(All)
                            {
                                return tTypeId;
                            }
                        }
                    }
                }
            }

            //源单单据类型在单据类型映射关系中找不到，则获取目标单据的默认单据类型
            return GetDefaultBillTypeId(context, convertRuleElement.TargetFormId);

        }

        /// <summary>
        /// 获取单据的默认单据类型
        /// </summary>
        /// <param name="formId"></param>
        /// <returns></returns>
        public static string GetDefaultBillTypeId(Context context, string formId)
        {
            string strSql = $@"/*dialect*/
SELECT t1.FBILLTYPEID AS BillTypeId 
FROM   T_BAS_BILLTYPE AS t1 
       LEFT OUTER JOIN T_BAS_BILLTYPE_L AS t2 
         ON t1.FBILLTYPEID = t2.FBILLTYPEID 
WHERE  t1.FBILLFORMID = '{formId}' 
       AND t1.FISDEFAULT = '1';";

            DynamicObjectCollection dynamicObjectCollection = DBServiceHelper.ExecuteDynamicObject(context, strSql);

            if (dynamicObjectCollection != null && dynamicObjectCollection.Count > 0)
            {
                return dynamicObjectCollection[0]["BillTypeId"].ToString();
            }

            return string.Empty;
        }
    }
}