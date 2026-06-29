using Kingdee.BOS.Orm.DataEntity;
using Zd.WMS.PGY.Model.Base;
using Kingdee.BOS;
using System;

namespace Zd.WMS.PGY.Model.BOS.OEM
{
    public class BOM : BaseData
    {
        public BOM(DynamicObject entity, Context context) : base(entity, context)
        {
        }

        /// <summary>
        /// 树形单据体
        /// </summary>
        public ItemList<BOMItem> BOMItemList
        {
            get { return new ItemList<BOMItem>(this.GetPropertyValue<DynamicObjectCollection>("TreeEntity"), this.Context); }
        }

        /// <summary>
        /// 创建树形单据体
        /// </summary>
        public BOMItem CreateBOMItem()
        {
            return new BOMItem(new DynamicObject(this.BOMItemList.DynamicCollectionItemPropertyType), this.Context);
        }
    }
}