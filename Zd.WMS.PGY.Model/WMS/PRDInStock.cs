using Kingdee.BOS;
using Kingdee.BOS.Orm.DataEntity;
using System;
using System.Collections.Generic;
using System.Linq;
using Zd.WMS.PGY.Model.Base;
using Zd.WMS.PGY.Model.BOS.BD;

namespace Zd.WMS.PGY.Model.WMS
{
    public class PRDInStock : InOutStockRecord
    {
        public PRDInStock(DynamicObject entity, Context context) : base(entity, context)
        {
        }

        /// <summary>
        /// 明细信息单据体
        /// </summary>
        public ItemList<PRDInStockEntity> PRDInStockEntityList
        {
            get { return new ItemList<PRDInStockEntity>(this.GetPropertyValue<DynamicObjectCollection>("Entity"), this.Context); }
        }

        /// <summary>
        /// 创建明细信息单据体
        /// </summary>
        public PRDInStockEntity CreatePRDInStockEntity()
        {
            return new PRDInStockEntity(new DynamicObject(PRDInStockEntityList.DynamicCollectionItemPropertyType), this.Context);
        }

    }
}
