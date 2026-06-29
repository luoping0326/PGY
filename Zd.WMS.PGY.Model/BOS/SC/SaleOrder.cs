using Kingdee.BOS.Orm.DataEntity;
using Zd.WMS.PGY.Model.Base;
using Kingdee.BOS;

namespace Zd.WMS.PGY.Model.BOS.SC
{
    /// <summary>
    /// 销售订单 
    /// </summary>  
    public class SaleOrder : Bill
    {
        public SaleOrder(DynamicObject entity, Context context) : base(entity, context)
        {
        }


        /// <summary>
        /// 明细信息
        /// </summary>      
        public ItemList<SaleOrderEntity> SaleOrderEntityList
        {
            get { return new ItemList<SaleOrderEntity>(this.GetPropertyValue<DynamicObjectCollection>("SaleOrderEntry"), this.Context); }
        }

        /// <summary>
        /// 创建明细信息
        /// </summary>      
        public SaleOrderEntity CreateSaleOrderEntity()
        {
            return new SaleOrderEntity(new DynamicObject(SaleOrderEntityList.DynamicCollectionItemPropertyType), this.Context);
        }
    }
}