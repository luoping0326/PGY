using Kingdee.BOS.Orm.DataEntity;
using Kingdee.BOS;
using Zd.WMS.PGY.Model.Base;

namespace Zd.WMS.PGY.Model.BOS.SC
{
    /// <summary>
    /// 明细信息
    /// </summary>  
    public class PURMRBEntry : Entry
    {
        public PURMRBEntry(DynamicObject entity, Context context) : base(entity, context)
        {
        }


        /// <summary>
        /// 不合格品审理单内码
        /// </summary>
        public long BAHUnQualifiedReviewId
        {
            get { return base.GetPropertyValue<long>("BAHUnQualifiedReviewId"); }
            set { base.SetPropertyValue("BAHUnQualifiedReviewId", value); }
        }

        /// <summary>
        /// 不合格品审理单编号
        /// </summary>
        public string BAHUnQualifiedReviewBillNo
        {
            get { return base.GetPropertyValue<string>("BAHUnQualifiedReviewBillNo"); }
            set { base.SetPropertyValue("BAHUnQualifiedReviewBillNo", value); }
        }
    }
}