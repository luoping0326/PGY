using Kingdee.BOS;
using Kingdee.BOS.Orm.DataEntity;
using System;
using System.Collections.Generic;
using System.Linq;
using Zd.WMS.PGY.Model.Base;
using Zd.WMS.PGY.Model.BOS.BD;

namespace Zd.WMS.PGY.Model.WMS
{
    public class PickTask : Bill
    {
        public PickTask(DynamicObject entity, Context context) : base(entity, context)
        {
        }

        /// <summary>
        /// 明细信息单据体
        /// </summary>
        public ItemList<PickTaskEntity> PickTaskEntityList
        {
            get { return new ItemList<PickTaskEntity>(this.GetPropertyValue<DynamicObjectCollection>("Entity"), this.Context); }
        }

        /// <summary>
        /// 创建明细信息单据体
        /// </summary>
        public PickTaskEntity CreatePickTaskEntity()
        {
            return new PickTaskEntity(new DynamicObject(PickTaskEntityList.DynamicCollectionItemPropertyType), this.Context);
        }

    }
}
