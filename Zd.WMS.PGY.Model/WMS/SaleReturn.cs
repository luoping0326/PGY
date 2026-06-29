using Kingdee.BOS;
using Kingdee.BOS.Orm.DataEntity;
using System;
using System.Collections.Generic;
using System.Linq;
using Zd.WMS.PGY.Model.Base;
using Zd.WMS.PGY.Model.BOS.BD;

namespace Zd.WMS.PGY.Model.WMS
{
    public class SaleReturn : InOutStockRecord
    {
        public SaleReturn(DynamicObject entity, Context context) : base(entity, context)
        {
        }

        /// <summary>
        /// 明细信息单据体
        /// </summary>
        public ItemList<SaleReturnEntity> SaleReturnEntityList
        {
            get { return new ItemList<SaleReturnEntity>(this.GetPropertyValue<DynamicObjectCollection>("Entity"), this.Context); }
        }

        /// <summary>
        /// 创建明细信息单据体
        /// </summary>
        public SaleReturnEntity CreateSaleReturnEntity()
        {
            return new SaleReturnEntity(new DynamicObject(SaleReturnEntityList.DynamicCollectionItemPropertyType), this.Context);
        }

    }
}
