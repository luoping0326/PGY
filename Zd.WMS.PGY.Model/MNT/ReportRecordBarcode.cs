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
    /// 工序汇报记录-条码信息 
    /// </summary>  
    public partial class ReportRecordBarcode : Entry
    {
        public ReportRecordBarcode(DynamicObject entity, Context context) : base(entity, context)
        {
        }

        /// <summary>
        /// 周转条码 
        /// </summary>
        public TurnoverBarcode TurnoverBarcode
        {
            get { return this.TurnoverBarcodeId > 0 ? this.GetPropertyModel<TurnoverBarcode>("ProBarcodeId") : null; }
            set { base.SetPropertyValue("ProBarcodeId", value?.DynamicObject); }
        }

        /// <summary>
        /// 周转条码 id
        /// </summary>      
        public long TurnoverBarcodeId
        {
            get { return this.GetPropertyValue<long>("ProBarcodeId_Id"); }
            set { this.SetPropertyValue("ProBarcodeId_Id", value); }
        }


        /// <summary>
        /// 周转条码编码
        /// </summary>      
        public string TurnoverBarcodeNumber
        {
            get { return this.TurnoverBarcodeId > 0 && this.TurnoverBarcode != null ? this.TurnoverBarcode.Number : string.Empty; }
        }

    }
}
