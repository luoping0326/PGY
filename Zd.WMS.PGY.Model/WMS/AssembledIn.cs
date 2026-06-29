using Kingdee.BOS;
using Kingdee.BOS.Orm.DataEntity;
using System;
using System.Collections.Generic;
using System.Linq;
using Zd.WMS.PGY.Model.Base;
using Zd.WMS.PGY.Model.BOS.BD;

namespace Zd.WMS.PGY.Model.WMS
{
    public class AssembledIn : InOutStockRecord
    {
        public AssembledIn(DynamicObject entity, Context context) : base(entity, context)
        {
        }

        /// <summary>
        /// 明细信息单据体
        /// </summary>
        public ItemList<AssembledInEntity> AssembledInEntityList
        {
            get { return new ItemList<AssembledInEntity>(this.GetPropertyValue<DynamicObjectCollection>("Entity"), this.Context); }
        }

        /// <summary>
        /// 创建明细信息单据体
        /// </summary>
        public AssembledInEntity CreateAssembledInEntity()
        {
            return new AssembledInEntity(new DynamicObject(AssembledInEntityList.DynamicCollectionItemPropertyType), this.Context);
        }

    }
}
