using Kingdee.BOS.Orm.DataEntity;
using Kingdee.BOS;
using Zd.WMS.PGY.Model.Base;

namespace Zd.WMS.PGY.Model.BOS.SC
{
    /// <summary>
    /// 销售订单
    /// </summary>
    public class SALSaleOrder : Bill
    {
        public SALSaleOrder(DynamicObject entity, Context context) : base(entity, context)
        {
        }
    }
}