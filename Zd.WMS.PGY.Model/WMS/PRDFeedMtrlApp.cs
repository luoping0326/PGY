using Kingdee.BOS;
using Kingdee.BOS.Orm.DataEntity;
using System;
using System.Collections.Generic;
using System.Linq;
using Zd.WMS.PGY.Model.Base;
using Zd.WMS.PGY.Model.BOS.BD;

namespace Zd.WMS.PGY.Model.WMS
{
    public class PRDFeedMtrlApp : Bill
    {
        public PRDFeedMtrlApp(DynamicObject entity, Context context) : base(entity, context)
        {
        }

        /// <summary>
        /// 明细信息单据体
        /// </summary>
        public ItemList<PRDFeedMtrlAppEntity> PRDFeedMtrlAppEntityList
        {
            get { return new ItemList<PRDFeedMtrlAppEntity>(this.GetPropertyValue<DynamicObjectCollection>("Entity"), this.Context); }
        }

        /// <summary>
        /// 创建明细信息单据体
        /// </summary>
        public PRDFeedMtrlAppEntity CreatePRDFeedMtrlAppEntity()
        {
            return new PRDFeedMtrlAppEntity(new DynamicObject(PRDFeedMtrlAppEntityList.DynamicCollectionItemPropertyType), this.Context);
        }

        /// <summary>
        /// FSTATUS
        /// </summary>
        public string STATUS
        {
            get { return this.GetPropertyValue<string>("STATUS"); }
            set { this.SetPropertyValue("STATUS", value); }
        }

        /// <summary>
        /// FLASTSTATUS
        /// </summary>
        public string LASTSTATUS
        {
            get { return this.GetPropertyValue<string>("LASTSTATUS"); }
            set { this.SetPropertyValue("LASTSTATUS", value); }
        }

        /// <summary>
        /// FDEPTID
        /// </summary>
        public int DEPTID
        {
            get { return this.GetPropertyValue<int>("DEPTID"); }
            set { this.SetPropertyValue("DEPTID", value); }
        }

        /// <summary>
        /// FEMPINFOID
        /// </summary>
        public int EMPINFOID
        {
            get { return this.GetPropertyValue<int>("EMPINFOID"); }
            set { this.SetPropertyValue("EMPINFOID", value); }
        }

        /// <summary>
        /// FSHIFTGROUPID
        /// </summary>
        public int SHIFTGROUPID
        {
            get { return this.GetPropertyValue<int>("SHIFTGROUPID"); }
            set { this.SetPropertyValue("SHIFTGROUPID", value); }
        }

        /// <summary>
        /// FPRINTACTIONTIMES
        /// </summary>
        public int PRINTACTIONTIMES
        {
            get { return this.GetPropertyValue<int>("PRINTACTIONTIMES"); }
            set { this.SetPropertyValue("PRINTACTIONTIMES", value); }
        }

        /// <summary>
        /// FCLOSETYPE
        /// </summary>
        public string CLOSETYPE
        {
            get { return this.GetPropertyValue<string>("CLOSETYPE"); }
            set { this.SetPropertyValue("CLOSETYPE", value); }
        }

        /// <summary>
        /// FNEEDDATE
        /// </summary>
        public DateTime? NEEDDATE
        {
            get { return this.GetPropertyValue<DateTime?>("NEEDDATE"); }
            set { this.SetPropertyValue("NEEDDATE", value); }
        }

        /// <summary>
        /// FREMARK
        /// </summary>
        public string REMARK
        {
            get { return this.GetPropertyValue<string>("REMARK"); }
            set { this.SetPropertyValue("REMARK", value); }
        }

    }
}
