using Kingdee.BOS;
using Kingdee.BOS.Orm.DataEntity;
using System;
using Zd.WMS.PGY.Model.Base;

namespace Zd.WMS.PGY.Model.WMS
{
    public class SUBReturnMtrlRecord : InOutStockRecord
    {
        public SUBReturnMtrlRecord(DynamicObject entity, Context context) : base(entity, context) { }

        public ItemList<SUBReturnMtrlRecordEntity> SUBReturnMtrlRecordEntityList
        {
            get { return new ItemList<SUBReturnMtrlRecordEntity>(this.GetPropertyValue<DynamicObjectCollection>("Entity"), this.Context); }
        }

        public SUBReturnMtrlRecordEntity CreateSUBReturnMtrlRecordEntity()
        {
            return new SUBReturnMtrlRecordEntity(new DynamicObject(SUBReturnMtrlRecordEntityList.DynamicCollectionItemPropertyType), this.Context);
        }
    }
}
