using Kingdee.BOS;
using Kingdee.BOS.Orm.DataEntity;
using System;
using Zd.WMS.PGY.Model.Base;
using Zd.WMS.PGY.Model.BOS.BD;
using Zd.WMS.PGY.Model.BOS.OEM;

namespace Zd.WMS.PGY.Model.BOS.SC
{
    /// <summary>
    /// 物料盘点作业->物料明细 
    /// </summary>  
    public class STKStockCountInputEntry : Entry
    {
        public STKStockCountInputEntry(DynamicObject entity, Context context) : base(entity, context)
        {
        }

        /// <summary>
        /// 仓库编码 
        /// </summary>
        public Stock Stock
        {
            get { return this.StockId > 0 ? this.GetPropertyModel<Stock>("StockId") : null; }
            set { base.SetPropertyValue("StockId", value?.DynamicObject); }
        }

        /// <summary>
        /// 仓库编码 id
        /// </summary>      
        public long StockId
        {
            get { return this.GetPropertyValue<long>("StockId_Id"); }
            set { this.SetPropertyValue("StockId_Id", value); }
        }

        /// <summary>
        /// 仓库编码编码
        /// </summary>      
        public string StockNumber
        {
            get { return this.StockId > 0 && this.Stock != null ? this.Stock.Number : string.Empty; }
        }

        /// <summary>
        /// 仓库编码名称
        /// </summary>      
        public string StockName
        {
            get { return this.StockId > 0 && this.Stock != null ? this.Stock.Name : string.Empty; }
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
        /// 计量单位 
        /// </summary>
        public Unit Unit
        {
            get { return this.UnitId > 0 ? this.GetPropertyModel<Unit>("UnitID") : null; }
            set { base.SetPropertyValue("UnitID", value?.DynamicObject); }
        }

        /// <summary>
        /// 计量单位 id
        /// </summary>      
        public long UnitId
        {
            get { return this.GetPropertyValue<long>("UnitID_Id"); }
            set { this.SetPropertyValue("UnitID_Id", value); }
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
        /// 盘亏数量
        /// </summary>      
        public decimal LossQty
        {
            get { return this.GetPropertyValue<decimal>("LossQty"); }
            set { this.SetPropertyValue("LossQty", value); }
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
        public long OwnerId
        {
            get { return this.GetPropertyValue<long>("OwnerId"); }
            set { this.SetPropertyValue("OwnerId", value); }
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
        /// 备注
        /// </summary>      
        public string Note
        {
            get { return this.GetPropertyValue<string>("Note"); }
            set { this.SetPropertyValue("Note", value); }
        }

        /// <summary>
        /// 项目跟踪号
        /// </summary>      
        public string ProjectNo
        {
            get { return this.GetPropertyValue<string>("ProjectNo"); }
            set { this.SetPropertyValue("ProjectNo", value); }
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
        /// 账存数量(基本)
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
        /// 盘亏数量（基本）
        /// </summary>      
        public string BaseLossQty
        {
            get { return this.GetPropertyValue<string>("BaseLossQty"); }
            set { this.SetPropertyValue("BaseLossQty", value); }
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
        /// 盘亏数量(库存辅单位)
        /// </summary>      
        public decimal SecLossQty
        {
            get { return this.GetPropertyValue<decimal>("SecLossQty"); }
            set { this.SetPropertyValue("SecLossQty", value); }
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
        /// 仓位内码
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
            get { return this.GetPropertyValue<long>("Lot_Id"); }
            set { this.SetPropertyValue("Lot_Id", value); }
        }

        /// <summary>
        /// 批号
        /// </summary>      
        public string LotText
        {
            get { return this.GetPropertyValue<string>("Lot_Text"); }
            set { this.SetPropertyValue("Lot_Text", value); }
        }

        /// <summary>
        /// 是否盘点方案系统生成
        /// </summary>      
        public bool IsSystem
        {
            get { return this.GetPropertyValue<bool>("IsSystem"); }
            set { this.SetPropertyValue("IsSystem", value); }
        }

        /// <summary>
        /// 盘点误差%
        /// </summary>      
        public decimal CountError
        {
            get { return this.GetPropertyValue<decimal>("CountError"); }
            set { this.SetPropertyValue("CountError", value); }
        }

        /// <summary>
        /// 获取账存日期
        /// </summary>      
        public DateTime GetBackUpDate
        {
            get { return this.GetPropertyValue<DateTime>("GetBackUpDate"); }
            set { this.SetPropertyValue("GetBackUpDate", value); }
        }

        /// <summary>
        /// 计划盘点日期
        /// </summary>      
        public DateTime PlanDate
        {
            get { return this.GetPropertyValue<DateTime>("PlanDate"); }
            set { this.SetPropertyValue("PlanDate", value); }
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
        /// 序列号单位盘盈数量
        /// </summary>      
        public decimal SNGainQty
        {
            get { return this.GetPropertyValue<decimal>("SNGainQty"); }
            set { this.SetPropertyValue("SNGainQty", value); }
        }

        /// <summary>
        /// 序列号单位盘亏数量
        /// </summary>      
        public decimal SNLossQty
        {
            get { return this.GetPropertyValue<decimal>("SNLossQty"); }
            set { this.SetPropertyValue("SNLossQty", value); }
        }

        /// <summary>
        /// 基本单位序列号盘盈个数
        /// </summary>      
        public string BaseGainSNCount
        {
            get { return this.GetPropertyValue<string>("BaseGainSNCount"); }
            set { this.SetPropertyValue("BaseGainSNCount", value); }
        }

        /// <summary>
        /// 基本单位序列号盘亏个数
        /// </summary>      
        public string BaseLossSNCount
        {
            get { return this.GetPropertyValue<string>("BaseLossSNCount"); }
            set { this.SetPropertyValue("BaseLossSNCount", value); }
        }

        /// <summary>
        /// 序列号盘盈个数
        /// </summary>      
        public decimal GainSNCount
        {
            get { return this.GetPropertyValue<decimal>("GainSNCount"); }
            set { this.SetPropertyValue("GainSNCount", value); }
        }

        /// <summary>
        /// 序列号盘亏个数
        /// </summary>      
        public decimal LossSNCount
        {
            get { return this.GetPropertyValue<decimal>("LossSNCount"); }
            set { this.SetPropertyValue("LossSNCount", value); }
        }

        /// <summary>
        /// 盘盈单据类型 
        /// </summary>
        public BillType GainBillType
        {
            get { return this.GainBillTypeId > 0 ? this.GetPropertyModel<BillType>("GainBillTypeId") : null; }
            set { base.SetPropertyValue("GainBillTypeId", value?.DynamicObject); }
        }

        /// <summary>
        /// 盘盈单据类型 id
        /// </summary>      
        public long GainBillTypeId
        {
            get { return this.GetPropertyValue<long>("GainBillTypeId_Id"); }
            set { this.SetPropertyValue("GainBillTypeId_Id", value); }
        }

        /// <summary>
        /// 盘盈单据类型编码
        /// </summary>      
        public string GainBillTypeNumber
        {
            get { return this.GainBillTypeId > 0 ? this.GainBillType.Number : string.Empty; }
        }

        /// <summary>
        /// 盘盈单据类型名称
        /// </summary>      
        public string GainBillTypeName
        {
            get { return this.GainBillTypeId > 0 ? this.GainBillType.Name : string.Empty; }
        }

        /// <summary>
        /// 盘亏单据类型 
        /// </summary>
        public BillType LossBillType
        {
            get { return this.LossBillTypeId > 0 ? this.GetPropertyModel<BillType>("LossBillTypeId") : null; }
            set { base.SetPropertyValue("LossBillTypeId", value?.DynamicObject); }
        }

        /// <summary>
        /// 盘亏单据类型 id
        /// </summary>      
        public long LossBillTypeId
        {
            get { return this.GetPropertyValue<long>("LossBillTypeId_Id"); }
            set { this.SetPropertyValue("LossBillTypeId_Id", value); }
        }

        /// <summary>
        /// 盘亏单据类型编码
        /// </summary>      
        public string LossBillTypeNumber
        {
            get { return this.LossBillTypeId > 0 ? this.LossBillType.Number : string.Empty; }
        }

        /// <summary>
        /// 盘亏单据类型名称
        /// </summary>      
        public string LossBillTypeName
        {
            get { return this.LossBillTypeId > 0 ? this.LossBillType.Name : string.Empty; }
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
        /// 盘亏数量（辅单位）
        /// </summary>      
        public decimal ExtSecLOSSQty
        {
            get { return this.GetPropertyValue<decimal>("ExtSecLOSSQty"); }
            set { this.SetPropertyValue("ExtSecLOSSQty", value); }
        }

        /// <summary>
        /// 盘点误差%(辅单位)
        /// </summary>      
        public decimal SecCountError
        {
            get { return this.GetPropertyValue<decimal>("SecCountError"); }
            set { this.SetPropertyValue("SecCountError", value); }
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