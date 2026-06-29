using Kingdee.BOS;
using Kingdee.BOS.Orm.DataEntity;
using System;
using System.Collections.Generic;
using System.Linq;
using Zd.WMS.PGY.Model.Base;
using Zd.WMS.PGY.Model.BOS.BD;

namespace Zd.WMS.PGY.Model.WMS
{
    public class OtherOutStock : InOutStockRecord
    {
        public OtherOutStock(DynamicObject entity, Context context) : base(entity, context)
        {
        }

        /// <summary>
        /// 明细信息单据体
        /// </summary>
        public ItemList<OtherOutStockEntity> OtherOutStockEntityList
        {
            get { return new ItemList<OtherOutStockEntity>(this.GetPropertyValue<DynamicObjectCollection>("Entity"), this.Context); }
        }

        /// <summary>
        /// 创建明细信息单据体
        /// </summary>
        public OtherOutStockEntity CreateOtherOutStockEntity()
        {
            return new OtherOutStockEntity(new DynamicObject(OtherOutStockEntityList.DynamicCollectionItemPropertyType), this.Context);
        }

    }
}
