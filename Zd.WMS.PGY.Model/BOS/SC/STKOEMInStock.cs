using Kingdee.BOS;
using Kingdee.BOS.Orm.DataEntity;
using Zd.WMS.PGY.Model.Base;

namespace Zd.WMS.PGY.Model.BOS.SC
{
    /// <summary>
    /// 受托加工材料入库单
    /// </summary>
    public class STKOEMInStock : Bill
    {
        public STKOEMInStock(DynamicObject entity, Context context) : base(entity, context)
        {
        }
    }
}