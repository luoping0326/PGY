using Kingdee.BOS;
using Kingdee.BOS.Orm.DataEntity;
using Zd.WMS.PGY.Model.Base;
using Zd.WMS.PGY.Model.BOS.BD;
using Zd.WMS.PGY.Model.MDL;

namespace Zd.WMS.PGY.Model.BOS.SC
{
    /// <summary>
    /// 采购入库单--明细信息
    /// </summary>
    public class STKInStockEntity : Entry
    {
        public STKInStockEntity(DynamicObject entity, Context context) : base(entity, context)
        {
        }

        /// <summary>
        /// 物料id
        /// </summary>      
        public long MaterialId
        {
            get { return base.GetPropertyValue<long>("MaterialId_Id"); }
            set { base.SetPropertyValue("MaterialId_Id", value); }
        }

        /// <summary>
        /// 物料 
        /// </summary>
		public Material Material
        {
            private get { return this.MaterialId > 0 ? base.GetPropertyModel<Material>("MaterialId") : null; }
            set { base.SetPropertyValue("MaterialId", value?.DynamicObject); }
        }

        /// <summary>
        /// 物料编码
        /// </summary>      
        public string MaterialNumber
        {
            get { return this.MaterialId > 0 && this.Material != null ? this.Material.Number : string.Empty; }
        }

        /// <summary>
        /// 物料名称
        /// </summary>      
        public string MaterialName
        {
            get { return this.MaterialId > 0 && this.Material != null ? this.Material.Name : string.Empty; }
        }

        /// <summary>
        /// 基本单位 
        /// </summary>
        public Unit BaseUnit
        {
            private get { return this.BaseUnitId > 0 ? base.GetPropertyModel<Unit>("BaseUnitID") : null; }
            set { base.SetPropertyValue("BaseUnitID", value?.DynamicObject); }
        }

        /// <summary>
        /// 基本单位 id
        /// </summary>      
        public long BaseUnitId
        {
            get { return base.GetPropertyValue<long>("BaseUnitID_Id"); }
            set { base.SetPropertyValue("BaseUnitID_Id", value); }
        }

        /// <summary>
        /// 基本单位编码
        /// </summary>      
        public string BaseUnitNumber
        {
            get { return this.BaseUnitId > 0 && this.BaseUnit != null ? this.BaseUnit.Number : string.Empty; }
        }

        /// <summary>
        /// 基本单位名称
        /// </summary>      
        public string BaseUnitName
        {
            get { return this.BaseUnitId > 0 && this.BaseUnit != null ? this.BaseUnit.Name : string.Empty; }
        }

    }
}