using Kingdee.BOS;
using Kingdee.BOS.Orm.DataEntity;
using Zd.WMS.PGY.Model.Base;
using Zd.WMS.PGY.Model.BOS.BD;
using Zd.WMS.PGY.Model.MDL;

namespace Zd.WMS.PGY.Model.BOS.SC
{
    /// <summary>
    /// 直接调拨单--明细信息
    /// </summary>
    public class STKTransferDirectEntity : Entry
    {
        public STKTransferDirectEntity(DynamicObject entity, Context context) : base(entity, context)
        {
        }

        /// <summary>
        /// 源单内码
        /// </summary>      
        public long SourceBillId
        {
            get { return this.GetPropertyValue<long>("SourceBillId"); }
            set { this.SetPropertyValue("SourceBillId", value); }
        }

        /// <summary>
        /// 源单行内码
        /// </summary>      
        public long SourceBillEntryId
        {
            get { return this.GetPropertyValue<long>("SourceBillEntryId"); }
            set { this.SetPropertyValue("SourceBillEntryId", value); }
        }

        /// <summary>
        /// 调入仓库
        /// </summary>      
        public long DestStockId
        {
            get { return this.GetPropertyValue<long>("DestStockId_Id"); }
            set { this.SetPropertyValue("DestStockId_Id", value); }
        }

        /// <summary>
        /// 调入仓位
        /// </summary>      
        public long DestStockLocId
        {
            get { return this.GetPropertyValue<long>("DestStockLocId_Id"); }
            set { this.SetPropertyValue("DestStockLocId_Id", value); }
        }
    }
}