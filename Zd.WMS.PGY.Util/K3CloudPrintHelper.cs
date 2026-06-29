using Kingdee.BOS.Core.DynamicForm;
using System.Collections.Generic;
using Kingdee.BOS.Orm.DataEntity;
using Kingdee.BOS.Core.NotePrint;
using Kingdee.BOS.Core.Bill;
using Kingdee.BOS.App.Data;
using Kingdee.BOS.JSON;
using Kingdee.BOS;
using System.Linq;
using System;
using Zd.WMS.PGY.Dto;

namespace Zd.WMS.PGY.Util
{
    /// <summary>
    /// K3Cloud套打操作类
    /// </summary>
    public class K3CloudPrintHelper
    {
        #region 套打模板
        //====================================================================================================

        /// <summary>
        /// 获取套打模板XML信息Sql语句
        /// </summary>
        private static string GetTemplateFileXmlSql
        {
            get
            {
                return string.Format(@"/*dialect*/
SELECT t1.FID,
       t2.FNAME,
       t1.FKERNELXML
FROM   T_META_OBJECTTYPE AS t1
       INNER JOIN T_META_OBJECTTYPE_L AS t2
         ON t1.FID = t2.FID
WHERE  t2.FLOCALEID = 2052");
            }
        }

        /// <summary>
        /// 获取套打模板XML信息
        /// </summary>
        /// <param name="context"></param>
        /// <param name="pkId"></param>
        /// <returns></returns>
        public static ObjectTypeOutput GetTemplateFileXml(Context context, string pkId)
        {
            if (context != null && !string.IsNullOrEmpty(pkId))
            {
                string strSql = $"{GetTemplateFileXmlSql} AND t1.FID = '{pkId}'";

                DynamicObjectCollection dynamicObjectCollection = DBUtils.ExecuteDynamicObject(context, strSql);

                if (dynamicObjectCollection != null && dynamicObjectCollection.Count > 0)
                {
                    return new ObjectTypeOutput
                    {
                        Id = dynamicObjectCollection[0].GetPropertyValue<string>("FID"),
                        Name = dynamicObjectCollection[0].GetPropertyValue<string>("FNAME"),
                        KernelXml = dynamicObjectCollection[0].GetPropertyValue<string>("FKERNELXML")
                    };
                }
            }

            return null;
        }

        /// <summary>
        /// 获取套打模板XML信息
        /// </summary>
        /// <param name="context"></param>
        /// <param name="pkIdList"></param>
        /// <returns></returns>
        public static List<ObjectTypeOutput> GetTemplateFileXml(Context context, List<string> pkIdList)
        {
            if (context != null && pkIdList != null && pkIdList.Count > 0)
            {
                string strSql = $"{GetTemplateFileXmlSql} AND t1.FID IN ('{string.Join("','", pkIdList)}')";

                DynamicObjectCollection dynamicObjectCollection = DBUtils.ExecuteDynamicObject(context, strSql);

                if (dynamicObjectCollection != null && dynamicObjectCollection.Count > 0)
                {
                    return dynamicObjectCollection.Select(p => new ObjectTypeOutput
                    {
                        Id = p.GetPropertyValue<string>("FID"),
                        Name = p.GetPropertyValue<string>("FNAME"),
                        KernelXml = p.GetPropertyValue<string>("FKERNELXML")
                    }).ToList();
                }
            }

            return null;
        }

        //====================================================================================================
        #endregion

        #region 调用套打
        //====================================================================================================

        /// <summary>
        /// 套打表单
        /// </summary>
        /// <param name="billView">表单</param>
        /// <param name="formId">业务对象的唯一标识</param>
        /// <param name="pkIds">业务对象的内码集合</param>
        /// <param name="noteTemplateId">套打模板的唯一标识</param>
        public static void CallPrint(IBillView billView, string formId, string[] pkIds, string noteTemplateId, string printerAddress = "")
        {
            List<PrintJobItem> printJobItemList = new List<PrintJobItem>();

            foreach (string billId in pkIds)
            {
                printJobItemList.Add(new PrintJobItem(billId, noteTemplateId, null)
                {
                    LogValue = string.Empty,
                    OperateName = "Print"
                });
            }

            string printJobId = Guid.NewGuid().ToString();

            billView.Session[printJobId] = new List<PrintJob>
            {
                new PrintJob
                {
                    Id = Guid.NewGuid().ToString(),
                    FormId = formId,
                    PrintJobItems = printJobItemList
                }
            };

            string actionName = "print";

            JSONObject jsonObject = new JSONObject();

            jsonObject.Put("action", actionName);
            jsonObject.Put("printJobId", printJobId);
            jsonObject.Put("pageID", billView.PageId);
            jsonObject.Put("printerAddress", string.IsNullOrWhiteSpace(printerAddress) ? string.Empty : printerAddress);

            billView.AddAction(actionName, jsonObject);
        }

        /// <summary>
        /// 套打表单
        /// </summary>
        /// <param name="billView">表单</param>
        /// <param name="formId">业务对象的唯一标识</param>
        /// <param name="pkIdList">业务对象的内码集合</param>
        /// <param name="noteTemplateId">套打模板的唯一标识</param>
        public static void CallPrint(IBillView billView, string formId, List<string> pkIdList, string noteTemplateId, string printerAddress = "")
        {
            CallPrint(billView, formId, pkIdList.ToArray(), noteTemplateId, printerAddress);
        }

        /// <summary>
        /// 套打动态表单
        /// </summary>
        /// <param name="dynamicFormView">动态表单</param>
        /// <param name="formId">业务对象的唯一标识</param>
        /// <param name="pkIds">业务对象的内码集合</param>
        /// <param name="noteTemplateId">套打模板的唯一标识</param>
        public static void CallPrint(IDynamicFormView dynamicFormView, string formId, string[] pkIds, string noteTemplateId, string printerAddress = "")
        {
            List<PrintJobItem> printJobItemList = new List<PrintJobItem>();

            foreach (string billId in pkIds)
            {
                printJobItemList.Add(new PrintJobItem(billId, noteTemplateId, null)
                {
                    LogValue = string.Empty,
                    OperateName = "Print"
                });
            }

            string printJobId = Guid.NewGuid().ToString();

            dynamicFormView.Session[printJobId] = new List<PrintJob>
            {
                new PrintJob
                {
                    Id = Guid.NewGuid().ToString(),
                    FormId = formId,
                    PrintJobItems = printJobItemList
                }
            };

            string actionName = "print";

            JSONObject jsonObject = new JSONObject();

            jsonObject.Put("action", actionName);
            jsonObject.Put("printJobId", printJobId);
            jsonObject.Put("printerAddress", string.IsNullOrWhiteSpace(printerAddress) ? string.Empty : printerAddress);
            jsonObject.Put("pageID", dynamicFormView.PageId);

            dynamicFormView.AddAction(actionName, jsonObject);
        }

        /// <summary>
        /// 套打动态表单
        /// </summary>
        /// <param name="dynamicFormView">动态表单</param>
        /// <param name="formId">业务对象的唯一标识</param>
        /// <param name="pkIdList">业务对象的内码集合</param>
        /// <param name="noteTemplateId">套打模板的唯一标识</param>
        public static void CallPrint(IDynamicFormView dynamicFormView, string formId, List<string> pkIdList, string noteTemplateId, string printerAddress = "")
        {
            CallPrint(dynamicFormView, formId, pkIdList.ToArray(), noteTemplateId, printerAddress);
        }

        //====================================================================================================
        #endregion
    }
}