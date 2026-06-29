using Kingdee.BOS;
using Kingdee.BOS.Orm.DataEntity;
using System;
using System.Collections.Generic;
using System.Linq;
using Zd.WMS.PGY.Model.Base;
using Zd.WMS.PGY.Model.BOS.BD;

namespace Zd.WMS.PGY.Model.WMS
{
    public class AssembledOut : InOutStockRecord
    {
        public AssembledOut(DynamicObject entity, Context context) : base(entity, context)
        {
        }

        /// <summary>
        /// 明细信息单据体
        /// </summary>
        public ItemList<AssembledOutEntity> AssembledOutEntityList
        {
            get { return new ItemList<AssembledOutEntity>(this.GetPropertyValue<DynamicObjectCollection>("Entity"), this.Context); }
        }

        /// <summary>
        /// 创建明细信息单据体
        /// </summary>
        public AssembledOutEntity CreateAssembledOutEntity()
        {
            return new AssembledOutEntity(new DynamicObject(AssembledOutEntityList.DynamicCollectionItemPropertyType), this.Context);
        }

    }
}
