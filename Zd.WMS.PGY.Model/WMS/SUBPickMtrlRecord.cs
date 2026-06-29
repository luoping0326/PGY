using Kingdee.BOS;
using Kingdee.BOS.Orm.DataEntity;
using System;
using Zd.WMS.PGY.Model.Base;

namespace Zd.WMS.PGY.Model.WMS
{
    public class SUBPickMtrlRecord : InOutStockRecord
    {
        public SUBPickMtrlRecord(DynamicObject entity, Context context) : base(entity, context) { }

        public ItemList<SUBPickMtrlRecordEntity> SUBPickMtrlRecordEntityList
        {
            get { return new ItemList<SUBPickMtrlRecordEntity>(this.GetPropertyValue<DynamicObjectCollection>("Entity"), this.Context); }
        }

        public SUBPickMtrlRecordEntity CreateSUBPickMtrlRecordEntity()
        {
            return new SUBPickMtrlRecordEntity(new DynamicObject(SUBPickMtrlRecordEntityList.DynamicCollectionItemPropertyType), this.Context);
        }
    }
}
