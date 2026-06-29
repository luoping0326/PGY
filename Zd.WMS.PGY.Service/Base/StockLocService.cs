using Kingdee.BOS.Orm.DataEntity;
using System.Collections.Generic;
using Kingdee.BOS.ServiceHelper;
using Kingdee.BOS;
using System.Linq;
using Zd.WMS.PGY.Util;

namespace Zd.WMS.PGY.Service.Base
{
    /// <summary>
    /// 仓库仓位领域信息
    /// </summary>

    public class StockLocValue
    {
        #region

        /// <summary>
        /// 仓库内码（仓库：基本信息 T_BD_STOCK：FSTOCKID）
        /// </summary>
        public virtual long StockId { get; set; } = 0;

        /// <summary>
        /// 仓库分录内码（仓库：仓位值集 T_BD_STOCKFLEXITEM：FENTRYID）
        /// </summary>
        public virtual long StockEntryId { get; set; } = 0;

        /// <summary>
        /// 仓库编码（仓库：基本信息 T_BD_STOCK：FNUMBER）
        /// </summary>
        public virtual string StockNumber { get; set; } = string.Empty;

        /// <summary>
        /// 仓库名称（仓库：基本信息 T_BD_STOCK_L：FNAME）
        /// </summary>
        public virtual string StockName { get; set; } = string.Empty;

        /// <summary>
        /// 仓位值集内码（仓库：仓位值集 T_BD_STOCKFLEXITEM：FFLEXID）
        /// </summary>
        public virtual long StockFlexId { get; set; } = 0;

        /// <summary>
        /// 仓位值集编码（仓位值集：基本信息T_BAS_FLEXVALUES：FNUMBER）
        /// </summary>
        public virtual string StockFlexNumber { get; set; } = string.Empty;

        /// <summary>
        /// 仓位值集名称（仓位值集：基本信息T_BAS_FLEXVALUES_L：FNAME）
        /// </summary>
        public virtual string StockFlexName { get; set; } = string.Empty;

        /// <summary>
        /// 仓位内码（仓位值集组合选择：表头 T_BD_FLEXVALUESCOM：FSTOCKLOCID = 值集资料维度数据：单据头 T_BAS_FLEXVALUESDETAIL：FID）
        /// </summary>
        public virtual long StockLocId { get; set; } = 0;

        /// <summary>
        /// 仓位分录主键（仓位值集：值列表 T_BAS_FLEXVALUESENTRY：FENTRYID）
        /// </summary>
        public virtual long StockLocEntryId { get; set; } = 0;

        /// <summary>
        /// 仓位值分录内码（仓库：仓位值 T_BD_STOCKFLEXDETAIL：FDETAILID）
        /// </summary>
        public virtual long StockLocDetailId { get; set; } = 0;

        /// <summary>
        /// 仓位编码（仓位值集：值列表T_BAS_FLEXVALUESENTRY：FNUMBER）
        /// </summary>
        public virtual string StockLocNumber { get; set; } = string.Empty;

        /// <summary>
        /// 仓位名称（仓位值集：值列表T_BAS_FLEXVALUESENTRY_L：FNAME）
        /// </summary>
        public virtual string StockLocName { get; set; } = string.Empty;

        /// <summary>
        /// 仓位描述（仓库名称/仓位名称）
        /// </summary>
        public virtual string StockLocDescription { get; set; } = string.Empty;

        #endregion
    }

    /// <summary>
    /// 仓库仓位值集信息
    /// </summary>

    public class StockFlexValue
    {
        #region

        /// <summary>
        /// 仓库内码（仓库：基本信息 T_BD_STOCK：FSTOCKID）
        /// </summary>
        public virtual long StockId { get; set; } = 0;

        /// <summary>
        /// 仓库分录内码（仓库：仓位值集 T_BD_STOCKFLEXITEM：FENTRYID）
        /// </summary>
        public virtual long StockEntryId { get; set; } = 0;

        /// <summary>
        /// 仓位值集内码（仓库：仓位值集 T_BD_STOCKFLEXITEM：FFLEXID）
        /// </summary>
        public virtual long StockFlexId { get; set; } = 0;

        /// <summary>
        /// 仓位值集编码（仓位值集：基本信息T_BAS_FLEXVALUES：FNUMBER）
        /// </summary>
        public virtual string StockFlexNumber { get; set; } = string.Empty;

        /// <summary>
        /// 仓位值集名称（仓位值集：基本信息T_BAS_FLEXVALUES_L：FNAME）
        /// </summary>
        public virtual string StockFlexName { get; set; } = string.Empty;

        /// <summary>
        /// 值集资料维度数据：单据头的字段名称（仓位值集：基本信息 T_BAS_FLEXVALUES：FFLEXNUMBER）
        /// </summary>
        public virtual string StockLocIdFieldName { get; set; } = string.Empty;

        #endregion
    }

    /// <summary>
    /// 仓位信息领域服务
    /// </summary>

    public class StockLocService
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
        public StockLocService(Context context)
        {
            this._Context = context;
        }

        /// <summary>
        /// 获取仓库仓位值集信息集合
        /// </summary>
        /// <param name="whereSql"></param>
        /// <returns></returns>
        private List<StockFlexValue> GetStockFlexValueList(string whereSql = "")
        {
            whereSql = string.IsNullOrWhiteSpace(whereSql) ? string.Empty : string.Format("WHERE {0}", whereSql);

            string strSql = $@"/*dialect*/
SELECT t1.FSTOCKID,
       t1.FENTRYID          AS FSTOCKENTRYID,
       t1.FFLEXID           AS FSTOCKFLEXID,
       t2.FNUMBER           AS FSTOCKFLEXNUMBER,
       ISNULL(t3.FNAME, '') AS FSTOCKFLEXNAME,
       t2.FFLEXNUMBER       AS FSTOCKLOCIDFIELDNAME
FROM   T_BD_STOCKFLEXITEM AS t1
       INNER JOIN T_BAS_FLEXVALUES AS t2
         ON t1.FFLEXID = t2.FID
       LEFT OUTER JOIN T_BAS_FLEXVALUES_L AS t3
         ON t2.FID = t3.FID
            AND t3.FLOCALEID = 2052
{whereSql}";

            DynamicObjectCollection dynamicObjectCollection = DBServiceHelper.ExecuteDynamicObject(this._Context, strSql);

            if (dynamicObjectCollection != null && dynamicObjectCollection.Count > 0)
            {
                return dynamicObjectCollection.Select(p => new StockFlexValue
                {
                    StockId = p.GetPropertyValue<long>("FSTOCKID"),
                    StockEntryId = p.GetPropertyValue<long>("FSTOCKENTRYID"),
                    StockFlexId = p.GetPropertyValue<long>("FSTOCKFLEXID"),
                    StockFlexNumber = p.GetPropertyValue<string>("FSTOCKFLEXNUMBER"),
                    StockFlexName = p.GetPropertyValue<string>("FSTOCKFLEXNAME"),
                    StockLocIdFieldName = p.GetPropertyValue<string>("FSTOCKLOCIDFIELDNAME")
                }).ToList();
            }

            return new List<StockFlexValue>();
        }

        /// <summary>
        /// 根据仓库内码获取仓位值集领域信息集合
        /// </summary>
        /// <param name="stockId"></param>
        /// <returns></returns>
        public virtual List<StockFlexValue> GetStockFlexValueListByStockId(long stockId)
        {
            if (stockId > 0)
            {
                return this.GetStockFlexValueList(string.Format(@"t1.FSTOCKID = {0}", stockId));
            }

            return new List<StockFlexValue>();
        }

        /// <summary>
        /// 根据仓库内码集合获取仓位值集领域信息集合
        /// </summary>
        /// <param name="stockIdList"></param>
        /// <returns></returns>
        public virtual List<StockFlexValue> GetStockFlexValueListByStockIdList(List<long> stockIdList)
        {
            if (stockIdList != null && stockIdList.Count > 0)
            {
                return this.GetStockFlexValueList(string.Format(@"t1.FSTOCKID IN ({0})", string.Join(",", stockIdList)));
            }

            return new List<StockFlexValue>();
        }

        /// <summary>
        /// 根据仓位内码获取仓位值集领域信息集合
        /// </summary>
        /// <param name="stockLocId"></param>
        /// <returns></returns>
        public virtual List<StockFlexValue> GetStockFlexValueListByStockLocId(long stockLocId)
        {
            if (stockLocId > 0)
            {
                return this.GetStockFlexValueList(string.Format(@"EXISTS(SELECT 1 FROM T_BD_FLEXVALUESCOM AS t WHERE t1.FSTOCKID = t.FSTOCKID AND t.FSTOCKLOCID = {0})", stockLocId));
            }

            return new List<StockFlexValue>();
        }

        /// <summary>
        /// 根据仓位内码集合获取仓位值集领域信息集合
        /// </summary>
        /// <param name="stockLocIdList"></param>
        /// <returns></returns>
        public virtual List<StockFlexValue> GetStockFlexValueListByStockLocIdList(List<long> stockLocIdList)
        {
            if (stockLocIdList != null && stockLocIdList.Count > 0)
            {
                return this.GetStockFlexValueList(string.Format(@"EXISTS(SELECT 1 FROM T_BD_FLEXVALUESCOM AS t WHERE t1.FSTOCKID = t.FSTOCKID AND t.FSTOCKLOCID IN ({0}))", string.Join(",", stockLocIdList)));
            }

            return new List<StockFlexValue>();
        }

        /// <summary>
        /// 根据仓库内码和仓位内码集合获取仓位值集领域信息集合
        /// </summary>
        /// <param name="stockId"></param>
        /// <param name="stockLocId"></param>
        /// <returns></returns>
        public virtual List<StockFlexValue> GetStockFlexValueListByStockIdAndStockLocId(long stockId, long stockLocId)
        {
            if (stockId > 0 && stockLocId > 0)
            {
                return this.GetStockFlexValueList(string.Format(@"EXISTS(SELECT 1 FROM T_BD_FLEXVALUESCOM AS t WHERE t1.FSTOCKID = t.FSTOCKID  AND t.FSTOCKID = {0} AND t.FSTOCKLOCID = {1})", stockId, stockLocId));
            }

            return new List<StockFlexValue>();
        }

        /// <summary>
        /// 根据仓库内码和仓位内码获取仓库仓位领域信息
        /// </summary>
        /// <param name="stockId"></param>
        /// <param name="stockLocId"></param>
        /// <returns></returns>
        public virtual StockLocValue GetStockLocValueByStockIdAndStockLocId(long stockId, long stockLocId)
        {
            if (!(stockId > 0 && stockLocId > 0))
            {
                return null;
            }

            //根据仓库内码和仓位内码集合获取仓位值集领域信息集合
            List<StockFlexValue> stockFlexItemList = this.GetStockFlexValueListByStockIdAndStockLocId(stockId, stockLocId);

            if (!(stockFlexItemList != null && stockFlexItemList.Count > 0))
            {
                return null;
            }

            List<StockLocValue> stockLocValueList = this.GetStockLocValueListByStockFlexValueList(stockFlexItemList, string.Format("t1.FSTOCKLOCID = {0}", stockLocId));

            if (!(stockLocValueList != null && stockLocValueList.Count > 0))
            {
                return null;
            }

            return stockLocValueList[0];
        }

        /// <summary>
        /// 根据仓库内码和仓位编码获取仓库仓位领域信息
        /// </summary>
        /// <param name="stockId"></param>
        /// <param name="stockLocNumber"></param>
        /// <returns></returns>
        public virtual StockLocValue GetStockLocValueByStockIdAndStockLocNumber(long stockId, string stockLocNumber)
        {
            if (!(stockId > 0 && !string.IsNullOrWhiteSpace(stockLocNumber)))
            {
                return null;
            }

            //根据仓库内码集合获取仓位值集领域信息集合
            List<StockFlexValue> stockFlexItemList = this.GetStockFlexValueListByStockId(stockId);

            if (!(stockFlexItemList != null && stockFlexItemList.Count > 0))
            {
                return null;
            }

            List<StockLocValue> stockLocValueList = this.GetStockLocValueListByStockFlexValueList(stockFlexItemList, string.Empty, string.Format("t1.FSTOCKID = {0} AND t4.FNUMBER = '{1}'", stockId, stockLocNumber));

            if (!(stockLocValueList != null && stockLocValueList.Count > 0))
            {
                return null;
            }

            return stockLocValueList[0];
        }

        /// <summary>
        /// 根据使用组织内码、仓库编码和仓位编码获取仓库仓位领域信息
        /// </summary>
        /// <param name="orgId"></param>
        /// <param name="stockNumber"></param>
        /// <param name="stockLocNumber"></param>
        /// <returns></returns>
        public virtual StockLocValue GetStockLocValueByOrgIdAndStockNumberAndStockLocNumber(long orgId, string stockNumber, string stockLocNumber)
        {
            if (!(orgId > 0 && !string.IsNullOrWhiteSpace(stockNumber) && !string.IsNullOrWhiteSpace(stockLocNumber)))
            {
                return null;
            }

            string strSql = $@"/*dialect*/
SELECT FSTOCKID
FROM   T_BD_STOCK
WHERE  FUSEORGID = {orgId}
       AND FNUMBER = '{stockNumber}'
       AND FDOCUMENTSTATUS = 'C'
       AND FFORBIDSTATUS = 'A';";

            DynamicObjectCollection dynamicObjectCollection = DBServiceHelper.ExecuteDynamicObject(this._Context, strSql);

            if (!(dynamicObjectCollection != null && dynamicObjectCollection.Count > 0))
            {
                return null;
            }

            return this.GetStockLocValueByStockIdAndStockLocNumber(dynamicObjectCollection[0].GetPropertyValue<long>("FSTOCKID"), stockLocNumber);
        }

        /// <summary>
        /// 根据仓库内码获取仓库仓位领域信息集合
        /// </summary>
        /// <param name="stockId"></param>
        /// <returns></returns>
        public virtual List<StockLocValue> GetStockLocValueListByStockId(long stockId)
        {
            if (!(stockId > 0))
            {
                return new List<StockLocValue>();
            }

            //根据仓库内码获取仓位值集领域信息集合
            List<StockFlexValue> stockFlexItemList = this.GetStockFlexValueListByStockId(stockId);

            if (!(stockFlexItemList != null && stockFlexItemList.Count > 0))
            {
                return new List<StockLocValue>();
            }

            return this.GetStockLocValueListByStockFlexValueList(stockFlexItemList);
        }

        /// <summary>
        /// 根据仓库内码集合获取仓库仓位领域信息集合
        /// </summary>
        /// <param name="stockId"></param>
        /// <returns></returns>
        public virtual List<StockLocValue> GetStockLocValueListByStockIdList(List<long> stockIdList)
        {
            if (!(stockIdList != null && stockIdList.Count > 0))
            {
                return new List<StockLocValue>();
            }

            //根据仓库内码集合获取仓位值集领域信息集合
            List<StockFlexValue> stockFlexItemList = this.GetStockFlexValueListByStockIdList(stockIdList);

            if (!(stockFlexItemList != null && stockFlexItemList.Count > 0))
            {
                return new List<StockLocValue>();
            }

            return this.GetStockLocValueListByStockFlexValueList(stockFlexItemList);
        }

        /// <summary>
        /// 根据仓位内码集合获取仓库仓位领域信息集合
        /// </summary>
        /// <param name="stockLocIdList"></param>
        /// <returns></returns>
        public virtual List<StockLocValue> GetStockLocValueListByStockLocIdList(List<long> stockLocIdList)
        {
            if (!(stockLocIdList != null && stockLocIdList.Count > 0))
            {
                return new List<StockLocValue>();
            }

            //根据仓位内码集合获取仓位值集领域信息集合
            List<StockFlexValue> stockFlexItemList = this.GetStockFlexValueListByStockLocIdList(stockLocIdList);

            if (!(stockFlexItemList != null && stockFlexItemList.Count > 0))
            {
                return new List<StockLocValue>();
            }

            return this.GetStockLocValueListByStockFlexValueList(stockFlexItemList, string.Format("t1.FSTOCKLOCID IN ({0})", string.Join(",", stockLocIdList)));
        }

        /// <summary>
        /// 根据仓位值集领域信息集合获取仓库仓位领域信息集合
        /// </summary>
        /// <param name="stockFlexValueList"></param>
        /// <param name="stockFlexWhereSql"></param>
        /// <param name="stockLocWhereSql"></param>
        /// <returns></returns>
        private List<StockLocValue> GetStockLocValueListByStockFlexValueList(List<StockFlexValue> stockFlexValueList, string stockFlexWhereSql = "", string stockLocWhereSql = "")
        {
            if (stockFlexValueList != null && stockFlexValueList.Count > 0)
            {
                string strSql = string.Empty;

                if (!string.IsNullOrWhiteSpace(stockFlexWhereSql))
                {
                    stockFlexWhereSql = string.Format("AND {0}", stockFlexWhereSql);
                }

                foreach (StockFlexValue stockFlexValue in stockFlexValueList)
                {
                    if (!string.IsNullOrWhiteSpace(strSql))
                    {
                        strSql += " UNION ALL ";
                    }

                    strSql += $@"(
SELECT t1.FSTOCKID,
	   t1.FSTOCKLOCID,
       {stockFlexValue.StockEntryId} AS FSTOCKENTRYID,
	   {stockFlexValue.StockFlexId} AS FSTOCKFLEXID,
       '{stockFlexValue.StockFlexNumber}' AS FSTOCKFLEXNUMBER,
       '{stockFlexValue.StockFlexName}' AS FSTOCKFLEXNAME,
	   t2.{stockFlexValue.StockLocIdFieldName} AS FENTRYID
FROM   T_BD_FLEXVALUESCOM AS t1
	   INNER JOIN T_BAS_FLEXVALUESDETAIL AS t2
	     ON t1.FSTOCKLOCID = t2.FID
WHERE  t1.FSTOCKID = {stockFlexValue.StockId}
       {stockFlexWhereSql}
)";
                }

                if (!string.IsNullOrWhiteSpace(strSql))
                {
                    if (!string.IsNullOrWhiteSpace(stockLocWhereSql))
                    {
                        stockLocWhereSql = string.Format("WHERE {0}", stockLocWhereSql);
                    }

                    strSql = $@"/*dialect*/
WITH TemporaryTable
AS
(
	{strSql}
)
SELECT t1.FSTOCKID,
       t1.FSTOCKENTRYID,
       t2.FNUMBER                                          AS FSTOCKNUMBER,
       ISNULL(t3.FNAME, '')                                AS FSTOCKNAME,
       t1.FSTOCKFLEXID,
       t1.FSTOCKFLEXNUMBER,
       t1.FSTOCKFLEXNAME,
       t1.FSTOCKLOCID,
       t1.FENTRYID                                         AS FSTOCKLOCENTRYID,
       t6.FDETAILID                                        AS FSTOCKLOCDETAILID,
       t4.FNUMBER                                          AS FSTOCKLOCNUMBER,
       ISNULL(t5.FNAME, '')                                AS FSTOCKLOCNAME,
       (ISNULL(t3.FNAME, '') + '/' + ISNULL(t5.FNAME, '')) AS FSTOCKLOCDESCRIPTION
FROM   TemporaryTable AS t1
       INNER JOIN T_BD_STOCK AS t2
         ON t1.FSTOCKID = t2.FSTOCKID
       LEFT OUTER JOIN T_BD_STOCK_L AS t3
         ON t2.FSTOCKID = t3.FSTOCKID
            AND t3.FLOCALEID = 2052
       INNER JOIN T_BAS_FLEXVALUESENTRY AS t4
         ON t1.FSTOCKFLEXID = t4.FID
            AND t1.FENTRYID = t4.FENTRYID
       LEFT OUTER JOIN T_BAS_FLEXVALUESENTRY_L AS t5
         ON t4.FENTRYID = t5.FENTRYID
            AND t5.FLOCALEID = 2052
       LEFT OUTER JOIN T_BD_STOCKFLEXDETAIL AS t6
         ON t1.FSTOCKENTRYID = t6.FENTRYID
            AND t1.FENTRYID = t6.FFLEXENTRYID
{stockLocWhereSql}
ORDER BY t1.FSTOCKID,
         t1.FSTOCKLOCID ASC;";

                    DynamicObjectCollection dynamicObjectCollection = DBServiceHelper.ExecuteDynamicObject(this._Context, strSql);

                    if (dynamicObjectCollection != null && dynamicObjectCollection.Count > 0)
                    {
                        return dynamicObjectCollection.Select(p => new StockLocValue
                        {
                            StockId = p.GetPropertyValue<long>("FSTOCKID"),
                            StockEntryId = p.GetPropertyValue<long>("FSTOCKENTRYID"),
                            StockNumber = p.GetPropertyValue<string>("FSTOCKNUMBER"),
                            StockName = p.GetPropertyValue<string>("FSTOCKNAME"),
                            StockFlexId = p.GetPropertyValue<long>("FSTOCKFLEXID"),
                            StockFlexNumber = p.GetPropertyValue<string>("FSTOCKFLEXNUMBER"),
                            StockFlexName = p.GetPropertyValue<string>("FSTOCKFLEXNAME"),
                            StockLocId = p.GetPropertyValue<long>("FSTOCKLOCID"),
                            StockLocEntryId = p.GetPropertyValue<long>("FSTOCKLOCENTRYID"),
                            StockLocDetailId = p.GetPropertyValue<long>("FSTOCKLOCDETAILID"),
                            StockLocNumber = p.GetPropertyValue<string>("FSTOCKLOCNUMBER"),
                            StockLocName = p.GetPropertyValue<string>("FSTOCKLOCNAME"),
                            StockLocDescription = p.GetPropertyValue<string>("FSTOCKLOCDESCRIPTION")
                        }).ToList();
                    }
                }
            }

            return new List<StockLocValue>();
        }
    }
}