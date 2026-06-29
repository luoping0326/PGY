using Kingdee.BOS;
using Kingdee.BOS.Orm.DataEntity;

using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

using Zd.WMS.PGY.Model.Base;

namespace Zd.WMS.PGY.Model.BOS.SC
{
    /// <summary>
    /// 仓位值
    /// </summary>
    public class StockLocVal : BaseData
    {
        public StockLocVal(DynamicObject entity, Context context) : base(entity, context)
        {
        }
    }
}
