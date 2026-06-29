using Kingdee.BOS;
using Kingdee.BOS.Orm.DataEntity;
using System;
using Zd.WMS.PGY.Model.Base;

namespace Zd.WMS.PGY.Model.WMS
{
    public class PRDReturnMtrlRecord : InOutStockRecord
    {
        public PRDReturnMtrlRecord(DynamicObject entity, Context context) : base(entity, context) { }

        public ItemList<PRDReturnMtrlRecordEntity> PRDReturnMtrlRecordEntityList
        {
            get { return new ItemList<PRDReturnMtrlRecordEntity>(this.GetPropertyValue<DynamicObjectCollection>("Entity"), this.Context); }
        }

        public PRDReturnMtrlRecordEntity CreatePRDReturnMtrlRecordEntity()
        {
            return new PRDReturnMtrlRecordEntity(new DynamicObject(PRDReturnMtrlRecordEntityList.DynamicCollectionItemPropertyType), this.Context);
        }
    }
}
