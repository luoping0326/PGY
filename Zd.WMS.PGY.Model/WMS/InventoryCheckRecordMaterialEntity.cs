using Kingdee.BOS;
using Kingdee.BOS.Orm.DataEntity;
using System;
using Zd.WMS.PGY.Model.Base;

namespace Zd.WMS.PGY.Model.WMS
{
    /// <summary>
    /// 盘点记录-物料明细
    /// </summary>
    public class InventoryCheckRecordMaterialEntity : Entry
    {
        /// <summary>
        /// 构造函数
        /// </summary>
        /// <param name="entity">动态对象</param>
        /// <param name="context">上下文对象</param>
        public InventoryCheckRecordMaterialEntity(DynamicObject entity, Context context) : base(entity, context)
        {
        }

        #region 业务字段

        /// <summary>
        /// 是否已物料盘点
        /// </summary>
        public bool IsMaterialCheck
        {
            get { return this.GetPropertyValue<bool>("IsMaterialCheck"); }
            set { this.SetPropertyValue("IsMaterialCheck", value); }
        }

        /// <summary>
        /// 物料
        /// </summary>
        public long MaterialId
        {
            get { return this.GetPropertyValue<long>("MaterialId"); }
            set { this.SetPropertyValue("MaterialId", value); }
        }

        /// <summary>
        /// 单位
        /// </summary>
        public long UnitId
        {
            get { return this.GetPropertyValue<long>("UnitId"); }
            set { this.SetPropertyValue("UnitId", value); }
        }

        /// <summary>
        /// 批号
        /// </summary>
        public string LotText
        {
            get { return this.GetPropertyValue<string>("LotText"); }
            set { this.SetPropertyValue("LotText", value); }
        }

        /// <summary>
        /// 仓库
        /// </summary>
        public long StockId
        {
            get { return this.GetPropertyValue<long>("StockId"); }
            set { this.SetPropertyValue("StockId", value); }
        }

        /// <summary>
        /// 库位
        /// </summary>
        public long StockLocId
        {
            get { return this.GetPropertyValue<long>("StockLocId"); }
            set { this.SetPropertyValue("StockLocId", value); }
        }

        /// <summary>
        /// 辅助属性
        /// </summary>
        public long AuxPropId
        {
            get { return this.GetPropertyValue<long>("AuxPropId"); }
            set { this.SetPropertyValue("AuxPropId", value); }
        }

        /// <summary>
        /// 货主类型
        /// </summary>
        public string OwnerTypeId
        {
            get { return this.GetPropertyValue<string>("OwnerTypeId"); }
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
        public string KeeperTypeId
        {
            get { return this.GetPropertyValue<string>("KeeperTypeId"); }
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
        /// 源单类型
        /// </summary>
        public string SourceBillType
        {
            get { return this.GetPropertyValue<string>("SourceBillType"); }
            set { this.SetPropertyValue("SourceBillType", value); }
        }

        /// <summary>
        /// 源单编号
        /// </summary>
        public string SourceBillNo
        {
            get { return this.GetPropertyValue<string>("SourceBillNo"); }
            set { this.SetPropertyValue("SourceBillNo", value); }
        }

        /// <summary>
        /// ERP源单内码
        /// </summary>
        public long ERPSourceBillId
        {
            get { return this.GetPropertyValue<long>("ERPSourceBillId"); }
            set { this.SetPropertyValue("ERPSourceBillId", value); }
        }

        /// <summary>
        /// ERP源单分录内码
        /// </summary>
        public long ERPSourceEntryId
        {
            get { return this.GetPropertyValue<long>("ERPSourceEntryId"); }
            set { this.SetPropertyValue("ERPSourceEntryId", value); }
        }

        /// <summary>
        /// ERP源单分录序号
        /// </summary>
        public int ERPSourceEntrySeq
        {
            get { return this.GetPropertyValue<int>("ERPSourceEntrySeq"); }
            set { this.SetPropertyValue("ERPSourceEntrySeq", value); }
        }

        /// <summary>
        /// ERP源单编号
        /// </summary>
        public string ERPSourceBillNo
        {
            get { return this.GetPropertyValue<string>("ERPSourceBillNo"); }
            set { this.SetPropertyValue("ERPSourceBillNo", value); }
        }

        /// <summary>
        /// 盘点数量（通用）
        /// </summary>
        public decimal GeneralCheckQty
        {
            get { return this.GetPropertyValue<decimal>("GeneralCheckQty"); }
            set { this.SetPropertyValue("GeneralCheckQty", value); }
        }

        /// <summary>
        /// ERP盘点录入单分录内码
        /// </summary>
        public long STKStockCountInputEntryId
        {
            get { return this.GetPropertyValue<long>("STKStockCountInputEntryId"); }
            set { this.SetPropertyValue("STKStockCountInputEntryId", value); }
        }

        /// <summary>
        /// ERP盘盈单内码
        /// </summary>
        public long ERPStockCountGainId
        {
            get { return this.GetPropertyValue<long>("ERPStockCountGainId"); }
            set { this.SetPropertyValue("ERPStockCountGainId", value); }
        }

        /// <summary>
        /// ERP盘盈单编号
        /// </summary>
        public string ERPStockCountGainBillNo
        {
            get { return this.GetPropertyValue<string>("ERPStockCountGainBillNo"); }
            set { this.SetPropertyValue("ERPStockCountGainBillNo", value); }
        }

        /// <summary>
        /// ERP盘盈单分录内码
        /// </summary>
        public long ERPStockCountGainEntryId
        {
            get { return this.GetPropertyValue<long>("ERPStockCountGainEntryId"); }
            set { this.SetPropertyValue("ERPStockCountGainEntryId", value); }
        }

        /// <summary>
        /// ERP盘亏单内码
        /// </summary>
        public long ERPStockCountLossId
        {
            get { return this.GetPropertyValue<long>("ERPStockCountLossId"); }
            set { this.SetPropertyValue("ERPStockCountLossId", value); }
        }

        /// <summary>
        /// ERP盘亏单编号
        /// </summary>
        public string ERPStockCountLossBillNo
        {
            get { return this.GetPropertyValue<string>("ERPStockCountLossBillNo"); }
            set { this.SetPropertyValue("ERPStockCountLossBillNo", value); }
        }

        /// <summary>
        /// ERP盘亏单分录内码
        /// </summary>
        public long ERPStockCountLossEntryId
        {
            get { return this.GetPropertyValue<long>("ERPStockCountLossEntryId"); }
            set { this.SetPropertyValue("ERPStockCountLossEntryId", value); }
        }

        //====================================================================================================
        #endregion
    }
}
