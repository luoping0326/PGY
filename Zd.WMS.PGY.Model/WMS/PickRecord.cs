using Kingdee.BOS;
using Kingdee.BOS.Orm.DataEntity;
using System;
using System.Collections.Generic;
using System.Linq;
using Zd.WMS.PGY.Model.Base;
using Zd.WMS.PGY.Model.BOS.BD;

namespace Zd.WMS.PGY.Model.WMS
{
    public class PickRecord : InOutStockRecord
    {
        public PickRecord(DynamicObject entity, Context context) : base(entity, context)
        {
        }

        /// <summary>
        /// 明细信息单据体
        /// </summary>
        public ItemList<PickRecordEntity> PickRecordEntityList
        {
            get { return new ItemList<PickRecordEntity>(this.GetPropertyValue<DynamicObjectCollection>("Entity"), this.Context); }
        }

        /// <summary>
        /// 创建明细信息单据体
        /// </summary>
        public PickRecordEntity CreatePickRecordEntity()
        {
            return new PickRecordEntity(new DynamicObject(PickRecordEntityList.DynamicCollectionItemPropertyType), this.Context);
        }

    }
}
