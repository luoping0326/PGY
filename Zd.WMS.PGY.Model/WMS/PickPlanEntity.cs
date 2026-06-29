using Kingdee.BOS;
using Kingdee.BOS.Orm.DataEntity;
using System;
using Zd.WMS.PGY.Model.Base;
using Zd.WMS.PGY.Model.BOS.BD;
using Zd.WMS.PGY.Model.BOS.SC;

namespace Zd.WMS.PGY.Model.WMS
{
    public class PickPlanEntity : Entry
    {
        public PickPlanEntity(DynamicObject entity, Context context) : base(entity, context)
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
        /// FISMATERIALCHECK
        /// </summary>
        public string ISMATERIALCHECK
        {
            get { return this.GetPropertyValue<string>("ISMATERIALCHECK"); }
            set { this.SetPropertyValue("ISMATERIALCHECK", value); }
        }

    }
}
