using Kingdee.BOS;
using Kingdee.BOS.Orm.DataEntity;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Zd.WMS.PGY.Domain.Model.MNT;
using Zd.WMS.PGY.Model.Base;
using Zd.WMS.PGY.Model.BOS.BD;
using Zd.WMS.PGY.Model.NNT;

namespace Zd.WMS.PGY.Model.MNT
{
    /// <summary>
    /// 不良记录 
    /// </summary>  
    public partial class ReportRecordReason : Entry
    {
        public ReportRecordReason(DynamicObject entity, Context context) : base(entity, context)
        {
        }

        /// <summary>
        /// 条码类型
        /// </summary>
        public string BadBarcodeType
        {
            get { return this.GetPropertyValue<string>("BadBarcodeType"); }
            set { this.SetPropertyValue("BadBarcodeType", value); }
        }

        /// <summary>
        /// 条码号 
        /// </summary>
        public string BadBarcodeNumber
        {
            get { return this.GetPropertyValue<string>("BadBarcodeNumber"); }
            set { this.SetPropertyValue("BadBarcodeNumber", value); }
        }

        /// <summary>
        /// 周转条码号 
        /// </summary>
        public TurnoverBarcode BadTurnoverBarcode
        {
            get { return this.BadTurnoverBarcodeId > 0 ? this.GetPropertyModel<TurnoverBarcode>("BadTurnoverBarcodeId") : null; }
            set { base.SetPropertyValue("BadTurnoverBarcodeId", value?.DynamicObject); }
        }

        /// <summary>
        /// 条码号 id
        /// </summary>      
        public long BadTurnoverBarcodeId
        {
            get { return this.GetPropertyValue<long>("BadTurnoverBarcodeId_Id"); }
            set { this.SetPropertyValue("BadTurnoverBarcodeId_Id", value); }
        }

        /// <summary>
        /// 条码号编码
        /// </summary>      
        public string BadTurnoverBarcodeNumber
        {
            get { return this.BadTurnoverBarcodeId > 0 && this.BadTurnoverBarcode != null ? this.BadTurnoverBarcode.Number : string.Empty; }
        }


        /// <summary>
        /// 物料条码 
        /// </summary>
        public BarcodeMainFile BadMaterialBarcode
        {
            get { return this.BadMaterialBarcodeId > 0 ? this.GetPropertyModel<BarcodeMainFile>("BadMaterialBarcodeId") : null; }
            set { base.SetPropertyValue("BadMaterialBarcodeId", value?.DynamicObject); }
        }

        /// <summary>
        /// 物料条码 id
        /// </summary>      
        public long BadMaterialBarcodeId
        {
            get { return this.GetPropertyValue<long>("BadMaterialBarcodeId_Id"); }
            set { this.SetPropertyValue("BadMaterialBarcodeId_Id", value); }
        }

        /// <summary>
        /// 不良原因 
        /// </summary>
        public BadReason BadReason
        {
            get { return this.BadReasonId > 0 ? this.GetPropertyModel<BadReason>("BadReasonId") : null; }
            set { base.SetPropertyValue("BadReasonId", value?.DynamicObject); }
        }

        /// <summary>
        /// 不良原因内码
        /// </summary>      
        public long BadReasonId
        {
            get { return this.GetPropertyValue<long>("BadReasonId_Id"); }
            set { this.SetPropertyValue("BadReasonId_Id", value); }
        }

        /// <summary>
        /// 不良数量
        /// </summary>      
        public decimal BadQty
        {
            get { return this.GetPropertyValue<decimal>("BadQty"); }
            set { this.SetPropertyValue("BadQty", value); }
        }

        /// <summary>
        /// 处置措施
        /// </summary>      
        public string HandleType
        {
            get { return this.GetPropertyValue<string>("HandleType"); }
            set { this.SetPropertyValue("HandleType", value); }
        }

    }
}
