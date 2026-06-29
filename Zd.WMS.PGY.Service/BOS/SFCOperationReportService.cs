using Kingdee.BOS;
using Kingdee.BOS.App.Data;
using Kingdee.BOS.Orm.DataEntity;
using System.Collections.Generic;
using System.Linq;
using Zd.WMS.PGY.Core;
using Zd.WMS.PGY.Dto.BOS;
using Zd.WMS.PGY.Model.BOS.OEM;
using Zd.WMS.PGY.Service.Base;
using Zd.WMS.PGY.Util;

namespace Zd.WMS.PGY.Service.BOS
{
    /// <summary>
    /// 工序汇报
    /// </summary>

    public class SFCOperationReportService : BaseService
    {

        /// <summary>
        /// 构造函数
        /// </summary>
        /// <param name="context">上下文对象</param>
        public SFCOperationReportService(Context context) : base(context, FormConstants.SFC_OperationReport)
        {

        }

        /// <summary>
        /// 创建SFCOperationReport
        /// </summary>
        /// <returns></returns>
        public virtual SFCOperationReport CreateSFCOperationReport()
        {
            return new SFCOperationReport(new DynamicObject(this.BusinessInfo.GetDynamicObjectType()), this.Context);
        }

        /// <summary>
        /// 加载ById
        /// </summary>
        /// <param name="pkId">主键内码</param>
        /// <returns></returns>
        public virtual SFCOperationReport LoadById(long pkId)
        {
            if (pkId > 0)
            {
                DynamicObject dynamicObject = base.LoadSingle(pkId);

                if (dynamicObject != null)
                {
                    return new SFCOperationReport(dynamicObject, this.Context);
                }
            }

            return null;
        }

        /// <summary>
        /// 根据工序计划内码，工序序列行内码，工序列表行内码，取取所有关联的、已审核的、未作废的工序汇报单 的 可入库的数量和
        /// </summary>
        /// <param name="sfcOperationPlanningId"></param>
        /// <param name="sfcOperationPlanningEntryId"></param>
        /// <param name="sfcOperationPlanningDetailId"></param>
        /// <returns></returns>
        public virtual decimal GetSumCanInStockQtyBySFCOperationPlanningDetailId(long sfcOperationPlanningId, long sfcOperationPlanningEntryId, long sfcOperationPlanningDetailId)
        {
            decimal sumCanInStockQty = 0;

            if (sfcOperationPlanningId > 0 && sfcOperationPlanningEntryId > 0 && sfcOperationPlanningDetailId > 0)
            {
                string strSql = $@"/*dialect*/
SELECT B.FOPTPLANID,
       B.FOPTPLANSEQID,
       B.FOPTPLANOPTID,
       SUM(C.FPrdQuaQty)                                                                    AS SumFPrdQuaQty,
       SUM(C.FPrdStockInQuaSelQty)                                                          AS SumFPrdStockInQuaSelQty,
       SUM(C.FPrdFailQty)                                                                   AS SumFPrdFailQty,
       SUM(C.FPrdStockInFailSelQty)                                                         AS SumFPrdStockInFailSelQty,
       SUM(C.FPrdQuaQty - C.FPrdStockInQuaSelQty + C.FPrdFailQty - C.FPrdStockInFailSelQty) AS SumCanInStockQty
FROM   T_SFC_OPTRPT A
       LEFT JOIN T_SFC_OPTRPTENTRY B
              ON A.FID = B.FID
       LEFT JOIN T_SFC_OPTRPTENTRY_A C
              ON C.FID = B.FID
                 AND C.FENTRYID = B.FENTRYID
WHERE  B.FOPTPLANID = {sfcOperationPlanningId}
       AND B.FOPTPLANSEQID = {sfcOperationPlanningEntryId}
       AND B.FOPTPLANOPTID = {sfcOperationPlanningDetailId}
       AND A.FDOCUMENTSTATUS = 'C'
       AND A.FCANCELSTATUS = 'A'
GROUP  BY B.FOPTPLANID,
          B.FOPTPLANSEQID,
          B.FOPTPLANOPTID;";

                DynamicObjectCollection dynamicObjectCollection = DBUtils.ExecuteDynamicObject(this.Context, strSql);

                if (dynamicObjectCollection != null && dynamicObjectCollection.Count > 0)
                {
                    sumCanInStockQty = dynamicObjectCollection[0].GetPropertyValue<decimal>("SumCanInStockQty");
                }
            }

            return sumCanInStockQty;
        }

        /// <summary>
        /// 根据工序计划内码，工序序列行内码，工序列表行内码，取取所有关联的、已审核的、未作废的工序汇报单 的 详细数据
        /// </summary>
        /// <param name="sfcOperationPlanningId"></param>
        /// <param name="sfcOperationPlanningEntryId"></param>
        /// <param name="sfcOperationPlanningDetailId"></param>
        /// <returns></returns>
        public virtual DynamicObjectCollection GetSFCOperationReportInfoBySFCOperationPlanningDetailId(long sfcOperationPlanningId, long sfcOperationPlanningEntryId, long sfcOperationPlanningDetailId)
        {
            if (sfcOperationPlanningId > 0 && sfcOperationPlanningEntryId > 0 && sfcOperationPlanningDetailId > 0)
            {
                string strSql = $@"/*dialect*/
SELECT A.FID,
       A.FBILLNO,
       B.FENTRYID,
       B.FSEQ,
       B.FMATERIALID,
       B.FAUXPROPID,
       B.FLOT_TEXT,
       B.FSTOCKID,
       B.FSTOCKLOCID,
       B.FOPTPLANID,
       B.FOPTPLANSEQID,
       B.FOPTPLANOPTID,
       C.FUNITID,
       C.FPrdQuaQty,
       C.FPrdStockInQuaSelQty,
       C.FPrdFailQty,
       C.FPrdStockInFailSelQty,
       ( C.FPrdQuaQty - C.FPrdStockInQuaSelQty + C.FPrdFailQty - C.FPrdStockInFailSelQty ) AS CanInStockQty
FROM   T_SFC_OPTRPT A
       LEFT JOIN T_SFC_OPTRPTENTRY B
              ON A.FID = B.FID
       LEFT JOIN T_SFC_OPTRPTENTRY_A C
              ON C.FID = B.FID
                 AND C.FENTRYID = B.FENTRYID
WHERE  B.FOPTPLANID = {sfcOperationPlanningId}
       AND B.FOPTPLANSEQID = {sfcOperationPlanningEntryId}
       AND B.FOPTPLANOPTID = {sfcOperationPlanningDetailId}
       AND A.FDOCUMENTSTATUS = 'C'
       AND A.FCANCELSTATUS = 'A';";

                return DBUtils.ExecuteDynamicObject(this.Context, strSql);
            }

            return null;
        }

        /// <summary>
        /// 根据工序汇报内码、行内码，获取行详细信息（包括物料信息、对应工序计划内码、行内码、子行内码、生产单位合格数量、生产单位合格品入库选单数量、生产单位不合格数量、生产单位不合格品入库选单数量、计算应产数量、计算可入库合格数量、计算可入库不合格数量）
        /// </summary>
        /// <param name="sfcOperationReportId"></param>
        /// <param name="sfcOperationReportEntryId"></param>
        /// <returns></returns>
        public virtual DynamicObject GetSFCOperationReportInfoByIdAndEntryId(long sfcOperationReportId, long sfcOperationReportEntryId)
        {
            string strSql = $@"/*dialect*/
SELECT A.FID,
       A.FBILLNO,
       B.FENTRYID,
       B.FSEQ,
       B.FMATERIALID,
       B.FAUXPROPID,
       B.FLOT_TEXT,
       B.FSTOCKID,
       B.FSTOCKLOCID,
       B.FOPTPLANID,
       B.FOPTPLANSEQID,
       B.FOPTPLANOPTID,
       C.FUNITID,
       C.FPrdQuaQty,
       C.FPrdStockInQuaSelQty,
       C.FPrdFailQty,
       C.FPrdStockInFailSelQty,
       ( CASE
           WHEN D.FISSTOREINPOINT = '1' THEN ( C.FPrdQuaQty - C.FPrdStockInQuaSelQty + C.FPrdFailQty - C.FPrdStockInFailSelQty )
           WHEN D.FISSTOREINPOINT = '0' THEN ( C.FPrdFailQty - C.FPrdStockInFailSelQty )
           ELSE 0
         END ) AS MustQty,
       ( CASE
           WHEN D.FISSTOREINPOINT = '1' THEN ( C.FPrdQuaQty - C.FPrdStockInQuaSelQty )
           WHEN D.FISSTOREINPOINT = '0' THEN 0
           ELSE 0
         END ) AS CanInStockQualifiedQty,
       ( CASE
           WHEN D.FISSTOREINPOINT = '1' THEN ( C.FPrdFailQty - C.FPrdStockInFailSelQty )
           WHEN D.FISSTOREINPOINT = '0' THEN ( C.FPrdFailQty - C.FPrdStockInFailSelQty )
           ELSE 0
         END ) AS CanInStockUnQualifiedQty
FROM   T_SFC_OPTRPT A
       LEFT JOIN T_SFC_OPTRPTENTRY B
              ON A.FID = B.FID
       LEFT JOIN T_SFC_OPTRPTENTRY_A C
              ON C.FID = B.FID
                 AND C.FENTRYID = B.FENTRYID
       INNER JOIN T_SFC_OPERPLANNINGDETAIL D
               ON D.FENTRYID = B.FOPTPLANSEQID
                  AND D.FDETAILID = B.FOPTPLANOPTID
WHERE  A.FID = {sfcOperationReportId}
       AND B.FENTRYID = {sfcOperationReportEntryId}
       AND A.FDOCUMENTSTATUS = 'C'
       AND A.FCANCELSTATUS = 'A';";

            DynamicObjectCollection dynamicObjectCollection = DBUtils.ExecuteDynamicObject(this.Context, strSql);

            if (dynamicObjectCollection != null && dynamicObjectCollection.Count > 0)
            {
                return dynamicObjectCollection[0];
            }

            return null;
        }
    }
}