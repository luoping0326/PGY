using Kingdee.BOS;
using Kingdee.BOS.Orm.DataEntity;
using System;
using Zd.WMS.PGY.Model.Base;

namespace Zd.WMS.PGY.Model.WMS
{
    public class PRDFeedMtrlRecord : InOutStockRecord
    {
        public PRDFeedMtrlRecord(DynamicObject entity, Context context) : base(entity, context) { }

        public ItemList<PRDFeedMtrlRecordEntity> PRDFeedMtrlRecordEntityList
        {
            get { return new ItemList<PRDFeedMtrlRecordEntity>(this.GetPropertyValue<DynamicObjectCollection>("Entity"), this.Context); }
        }

        public PRDFeedMtrlRecordEntity CreatePRDFeedMtrlRecordEntity()
        {
            return new PRDFeedMtrlRecordEntity(new DynamicObject(PRDFeedMtrlRecordEntityList.DynamicCollectionItemPropertyType), this.Context);
        }
    }
}
