using Kingdee.BOS;
using Kingdee.BOS.Orm.DataEntity;
using Zd.WMS.PGY.Model.Base;
using Zd.WMS.PGY.Model.BOS.BD;

namespace Zd.WMS.PGY.Model.MNT
{
    /// <summary>
    /// 客户码关联记录-明细信息 
    /// </summary>
    public partial class CuBarcodeLinkRecordEntity : Entry
    {
        public CuBarcodeLinkRecordEntity(DynamicObject entity, Context context) : base(entity, context)
        {
        }

        /// <summary>
        /// 包装条码 
        /// </summary>
        public BarcodeMainFile Barcode
        {
            get { return this.BarcodeId > 0 ? this.GetPropertyModel<BarcodeMainFile>("BarcodeId") : null; }
            set { base.SetPropertyValue("BarcodeId", value?.DynamicObject); }
        }

        /// <summary>
        /// 包装条码 id
        /// </summary>      
        public long BarcodeId
        {
            get { return this.GetPropertyValue<long>("BarcodeId_Id"); }
            set { this.SetPropertyValue("BarcodeId_Id", value); }
        }

        /// <summary>
        /// 包装条码编码
        /// </summary>      
        public string BarcodeNumber
        {
            get { return this.BarcodeId > 0 && this.Barcode != null ? this.Barcode.Number : string.Empty; }
        }

        /// <summary>
        /// 客户盘码
        /// </summary>      
        public string CuBarcodeNumber
        {
            get { return this.GetPropertyValue<string>("CuBarcodeNumber"); }
            set { this.SetPropertyValue("CuBarcodeNumber", value); }
        }

        /// <summary>
        /// 条码数量
        /// </summary>      
        public decimal BarcodeQty
        {
            get { return this.GetPropertyValue<decimal>("BarcodeQty"); }
            set { this.SetPropertyValue("BarcodeQty", value); }
        }

        /// <summary>
        /// 客户箱码
        /// </summary>      
        public string CuBoxNumber
        {
            get { return this.GetPropertyValue<string>("CuBoxNumber"); }
            set { this.SetPropertyValue("CuBoxNumber", value); }
        }

    }
}