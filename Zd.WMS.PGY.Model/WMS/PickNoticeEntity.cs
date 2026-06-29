using Kingdee.BOS;
using Kingdee.BOS.Orm.DataEntity;
using System;
using Zd.WMS.PGY.Model.Base;
using Zd.WMS.PGY.Model.BOS.BD;

namespace Zd.WMS.PGY.Model.WMS
{
    /// <summary>
    /// 拣货通知
    /// </summary>
    public class PickNoticeEntity : Entry
    {
        public PickNoticeEntity(DynamicObject entity, Context context) : base(entity, context)
        {
        }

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
        /// 计量单位信息
        /// </summary>
        public Unit Unit
        {
            private get { return this.UnitId > 0 ? this.GetPropertyModel<Unit>("UnitId") : null; }
            set { base.SetPropertyValue("UnitId", value == null ? null : value.DynamicObject); }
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
        /// 批号
        /// </summary>
        public string LotText
        {
            get { return this.GetPropertyValue<string>("LotText"); }
            set { this.SetPropertyValue("LotText", value); }
        }

        /// <summary>
        /// 数量
        /// </summary>
        public decimal Qty
        {
            get { return this.GetPropertyValue<decimal>("Qty"); }
            set { this.SetPropertyValue("Qty", value); }
        }
    }
}