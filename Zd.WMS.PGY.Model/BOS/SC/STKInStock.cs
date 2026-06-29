using Kingdee.BOS.Orm.DataEntity;
using Zd.WMS.PGY.Model.Base;
using Kingdee.BOS;
using Zd.WMS.PGY.Model.BOS.BD;

namespace Zd.WMS.PGY.Model.BOS.SC
{
    /// <summary>
    /// 采购入库单
    /// </summary>
    public class STKInStock : Bill
    {
        public STKInStock(DynamicObject entity, Context context) : base(entity, context)
        {

        }

        /// <summary>
        /// 明细信息单据体
        /// </summary>      
        public ItemList<STKInStockEntity> STKInStockEntityList
        {
            get { return new ItemList<STKInStockEntity>(base.GetPropertyValue<DynamicObjectCollection>("InStockEntry"), this.Context); }
        }

        /// <summary>
        /// 创建明细信息单据体
        /// </summary>      
        public STKInStockEntity CreateSTKInStockEntity()
        {
            return new STKInStockEntity(new DynamicObject(STKInStockEntityList.DynamicCollectionItemPropertyType), this.Context);
        }
    }
}