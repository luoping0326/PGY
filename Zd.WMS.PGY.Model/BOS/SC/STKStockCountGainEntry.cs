using Kingdee.BOS;
using Kingdee.BOS.Orm.DataEntity;
using System;
using Zd.WMS.PGY.Model.Base;
using Zd.WMS.PGY.Model.BOS.BD;
using Zd.WMS.PGY.Model.BOS.OEM;

namespace Zd.WMS.PGY.Model.BOS.SC
{
    /// <summary>
    /// 盘盈单->明细信息 
    /// </summary>  
    public class STKStockCountGainEntry : Entry
    {
        public STKStockCountGainEntry(DynamicObject entity, Context context) : base(entity, context)
        {
        }

        /// <summary>
        /// 物料编码 
        /// </summary>
		public Material Material
        {
            private get { return this.MaterialId > 0 ? base.GetPropertyModel<Material>("MaterialId") : null; }
            set { base.SetPropertyValue("MaterialId", value?.DynamicObject); }
        }

        /// <summary>
        /// 物料编码 id
        /// </summary>      
        public long MaterialId
        {
            get { return this.GetPropertyValue<long>("MaterialId_Id"); }
            set { this.SetPropertyValue("MaterialId_Id", value); }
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
        /// 基本单位 
        /// </summary>
        public Unit Unit
        {
            get { return this.UnitId > 0 ? this.GetPropertyModel<Unit>("UnitID") : null; }
            set { base.SetPropertyValue("UnitID", value?.DynamicObject); }
        }

        /// <summary>
        /// 基本单位 id
        /// </summary>      
        public long UnitId
        {
            get { return this.GetPropertyValue<long>("UnitID_Id"); }
            set { this.SetPropertyValue("UnitID_Id", value); }
        }

        /// <summary>
        /// 基本单位编码
        /// </summary>      
        public string GeneralUnitNumber
        {
            get { return this.UnitId > 0 && this.Unit != null ? this.Unit.Number : string.Empty; }
        }

        /// <summary>
        /// 基本单位名称
        /// </summary>      
        public string GeneralUnitName
        {
            get { return this.UnitId > 0 && this.Unit != null ? this.Unit.Name : string.Empty; }
        }

        /// <summary>
        /// 账存数量
        /// </summary>      
        public decimal AcctQty
        {
            get { return this.GetPropertyValue<decimal>("AcctQty"); }
            set { this.SetPropertyValue("AcctQty", value); }
        }

        /// <summary>
        /// 盘点数量
        /// </summary>      
        public decimal CountQty
        {
            get { return this.GetPropertyValue<decimal>("CountQty"); }
            set { this.SetPropertyValue("CountQty", value); }
        }

        /// <summary>
        /// 盘盈数量
        /// </summary>      
        public decimal GainQty
        {
            get { return this.GetPropertyValue<decimal>("GainQty"); }
            set { this.SetPropertyValue("GainQty", value); }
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
            get { return this.StockStatusId > 0 ? this.StockStatus.Number : string.Empty; }
        }

        /// <summary>
        /// 库存状态名称
        /// </summary>      
        public string StockStatusName
        {
            get { return this.StockStatusId > 0 ? this.StockStatus.Name : string.Empty; }
        }

        /// <summary>
        /// 货主类型
        /// </summary>      
        public long OwnerTypeId
        {
            get { return this.GetPropertyValue<long>("OwnerTypeId"); }
            set { this.SetPropertyValue("OwnerTypeId", value); }
        }

        /// <summary>
        /// 货主
        /// </summary>      
        public long Ownerid
        {
            get { return this.GetPropertyValue<long>("Ownerid"); }
            set { this.SetPropertyValue("Ownerid", value); }
        }

        /// <summary>
        /// 保管者类型
        /// </summary>      
        public long KeeperTypeId
        {
            get { return this.GetPropertyValue<long>("KeeperTypeId"); }
            set { this.SetPropertyValue("KeeperTypeId", value); }
        }

        /// <summary>
        /// 保管者
        /// </summary>      
        public long KeeperId
        {
            get { return this.GetPropertyValue<long>("KeeperId"); }
            set { this.SetPropertyValue("KeeperId", value); }
        }

        /// <summary>
        /// 成本价
        /// </summary>      
        public decimal FPrice
        {
            get { return this.GetPropertyValue<decimal>("FPrice"); }
            set { this.SetPropertyValue("FPrice", value); }
        }

        /// <summary>
        /// 总成本
        /// </summary>      
        public decimal FAmount
        {
            get { return this.GetPropertyValue<decimal>("FAmount"); }
            set { this.SetPropertyValue("FAmount", value); }
        }

        /// <summary>
        /// 备注
        /// </summary>      
        public string note
        {
            get { return this.GetPropertyValue<string>("note"); }
            set { this.SetPropertyValue("note", value); }
        }

        /// <summary>
        /// BOM版本 
        /// </summary>
        public BOM Bom
        {
            get { return this.BomId > 0 ? this.GetPropertyModel<BOM>("BomId") : null; }
            set { base.SetPropertyValue("BomId", value?.DynamicObject); }
        }

        /// <summary>
        /// BOM版本 id
        /// </summary>      
        public long BomId
        {
            get { return this.GetPropertyValue<long>("BomId_Id"); }
            set { this.SetPropertyValue("BomId_Id", value); }
        }

        /// <summary>
        /// BOM版本编码
        /// </summary>      
        public string BomNumber
        {
            get { return this.BomId > 0 ? this.Bom.Number : string.Empty; }
        }

        /// <summary>
        /// BOM版本名称
        /// </summary>      
        public string BomName
        {
            get { return this.BomId > 0 ? this.Bom.Name : string.Empty; }
        }

        /// <summary>
        /// 辅助属性
        /// </summary>
        public long AuxPropId
        {
            get { return base.GetPropertyValue<long>("AuxPropId_Id"); }
            set { base.SetPropertyValue("AuxPropId_Id", value); }
        }

        /// <summary>
        /// 生产日期
        /// </summary>      
        public DateTime ProduceDate
        {
            get { return this.GetPropertyValue<DateTime>("ProduceDate"); }
            set { this.SetPropertyValue("ProduceDate", value); }
        }

        /// <summary>
        /// 到期日
        /// </summary>      
        public DateTime ExpiryDate
        {
            get { return this.GetPropertyValue<DateTime>("ExpiryDate"); }
            set { this.SetPropertyValue("ExpiryDate", value); }
        }

        /// <summary>
        /// 基本单位
        /// </summary>      
        public string BaseUnitId
        {
            get { return this.GetPropertyValue<string>("BaseUnitId"); }
            set { this.SetPropertyValue("BaseUnitId", value); }
        }

        /// <summary>
        /// 账存数量（基本）
        /// </summary>      
        public string BaseAcctQty
        {
            get { return this.GetPropertyValue<string>("BaseAcctQty"); }
            set { this.SetPropertyValue("BaseAcctQty", value); }
        }

        /// <summary>
        /// 盘点数量（基本）
        /// </summary>      
        public string BaseCountQty
        {
            get { return this.GetPropertyValue<string>("BaseCountQty"); }
            set { this.SetPropertyValue("BaseCountQty", value); }
        }

        /// <summary>
        /// 盘盈数量（基本）
        /// </summary>      
        public string BaseGainQty
        {
            get { return this.GetPropertyValue<string>("BaseGainQty"); }
            set { this.SetPropertyValue("BaseGainQty", value); }
        }

        /// <summary>
        /// 库存辅单位
        /// </summary>      
        public string SecUnitId
        {
            get { return this.GetPropertyValue<string>("SecUnitId"); }
            set { this.SetPropertyValue("SecUnitId", value); }
        }

        /// <summary>
        /// 账存数量(库存辅单位)
        /// </summary>      
        public decimal SecAcctQty
        {
            get { return this.GetPropertyValue<decimal>("SecAcctQty"); }
            set { this.SetPropertyValue("SecAcctQty", value); }
        }

        /// <summary>
        /// 盘点数量(库存辅单位)
        /// </summary>      
        public decimal SecCountQty
        {
            get { return this.GetPropertyValue<decimal>("SecCountQty"); }
            set { this.SetPropertyValue("SecCountQty", value); }
        }

        /// <summary>
        /// 盘盈数量(库存辅单位)
        /// </summary>      
        public decimal SecGainQty
        {
            get { return this.GetPropertyValue<decimal>("SecGainQty"); }
            set { this.SetPropertyValue("SecGainQty", value); }
        }

        /// <summary>
        /// 计划跟踪号
        /// </summary>      
        public string MtoNo
        {
            get { return this.GetPropertyValue<string>("MtoNo"); }
            set { this.SetPropertyValue("MtoNo", value); }
        }

        /// <summary>
        /// 项目编号
        /// </summary>      
        public string ProjectNo
        {
            get { return this.GetPropertyValue<string>("ProjectNo"); }
            set { this.SetPropertyValue("ProjectNo", value); }
        }

        /// <summary>
        /// 库存更新标识
        /// </summary>      
        public bool StockFlag
        {
            get { return this.GetPropertyValue<bool>("StockFlag"); }
            set { this.SetPropertyValue("StockFlag", value); }
        }

        /// <summary>
        /// 仓位内码
        /// </summary>
        public long StockLocId
        {
            get { return this.GetPropertyValue<long>("StockLocId_Id"); }
            set { this.SetPropertyValue("StockLocId_Id", value); }
        }

        /// <summary>
        /// 批号
        /// </summary>      
        public string Lot
        {
            get { return this.GetPropertyValue<string>("LOT"); }
            set { this.SetPropertyValue("LOT", value); }
        }

        /// <summary>
        /// 入库日期
        /// </summary>      
        public DateTime BusinessDate
        {
            get { return this.GetPropertyValue<DateTime>("BusinessDate"); }
            set { this.SetPropertyValue("BusinessDate", value); }
        }

        /// <summary>
        /// 零售条形码
        /// </summary>      
        public string FCMKBarCode
        {
            get { return this.GetPropertyValue<string>("FCMKBarCode"); }
            set { this.SetPropertyValue("FCMKBarCode", value); }
        }

        /// <summary>
        /// 序列号单位
        /// </summary>      
        public string SNUnitID
        {
            get { return this.GetPropertyValue<string>("SNUnitID"); }
            set { this.SetPropertyValue("SNUnitID", value); }
        }

        /// <summary>
        /// 序列号单位数量
        /// </summary>      
        public decimal SNQty
        {
            get { return this.GetPropertyValue<decimal>("SNQty"); }
            set { this.SetPropertyValue("SNQty", value); }
        }

        /// <summary>
        /// 辅单位
        /// </summary>      
        public string ExtAuxUnitId
        {
            get { return this.GetPropertyValue<string>("ExtAuxUnitId"); }
            set { this.SetPropertyValue("ExtAuxUnitId", value); }
        }

        /// <summary>
        /// 盘点数量（辅单位）
        /// </summary>      
        public decimal ExtAuxUnitQty
        {
            get { return this.GetPropertyValue<decimal>("ExtAuxUnitQty"); }
            set { this.SetPropertyValue("ExtAuxUnitQty", value); }
        }

        /// <summary>
        /// 账存数量（辅单位）
        /// </summary>      
        public decimal ExtSecAcctQty
        {
            get { return this.GetPropertyValue<decimal>("ExtSecAcctQty"); }
            set { this.SetPropertyValue("ExtSecAcctQty", value); }
        }

        /// <summary>
        /// 盘盈数量（辅单位）
        /// </summary>      
        public decimal ExtSecGAINQty
        {
            get { return this.GetPropertyValue<decimal>("ExtSecGAINQty"); }
            set { this.SetPropertyValue("ExtSecGAINQty", value); }
        }

        /// <summary>
        /// 服务上下文
        /// </summary>      
        public string ServiceContext
        {
            get { return this.GetPropertyValue<string>("ServiceContext"); }
            set { this.SetPropertyValue("ServiceContext", value); }
        }

        /// <summary>
        /// 盘点作业分录序号
        /// </summary>      
        public long InputEntrySeq
        {
            get { return this.GetPropertyValue<long>("InputEntrySeq"); }
            set { this.SetPropertyValue("InputEntrySeq", value); }
        }

        /// <summary>
        /// 第三方源单分录编码
        /// </summary>      
        public string ThirdSrcEntryId
        {
            get { return this.GetPropertyValue<string>("ThirdSrcEntryId"); }
            set { this.SetPropertyValue("ThirdSrcEntryId", value); }
        }

        /// <summary>
        /// 即时库存
        /// </summary>      
        public decimal InvQty
        {
            get { return this.GetPropertyValue<decimal>("InvQty"); }
            set { this.SetPropertyValue("InvQty", value); }
        }
    }
}