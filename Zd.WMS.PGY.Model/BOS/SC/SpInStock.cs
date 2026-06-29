using Kingdee.BOS.Orm.DataEntity;
using Zd.WMS.PGY.Model.Base;
using Kingdee.BOS;

namespace Zd.WMS.PGY.Model.BOS.SC
{
    /// <summary>
    /// 简单生产入库
    /// </summary>  
    public class SpInStock : Bill
    {
        public SpInStock(DynamicObject entity, Context context) : base(entity, context)
        {
        }


        /// <summary>
        /// 明细信息
        /// </summary>      
        public ItemList<SpInStockEntity> SpInStockEntityList
        {
            get { return new ItemList<SpInStockEntity>(this.GetPropertyValue<DynamicObjectCollection>("Entity"), this.Context); }
        }

        /// <summary>
        /// 创建明细信息
        /// </summary>      
        public SpInStockEntity CreateSpInStockEntity()
        {
            return new SpInStockEntity(new DynamicObject(SpInStockEntityList.DynamicCollectionItemPropertyType), this.Context);
        }
    }
}