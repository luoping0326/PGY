using Kingdee.BOS;
using Kingdee.BOS.Orm.DataEntity;
using Zd.WMS.PGY.Model.Base;
using Zd.WMS.PGY.Model.BOS.BD;
using Zd.WMS.PGY.Model.MDL;

namespace Zd.WMS.PGY.Model.BOS.SC
{
    /// <summary>
    /// 其他出库记录--明细信息
    /// </summary>
    public class STKMisDeliveryEntity : Entry
    {
        public STKMisDeliveryEntity(DynamicObject entity, Context context) : base(entity, context)
        {
        }

        /// <summary>
        /// 源单内码
        /// </summary>      
        public long SrcInterId
        {
            get { return base.GetPropertyValue<long>("SrcInterId"); }
            set { base.SetPropertyValue("SrcInterId", value); }
        }

        /// <summary>
        /// 源单行内码
        /// </summary>      
        public long SrcEnteryId
        {
            get { return base.GetPropertyValue<long>("SrcEnteryId"); }
            set { base.SetPropertyValue("SrcEnteryId", value); }
        }

        /// <summary>
        /// 单位 
        /// </summary>
        public Unit Unit
        {
            get { return this.UnitId > 0 ? this.GetPropertyModel<Unit>("UnitId") : null; }
            set { base.SetPropertyValue("UnitId", value?.DynamicObject); }
        }

        /// <summary>
        /// 单位 id
        /// </summary>      
        public long UnitId
        {
            get { return this.GetPropertyValue<long>("UnitId_Id"); }
            set { this.SetPropertyValue("UnitId_Id", value); }
        }

        /// <summary>
        /// 单位编码
        /// </summary>      
        public string UnitNumber
        {
            get { return this.UnitId > 0 && this.Unit != null ? this.Unit.Number : string.Empty; }
        }

        /// <summary>
        /// 单位名称
        /// </summary>      
        public string UnitName
        {
            get { return this.UnitId > 0 && this.Unit != null ? this.Unit.Name : string.Empty; }
        }

        /// <summary>
        /// 基本单位 
        /// </summary>
        public Unit BaseUnit
        {
            get { return this.BaseUnitId > 0 ? this.GetPropertyModel<Unit>("BaseUnitId") : null; }
            set { base.SetPropertyValue("BaseUnitId", value?.DynamicObject); }
        }

        /// <summary>
        /// 基本单位 id
        /// </summary>      
        public long BaseUnitId
        {
            get { return this.GetPropertyValue<long>("BaseUnitId_Id"); }
            set { this.SetPropertyValue("BaseUnitId_Id", value); }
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


        /// <summary>
        /// 库存单位 
        /// </summary>
        public Unit StockUnit
        {
            get { return this.StockUnitId > 0 ? this.GetPropertyModel<Unit>("StockUnitId") : null; }
            set { base.SetPropertyValue("StockUnitId", value?.DynamicObject); }
        }

        /// <summary>
        /// 库存单位 id
        /// </summary>      
        public long StockUnitId
        {
            get { return this.GetPropertyValue<long>("StockUnitId_Id"); }
            set { this.SetPropertyValue("StockUnitId_Id", value); }
        }

        /// <summary>
        /// 库存单位编码
        /// </summary>      
        public string StockUnitNumber
        {
            get { return this.StockUnitId > 0 && this.StockUnit != null ? this.StockUnit.Number : string.Empty; }
        }

        /// <summary>
        /// 库存单位名称
        /// </summary>      
        public string StockUnitName
        {
            get { return this.StockUnitId > 0 && this.StockUnit != null ? this.StockUnit.Name : string.Empty; }
        }

        /// <summary>
        /// 仓库 
        /// </summary>
        public Stock Stock
        {
            get { return this.StockId > 0 ? this.GetPropertyModel<Stock>("StockId") : null; }
            set { base.SetPropertyValue("StockId", value?.DynamicObject); }
        }

        /// <summary>
        /// 仓库 id
        /// </summary>      
        public long StockId
        {
            get { return this.GetPropertyValue<long>("StockId_Id"); }
            set { this.SetPropertyValue("StockId_Id", value); }
        }

        /// <summary>
        /// 仓库编码
        /// </summary>      
        public string StockNumber
        {
            get { return this.StockId > 0 && this.Stock != null ? this.Stock.Number : string.Empty; }
        }

        /// <summary>
        /// 仓库名称
        /// </summary>      
        public string StockName
        {
            get { return this.StockId > 0 && this.Stock != null ? this.Stock.Name : string.Empty; }
        }

        /// <summary>
        /// 仓位
        /// </summary>      
        public long StockLocId
        {
            get { return this.GetPropertyValue<long>("StockLocId_Id"); }
            set { this.SetPropertyValue("StockLocId_Id", value); }
        }

        /// <summary>
        /// 批号Id
        /// </summary>      
        public long LotId
        {
            get { return this.GetPropertyValue<long>("LotId_Id"); }
            set { this.SetPropertyValue("LotId_Id", value); }
        }

        /// <summary>
        /// 批号
        /// </summary>      
        public string LotText
        {
            get { return this.GetPropertyValue<string>("LotId_Text"); }
            set { this.SetPropertyValue("LotId_Text", value); }
        }

        /// <summary>
        /// 基本单位数量
        /// </summary>      
        public decimal BaseActualQty
        {
            get { return this.GetPropertyValue<decimal>("BaseActualQty"); }
            set { this.SetPropertyValue("BaseActualQty", value); }
        }

        /// <summary>
        /// 申请数量
        /// </summary>      
        public decimal AppQty
        {
            get { return this.GetPropertyValue<decimal>("AppQty"); }
            set { this.SetPropertyValue("AppQty", value); }
        }

        /// <summary>
        /// 生产编号
        /// </summary>
        public string ProductNo
        {
            get { return this.GetPropertyValue<string>("ProductNo"); }
            set { this.SetPropertyValue("ProductNo", value); }
        }
    }
}