using Kingdee.BOS;
using Kingdee.BOS.Orm.DataEntity;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Zd.WMS.PGY.Model.Base;
using Zd.WMS.PGY.Model.BOS.BD;
using Zd.WMS.PGY.Model.BOS.OEM;
using Zd.WMS.PGY.Model.BOS.SC;
using Zd.WMS.PGY.Core;

namespace Zd.WMS.PGY.Model.WMS
{
    public class STKInStockRecordEntity : InOutStockRecordEntity
    {
        public STKInStockRecordEntity(DynamicObject entity, Context context) : base(entity, context)
        {
        }

    }
}
