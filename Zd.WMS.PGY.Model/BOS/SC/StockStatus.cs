using Kingdee.BOS;
using Kingdee.BOS.Orm.DataEntity;

using Zd.WMS.PGY.Model.Base;

namespace Zd.WMS.PGY.Model.BOS.SC
{
    /// <summary>
    /// 库存状态 
    /// </summary>  
    public class StockStatus : BaseData
    {
        public StockStatus(DynamicObject entity, Context context) : base(entity, context)
        {
        }
    }
}