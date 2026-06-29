using Kingdee.BOS;
using Kingdee.BOS.Orm.DataEntity;
using Zd.WMS.PGY.Domain.Model.MNT;
using Zd.WMS.PGY.Model.Base;
using Zd.WMS.PGY.Model.BOS.BD;

namespace Zd.WMS.PGY.Model.MNT
{
    /// <summary>
    /// 明细信息 
    /// </summary>  
    public partial class PackageRecordEntity : Entry
    {
        public PackageRecordEntity(DynamicObject entity, Context context) : base(entity, context)
        {
        }

        /// <summary>
        /// 物料条码 
        /// </summary>
        public BarcodeMainFile Barcode
        {
            get { return this.BarcodeId > 0 ? this.GetPropertyModel<BarcodeMainFile>("BarcodeId") : null; }
            set { base.SetPropertyValue("BarcodeId", value?.DynamicObject); }
        }

        /// <summary>
        /// 物料条码 id
        /// </summary>      
        public long BarcodeId
        {
            get { return this.GetPropertyValue<long>("BarcodeId_Id"); }
            set { this.SetPropertyValue("BarcodeId_Id", value); }
        }

        /// <summary>
        /// 物料条码编码
        /// </summary>      
        public string MaterialBarcodeNumber
        {
            get { return this.BarcodeId > 0 && this.Barcode != null ? this.Barcode.Number : string.Empty; }
        }

        /// <summary>
        /// 物料条码名称
        /// </summary>      
        public string MaterialBarcodeName
        {
            get { return this.BarcodeId > 0 && this.Barcode != null ? this.Barcode.Name : string.Empty; }
        }

        /// <summary>
        /// 条码数量
        /// </summary>      
        public decimal Qty
        {
            get { return this.GetPropertyValue<decimal>("Qty"); }
            set { this.SetPropertyValue("Qty", value); }
        }

        /// <summary>
        /// 条码号
        /// </summary>      
        public string BarcodeNumber
        {
            get { return this.GetPropertyValue<string>("BarcodeNumber"); }
            set { this.SetPropertyValue("BarcodeNumber", value); }
        }

        /// <summary>
        /// 条码类型
        /// </summary>      
        public string BarcodeType
        {
            get { return this.GetPropertyValue<string>("BarcodeType"); }
            set { this.SetPropertyValue("BarcodeType", value); }
        }

        /// <summary>
        /// 周转条码 
        /// </summary>
        public TurnoverBarcode TurnoverBarcode
        {
            get { return this.TurnoverBarcodeId > 0 ? this.GetPropertyModel<TurnoverBarcode>("TurnoverBarcodeId") : null; }
            set { base.SetPropertyValue("TurnoverBarcodeId", value?.DynamicObject); }
        }

        /// <summary>
        /// 周转条码 id
        /// </summary>      
        public long TurnoverBarcodeId
        {
            get { return this.GetPropertyValue<long>("TurnoverBarcodeId_Id"); }
            set { this.SetPropertyValue("TurnoverBarcodeId_Id", value); }
        }

        /// <summary>
        /// 周转条码编码
        /// </summary>      
        public string TurnoverBarcodeNumber
        {
            get { return this.TurnoverBarcodeId > 0 && this.TurnoverBarcode != null ? this.TurnoverBarcode.Number : string.Empty; }
        }

        /// <summary>
        /// 周转条码名称
        /// </summary>      
        public string TurnoverBarcodeName
        {
            get { return this.TurnoverBarcodeId > 0 && this.TurnoverBarcode != null ? this.TurnoverBarcode.Name : string.Empty; }
        }

    }
}
