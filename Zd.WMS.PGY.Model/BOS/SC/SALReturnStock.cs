using Kingdee.BOS.Orm.DataEntity;
using Kingdee.BOS;
using Zd.WMS.PGY.Model.Base;

namespace Zd.WMS.PGY.Model.BOS.SC
{
    /// <summary>
    /// 销售退货单
    /// </summary>
    public class SALReturnStock : Bill
    {
        public SALReturnStock(DynamicObject entity, Context context) : base(entity, context)
        {
        }
    }
}