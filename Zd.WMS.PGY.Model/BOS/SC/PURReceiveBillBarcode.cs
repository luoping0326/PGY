using Kingdee.BOS;
using Kingdee.BOS.Core.Metadata.Util;
using Kingdee.BOS.Orm.DataEntity;
using Zd.WMS.PGY.Model.Base;
using Zd.WMS.PGY.Model.BOS.BD;
using Zd.WMS.PGY.Model.PTM;
using Zd.WMS.PGY.Model.WMS;
using Zd.WMS.PGY.Util;

namespace Zd.WMS.PGY.Model.BOS.SC
{
    public class PURReceiveBillBarcode:Entry
    {
        public PURReceiveBillBarcode(DynamicObject entity, Context context) : base(entity, context)
        {
        }
        public bool IsChecked
        {
            get { return this.GetPropertyValue<bool>("IsBarcodeChecked"); }
            set { this.SetPropertyValue("IsBarcodeChecked", value); }
        }

        /// <summary>
        /// 物料条码
        /// </summary>
		public Barcode Barcode
        {
            private get { return this.BarcodeId > 0 ? base.GetPropertyModel<Barcode>("BarcodeId") : null; }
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
        public string BarcodeNumber
        {
            get { return this.BarcodeId > 0 && this.Barcode != null ? this.Barcode.Number : string.Empty; }
        }


        /// <summary>
        /// 打印份数
        /// </summary>
        public int PrintCount
        {
            get { return this.GetPropertyValue<int>("PrintCount"); }
            set { this.SetPropertyValue("PrintCount", value); }
        }

        /// <summary>
        /// 标签模板 
        /// </summary>
        public LabelTemplate LabelTemplate
        {
            private get { return this.LabelTemplateId > 0 ? this.GetPropertyModel<LabelTemplate>("LabelTemplateId") : null; }
            set { base.SetPropertyValue("LabelTemplateId", value == null ? null : value.DynamicObject); }
        }

        /// <summary>
        /// 标签模板 id
        /// </summary>      
        public long LabelTemplateId
        {
            get { return this.GetPropertyValue<long>("LabelTemplateId_Id"); }
            set { this.SetPropertyValue("LabelTemplateId_Id", value); }
        }

        /// <summary>
        /// 标签模板编码
        /// </summary>      
        public string LabelTemplateNumber
        {
            get { return LabelTemplateId > 0 && this.LabelTemplate != null ? this.LabelTemplate.Number : string.Empty; }
        }

        /// <summary>
        /// 标签模板名称
        /// </summary>      
        public string LabelTemplateName
        {
            get { return LabelTemplateId > 0 && this.LabelTemplate != null ? this.LabelTemplate.Name : string.Empty; }
        }
    }
}