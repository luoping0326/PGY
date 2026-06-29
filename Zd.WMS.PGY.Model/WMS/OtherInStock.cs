using Kingdee.BOS;
using Kingdee.BOS.Orm.DataEntity;
using System;
using System.Collections.Generic;
using System.Linq;
using Zd.WMS.PGY.Model.Base;
using Zd.WMS.PGY.Model.BOS.BD;

namespace Zd.WMS.PGY.Model.WMS
{
    public class OtherInStock : InOutStockRecord
    {
        public OtherInStock(DynamicObject entity, Context context) : base(entity, context)
        {
        }

        /// <summary>
        /// 明细信息单据体
        /// </summary>
        public ItemList<OtherInStockEntity> OtherInStockEntityList
        {
            get { return new ItemList<OtherInStockEntity>(this.GetPropertyValue<DynamicObjectCollection>("Entity"), this.Context); }
        }

        /// <summary>
        /// 创建明细信息单据体
        /// </summary>
        public OtherInStockEntity CreateOtherInStockEntity()
        {
            return new OtherInStockEntity(new DynamicObject(OtherInStockEntityList.DynamicCollectionItemPropertyType), this.Context);
        }

    }
}
