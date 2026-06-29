using Kingdee.BOS;
using Kingdee.BOS.Orm.DataEntity;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Zd.WMS.PGY.Domain.Model.MNT;
using Zd.WMS.PGY.Model.Base;

namespace Zd.WMS.PGY.Model.MNT
{
    /// <summary>
    /// 汇报记录-原料耗用 
    /// </summary>  
    public partial class ReportRecordExpend : Entry
    {
        public ReportRecordExpend(DynamicObject entity, Context context) : base(entity, context)
        {
        }

        /// <summary>
        /// 周转条码 
        /// </summary>
        public TurnoverBarcode Barcode
        {
            get { return this.BarcodeId > 0 ? this.GetPropertyModel<TurnoverBarcode>("BarcodeId") : null; }
            set { base.SetPropertyValue("BarcodeId", value?.DynamicObject); }
        }

        /// <summary>
        /// 周转条码 id
        /// </summary>      
        public long BarcodeId
        {
            get { return this.GetPropertyValue<long>("BarcodeId_Id"); }
            set { this.SetPropertyValue("BarcodeId_Id", value); }
        }

        /// <summary>
        /// 周转条码名称
        /// </summary>      
        public string BarcodeName
        {
            get { return this.BarcodeId > 0 && this.Barcode != null ? this.Barcode.Name : string.Empty; }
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
        /// 完工数量
        /// </summary>      
        public decimal FinishQty
        {
            get { return this.GetPropertyValue<decimal>("FinishQty"); }
            set { this.SetPropertyValue("FinishQty", value); }
        }

        /// <summary>
        /// 条码号
        /// </summary>      
        public string BarcodeNumber
        {
            get { return this.GetPropertyValue<string>("BarcodeNumber"); }
            set { this.SetPropertyValue("BarcodeNumber", value); }
        }

    }
}
