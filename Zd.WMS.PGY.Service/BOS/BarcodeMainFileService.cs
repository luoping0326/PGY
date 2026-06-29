using Kingdee.BOS;
using Kingdee.BOS.Core;
using Kingdee.BOS.Orm.DataEntity;

using System;
using System.Collections.Generic;
using System.Linq;
using Zd.WMS.PGY.Core;
using Zd.WMS.PGY.Model.BOS.BD;
using Zd.WMS.PGY.Service.Base;
using Zd.WMS.PGY.Util;

namespace Zd.WMS.PGY.Service.BOS
{
    /// <summary>
    /// 条码主档
    /// </summary>

    public class BarcodeMainFileService : BaseService
    {

        /// <summary>
        /// 构造函数
        /// </summary>
        /// <param name="context">上下文对象</param>
        public BarcodeMainFileService(Context context) : base(context, FormConstants.BD_BarCodeMainFile)
        {
        }

        /// <summary>
        /// 加载ById
        /// </summary>
        /// <param name="pkId">主键内码</param>
        /// <returns></returns>
        public BarcodeMainFile LoadById(long pkId)
        {
            if (pkId > 0)
            {
                DynamicObject dynamicObject = base.LoadSingle(pkId);

                if (dynamicObject != null)
                {
                    return new BarcodeMainFile(dynamicObject, this.Context);
                }
            }

            return null;
        }

        /// <summary>
        /// 加载ByNumber
        /// </summary>
        /// <param name="number">number</param>
        /// <param name="orgId">orgId</param>
        /// <returns></returns>
        public BarcodeMainFile LoadByNumber(string number,long orgId)
        {
            string strSql = $" FBARCODE = '{number}' AND FCREATEORGID = {orgId}";

            DynamicObject[] dynamicObjectCollection = base.LoadEffectiveBaseData(strSql);

            if (dynamicObjectCollection != null && dynamicObjectCollection.Length > 0)
            {
                return InstanceHelper.BatchInstanceModel<BarcodeMainFile>(dynamicObjectCollection, this.Context).First();
            }

            return null;
        }

        /// <summary>
        /// 加载ByLotText
        /// </summary>
        /// <param name="useOrgId">useOrgId</param>
        /// <param name="msterID">msterID</param>
        /// <param name="lotText">lotText</param>
        /// <returns></returns>
        public BarcodeMainFile LoadByLotText(long useOrgId, long msterID, string lotText)
        {
            string strSql = " FBIZTYPE = '1' ";//库存批次

            if (useOrgId > 0)
            {
                strSql += $" AND FUSEORGID = {useOrgId} ";
            }

            if (msterID > 0)
            {
                strSql += $" AND FMATERIALID = {msterID} ";
            }

            if (!string.IsNullOrWhiteSpace(lotText))
            {
                strSql += $" AND FNUMBER = '{lotText}'";
            }

            DynamicObject[] dynamicObjectCollection = base.LoadEffectiveBaseData(strSql);

            if (dynamicObjectCollection != null && dynamicObjectCollection.Length > 0)
            {
                return InstanceHelper.BatchInstanceModel<BarcodeMainFile>(dynamicObjectCollection, this.Context).First();
            }

            return null;
        }

        /// <summary>
        /// 加载ListByMaterial
        /// </summary>
        /// <param name="useOrgId">useOrgId</param>
        /// <param name="msterID">msterID</param>
        /// <returns></returns>
        public List<BarcodeMainFile> LoadListByMaterial(long useOrgId, long msterID)
        {
            string strSql = " FBIZTYPE = '1' ";//库存批次

            if (useOrgId > 0)
            {
                strSql += $" AND FUSEORGID = {useOrgId} ";
            }

            if (msterID > 0)
            {
                strSql += $" AND FMATERIALID = {msterID} ";
            }

            DynamicObject[] dynamicObjectCollection = base.LoadEffectiveBaseData(strSql);

            if (dynamicObjectCollection != null && dynamicObjectCollection.Length > 0)
            {
                return InstanceHelper.BatchInstanceModel<BarcodeMainFile>(dynamicObjectCollection, this.Context);
            }

            return null;
        }

        /// <summary>
        /// BatchLoad
        /// </summary>
        /// <param name="useOrgId">useOrgId</param>
        /// <param name="materialMasterId">materialMasterId</param>
        /// <param name="batchTextList">batchTextList</param>
        /// <returns></returns>
        public List<BarcodeMainFile> BatchLoad(long useOrgId, List<long> materialMasterId, List<string> batchTextList)
        {
            string strSql = " FBIZTYPE = '1' ";//库存批次

            if (useOrgId > 0)
            {
                strSql += $" AND FUSEORGID = {useOrgId} ";
            }

            if (materialMasterId != null && materialMasterId.Count > 0)
            {
                strSql += $" AND FMATERIALID IN ({string.Join(",",materialMasterId)}) ";
            }

            if (batchTextList != null && batchTextList.Count > 0)
            {
                strSql += $" AND FNUMBER IN ('{string.Join("','", batchTextList)}') ";
            }

            DynamicObject[] dynamicObjectCollection = base.LoadEffectiveBaseData(strSql);

            if (dynamicObjectCollection != null && dynamicObjectCollection.Length > 0)
            {
                return InstanceHelper.BatchInstanceModel<BarcodeMainFile>(dynamicObjectCollection, this.Context).OrderBy(p => p.Number).ToList();
            }

            return new List<BarcodeMainFile>();
        }

    }
}
