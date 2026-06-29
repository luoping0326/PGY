using Kingdee.BOS;
using Kingdee.BOS.Orm.DataEntity;
using System;
using System.Collections.Generic;
using System.Linq;
using Zd.WMS.PGY.Model.Base;
using Zd.WMS.PGY.Model.BOS.BD;

namespace Zd.WMS.PGY.Model.WMS
{
    public class ArrivalNotice : Bill
    {
        public ArrivalNotice(DynamicObject entity, Context context) : base(entity, context)
        {
        }

        /// <summary>
        /// 明细信息单据体
        /// </summary>
        public ItemList<ArrivalNoticeEntity> ArrivalNoticeEntityList
        {
            get { return new ItemList<ArrivalNoticeEntity>(this.GetPropertyValue<DynamicObjectCollection>("Entity"), this.Context); }
        }

        /// <summary>
        /// 创建明细信息单据体
        /// </summary>
        public ArrivalNoticeEntity CreateArrivalNoticeEntity()
        {
            return new ArrivalNoticeEntity(new DynamicObject(ArrivalNoticeEntityList.DynamicCollectionItemPropertyType), this.Context);
        }

        /// <summary>
        /// FPURORGID
        /// </summary>
        public int PURORGID
        {
            get { return this.GetPropertyValue<int>("PURORGID"); }
            set { this.SetPropertyValue("PURORGID", value); }
        }

        /// <summary>
        /// FSENDDATE
        /// </summary>
        public DateTime? SENDDATE
        {
            get { return this.GetPropertyValue<DateTime?>("SENDDATE"); }
            set { this.SetPropertyValue("SENDDATE", value); }
        }

        /// <summary>
        /// FSUPPLIERID
        /// </summary>
        public int SUPPLIERID
        {
            get { return this.GetPropertyValue<int>("SUPPLIERID"); }
            set { this.SetPropertyValue("SUPPLIERID", value); }
        }

        /// <summary>
        /// FSENDSTATUS
        /// </summary>
        public string SENDSTATUS
        {
            get { return this.GetPropertyValue<string>("SENDSTATUS"); }
            set { this.SetPropertyValue("SENDSTATUS", value); }
        }

        /// <summary>
        /// FPLANARRIVETIME
        /// </summary>
        public DateTime? PLANARRIVETIME
        {
            get { return this.GetPropertyValue<DateTime?>("PLANARRIVETIME"); }
            set { this.SetPropertyValue("PLANARRIVETIME", value); }
        }

        /// <summary>
        /// FPURTYPE
        /// </summary>
        public string PURTYPE
        {
            get { return this.GetPropertyValue<string>("PURTYPE"); }
            set { this.SetPropertyValue("PURTYPE", value); }
        }

        /// <summary>
        /// FSENDCHECKSTATUS
        /// </summary>
        public string SENDCHECKSTATUS
        {
            get { return this.GetPropertyValue<string>("SENDCHECKSTATUS"); }
            set { this.SetPropertyValue("SENDCHECKSTATUS", value); }
        }

        /// <summary>
        /// FSENDWAY
        /// </summary>
        public string SENDWAY
        {
            get { return this.GetPropertyValue<string>("SENDWAY"); }
            set { this.SetPropertyValue("SENDWAY", value); }
        }

        /// <summary>
        /// FCOURIERCOMPANY
        /// </summary>
        public string COURIERCOMPANY
        {
            get { return this.GetPropertyValue<string>("COURIERCOMPANY"); }
            set { this.SetPropertyValue("COURIERCOMPANY", value); }
        }

        /// <summary>
        /// FSENDTYPE
        /// </summary>
        public string SENDTYPE
        {
            get { return this.GetPropertyValue<string>("SENDTYPE"); }
            set { this.SetPropertyValue("SENDTYPE", value); }
        }

        /// <summary>
        /// FMATERIALBILLNO
        /// </summary>
        public string MATERIALBILLNO
        {
            get { return this.GetPropertyValue<string>("MATERIALBILLNO"); }
            set { this.SetPropertyValue("MATERIALBILLNO", value); }
        }

        /// <summary>
        /// FTRANSPORTWAY
        /// </summary>
        public string TRANSPORTWAY
        {
            get { return this.GetPropertyValue<string>("TRANSPORTWAY"); }
            set { this.SetPropertyValue("TRANSPORTWAY", value); }
        }

        /// <summary>
        /// FPRINTSTATUS
        /// </summary>
        public string PRINTSTATUS
        {
            get { return this.GetPropertyValue<string>("PRINTSTATUS"); }
            set { this.SetPropertyValue("PRINTSTATUS", value); }
        }

        /// <summary>
        /// FSENDPLATE
        /// </summary>
        public string SENDPLATE
        {
            get { return this.GetPropertyValue<string>("SENDPLATE"); }
            set { this.SetPropertyValue("SENDPLATE", value); }
        }

        /// <summary>
        /// FSENDCONTRACT
        /// </summary>
        public string SENDCONTRACT
        {
            get { return this.GetPropertyValue<string>("SENDCONTRACT"); }
            set { this.SetPropertyValue("SENDCONTRACT", value); }
        }

        /// <summary>
        /// FPROXYBAND
        /// </summary>
        public string PROXYBAND
        {
            get { return this.GetPropertyValue<string>("PROXYBAND"); }
            set { this.SetPropertyValue("PROXYBAND", value); }
        }

        /// <summary>
        /// FSENDADDRESS
        /// </summary>
        public string SENDADDRESS
        {
            get { return this.GetPropertyValue<string>("SENDADDRESS"); }
            set { this.SetPropertyValue("SENDADDRESS", value); }
        }

        /// <summary>
        /// FCONTRACTPHONE
        /// </summary>
        public string CONTRACTPHONE
        {
            get { return this.GetPropertyValue<string>("CONTRACTPHONE"); }
            set { this.SetPropertyValue("CONTRACTPHONE", value); }
        }

        /// <summary>
        /// FPRIORITYCHECK
        /// </summary>
        public string PRIORITYCHECK
        {
            get { return this.GetPropertyValue<string>("PRIORITYCHECK"); }
            set { this.SetPropertyValue("PRIORITYCHECK", value); }
        }

        /// <summary>
        /// FISFOLLOWINVOICE
        /// </summary>
        public string ISFOLLOWINVOICE
        {
            get { return this.GetPropertyValue<string>("ISFOLLOWINVOICE"); }
            set { this.SetPropertyValue("ISFOLLOWINVOICE", value); }
        }

        /// <summary>
        /// FSENDREMARK
        /// </summary>
        public string SENDREMARK
        {
            get { return this.GetPropertyValue<string>("SENDREMARK"); }
            set { this.SetPropertyValue("SENDREMARK", value); }
        }

        /// <summary>
        /// FPACKAGEWAY
        /// </summary>
        public string PACKAGEWAY
        {
            get { return this.GetPropertyValue<string>("PACKAGEWAY"); }
            set { this.SetPropertyValue("PACKAGEWAY", value); }
        }

        /// <summary>
        /// FMATERIALSTATUS
        /// </summary>
        public string MATERIALSTATUS
        {
            get { return this.GetPropertyValue<string>("MATERIALSTATUS"); }
            set { this.SetPropertyValue("MATERIALSTATUS", value); }
        }

        /// <summary>
        /// FWEIGHTUNITID
        /// </summary>
        public int WEIGHTUNITID
        {
            get { return this.GetPropertyValue<int>("WEIGHTUNITID"); }
            set { this.SetPropertyValue("WEIGHTUNITID", value); }
        }

        /// <summary>
        /// FNETWEIGHT
        /// </summary>
        public decimal NETWEIGHT
        {
            get { return this.GetPropertyValue<decimal>("NETWEIGHT"); }
            set { this.SetPropertyValue("NETWEIGHT", value); }
        }

        /// <summary>
        /// FTOTALPACKAGEQTY
        /// </summary>
        public decimal TOTALPACKAGEQTY
        {
            get { return this.GetPropertyValue<decimal>("TOTALPACKAGEQTY"); }
            set { this.SetPropertyValue("TOTALPACKAGEQTY", value); }
        }

        /// <summary>
        /// FGROSSWEIGHT
        /// </summary>
        public decimal GROSSWEIGHT
        {
            get { return this.GetPropertyValue<decimal>("GROSSWEIGHT"); }
            set { this.SetPropertyValue("GROSSWEIGHT", value); }
        }

        /// <summary>
        /// FPACKAGECOUNT
        /// </summary>
        public int PACKAGECOUNT
        {
            get { return this.GetPropertyValue<int>("PACKAGECOUNT"); }
            set { this.SetPropertyValue("PACKAGECOUNT", value); }
        }

    }
}
