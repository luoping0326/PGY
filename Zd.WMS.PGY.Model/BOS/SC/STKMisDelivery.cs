using Kingdee.BOS.Orm.DataEntity;
using Zd.WMS.PGY.Model.Base;
using Kingdee.BOS;

namespace Zd.WMS.PGY.Model.BOS.SC
{
    /// <summary>
    /// 其他出库 
    /// </summary>  
    public class STKMisDelivery : Bill
    {
        public STKMisDelivery(DynamicObject entity, Context context) : base(entity, context)
        {
        }

        
        /// <summary>
        /// 明细信息
        /// </summary>      
        public ItemList<STKMisDeliveryEntity> STKMisDeliveryEntityList
        {
            get { return new ItemList<STKMisDeliveryEntity>(this.GetPropertyValue<DynamicObjectCollection>("BillEntry"), this.Context); }
        }

        /// <summary>
        /// 创建明细信息
        /// </summary>      
        public STKMisDeliveryEntity CreateSTKMisDeliveryEntity()
        {
            return new STKMisDeliveryEntity(new DynamicObject(STKMisDeliveryEntityList.DynamicCollectionItemPropertyType), this.Context);
        }
    }
}