using Kingdee.BOS;
using Kingdee.BOS.Orm.DataEntity;
using System;
using Zd.WMS.PGY.Model.Base;

namespace Zd.WMS.PGY.Model.WMS
{
    public class PRDPickMtrl : InOutStockRecord
    {
        public PRDPickMtrl(DynamicObject entity, Context context) : base(entity, context) { }

        public ItemList<PRDPickMtrlEntity> PRDPickMtrlEntityList
        {
            get { return new ItemList<PRDPickMtrlEntity>(this.GetPropertyValue<DynamicObjectCollection>("Entity"), this.Context); }
        }

        public PRDPickMtrlEntity CreatePRDPickMtrlEntity()
        {
            return new PRDPickMtrlEntity(new DynamicObject(PRDPickMtrlEntityList.DynamicCollectionItemPropertyType), this.Context);
        }
    }
}
