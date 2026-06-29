using System.Collections.Generic;
using Kingdee.BOS.Orm.DataEntity;
using Kingdee.BOS.ServiceHelper;
using Kingdee.BOS;
using System.Linq;
using Zd.WMS.PGY.Core;
using Zd.WMS.PGY.Service.Base;
using Zd.WMS.PGY.Model.BOS.BD;
using Zd.WMS.PGY.Util;
using Zd.WMS.PGY.Dto.BOS;

namespace Zd.WMS.PGY.Service.BOS
{
    /// <summary>
    /// 供应商
    /// </summary>

    public class SupplierService : BaseService
    {

        /// <summary>
        /// 构造函数
        /// </summary>
        /// <param name="context">上下文对象</param>
        public SupplierService(Context context) : base(context, FormConstants.BD_Supplier)
        {

        }

        /// <summary>
        /// 创建Supplier
        /// </summary>
        /// <returns></returns>
        public virtual Supplier CreateSupplier()
        {
            return new Supplier(new DynamicObject(this.BusinessInfo.GetDynamicObjectType()), this.Context);
        }

        /// <summary>
        /// 加载ById
        /// </summary>
        /// <param name="pkId">主键内码</param>
        /// <returns></returns>
        public virtual Supplier LoadById(long pkId)
        {
            if (pkId > 0)
            {
                DynamicObject dynamicObject = base.LoadSingle(pkId);

                if (dynamicObject != null)
                {
                    return new Supplier(dynamicObject, this.Context);
                }
            }

            return null;
        }

        /// <summary>
        /// 根据使用组织内码获取供应商信息集合
        /// </summary>
        /// <param name="useOrgId"></param>
        /// <returns></returns>
        public virtual List<Supplier> LoadByUseOrgId(long useOrgId)
        {
            string strSql = string.Empty;

            if (useOrgId > 0)
            {
                strSql = $"FUSEORGID = {useOrgId}";
            }

            DynamicObject[] dynamicObjectCollection = base.LoadEffectiveBaseData(strSql);

            if (dynamicObjectCollection != null && dynamicObjectCollection.Length > 0)
            {
                return InstanceHelper.BatchInstanceModel<Supplier>(dynamicObjectCollection, this.Context).OrderBy(p => p.Number).ToList();
            }

            return new List<Supplier>();
        }

        /// <summary>
        /// 加载ByIdList
        /// </summary>
        /// <param name="pkIdList">pkIdList</param>
        /// <returns></returns>
        public virtual List<Supplier> LoadByIdList(List<long> pkIdList)
        {
            if (pkIdList != null && pkIdList.Count > 0)
            {
                DynamicObject[] dynamicObjectCollection = base.LoadByFilterString($"FID IN ({string.Join(",", pkIdList)})");

                if (dynamicObjectCollection != null && dynamicObjectCollection.Length > 0)
                {
                    return InstanceHelper.BatchInstanceModel<Supplier>(dynamicObjectCollection, this.Context).OrderBy(p => p.Number).ToList();
                }
            }

            return new List<Supplier>();
        }

        /// <summary>
        /// 根据内码集合，获取供应商编码集合（仅ID和编码）
        /// </summary>
        /// <param name="pkIdList"></param>
        /// <returns></returns>
        public virtual DynamicObjectCollection GetSupplierNumberListByIdList(List<long> pkIdList)
        {
            if (pkIdList != null && pkIdList.Count() > 0)
            {
                string strSql = $@"/*dialect*/
SELECT FSUPPLIERID,
       FNUMBER
FROM   T_BD_SUPPLIER
WHERE  FSUPPLIERID IN ({string.Join(",", pkIdList)})";

                return DBServiceHelper.ExecuteDynamicObject(this.Context, strSql);
            }

            return null;
        }

        /// <summary>
        /// 转换SupplierToOutputDto
        /// </summary>
        /// <param name="supplier">supplier</param>
        /// <returns></returns>
        public virtual SupplierOutput ConvertSupplierToOutputDto(Supplier supplier)
        {
            if (supplier != null)
            {
                return new SupplierOutput
                {
                    SupplierId = supplier.Id,
                    SupplierNumber = supplier.Number,
                    SupplierName = supplier.Name,

                    RegNumber = supplier.RegNumber,
                    ShortName = supplier.ShortName
                };
            }

            return null;
        }

        /// <summary>
        /// 转换SupplierToOutputDto
        /// </summary>
        /// <param name="supplierList">supplierList</param>
        /// <returns></returns>
        public virtual List<SupplierOutput> ConvertSupplierToOutputDto(List<Supplier> supplierList)
        {
            if (supplierList != null && supplierList.Count > 0)
            {
                return supplierList.Select(p => this.ConvertSupplierToOutputDto(p)).ToList();
            }

            return new List<SupplierOutput>();
        }
    }
}