using Kingdee.BOS.Orm.DataEntity;
using Kingdee.BOS;
using Zd.WMS.PGY.Model.Base;
using Zd.WMS.PGY.Model.BOS.BD;

namespace Zd.WMS.PGY.Model.BOS.SC
{
	/// <summary>
	/// 收料通知单
	/// </summary>
	public class PURReceiveBill : Bill
	{
		public PURReceiveBill(DynamicObject entity, Context context) : base(entity, context)
		{
		}

        /// <summary>
        /// 收料组织
        /// </summary>      
        public long StockOrgId
        {
            get { return base.GetPropertyValue<long>("StockOrgId_Id"); }
            set { base.SetPropertyValue("StockOrgId_Id", value); }
        }

        /// <summary>
        /// 单据类型
        /// </summary>      
        public string BillTypeId
        {
            get { return base.GetPropertyValue<string>("BillTypeId_Id"); }
            set { base.SetPropertyValue("BillTypeId_Id", value); }
        }

        /// <summary>
        /// 单据类型
        /// </summary>      
        public BillType BillType
        {
            get { return string.IsNullOrWhiteSpace(this.BillTypeId) ? null : base.GetPropertyModel<BillType>("BillTypeId"); }
        }


        /// <summary>
        /// 收料通知单->明细信息集合
        /// </summary>
        public ItemList<PURReceiveBillEntity> PURReceiveEntityList
        {
            get { return new ItemList<PURReceiveBillEntity>(base.GetPropertyValue<DynamicObjectCollection>("PUR_ReceiveEntry"), this.Context); }
        }

        /// <summary>
        /// 收料通知单->条码信息集合
        /// </summary>
        public ItemList<PURReceiveBillBarcode> PURReceiveBarcodeList
        {
            get { return new ItemList<PURReceiveBillBarcode>(base.GetPropertyValue<DynamicObjectCollection>("BarcodeEntity"), this.Context); }
        }
    }
}