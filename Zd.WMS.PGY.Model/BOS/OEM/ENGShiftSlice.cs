using Kingdee.BOS.Orm.DataEntity;
using Zd.WMS.PGY.Model.Base;
using Kingdee.BOS;
using System;

namespace Zd.WMS.PGY.Model.BOS.OEM
{
    /// <summary>
    /// 班次
    /// </summary>
    public class ENGShiftSlice : BaseData
    {
        public ENGShiftSlice(DynamicObject entity, Context context) : base(entity, context)
        {
        }


        /// <summary>
        /// 工作时间（小时）
        /// </summary>
        public decimal WorkHours
        {
            get { return base.GetPropertyValue<decimal>("WorkHours"); }
            set { base.SetPropertyValue("WorkHours", value); }
        }

        /// <summary>
        /// 生效日期
        /// </summary>
        public DateTime EffectDate
        {
            get { return base.GetPropertyValue<DateTime>("EffectDate"); }
            set { base.SetPropertyValue("EffectDate", value); }
        }

        /// <summary>
        /// 失效日期
        /// </summary>
        public DateTime ExpireDate
        {
            get { return base.GetPropertyValue<DateTime>("ExpireDate"); }
            set { base.SetPropertyValue("ExpireDate", value); }
        }


        /// <summary>
        /// 工作时段单据体
        /// </summary>
        public ItemList<ENGShiftSliceItem> ENGShiftSliceItemList
        {
            get { return new ItemList<ENGShiftSliceItem>(base.GetPropertyValue<DynamicObjectCollection>("ShiftSliceData"), this.Context); }
        }

        /// <summary>
        /// 创建工作时段单据体
        /// </summary>
        public ENGShiftSliceItem CreateENGShiftSliceItem()
        {
            return new ENGShiftSliceItem(new DynamicObject(this.ENGShiftSliceItemList.DynamicCollectionItemPropertyType), this.Context);
        }
    }
}