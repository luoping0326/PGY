using Kingdee.BOS.Orm.DataEntity;
using Kingdee.BOS;
using Zd.WMS.PGY.Model.Base;
using Zd.WMS.PGY.Model.BOS.BD;

namespace Zd.WMS.PGY.Model.BOS.SC
{
    /// <summary>
    /// 收料通知单->明细信息
    /// </summary>
    public class PURReceiveBillEntity : Entry
    {
        public PURReceiveBillEntity(DynamicObject entity, Context context) : base(entity, context)
        {
        }
        public bool IsChecked
        {
            get { return this.GetPropertyValue<bool>("IsChecked"); }
            set { this.SetPropertyValue("IsChecked", value); }
        }

        /// <summary>
        /// 物料编码 
        /// </summary>
		public Material Material
        {
            private get { return this.MaterialId > 0 ? base.GetPropertyModel<Material>("MaterialID") : null; }
            set { base.SetPropertyValue("MaterialID", value?.DynamicObject); }
        }

        /// <summary>
        /// 物料编码 id
        /// </summary>      
        public long MaterialId
        {
            get { return this.GetPropertyValue<long>("MaterialID_Id"); }
            set { this.SetPropertyValue("MaterialID_Id", value); }
        }

        /// <summary>
        /// 物料编码编码
        /// </summary>      
        public string MaterialNumber
        {
            get { return this.MaterialId > 0 && this.Material != null ? this.Material.Number : string.Empty; }
        }

        /// <summary>
        /// 物料编码名称
        /// </summary>      
        public string MaterialName
        {
            get { return this.MaterialId > 0 && this.Material != null ? this.Material.Name : string.Empty; }
        }

        /// <summary>
        /// 辅助属性
        /// </summary>      
        public long AuxPropId
        {
            get { return this.GetPropertyValue<long>("AuxPropId_Id"); }
            set { this.SetPropertyValue("AuxPropId_Id", value); }
        }

        /// <summary>
        /// 实收数量
        /// </summary>
        public decimal MustQty
        {
            get { return base.GetPropertyValue<decimal>("MustQty"); }
            set { base.SetPropertyValue("MustQty", value); }
        }

        /// <summary>
        /// 实到数量
        /// </summary>      
        public decimal ActlandQty
        {
            get { return this.GetPropertyValue<decimal>("ActlandQty"); }
            set { this.SetPropertyValue("ActlandQty", value); }
        }

        /// <summary>
        /// 交货数量
        /// </summary>      
        public decimal ActReceiveQty
        {
            get { return this.GetPropertyValue<decimal>("ActReceiveQty"); }
            set { this.SetPropertyValue("ActReceiveQty", value); }
        }

        /// <summary>
        /// 仓库 
        /// </summary>
        public Stock Stock
        {
            get { return this.StockID > 0 ? this.GetPropertyModel<Stock>("StockID") : null; }
            set { base.SetPropertyValue("StockID", value?.DynamicObject); }
        }

        /// <summary>
        /// 仓库 id
        /// </summary>      
        public long StockID
        {
            get { return this.GetPropertyValue<long>("StockID_Id"); }
            set { this.SetPropertyValue("StockID_Id", value); }
        }

        /// <summary>
        /// 仓库编码
        /// </summary>      
        public string StockNumber
        {
            get { return this.StockID > 0 && this.Stock != null ? this.Stock.Number : string.Empty; }
        }

        /// <summary>
        /// 仓库名称
        /// </summary>      
        public string StockName
        {
            get { return this.StockID > 0 && this.Stock != null ? this.Stock.Name : string.Empty; }
        }

        /// <summary>
        /// 库存状态 
        /// </summary>
        public StockStatus StockStatus
        {
            get { return this.StockStatusId > 0 ? this.GetPropertyModel<StockStatus>("StockStatusId") : null; }
            set { base.SetPropertyValue("StockStatusId", value?.DynamicObject); }
        }

        /// <summary>
        /// 库存状态 id
        /// </summary>      
        public long StockStatusId
        {
            get { return this.GetPropertyValue<long>("StockStatusId_Id"); }
            set { this.SetPropertyValue("StockStatusId_Id", value); }
        }

        /// <summary>
        /// 库存状态编码
        /// </summary>      
        public string StockStatusNumber
        {
            get { return this.StockStatusId > 0 && this.StockStatus != null ? this.StockStatus.Number : string.Empty; }
        }

        /// <summary>
        /// 库存状态名称
        /// </summary>      
        public string StockStatusName
        {
            get { return this.StockStatusId > 0 && this.StockStatus != null ? this.StockStatus.Name : string.Empty; }
        }

        /// <summary>
        /// 计量单位 
        /// </summary>
        public Unit Unit
        {
            private get { return this.UnitId > 0 ? this.GetPropertyModel<Unit>("BaseUnitId") : null; }
            set { base.SetPropertyValue("BaseUnitId", value == null ? null : value.DynamicObject); }
        }

        /// <summary>
        /// 计量单位 id
        /// </summary>      
        public long UnitId
        {
            get { return this.GetPropertyValue<long>("BaseUnitId_Id"); }
            set { this.SetPropertyValue("BaseUnitId_Id", value); }
        }

        /// <summary>
        /// 计量单位编码
        /// </summary>      
        public string UnitNumber
        {
            get { return this.UnitId > 0 && this.Unit != null ? this.Unit.Number : string.Empty; }
        }

        /// <summary>
        /// 计量单位名称
        /// </summary>      
        public string UnitName
        {
            get { return this.UnitId > 0 && this.Unit != null ? this.Unit.Name : string.Empty; }
        }

        /// <summary>
        /// 已生成条码数量
        /// </summary>      
        public decimal SumBarcodeQty
        {
            get { return this.GetPropertyValue<decimal>("SumBarcodeQty"); }
            set { this.SetPropertyValue("SumBarcodeQty", value); }
        }


        /// <summary>
        /// 批号Id
        /// </summary>      
        public long LotId
        {
            get { return base.GetPropertyValue<long>("Lot_Id"); }
            set { base.SetPropertyValue("Lot_Id", value); }
        }

        /// <summary>
        /// 批号
        /// </summary>      
        public string LotText
        {
            get { return base.GetPropertyValue<string>("Lot_Text"); }
            set { base.SetPropertyValue("Lot_Text", value); }
        }
    }
}