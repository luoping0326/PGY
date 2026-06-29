using System.Collections.Generic;
using Kingdee.BOS.Orm.DataEntity;
using Kingdee.BOS;
using System.Linq;
using Kingdee.BOS.Core.BusinessFlow;
using Zd.WMS.PGY.Service.Base;
using Zd.WMS.PGY.Core;
using Zd.WMS.PGY.Model.BOS.BD;
using Zd.WMS.PGY.Util;
using Zd.WMS.PGY.Dto.BOS;
using Kingdee.BOS.ServiceHelper;

namespace Zd.WMS.PGY.Service.BOS
{
    /// <summary> 
    /// 销售出库单 
    /// </summary>  

    public class SaleOutStockService : BaseService
    {

        /// <summary>
        /// 构造函数
        /// </summary>
        /// <param name="context">上下文对象</param>
        public SaleOutStockService(Context context) : base(context, FormConstants.SAL_OutStock)
        {

        }

        /// <summary>
        /// 获取销售出库单行信息集合
        /// </summary>
        /// <param name="SaleOutStockInput"></param>
        /// <returns></returns>
        public List<SaleOutStockOutput> GetSaleOutStockOutputList(SaleOutStockInput input)
        {

            string strSql = $@"/*dialect*/
--获取客户码绑定集合
SELECT MAX(t1.FID) AS LinkId,
	   t1.FSALEOUTSTOCKID,
	   t1.FSALEOUTSTOCKENTRYID,
	   ISNULL(SUM(t2.FBARCODEQTY), 0.00) AS LinkQty
INTO  #CustLinkData
FROM MES_ZD_CuBarcodeLink t1
INNER JOIN MES_ZD_CuBarcodeLinkEntry t2
ON t1.FID = t2.FID
INNER JOIN T_SAL_OUTSTOCKENTRY t3
ON t1.FSALEOUTSTOCKENTRYID = t3.FENTRYID
INNER JOIN T_SAL_OUTSTOCK t4
ON t1.FSALEOUTSTOCKID = t4.FID

WHERE t1.FDOCUMENTSTATUS = 'C' 
		AND t1.FORGID = {input.OrgId} 
		AND t4.FBILLNO  = '{input.BillNo}'
GROUP BY 
	   t1.FOUTSTOCKNO,
	   t1.FSALEOUTSTOCKID,
	   t1.FSALEOUTSTOCKENTRYID

SELECT 
    t1.FSALEORGID AS OrgId,
	t1.FID AS BillId,
	t1.FBILLNO AS BillNo,
	t2.FENTRYID AS BillEntryId,
	t2.FSEQ AS BillSeq,
	t1.FBILLNO AS BillNo,
	t2.FREALQTY AS OutStockQty,
	t2.FMATERIALID AS MaterialId,
    CASE WHEN orderHead.FBILLNO IS NULL THEN orderHead1.FBILLNO ELSE orderHead.FBILLNO END AS SaleOrderNo,
    CASE WHEN orderEntry.FSeq IS NULL THEN orderEntry1.FSeq ELSE orderEntry.FSeq END AS SaleOrderSeq,
    CASE WHEN orderEntry.FENTRYID IS NULL THEN orderEntry1.FENTRYID ELSE orderEntry.FENTRYID END AS SaleOrderEntryId,
    t1.FCUSTOMERID AS CustomerId,
    ISNULL(Cust.FNUMBER,'') AS CustomerNumber,
    ISNULL(CustL.FNAME,'') AS CustomerName,
	ISNULL(t4.FNUMBER,'') AS MaterialNumber,
	ISNULL(t4.FTOTALQTYPERBOX,0) AS TotalQtyPerBox,
	ISNULL(t4.FBAGQTYPERBOX,0) AS BagQtyPerBox,
	ISNULL(t5.FNAME,'') AS MaterialName,
	ISNULL(t5.FSPECIFICATION,'') AS Specification,
	ISNULL(t3.LinkId,0) AS LinkId,
	ISNULL(t3.LinkQty,0) AS LinkQty
FROM T_SAL_OUTSTOCK t1
INNER JOIN T_SAL_OUTSTOCKENTRY t2
ON t1.FID = t2.FID

-- 出库单明细关联LK表（FEntryID匹配）
LEFT JOIN T_SAL_OUTSTOCKENTRY_LK outLK 
    ON t2.FEntryID = outLK.FEntryID
	AND outLK.FSTableName =  'T_SAL_ORDERENTRY'
-- LK表关联订单明细（FSID=订单明细内码，FSTableName=订单明细表名）
LEFT JOIN T_SAL_ORDERENTRY orderEntry 
    ON outLK.FSID = orderEntry.FEntryID 
    AND outLK.FSTableName = 'T_SAL_ORDERENTRY'
-- 关联订单主表
LEFT JOIN T_SAL_ORDER orderHead 
    ON t2.FID = orderHead.FID

LEFT JOIN T_SAL_OUTSTOCKENTRY_LK outLK2
	ON t2.FEntryID = outLK2.FEntryID
	AND outLK2.FSTableName =  'T_SAL_DELIVERYNOTICEENTRY'
LEFT JOIN T_SAL_DELIVERYNOTICEENTRY_LK outLK3
	ON outLK2.FSID = outLK3.FENTRYID
LEFT JOIN T_SAL_ORDERENTRY orderEntry1 
    ON outLK3.FSID = orderEntry1.FEntryID 
    AND outLK3.FSTableName = 'T_SAL_ORDERENTRY'
-- 关联订单主表
LEFT JOIN T_SAL_ORDER orderHead1 
    ON orderEntry1.FID = orderHead1.FID

LEFT JOIN #CustLinkData t3
ON t2.FID = t3.FSALEOUTSTOCKID 
	AND t2.FENTRYID = t3.FSALEOUTSTOCKENTRYID

LEFT JOIN T_BD_MATERIAL t4
	LEFT JOIN T_BD_MATERIAL_L t5
		ON t4.FMATERIALID = t5.FMATERIALID
			AND t5.FLOCALEID = 2052
	ON t2.FMATERIALID = t4.FMATERIALID

LEFT JOIN T_BD_CUSTOMER Cust
	ON t1.FCUSTOMERID = Cust.FCUSTID
LEFT JOIN T_BD_CUSTOMER_L CustL
	ON Cust.FCUSTID = CustL.FCUSTID
	AND CustL.FLOCALEID = 2052

WHERE t1.FBILLNO = '{input.BillNo}'
    AND t1.FSALEORGID = {input.OrgId} 

DROP TABLE #CustLinkData
";

            DynamicObjectCollection dynamicObjectCollection = DBServiceHelper.ExecuteDynamicObject(this.Context, strSql);

            if (dynamicObjectCollection != null && dynamicObjectCollection.Count > 0)
            {
                return dynamicObjectCollection.Select(p => new SaleOutStockOutput
                {
                    MaterialId = p.GetPropertyValue<long>("MaterialId"),
                    MaterialNumber = p.GetPropertyValue<string>("MaterialNumber"),
                    MaterialName = p.GetPropertyValue<string>("MaterialName"),
                    Specification = p.GetPropertyValue<string>("Specification"),
                    TotalQtyPerBox= p.GetPropertyValue<decimal>("TotalQtyPerBox"),
                    BagQtyPerBox = p.GetPropertyValue<decimal>("BagQtyPerBox"),

                    OutStockQty = p.GetPropertyValue<decimal>("OutStockQty"),
                    LinkQty = p.GetPropertyValue<decimal>("LinkQty"),
                    LinkId = p.GetPropertyValue<long>("LinkId"),

                    SaleOrderNo = p.GetPropertyValue<string>("SaleOrderNo"),
                    SaleOrderEntryId = p.GetPropertyValue<long>("SaleOrderEntryId"),
                    SaleOrderSeq = p.GetPropertyValue<int>("SaleOrderSeq"),

                    CustomerId = p.GetPropertyValue<long>("CustomerId"),
                    CustomerNumber = p.GetPropertyValue<string>("CustomerNumber"),
                    CustomerName = p.GetPropertyValue<string>("CustomerName"),

                    OrgId = p.GetPropertyValue<long>("OrgId"),
                    BillId = p.GetPropertyValue<long>("BillId"),
                    BillNo = p.GetPropertyValue<string>("BillNo"),
                    BillEntryId = p.GetPropertyValue<long>("BillEntryId"),
                    BillSeq = p.GetPropertyValue<int>("BillSeq")

                }).ToList();
            }

            return new List<SaleOutStockOutput>();
        }
    }
}