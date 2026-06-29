using Kingdee.BOS;
using Kingdee.BOS.Orm.DataEntity;
using System;
using Zd.WMS.PGY.Model.Base;

namespace Zd.WMS.PGY.Model.WMS
{
    public class SUBFeedMtrlRecord : InOutStockRecord
    {
        public SUBFeedMtrlRecord(DynamicObject entity, Context context) : base(entity, context) { }

        public ItemList<SUBFeedMtrlRecordEntity> SUBFeedMtrlRecordEntityList
        {
            get { return new ItemList<SUBFeedMtrlRecordEntity>(this.GetPropertyValue<DynamicObjectCollection>("Entity"), this.Context); }
        }

        public SUBFeedMtrlRecordEntity CreateSUBFeedMtrlRecordEntity()
        {
            return new SUBFeedMtrlRecordEntity(new DynamicObject(SUBFeedMtrlRecordEntityList.DynamicCollectionItemPropertyType), this.Context);
        }
    }
}
