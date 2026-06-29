using Kingdee.BOS;
using Kingdee.BOS.Orm.DataEntity;
using System;
using Zd.WMS.PGY.Model.Base;

namespace Zd.WMS.PGY.Model.WMS
{
    /// <summary>
    /// 盘点记录-条码明细
    /// </summary>
    public class InventoryCheckRecordEntity : Entry
    {
        /// <summary>
        /// 构造函数
        /// </summary>
        /// <param name="entity">动态对象</param>
        /// <param name="context">上下文对象</param>
        public InventoryCheckRecordEntity(DynamicObject entity, Context context) : base(entity, context)
        {
        }

        #region 业务字段

        /// <summary>
        /// 是否已扫码盘点
        /// </summary>
        public bool IsBarcodeCheck
        {
            get { return this.GetPropertyValue<bool>("IsBarcodeCheck"); }
            set { this.SetPropertyValue("IsBarcodeCheck", value); }
        }

        /// <summary>
        /// 物料
        /// </summary>
        public long BarCodeMaterialId
        {
            get { return this.GetPropertyValue<long>("BarCodeMaterialId"); }
            set { this.SetPropertyValue("BarCodeMaterialId", value); }
        }

        /// <summary>
        /// 单位
        /// </summary>
        public long BarCodeUnitId
        {
            get { return this.GetPropertyValue<long>("BarCodeUnitId"); }
            set { this.SetPropertyValue("BarCodeUnitId", value); }
        }

        /// <summary>
        /// 批号
        /// </summary>
        public string BarCodeLotText
        {
            get { return this.GetPropertyValue<string>("BarCodeLotText"); }
            set { this.SetPropertyValue("BarCodeLotText", value); }
        }

        /// <summary>
        /// 仓库
        /// </summary>
        public long BarCodeStockId
        {
            get { return this.GetPropertyValue<long>("BarCodeStockId"); }
            set { this.SetPropertyValue("BarCodeStockId", value); }
        }

        /// <summary>
        /// 库位
        /// </summary>
        public long BarCodeStockLocId
        {
            get { return this.GetPropertyValue<long>("BarCodeStockLocId"); }
            set { this.SetPropertyValue("BarCodeStockLocId", value); }
        }

        /// <summary>
        /// 辅助属性
        /// </summary>
        public long BarCodeAuxPropId
        {
            get { return this.GetPropertyValue<long>("BarCodeAuxPropId"); }
            set { this.SetPropertyValue("BarCodeAuxPropId", value); }
        }

        /// <summary>
        /// 货主类型
        /// </summary>
        public string BarCodeOwnerTypeId
        {
            get { return this.GetPropertyValue<string>("BarCodeOwnerTypeId"); }
            set { this.SetPropertyValue("BarCodeOwnerTypeId", value); }
        }

        /// <summary>
        /// 货主
        /// </summary>
        public long BarCodeOwnerId
        {
            get { return this.GetPropertyValue<long>("BarCodeOwnerId"); }
            set { this.SetPropertyValue("BarCodeOwnerId", value); }
        }

        /// <summary>
        /// 保管者类型
        /// </summary>
        public string BarCodeKeeperTypeId
        {
            get { return this.GetPropertyValue<string>("BarCodeKeeperTypeId"); }
            set { this.SetPropertyValue("BarCodeKeeperTypeId", value); }
        }

        /// <summary>
        /// 保管者
        /// </summary>
        public long BarCodeKeeperId
        {
            get { return this.GetPropertyValue<long>("BarCodeKeeperId"); }
            set { this.SetPropertyValue("BarCodeKeeperId", value); }
        }

        /// <summary>
        /// 账存数量
        /// </summary>
        public decimal OldQty
        {
            get { return this.GetPropertyValue<decimal>("OldQty"); }
            set { this.SetPropertyValue("OldQty", value); }
        }

        /// <summary>
        /// 实盘数量
        /// </summary>
        public decimal Qty
        {
            get { return this.GetPropertyValue<decimal>("Qty"); }
            set { this.SetPropertyValue("Qty", value); }
        }

        /// <summary>
        /// ERP盘点作业分录内码（对应 T_STK_STKCOUNTINPUTENTRY.FENTRYID）
        /// </summary>
        public long STKStockCountInputEntryId
        {
            get { return this.GetPropertyValue<long>("STKStockCountInputEntryId"); }
            set { this.SetPropertyValue("STKStockCountInputEntryId", value); }
        }

        //====================================================================================================
        #endregion
    }
}
