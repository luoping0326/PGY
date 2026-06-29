using System.Collections.Generic;
using Kingdee.BOS.Orm.DataEntity;
using Kingdee.BOS.ServiceHelper;
using Kingdee.BOS;
using System.Linq;
using Zd.WMS.PGY.Dto;
using Zd.WMS.PGY.Util;

namespace Zd.WMS.PGY.Service.Base
{
    /// <summary>
    /// 单据类型领域服务
    /// </summary>

    public class BillTypeService
    {
        private readonly Context _Context;
        /// <summary>
        /// 上下文对象
        /// </summary>
        public virtual Context Context
        {
            get { return this._Context; }
        }

        /// <summary>
        /// 构造函数
        /// </summary>
        /// <param name="context">上下文对象</param>
        public BillTypeService(Context context)
        {
            this._Context = context;
        }

        /// <summary>
        /// 取目标单单据类型
        /// </summary>
        /// <param name="billTypeDataList"></param>
        /// <returns></returns>
        public virtual List<BillTypeData> GetTargetBillTypeDataList(List<BillTypeData> billTypeDataList)
        {
            List<BillTypeData> returnList = new List<BillTypeData>();

            if (!(billTypeDataList != null && billTypeDataList.Count() > 0))
            {
                return returnList;
            }

            billTypeDataList = billTypeDataList.Where(t => !string.IsNullOrWhiteSpace(t.SourceBillFormId) && t.SourceBillId > 0 && !string.IsNullOrWhiteSpace(t.TargetBillFormId)).ToList();

            if (!(billTypeDataList != null && billTypeDataList.Count() > 0))
            {
                return returnList;
            }

            string strSql = string.Empty;

            foreach (BillTypeData billTypeData in billTypeDataList)
            {
                ERPBillInfoDto billInfo = new ERPBillInfoDto();

                billInfo.GetInfo(billTypeData.SourceBillFormId);

                if (!string.IsNullOrWhiteSpace(strSql))
                {
                    strSql += " UNION ALL ";
                }

                strSql += string.Format($@" 
(SELECT CAST('{billTypeData.SourceBillFormId}' AS NVARCHAR(100))                    AS SourceBillFormId,
        FID                                                                         AS SourceBillId,
        (CASE
            WHEN {billInfo.TableName_BillTypeId} IS NULL THEN CAST('' AS NVARCHAR(100))
            ELSE CAST({billInfo.TableName_BillTypeId} AS NVARCHAR(100))
        END)                                                                        AS SourceBillTypeId,
        CAST('{billTypeData.TargetBillFormId}' AS NVARCHAR(100))                    AS TargetBillFormId,
        CAST(ISNULL('{billTypeData.RuleId}','') AS NVARCHAR(100))                   AS RuleId,
        CAST(ISNULL('{billTypeData.TargetBillTypeId}','') AS NVARCHAR(100))         AS TargetBillTypeId
 FROM   {billInfo.FTable}
 WHERE  FID = {billTypeData.SourceBillId})");
            }

            strSql = string.Format($@"/*dialect*/{strSql}");

            DynamicObjectCollection dynamicObjectCollection = DBServiceHelper.ExecuteDynamicObject(this._Context, strSql);

            if (dynamicObjectCollection != null && dynamicObjectCollection.Count() > 0)
            {
                foreach (DynamicObject dynamicObject in dynamicObjectCollection)
                {
                    BillTypeData billTypeData = new BillTypeData
                    {
                        SourceBillFormId = dynamicObject.GetPropertyValue<string>("SourceBillFormId"),
                        SourceBillId = dynamicObject.GetPropertyValue<long>("SourceBillId"),
                        SourceBillTypeId = dynamicObject.GetPropertyValue<string>("SourceBillTypeId"),
                        TargetBillFormId = dynamicObject.GetPropertyValue<string>("TargetBillFormId"),
                        RuleId = dynamicObject.GetPropertyValue<string>("RuleId"),
                        TargetBillTypeId = dynamicObject.GetPropertyValue<string>("TargetBillTypeId")
                    };

                    returnList.Add(billTypeData);
                }
            }

            if (returnList != null && returnList.Count() > 0)
            {
                foreach (BillTypeData billTypeData in returnList)
                {
                    billTypeData.TargetBillTypeId = BillTypeHelper.GetTargetBillTypeId(this._Context, billTypeData.SourceBillFormId, billTypeData.SourceBillTypeId, billTypeData.TargetBillFormId, billTypeData.RuleId);
                }
            }

            return returnList;
        }
    }
}