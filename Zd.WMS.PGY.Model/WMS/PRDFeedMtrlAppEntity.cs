using Kingdee.BOS;
using Kingdee.BOS.Orm.DataEntity;
using System;
using Zd.WMS.PGY.Model.Base;
using Zd.WMS.PGY.Model.BOS.BD;
using Zd.WMS.PGY.Model.BOS.SC;

namespace Zd.WMS.PGY.Model.WMS
{
    public class PRDFeedMtrlAppEntity : Entry
    {
        public PRDFeedMtrlAppEntity(DynamicObject entity, Context context) : base(entity, context)
        {
        }

        /// <summary>
        /// FISMATERIALCHECK
        /// </summary>
        public string ISMATERIALCHECK
        {
            get { return this.GetPropertyValue<string>("ISMATERIALCHECK"); }
            set { this.SetPropertyValue("ISMATERIALCHECK", value); }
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
        /// FLOTTEXT
        /// </summary>
        public string LOTTEXT
        {
            get { return this.GetPropertyValue<string>("LOTTEXT"); }
            set { this.SetPropertyValue("LOTTEXT", value); }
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
        /// FAUXPROPID
        /// </summary>
        public long AUXPROPID
        {
            get { return this.GetPropertyValue<long>("AUXPROPID"); }
            set { this.SetPropertyValue("AUXPROPID", value); }
        }

        /// <summary>
        /// FOWNERTYPEID
        /// </summary>
        public string OWNERTYPEID
        {
            get { return this.GetPropertyValue<string>("OWNERTYPEID"); }
            set { this.SetPropertyValue("OWNERTYPEID", value); }
        }

        /// <summary>
        /// FOWNERID
        /// </summary>
        public long OWNERID
        {
            get { return this.GetPropertyValue<long>("OWNERID"); }
            set { this.SetPropertyValue("OWNERID", value); }
        }

        /// <summary>
        /// FKEEPERTYPEID
        /// </summary>
        public string KEEPERTYPEID
        {
            get { return this.GetPropertyValue<string>("KEEPERTYPEID"); }
            set { this.SetPropertyValue("KEEPERTYPEID", value); }
        }

        /// <summary>
        /// FKEEPERID
        /// </summary>
        public long KEEPERID
        {
            get { return this.GetPropertyValue<long>("KEEPERID"); }
            set { this.SetPropertyValue("KEEPERID", value); }
        }

        /// <summary>
        /// FSOURCEBILLTYPE
        /// </summary>
        public string SOURCEBILLTYPE
        {
            get { return this.GetPropertyValue<string>("SOURCEBILLTYPE"); }
            set { this.SetPropertyValue("SOURCEBILLTYPE", value); }
        }

        /// <summary>
        /// FSOURCEBILLNO
        /// </summary>
        public string SOURCEBILLNO
        {
            get { return this.GetPropertyValue<string>("SOURCEBILLNO"); }
            set { this.SetPropertyValue("SOURCEBILLNO", value); }
        }

        /// <summary>
        /// FERPSOURCEBILLID
        /// </summary>
        public int ERPSOURCEBILLID
        {
            get { return this.GetPropertyValue<int>("ERPSOURCEBILLID"); }
            set { this.SetPropertyValue("ERPSOURCEBILLID", value); }
        }

        /// <summary>
        /// FERPSOURCEENTRYID
        /// </summary>
        public int ERPSOURCEENTRYID
        {
            get { return this.GetPropertyValue<int>("ERPSOURCEENTRYID"); }
            set { this.SetPropertyValue("ERPSOURCEENTRYID", value); }
        }

        /// <summary>
        /// FERPSOURCEENTRYSEQ
        /// </summary>
        public int ERPSOURCEENTRYSEQ
        {
            get { return this.GetPropertyValue<int>("ERPSOURCEENTRYSEQ"); }
            set { this.SetPropertyValue("ERPSOURCEENTRYSEQ", value); }
        }

        /// <summary>
        /// FERPSOURCEBILLNO
        /// </summary>
        public string ERPSOURCEBILLNO
        {
            get { return this.GetPropertyValue<string>("ERPSOURCEBILLNO"); }
            set { this.SetPropertyValue("ERPSOURCEBILLNO", value); }
        }

        /// <summary>
        /// FFEEDREASONID
        /// </summary>
        public string FEEDREASONID
        {
            get { return this.GetPropertyValue<string>("FEEDREASONID"); }
            set { this.SetPropertyValue("FEEDREASONID", value); }
        }

        /// <summary>
        /// FMUSTQTY
        /// </summary>
        public decimal MUSTQTY
        {
            get { return this.GetPropertyValue<decimal>("MUSTQTY"); }
            set { this.SetPropertyValue("MUSTQTY", value); }
        }

        /// <summary>
        /// FTOTALQTY
        /// </summary>
        public decimal TOTALQTY
        {
            get { return this.GetPropertyValue<decimal>("TOTALQTY"); }
            set { this.SetPropertyValue("TOTALQTY", value); }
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
        /// FCOMPLETEQTY
        /// </summary>
        public decimal COMPLETEQTY
        {
            get { return this.GetPropertyValue<decimal>("COMPLETEQTY"); }
            set { this.SetPropertyValue("COMPLETEQTY", value); }
        }

        /// <summary>
        /// FSTOCKSTATUSID
        /// </summary>
        public int STOCKSTATUSID
        {
            get { return this.GetPropertyValue<int>("STOCKSTATUSID"); }
            set { this.SetPropertyValue("STOCKSTATUSID", value); }
        }

        /// <summary>
        /// FNUMERATOR
        /// </summary>
        public decimal NUMERATOR
        {
            get { return this.GetPropertyValue<decimal>("NUMERATOR"); }
            set { this.SetPropertyValue("NUMERATOR", value); }
        }

        /// <summary>
        /// FDENOMINATOR
        /// </summary>
        public decimal DENOMINATOR
        {
            get { return this.GetPropertyValue<decimal>("DENOMINATOR"); }
            set { this.SetPropertyValue("DENOMINATOR", value); }
        }

        /// <summary>
        /// FCOMPLETETYPE
        /// </summary>
        public string COMPLETETYPE
        {
            get { return this.GetPropertyValue<string>("COMPLETETYPE"); }
            set { this.SetPropertyValue("COMPLETETYPE", value); }
        }

        /// <summary>
        /// FCOMPLETETIME
        /// </summary>
        public DateTime? COMPLETETIME
        {
            get { return this.GetPropertyValue<DateTime?>("COMPLETETIME"); }
            set { this.SetPropertyValue("COMPLETETIME", value); }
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
