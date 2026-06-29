using Kingdee.BOS.Orm.DataEntity;
using Kingdee.BOS;
using Zd.WMS.PGY.Model.Base;

namespace Zd.WMS.PGY.Model.BOS.SC
{
    /// <summary>
    /// 销售出库单
    /// </summary>
    public class SALOutStock : Bill
    {
        public SALOutStock(DynamicObject entity, Context context) : base(entity, context)
        {
        }
    }
}