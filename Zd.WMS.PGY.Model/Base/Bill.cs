using Kingdee.BOS.Orm.DataEntity;
using Kingdee.BOS;
using System;

namespace Zd.WMS.PGY.Model.Base
{
    /// <summary>
    /// 业务单据
    /// </summary>
    public class Bill : K3CloudObject
    {
        public Bill(DynamicObject entity, Context context) : base(entity, context)
        {

        }


        /// <summary>
        /// 单据编号
        /// </summary>
        public virtual string BillNo
        {
            get { return base.DynamicObject.DynamicObjectType.Properties.Contains("BillNo") ? this.GetPropertyValue<string>("BillNo") : string.Empty; }
            set { if (base.DynamicObject.DynamicObjectType.Properties.Contains("BillNo")) { base.SetPropertyValue("BillNo", value); } }
        }

        /// <summary>
        /// 单据日期
        /// </summary>
        public virtual DateTime Date
        {
            get { return base.DynamicObject.DynamicObjectType.Properties.Contains("Date") ? this.GetPropertyValue<DateTime>("Date") : DateTime.Now; }
            set { if (base.DynamicObject.DynamicObjectType.Properties.Contains("Date")) { base.SetPropertyValue("Date", value); } }
        }

        /// <summary>
        /// 业务组织
        /// </summary>
        public virtual long OrgId
        {
            get { return base.DynamicObject.DynamicObjectType.Properties.Contains("OrgId_Id") ? this.GetPropertyValue<long>("OrgId_Id") : 0; }
            set { if (base.DynamicObject.DynamicObjectType.Properties.Contains("OrgId_Id")) { base.SetPropertyValue("OrgId_Id", value); } }
        }

        /// <summary>
        /// 创建人
        /// </summary>
        public virtual long CreatorId
        {
            get { return base.DynamicObject.DynamicObjectType.Properties.Contains("CreatorId_Id") ? this.GetPropertyValue<long>("CreatorId_Id") : 0; }
            set { if (base.DynamicObject.DynamicObjectType.Properties.Contains("CreatorId_Id")) { base.SetPropertyValue("CreatorId_Id", value); } }
        }

        /// <summary>
        /// 创建日期
        /// </summary>
        public virtual DateTime CreateDate
        {
            get { return base.DynamicObject.DynamicObjectType.Properties.Contains("CreateDate") ? this.GetPropertyValue<DateTime>("CreateDate") : DateTime.Now; }
            set { if (base.DynamicObject.DynamicObjectType.Properties.Contains("CreateDate")) { base.SetPropertyValue("CreateDate", value); } }
        }

        /// <summary>
        /// 修改人
        /// </summary>
        public virtual long ModifierId
        {
            get { return base.DynamicObject.DynamicObjectType.Properties.Contains("ModifierId_Id") ? this.GetPropertyValue<long>("ModifierId_Id") : 0; }
            set { if (base.DynamicObject.DynamicObjectType.Properties.Contains("ModifierId_Id")) { base.SetPropertyValue("ModifierId_Id", value); } }
        }

        /// <summary>
        /// 修改日期
        /// </summary>
        public virtual DateTime? ModifyDate
        {
            get { return base.DynamicObject.DynamicObjectType.Properties.Contains("ModifyDate") ? this.GetPropertyValue<DateTime?>("ModifyDate") : null; }
            set { if (base.DynamicObject.DynamicObjectType.Properties.Contains("ModifyDate")) { base.SetPropertyValue("ModifyDate", value); } }
        }

        /// <summary>
        /// 审核人
        /// </summary>
        public virtual long ApproverId
        {
            get { return base.DynamicObject.DynamicObjectType.Properties.Contains("ApproverId_Id") ? base.GetPropertyValue<long>("ApproverId_Id") : 0; }
            set { if (base.DynamicObject.DynamicObjectType.Properties.Contains("ApproverId_Id")) { base.SetPropertyValue("ApproverId_Id", value); } }
        }

        /// <summary>
        /// 审核日期
        /// </summary>
        public virtual DateTime? ApproveDate
        {
            get { return base.DynamicObject.DynamicObjectType.Properties.Contains("ApproveDate") ? this.GetPropertyValue<DateTime?>("ApproveDate") : null; }
            set { if (base.DynamicObject.DynamicObjectType.Properties.Contains("ApproveDate")) { base.SetPropertyValue("ApproveDate", value); } }
        }

        /// <summary>
        /// 数据状态
        /// </summary>
        public virtual string DocumentStatus
        {
            get { return base.DynamicObject.DynamicObjectType.Properties.Contains("DocumentStatus") ? base.GetPropertyValue<string>("DocumentStatus") : string.Empty; }
            set { if (base.DynamicObject.DynamicObjectType.Properties.Contains("DocumentStatus")) { base.SetPropertyValue("DocumentStatus", value); } }
        }
    }
}