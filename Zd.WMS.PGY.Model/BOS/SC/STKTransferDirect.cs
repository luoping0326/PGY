using Kingdee.BOS.Orm.DataEntity;
using Zd.WMS.PGY.Model.Base;
using Kingdee.BOS;

namespace Zd.WMS.PGY.Model.BOS.SC
{
    /// <summary>
    /// 直接调拨单
    /// </summary>
    public class STKTransferDirect : Bill
    {
        public STKTransferDirect(DynamicObject entity, Context context) : base(entity, context)
        {
        }

        /// <summary>
        /// 工单类型
        /// </summary>      
        public string WorkOrderType
        {
            get { return this.GetPropertyValue<string>("WorkOrderType"); }
            set { this.SetPropertyValue("WorkOrderType", value); }
        }

        /// <summary>
        /// 明细信息
        /// </summary>      
        public ItemList<STKTransferDirectEntity> STKTransferDirectEntityList
        {
            get { return new ItemList<STKTransferDirectEntity>(base.GetPropertyValue<DynamicObjectCollection>("TransferDirectEntry"), this.Context); }
        }

        /// <summary>
        /// 创建明细信息
        /// </summary>      
        public STKTransferDirectEntity CreateSTKTransferDirectEntity()
        {
            return new STKTransferDirectEntity(new DynamicObject(STKTransferDirectEntityList.DynamicCollectionItemPropertyType), this.Context);
        }
    }
}