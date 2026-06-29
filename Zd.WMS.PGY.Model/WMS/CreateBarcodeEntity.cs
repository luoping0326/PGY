using Kingdee.BOS;
using Kingdee.BOS.Orm.DataEntity;
using System;
using Zd.WMS.PGY.Model.Base;
using Zd.WMS.PGY.Model.BOS.BD;
using Zd.WMS.PGY.Model.BOS.SC;

namespace Zd.WMS.PGY.Model.WMS
{
    public class CreateBarcodeEntity : InOutStockRecordEntity
    {
        public CreateBarcodeEntity(DynamicObject entity, Context context) : base(entity, context)
        {
        }

        /// <summary>
        /// FSTOCKID
        /// </summary>
        public int STOCKID
        {
            get { return this.GetPropertyValue<int>("STOCKID"); }
            set { this.SetPropertyValue("STOCKID", value); }
        }

        /// <summary>
        /// FSTOCKLOCID
        /// </summary>
        public long STOCKLOCID
        {
            get { return this.GetPropertyValue<long>("STOCKLOCID"); }
            set { this.SetPropertyValue("STOCKLOCID", value); }
        }

        /// <summary>
        /// FISMATERIALCHECK
        /// </summary>
        public string ISMATERIALCHECK
        {
            get { return this.GetPropertyValue<string>("ISMATERIALCHECK"); }
            set { this.SetPropertyValue("ISMATERIALCHECK", value); }
        }

    }
}
