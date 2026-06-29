using Kingdee.BOS.Orm.DataEntity;
using Kingdee.BOS;
using Zd.WMS.PGY.Model.Base;

namespace Zd.WMS.PGY.Model.BOS.OEM
{
    /// <summary>
    /// 工序汇报->汇总信息单据体
    /// </summary>
    public class SFCOperationReportEntity : Entry
    {
        public SFCOperationReportEntity(DynamicObject entity, Context context) : base(entity, context)
        {
        }

        /// <summary>
        /// 工序计划内码
        /// </summary>
        public long OptPlanId
        {
            get { return this.GetPropertyValue<long>("OptPlanId"); }
            set { this.SetPropertyValue("OptPlanId", value); }
        }
    }
}