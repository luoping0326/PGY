using Kingdee.BOS.Orm.DataEntity;
using Zd.WMS.PGY.Model.Base;
using Kingdee.BOS;

namespace Zd.WMS.PGY.Model.BOS.SC
{
    /// <summary>
    /// 检验单
    /// </summary>  
    public class InspectBill : Bill
    {
        public InspectBill(DynamicObject entity, Context context) : base(entity, context)
        {
        }


        /// <summary>
        /// 明细信息
        /// </summary>      
        public ItemList<InspectBillEntity> InspectBillEntityList
        {
            get { return new ItemList<InspectBillEntity>(this.GetPropertyValue<DynamicObjectCollection>("Entity"), this.Context); }
        }

        /// <summary>
        /// 创建明细信息
        /// </summary>      
        public InspectBillEntity CreateInspectBillEntity()
        {
            return new InspectBillEntity(new DynamicObject(InspectBillEntityList.DynamicCollectionItemPropertyType), this.Context);
        }
    }
}