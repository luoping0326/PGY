using Kingdee.BOS;
using Kingdee.BOS.Orm.DataEntity;
using System;
using Zd.WMS.PGY.Model.Base;
using Zd.WMS.PGY.Model.BOS.BD;
using Zd.WMS.PGY.Model.BOS.SC;

namespace Zd.WMS.PGY.Model.WMS
{
    public class SendPackRecordEntity : Entry
    {
        public SendPackRecordEntity(DynamicObject entity, Context context) : base(entity, context)
        {
        }

        /// <summary>
        /// FBOXNUMBER
        /// </summary>
        public string BOXNUMBER
        {
            get { return this.GetPropertyValue<string>("BOXNUMBER"); }
            set { this.SetPropertyValue("BOXNUMBER", value); }
        }

        /// <summary>
        /// FBARCODEID
        /// </summary>
        public int BARCODEID
        {
            get { return this.GetPropertyValue<int>("BARCODEID"); }
            set { this.SetPropertyValue("BARCODEID", value); }
        }

        /// <summary>
        /// FMATERIALID
        /// </summary>
        public int MATERIALID
        {
            get { return this.GetPropertyValue<int>("MATERIALID"); }
            set { this.SetPropertyValue("MATERIALID", value); }
        }

        /// <summary>
        /// FUNITID
        /// </summary>
        public int UNITID
        {
            get { return this.GetPropertyValue<int>("UNITID"); }
            set { this.SetPropertyValue("UNITID", value); }
        }

        /// <summary>
        /// FQTY
        /// </summary>
        public decimal QTY
        {
            get { return this.GetPropertyValue<decimal>("QTY"); }
            set { this.SetPropertyValue("QTY", value); }
        }

        /// <summary>
        /// FLOTTEXT
        /// </summary>
        public string LOTTEXT
        {
            get { return this.GetPropertyValue<string>("LOTTEXT"); }
            set { this.SetPropertyValue("LOTTEXT", value); }
        }

    }
}
