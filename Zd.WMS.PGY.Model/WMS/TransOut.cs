using Kingdee.BOS;
using Kingdee.BOS.Orm.DataEntity;
using System;
using System.Collections.Generic;
using System.Linq;
using Zd.WMS.PGY.Model.Base;
using Zd.WMS.PGY.Model.BOS.BD;

namespace Zd.WMS.PGY.Model.WMS
{
    public class TransOut : InOutStockRecord
    {
        public TransOut(DynamicObject entity, Context context) : base(entity, context)
        {
        }

        /// <summary>
        /// 明细信息单据体
        /// </summary>
        public ItemList<TransOutEntity> TransOutEntityList
        {
            get { return new ItemList<TransOutEntity>(this.GetPropertyValue<DynamicObjectCollection>("Entity"), this.Context); }
        }

        /// <summary>
        /// 创建明细信息单据体
        /// </summary>
        public TransOutEntity CreateTransOutEntity()
        {
            return new TransOutEntity(new DynamicObject(TransOutEntityList.DynamicCollectionItemPropertyType), this.Context);
        }

    }
}
