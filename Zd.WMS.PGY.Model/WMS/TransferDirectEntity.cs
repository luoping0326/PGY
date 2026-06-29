using Kingdee.BOS;
using Kingdee.BOS.Orm.DataEntity;
using System;
using Zd.WMS.PGY.Model.Base;
using Zd.WMS.PGY.Model.BOS.BD;
using Zd.WMS.PGY.Model.BOS.SC;

namespace Zd.WMS.PGY.Model.WMS
{
    public class TransferDirectEntity : InOutStockRecordEntity
    {
        public TransferDirectEntity(DynamicObject entity, Context context) : base(entity, context)
        {
        }

    }
}
