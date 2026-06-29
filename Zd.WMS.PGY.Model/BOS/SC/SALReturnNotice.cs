using Kingdee.BOS.Orm.DataEntity;
using Kingdee.BOS;
using Zd.WMS.PGY.Model.Base;

namespace Zd.WMS.PGY.Model.BOS.SC
{
    /// <summary>
    /// 退货通知单
    /// </summary>
    public class SALReturnNotice : Bill
    {
        public SALReturnNotice(DynamicObject entity, Context context) : base(entity, context)
        {
        }
    }
}