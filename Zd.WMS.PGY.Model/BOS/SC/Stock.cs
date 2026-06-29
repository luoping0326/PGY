using Kingdee.BOS.Orm.DataEntity;
using Zd.WMS.PGY.Model.Base;
using Kingdee.BOS;

namespace Zd.WMS.PGY.Model.BOS.SC
{
    /// <summary>
    /// 仓库 
    /// </summary>  
    public class Stock : BaseData
    {
        public Stock(DynamicObject entity, Context context) : base(entity, context)
        {
        }


        /// <summary>
        /// 启用仓位管理
        /// </summary>      
        public bool IsOpenLocation
        {
            get { return base.GetPropertyValue<bool>("IsOpenLocation"); }
            set { base.SetPropertyValue("IsOpenLocation", value); }
        }

        /// <summary>
        /// 默认库存状态内码
        /// </summary>
        public long DefStockStatusId
        {
            get { return base.GetPropertyValue<long>("DefStockStatusId_Id"); }
            set { base.SetPropertyValue("DefStockStatusId_Id", value); }
        }

        /// <summary>
        /// 默认库存状态信息
        /// </summary>
        public StockStatus DefStockStatus
        {
            private get { return this.DefStockStatusId > 0 ? base.GetPropertyModel<StockStatus>("DefStockStatusId") : null; }
            set { base.SetPropertyValue("DefStockStatusId", value?.DynamicObject); }
        }

        /// <summary>
        /// 默认库存状态编码
        /// </summary>
        public string DefStockStatusNumber
        {
            get { return (this.DefStockStatusId > 0 && this.DefStockStatus != null) ? this.DefStockStatus.Number : string.Empty; }
        }

        /// <summary>
        /// 默认库存状态名称
        /// </summary>
        public string DefStockStatusName
        {
            get { return (this.DefStockStatusId > 0 && this.DefStockStatus != null) ? this.DefStockStatus.Name : string.Empty; }
        }
    }
}