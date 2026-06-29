using Kingdee.BOS;
using Kingdee.BOS.Orm.DataEntity;
using System;
using Zd.WMS.PGY.Model.Base;
using Zd.WMS.PGY.Model.BOS.BD;
using Zd.WMS.PGY.Model.BOS.SC;

namespace Zd.WMS.PGY.Model.WMS
{
    /// <summary>
    /// 生产退料申请-源单信息单据体
    /// </summary>
    public class PRDReturnAppEntity : Entry
    {
        public PRDReturnAppEntity(DynamicObject entity, Context context) : base(entity, context)
        {
        }

        /// <summary>
        /// 勾选
        /// </summary>
        public bool IsChecked
        {
            get { return this.GetPropertyValue<bool>("IsChecked"); }
            set { this.SetPropertyValue("IsChecked", value); }
        }
        

        #region 物料信息

        /// <summary>
        /// 物料内码
        /// </summary>
        public long MaterialId
        {
            get { return this.GetPropertyValue<long>("MaterialId_Id"); }
            set { this.SetPropertyValue("MaterialId_Id", value); }
        }

        /// <summary>
        /// 物料信息
        /// </summary>
        public Material Material
        {
            private get { return this.MaterialId > 0 ? this.GetPropertyModel<Material>("MaterialId") : null; }
            set { base.SetPropertyValue("MaterialId", value == null ? null : value.DynamicObject); }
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
        /// 计量单位内码
        /// </summary>
        public long UnitId
        {
            get { return this.GetPropertyValue<long>("UnitId_Id"); }
            set { this.SetPropertyValue("UnitId_Id", value); }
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
        /// 仓库内码
        /// </summary>
        public long StockId
        {
            get { return this.GetPropertyValue<long>("StockId_Id"); }
            set { this.SetPropertyValue("StockId_Id", value); }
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
        /// 辅助属性内码
        /// </summary>
        public long AuxPropId
        {
            get { return this.GetPropertyValue<long>("AuxPropId_Id"); }
            set { this.SetPropertyValue("AuxPropId_Id", value); }
        }

        #endregion

        #region 货主/保管者

        /// <summary>
        /// 货主类型
        /// </summary>
        public string OwnerTypeId
        {
            get { return this.GetPropertyValue<string>("OwnerTypeId"); }
            set { this.SetPropertyValue("OwnerTypeId", value); }
        }

        /// <summary>
        /// 货主内码
        /// </summary>
        public long OwnerId
        {
            get { return this.GetPropertyValue<long>("OwnerId_Id"); }
            set { this.SetPropertyValue("OwnerId_Id", value); }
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
        /// 保管者内码
        /// </summary>
        public long KeeperId
        {
            get { return this.GetPropertyValue<long>("KeeperId_Id"); }
            set { this.SetPropertyValue("KeeperId_Id", value); }
        }

        #endregion

        #region 来源信息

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
        /// ERP源单分录行号
        /// </summary>
        public int ERPSourceEntrySeq
        {
            get { return this.GetPropertyValue<int>("ERPSourceEntrySeq"); }
            set { this.SetPropertyValue("ERPSourceEntrySeq", value); }
        }

        /// <summary>
        /// ERP源单单号
        /// </summary>
        public string ERPSourceBillNo
        {
            get { return this.GetPropertyValue<string>("ERPSourceBillNo"); }
            set { this.SetPropertyValue("ERPSourceBillNo", value); }
        }

        #endregion

        #region 数量/状态

        /// <summary>
        /// 应退数量
        /// </summary>
        public decimal MustQty
        {
            get { return this.GetPropertyValue<decimal>("MustQty"); }
            set { this.SetPropertyValue("MustQty", value); }
        }

        /// <summary>
        /// 剩余可退数量
        /// </summary>
        public decimal TotalQty
        {
            get { return this.GetPropertyValue<decimal>("TotalQty"); }
            set { this.SetPropertyValue("TotalQty", value); }
        }

        /// <summary>
        /// 本次退料数量
        /// </summary>
        public decimal Qty
        {
            get { return this.GetPropertyValue<decimal>("Qty"); }
            set { this.SetPropertyValue("Qty", value); }
        }

        /// <summary>
        /// 已执行数量（已退数量）
        /// </summary>
        public decimal CompleteQty
        {
            get { return this.GetPropertyValue<decimal>("CompleteQty"); }
            set { this.SetPropertyValue("CompleteQty", value); }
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
        /// 可生成条码数量
        /// </summary>
        public decimal CanCreateBarcodeQty
        {
            get { return this.GetPropertyValue<decimal>("CanCreateBarcodeQty"); }
            set { this.SetPropertyValue("CanCreateBarcodeQty", value); }
        }

        /// <summary>
        /// 行结束类型
        /// </summary>
        public string CompleteType
        {
            get { return this.GetPropertyValue<string>("CompleteType"); }
            set { this.SetPropertyValue("CompleteType", value); }
        }

        /// <summary>
        /// 行结束时间
        /// </summary>
        public DateTime? CompleteTime
        {
            get { return this.GetPropertyValue<DateTime?>("CompleteTime"); }
            set { this.SetPropertyValue("CompleteTime", value); }
        }

        /// <summary>
        /// 行备注
        /// </summary>
        public string RowRemark
        {
            get { return this.GetPropertyValue<string>("RowRemark"); }
            set { this.SetPropertyValue("RowRemark", value); }
        }

        #endregion
    }
}
