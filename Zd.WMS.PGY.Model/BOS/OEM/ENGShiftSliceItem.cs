using Kingdee.BOS.Orm.DataEntity;
using Kingdee.BOS;
using System;
using Zd.WMS.PGY.Model.Base;

namespace Zd.WMS.PGY.Model.BOS.OEM
{
    /// <summary>
    /// 班次->工作时段单据体
    /// </summary>
    public class ENGShiftSliceItem : Entry
    {
        public ENGShiftSliceItem(DynamicObject entity, Context context) : base(entity, context)
        {
        }


        /// <summary>
        /// 时段描述
        /// </summary>
        public string Remarks
        {
            get { return base.GetPropertyValue<LocaleValue>("Remarks")[2052]; }
            set { base.SetPropertyValue("Remarks", value); }
        }

        /// <summary>
        /// 开始时间
        /// </summary>
        public DateTime StartTime
        {
            get { return base.GetPropertyValue<DateTime>("StartTime"); }
            set { base.SetPropertyValue("StartTime", value); }
        }

        /// <summary>
        /// 结束时间
        /// </summary>
        public DateTime EndTime
        {
            get { return base.GetPropertyValue<DateTime>("EndTime"); }
            set { base.SetPropertyValue("EndTime", value); }
        }

        /// <summary>
        /// 工作小时数
        /// </summary>
        public decimal Hours
        {
            get { return base.GetPropertyValue<decimal>("Hours"); }
            set { base.SetPropertyValue("Hours", value); }
        }
    }
}