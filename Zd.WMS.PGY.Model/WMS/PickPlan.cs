using Kingdee.BOS;
using Kingdee.BOS.Orm.DataEntity;
using System;
using System.Collections.Generic;
using System.Linq;
using Zd.WMS.PGY.Model.Base;
using Zd.WMS.PGY.Model.BOS.BD;

namespace Zd.WMS.PGY.Model.WMS
{
    public class PickPlan : Bill
    {
        public PickPlan(DynamicObject entity, Context context) : base(entity, context)
        {
        }

        /// <summary>
        /// 明细信息单据体
        /// </summary>
        public ItemList<PickPlanEntity> PickPlanEntityList
        {
            get { return new ItemList<PickPlanEntity>(this.GetPropertyValue<DynamicObjectCollection>("Entity"), this.Context); }
        }

        /// <summary>
        /// 创建明细信息单据体
        /// </summary>
        public PickPlanEntity CreatePickPlanEntity()
        {
            return new PickPlanEntity(new DynamicObject(PickPlanEntityList.DynamicCollectionItemPropertyType), this.Context);
        }

    }
}
