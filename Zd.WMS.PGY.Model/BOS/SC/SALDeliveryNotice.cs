using Kingdee.BOS.Orm.DataEntity;
using Kingdee.BOS;
using Zd.WMS.PGY.Model.Base;

namespace Zd.WMS.PGY.Model.BOS.SC
{
    /// <summary>
    /// 发货通知单
    /// </summary>
    public class SALDeliveryNotice : Bill
    {
        public SALDeliveryNotice(DynamicObject entity, Context context) : base(entity, context)
        {
        }
    }
}