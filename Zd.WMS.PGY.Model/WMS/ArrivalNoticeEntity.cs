using Kingdee.BOS;
using Kingdee.BOS.Orm.DataEntity;
using System;
using Zd.WMS.PGY.Model.Base;
using Zd.WMS.PGY.Model.BOS.BD;
using Zd.WMS.PGY.Model.BOS.SC;

namespace Zd.WMS.PGY.Model.WMS
{
    public class ArrivalNoticeEntity : Entry
    {
        public ArrivalNoticeEntity(DynamicObject entity, Context context) : base(entity, context)
        {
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
        /// FPURBILLNO
        /// </summary>
        public string PURBILLNO
        {
            get { return this.GetPropertyValue<string>("PURBILLNO"); }
            set { this.SetPropertyValue("PURBILLNO", value); }
        }

        /// <summary>
        /// FPURSTATUS
        /// </summary>
        public string PURSTATUS
        {
            get { return this.GetPropertyValue<string>("PURSTATUS"); }
            set { this.SetPropertyValue("PURSTATUS", value); }
        }

        /// <summary>
        /// FDELIVERYDATE
        /// </summary>
        public DateTime? DELIVERYDATE
        {
            get { return this.GetPropertyValue<DateTime?>("DELIVERYDATE"); }
            set { this.SetPropertyValue("DELIVERYDATE", value); }
        }

        /// <summary>
        /// FORDERQTY
        /// </summary>
        public decimal ORDERQTY
        {
            get { return this.GetPropertyValue<decimal>("ORDERQTY"); }
            set { this.SetPropertyValue("ORDERQTY", value); }
        }

        /// <summary>
        /// FSENDQTY
        /// </summary>
        public decimal SENDQTY
        {
            get { return this.GetPropertyValue<decimal>("SENDQTY"); }
            set { this.SetPropertyValue("SENDQTY", value); }
        }

        /// <summary>
        /// FSENDUNITID
        /// </summary>
        public int SENDUNITID
        {
            get { return this.GetPropertyValue<int>("SENDUNITID"); }
            set { this.SetPropertyValue("SENDUNITID", value); }
        }

        /// <summary>
        /// FPRICEQTY
        /// </summary>
        public decimal PRICEQTY
        {
            get { return this.GetPropertyValue<decimal>("PRICEQTY"); }
            set { this.SetPropertyValue("PRICEQTY", value); }
        }

        /// <summary>
        /// FPRICEUNITID
        /// </summary>
        public int PRICEUNITID
        {
            get { return this.GetPropertyValue<int>("PRICEUNITID"); }
            set { this.SetPropertyValue("PRICEUNITID", value); }
        }

        /// <summary>
        /// FLOTTEXT
        /// </summary>
        public string LOTTEXT
        {
            get { return this.GetPropertyValue<string>("LOTTEXT"); }
            set { this.SetPropertyValue("LOTTEXT", value); }
        }

        /// <summary>
        /// FORDERREMARK
        /// </summary>
        public string ORDERREMARK
        {
            get { return this.GetPropertyValue<string>("ORDERREMARK"); }
            set { this.SetPropertyValue("ORDERREMARK", value); }
        }

        /// <summary>
        /// FROWREMARK
        /// </summary>
        public string ROWREMARK
        {
            get { return this.GetPropertyValue<string>("ROWREMARK"); }
            set { this.SetPropertyValue("ROWREMARK", value); }
        }

    }
}
