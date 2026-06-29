using Kingdee.BOS;
using Kingdee.BOS.Orm.DataEntity;
using System;
using System.Collections.Generic;
using System.Linq;
using Zd.WMS.PGY.Model.Base;
using Zd.WMS.PGY.Model.BOS.BD;

namespace Zd.WMS.PGY.Model.WMS
{
    public class SaleOutStock : InOutStockRecord
    {
        public SaleOutStock(DynamicObject entity, Context context) : base(entity, context)
        {
        }

        /// <summary>
        /// 明细信息单据体
        /// </summary>
        public ItemList<SaleOutStockEntity> SaleOutStockEntityList
        {
            get { return new ItemList<SaleOutStockEntity>(this.GetPropertyValue<DynamicObjectCollection>("Entity"), this.Context); }
        }

        /// <summary>
        /// 创建明细信息单据体
        /// </summary>
        public SaleOutStockEntity CreateSaleOutStockEntity()
        {
            return new SaleOutStockEntity(new DynamicObject(SaleOutStockEntityList.DynamicCollectionItemPropertyType), this.Context);
        }

    }
}
