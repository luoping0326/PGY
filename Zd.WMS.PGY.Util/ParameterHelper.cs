using Kingdee.BOS;
using Kingdee.BOS.Orm.DataEntity;
using Kingdee.BOS.ServiceHelper;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;

namespace Zd.WMS.PGY.Util
{
    /// <summary>
    /// 参数操作类
    /// </summary>
    public class ParameterHelper
    {
        /// <summary>
        /// 获取系统参数
        /// </summary>
        /// <param name="context">上下文</param>
        /// <param name="businessFormId">业务表单标识</param>
        /// <param name="parameterName">参数名称</param>
        /// <param name="orgId">组织内码</param>
        /// <param name="acctBookId">账薄内码</param>
        /// <returns>参数值</returns>
        public static object GetSystemParameter(Context context, string businessFormId, string parameterName, long orgId = 0L, long acctBookId = 0L)
        {
            return SystemParameterServiceHelper.GetParamter(context, orgId, acctBookId, businessFormId, parameterName);
        }

        /// <summary>
        /// 获取用户参数
        /// </summary>
        /// <param name="parameterXml">参数XML</param>
        /// <param name="parameterName">参数名称</param>
        /// <returns>参数值</returns>
        public static string GetUserParameter(string parameterXml, string parameterName)
        {
            if (string.IsNullOrWhiteSpace(parameterXml) || string.IsNullOrWhiteSpace(parameterName))
            {
                return string.Empty;
            }
            string text = "<" + parameterName + ">";
            int num = parameterXml.IndexOf(text);
            if (num < 0)
            {
                return string.Empty;
            }
            num += text.Length;
            string value = "</" + parameterName + ">";
            int num2 = parameterXml.IndexOf(value);
            if (num2 <= num)
            {
                return string.Empty;
            }
            return parameterXml.Substring(num, num2 - num);
        }

        private static List<BillTypeParameter> smethod_0(Context context_0, List<string> list_0)
        {
            if (context_0 != null && list_0 != null && list_0.Count > 0)
            {
                string strSQL = "/*dialect*/\r\nSELECT FBILLTYPEID,\r\n       FBILLFORMID,\r\n\t   FPARASETTINGXML,\r\n       FDOCUMENTSTATUS\r\nFROM   T_BAS_BILLTYPE\r\nWHERE  FBILLFORMID IN ('" + string.Join("','", list_0) + "');";
                DynamicObjectCollection dynamicObjectCollection = DBServiceHelper.ExecuteDynamicObject(context_0, strSQL, null, null, CommandType.Text);
                if (dynamicObjectCollection != null && dynamicObjectCollection.Count > 0)
                {
                    return dynamicObjectCollection.Select((DynamicObject dynamicObject_0) => new BillTypeParameter
                    {
                        BillTypeId = dynamicObject_0.GetPropertyValue<string>("FBILLTYPEID"),
                        BillFormId = dynamicObject_0.GetPropertyValue<string>("FBILLFORMID"),
                        DocumentStatus = dynamicObject_0.GetPropertyValue<string>("FDOCUMENTSTATUS"),
                        ParameterSettingXml = dynamicObject_0.GetPropertyValue<string>("FPARASETTINGXML")
                    }).ToList();
                }
            }
            return new List<BillTypeParameter>();
        }

        private static List<BillTypeParameter> smethod_1(Context context_0, List<string> list_0)
        {
            if (context_0 != null && list_0 != null && list_0.Count > 0)
            {
                string strSQL = "/*dialect*/\r\nSELECT FBILLTYPEID,\r\n       FBILLFORMID,\r\n\t   FPARASETTINGXML,\r\n       FDOCUMENTSTATUS\r\nFROM   T_BAS_BILLTYPE\r\nWHERE  FBILLTYPEID IN ('" + string.Join("','", list_0) + "')";
                DynamicObjectCollection dynamicObjectCollection = DBServiceHelper.ExecuteDynamicObject(context_0, strSQL, null, null, CommandType.Text);
                if (dynamicObjectCollection != null && dynamicObjectCollection.Count > 0)
                {
                    return dynamicObjectCollection.Select((DynamicObject dynamicObject_0) => new BillTypeParameter
                    {
                        BillTypeId = dynamicObject_0.GetPropertyValue<string>("FBILLTYPEID"),
                        BillFormId = dynamicObject_0.GetPropertyValue<string>("FBILLFORMID"),
                        DocumentStatus = dynamicObject_0.GetPropertyValue<string>("FDOCUMENTSTATUS"),
                        ParameterSettingXml = dynamicObject_0.GetPropertyValue<string>("FPARASETTINGXML")
                    }).ToList();
                }
            }
            return new List<BillTypeParameter>();
        }

        private static List<BillTypeParameter> smethod_2(List<BillTypeParameter> list_0, List<string> list_1)
        {
            if (list_0 != null && list_0.Count > 0 && list_1 != null && list_1.Count > 0)
            {
                foreach (BillTypeParameter item in list_0)
                {
                    if (string.IsNullOrWhiteSpace(item.ParameterSettingXml))
                    {
                        continue;
                    }
                    foreach (string item2 in list_1)
                    {
                        item.KeyValuePairList.Add(new KeyValuePair<string, object>(item2, GetUserParameter(item.ParameterSettingXml, item2)));
                    }
                }
            }
            return list_0;
        }

        /// <summary>
        /// 根据单据FormId获取单据类型参数列表
        /// </summary>
        /// <param name="context">上下文</param>
        /// <param name="billFormId">单据FormId</param>
        /// <param name="parameterNameList">参数名称列表</param>
        /// <returns>单据类型参数列表</returns>
        public static List<BillTypeParameter> GetBillTypeParamterListByBillFormId(Context context, string billFormId, List<string> parameterNameList)
        {
            if (context != null && !string.IsNullOrWhiteSpace(billFormId))
            {
                return GetBillTypeParamterListByBillFormIdList(context, new List<string> { billFormId }, parameterNameList);
            }
            return new List<BillTypeParameter>();
        }

        /// <summary>
        /// 根据单据FormId列表获取单据类型参数列表
        /// </summary>
        /// <param name="context">上下文</param>
        /// <param name="billFormIdList">单据FormId列表</param>
        /// <param name="parameterNameList">参数名称列表</param>
        /// <returns>单据类型参数列表</returns>
        public static List<BillTypeParameter> GetBillTypeParamterListByBillFormIdList(Context context, List<string> billFormIdList, List<string> parameterNameList)
        {
            if (context != null && billFormIdList != null && billFormIdList.Count > 0)
            {
                List<BillTypeParameter> list = smethod_0(context, billFormIdList);
                if (parameterNameList != null && parameterNameList.Count > 0)
                {
                    list = smethod_2(list, parameterNameList);
                }
                return list;
            }
            return new List<BillTypeParameter>();
        }

        /// <summary>
        /// 根据单据类型内码获取单据类型参数列表
        /// </summary>
        /// <param name="context">上下文</param>
        /// <param name="billTypeId">单据类型内码</param>
        /// <param name="parameterNameList">参数名称列表</param>
        /// <returns>单据类型参数列表</returns>
        public static List<BillTypeParameter> GetBillTypeParamterListByBillTypeId(Context context, string billTypeId, List<string> parameterNameList)
        {
            if (context != null && !string.IsNullOrWhiteSpace(billTypeId))
            {
                return GetBillTypeParamterListByBillTypeIdList(context, new List<string> { billTypeId }, parameterNameList);
            }
            return new List<BillTypeParameter>();
        }

        /// <summary>
        /// 根据单据类型内码列表获取单据类型参数列表
        /// </summary>
        /// <param name="context">上下文</param>
        /// <param name="billTypeIdList">单据类型内码列表</param>
        /// <param name="parameterNameList">参数名称列表</param>
        /// <returns>单据类型参数列表</returns>
        public static List<BillTypeParameter> GetBillTypeParamterListByBillTypeIdList(Context context, List<string> billTypeIdList, List<string> parameterNameList)
        {
            if (context != null && billTypeIdList != null && billTypeIdList.Count > 0)
            {
                List<BillTypeParameter> list = smethod_1(context, billTypeIdList);
                if (parameterNameList != null && parameterNameList.Count > 0)
                {
                    list = smethod_2(list, parameterNameList);
                }
                return list;
            }
            return new List<BillTypeParameter>();
        }
    }
}
