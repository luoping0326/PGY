using Kingdee.BOS;
using Kingdee.BOS.Orm.DataEntity;
using Zd.WMS.PGY.Model.Base;

namespace Zd.WMS.PGY.Model.MNT
{
    /// <summary>
    /// 明细信息 
    /// </summary>  
    public partial class TurnoverBarcodeLinkEntity : Entry
    {
        public TurnoverBarcodeLinkEntity(DynamicObject entity, Context context) : base(entity, context)
        {
        }

        /// <summary>
        /// 单件条码号
        /// </summary>      
        public string SingleBarcodeNumber
        {
            get { return this.GetPropertyValue<string>("SingleBarcodeNumber"); }
            set { this.SetPropertyValue("SingleBarcodeNumber", value); }
        }

    }
}