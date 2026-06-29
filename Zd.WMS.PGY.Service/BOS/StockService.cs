using Kingdee.BOS;
using Kingdee.BOS.App.Data;
using Kingdee.BOS.Orm.DataEntity;
using Kingdee.BOS.ServiceHelper;
using System.Collections.Generic;
using System.Linq;
using Zd.WMS.PGY.Core;
using Zd.WMS.PGY.Dto.BOS;
using Zd.WMS.PGY.Model.BOS.OEM;
using Zd.WMS.PGY.Model.BOS.SC;
using Zd.WMS.PGY.Service.Base;
using Zd.WMS.PGY.Util;

namespace Zd.WMS.PGY.Service.BOS
{
    /// <summary>
    /// 仓库服务
    /// </summary>

    public class StockService : BaseService
    {

        /// <summary>
        /// 构造函数
        /// </summary>
        /// <param name="context">上下文对象</param>
        public StockService(Context context) : base(context, FormConstants.BD_Stock)
        {

        }
        /// <summary>
        /// 创建Stock
        /// </summary>
        /// <returns></returns>
        public virtual Stock CreateStock()
        {
            return new Stock(new DynamicObject(this.BusinessInfo.GetDynamicObjectType()), this.Context);
        }

        /// <summary>
        /// 加载ById
        /// </summary>
        /// <param name="pkId">主键内码</param>
        /// <returns></returns>
        public virtual Stock LoadById(long pkId)
        {
            if (pkId > 0)
            {
                DynamicObject dynamicObject = base.LoadSingle(pkId);

                if (dynamicObject != null)
                {
                    return new Stock(dynamicObject, this.Context);
                }
            }

            return null;
        }

        /// <summary>
        /// 加载ByOrgIdAndStockNumber
        /// </summary>
        /// <param name="orgId">orgId</param>
        /// <param name="number">number</param>
        /// <returns></returns>
        public virtual Stock LoadByOrgIdAndStockNumber(long orgId, string number)
        {
            if (!string.IsNullOrWhiteSpace(number))
            {
                DynamicObject[] dynamicObjectCollection = base.LoadByFilterString($"FUSEORGID = {orgId} AND FNUMBER = '{number}' ");

                if (dynamicObjectCollection != null && dynamicObjectCollection.Length > 0)
                {
                    return new Stock(dynamicObjectCollection[0], this.Context);
                }
            }

            return null;
        }

        /// <summary>
        /// 加载ByOrgId
        /// </summary>
        /// <param name="orgId">orgId</param>
        /// <returns></returns>
        public virtual List<Stock> LoadByOrgId(long orgId)
        {
            if (orgId > 0)
            {
                DynamicObject[] dynamicObjectCollection = base.LoadEffectiveBaseData($"FUSEORGID = {orgId}");

                if (dynamicObjectCollection != null && dynamicObjectCollection.Length > 0)
                {
                    return InstanceHelper.BatchInstanceModel<Stock>(dynamicObjectCollection, this.Context);
                }
            }

            return new List<Stock>();
        }

        /// <summary>
        /// 根据仓库属性和部门获取仓库集合
        /// </summary>
        /// <param name="orgId"></param>
        /// <param name="stockProperty"></param>
        /// <param name="deptId"></param>
        /// <returns></returns>
        public virtual List<Stock> LoadByStockPropertyAndDeptId(long orgId, string stockProperty, long deptId)
        {
            if (orgId > 0 && !string.IsNullOrWhiteSpace(stockProperty) && deptId > 0)
            {
                DynamicObject[] dynamicObjectCollection = base.LoadEffectiveBaseData($"FUSEORGID = {orgId} AND FStockProperty = '{stockProperty}' AND FDeptId = {deptId}");

                if (dynamicObjectCollection != null && dynamicObjectCollection.Length > 0)
                {
                    return InstanceHelper.BatchInstanceModel<Stock>(dynamicObjectCollection, this.Context);
                }
            }

            return new List<Stock>();
        }

        /// <summary>
        /// 转换StockToOutputDto
        /// </summary>
        /// <param name="stock">stock</param>
        /// <returns></returns>
        public virtual StockAndStockLocValOutput ConvertStockToOutputDto(Stock stock)
        {
            if (stock != null)
            {
                return new StockAndStockLocValOutput
                {
                    StockId = stock.Id,
                    StockNumber = stock.Number,
                    StockName = stock.Name,

                    StockStatusId = stock.DefStockStatusId,
                    StockStatusNumber = stock.DefStockStatusNumber,
                    StockStatusName = stock.DefStockStatusName,

                    StockDescription = stock.Name
                };
            }

            return null;
        }

        /// <summary>
        /// 转换StockToOutputDto
        /// </summary>
        /// <param name="stockList">stockList</param>
        /// <returns></returns>
        public virtual List<StockAndStockLocValOutput> ConvertStockToOutputDto(List<Stock> stockList)
        {
            if (stockList != null && stockList.Count > 0)
            {
                return stockList.Select(p => this.ConvertStockToOutputDto(p)).ToList();
            }

            return new List<StockAndStockLocValOutput>();
        }

        /// <summary>
        /// 从主表中获取仓库、仓位信息（mainTableName中需要含有FSTOCKID和FSTOCKLOCID字段）
        /// </summary>
        /// <param name="stockLocId"></param>
        /// <param name="stockLocNumber"></param>
        /// <returns></returns>
        public virtual DynamicObjectCollection LoadStockLocInfoByTable(string mainTableName)
        {
            string strSql = $@"/*dialect*/
IF OBJECT_ID('TEMPDB..#DATA') IS NOT NULL 
BEGIN 
	DROP TABLE #DATA
END

SELECT 
	ROW_NUMBER ( ) OVER ( ORDER BY T.FSTOCKID ) FROWNUM,
	T.FSTOCKID,
	T.FSTOCKLOCID,
	'FF'+CAST (T.FFLEXID AS VARCHAR ) FFLEXID,
	'' AS FFLEXVALUE
INTO 
	#DATA
FROM 
	(
		SELECT 
			DISTINCT	
			A.FSTOCKID,	
			A.FSTOCKLOCID,	
			B.FFLEXID
		FROM	
			{mainTableName} A	
		INNER JOIN 
			T_BD_STOCKFLEXITEM B 
		ON 
			A.FSTOCKID=B.FSTOCKID
	) T	

ALTER TABLE #DATA ALTER COLUMN FFLEXVALUE NVARCHAR(MAX);

DECLARE @I INT = 1;

WHILE (@I <= (SELECT COUNT(*) FROM #DATA ))
BEGIN    
	DECLARE @SQLRUN VARCHAR(MAX);
	SET @SQLRUN = ('UPDATE 
						#DATA 
					SET 
					FFLEXVALUE=	(
									SELECT 
										' + CAST ((SELECT FFLEXID FROM #DATA WHERE FROWNUM=@I) AS VARCHAR ) + ' 
									FROM 
										T_BAS_FLEXVALUESDETAIL A 
									WHERE A.FID= '+CAST ((SELECT FSTOCKLOCID FROM #DATA WHERE FROWNUM=@I) AS VARCHAR ) +'
								) 
					WHERE FROWNUM='+CAST (@I AS VARCHAR )); 
	EXEC(@SQLRUN);
	SET @I = @I + 1;
END	

SELECT 
	T2.FSTOCKID,
	T3.FNUMBER AS FSTOCKNUMBER,
	T4.FNAME AS FSTOCKNAME,
	T2.FSTOCKLOCID, 
	FSTOCKLOCNUMBER = T2.FNUMBER,
	FSTOCKLOC = ( STUFF(
						( 
							SELECT 
									',' + T1.FNAME 
							FROM 
								(
									SELECT 
										DISTINCT 
										A.FSTOCKLOCID,
										B.FNAME 
									FROM 
										#DATA A	
									INNER JOIN 
										T_BAS_FLEXVALUESENTRY_L B 
									ON A.FFLEXVALUE=B.FENTRYID 
										AND B.FLOCALEID=2052
								) T1
							 WHERE 
									T1.FSTOCKLOCID = T2.FSTOCKLOCID 
							 FOR 
								XML PATH ( '' ) ),1,1,'' ) ) 
FROM
	(
		SELECT 
				DISTINCT 
				A.FSTOCKID,
				A.FSTOCKLOCID,
				B.FNAME,
				C.FNUMBER
		FROM 
				#DATA A	
		INNER JOIN 
				T_BAS_FLEXVALUESENTRY_L B 
		ON 
				A.FFLEXVALUE=B.FENTRYID 
				AND B.FLOCALEID=2052
		INNER JOIN 
				T_BAS_FLEXVALUESENTRY C
		ON
				C.FENTRYID = B.FENTRYID
	) T2
LEFT JOIN 
	T_BD_STOCK T3
ON 
	T3.FSTOCKID = T2.FSTOCKID
LEFT JOIN 
	T_BD_STOCK_L T4
ON
	T4.FSTOCKID = T3.FSTOCKID
GROUP BY	
	T2.FSTOCKID,
	T3.FNUMBER ,
	T4.FNAME,
	T2.FNUMBER,
	T2.FSTOCKLOCID;";

            DynamicObjectCollection dynamicObjectCollection = DBUtils.ExecuteDynamicObject(this.Context, strSql);

            if (dynamicObjectCollection != null && dynamicObjectCollection.Count > 0)
            {
                return dynamicObjectCollection;
            }
            else
            {
                return null;
            }
        }
    }
}