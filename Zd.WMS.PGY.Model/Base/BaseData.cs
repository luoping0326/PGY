using Kingdee.BOS.Orm.DataEntity;
using Kingdee.BOS;
using System;

namespace Zd.WMS.PGY.Model.Base
{
    /// <summary>
    /// 基础资料
    /// </summary>
    public class BaseData : K3CloudObject
    {
        public BaseData(DynamicObject entity, Context context) : base(entity, context)
        {

        }


        /// <summary>
        /// 创建组织
        /// </summary>
        public virtual long CreateOrgId
        {
            get { return base.DynamicObject.DynamicObjectType.Properties.Contains("CreateOrgId_Id") ? base.GetPropertyValue<long>("CreateOrgId_Id") : 0; }
            set { if (base.DynamicObject.DynamicObjectType.Properties.Contains("CreateOrgId_Id")) { base.SetPropertyValue("CreateOrgId_Id", value); } }
        }

        /// <summary>
        /// 使用组织
        /// </summary>
        public virtual long UseOrgId
        {
            get { return base.DynamicObject.DynamicObjectType.Properties.Contains("UseOrgId_Id") ? this.GetPropertyValue<long>("UseOrgId_Id") : 0; }
            set { if (base.DynamicObject.DynamicObjectType.Properties.Contains("UseOrgId_Id")) { this.SetPropertyValue("UseOrgId_Id", value); } }
        }

        /// <summary>
        /// 编码
        /// </summary>
        public virtual string Number
        {
            get { return base.DynamicObject.DynamicObjectType.Properties.Contains("Number") ? this.GetPropertyValue<string>("Number") : string.Empty; }
            set { if (base.DynamicObject.DynamicObjectType.Properties.Contains("Number")) { base.SetPropertyValue("Number", value); } }
        }

        /// <summary>
        /// 名称
        /// </summary>
        public virtual string Name
        {
            get { return base.DynamicObject.DynamicObjectType.Properties.Contains("Name") && this.GetPropertyValue<LocaleValue>("Name") != null ? this.GetPropertyValue<LocaleValue>("Name")[2052] : null; }
            set { if (base.DynamicObject.DynamicObjectType.Properties.Contains("Name")) { base.SetPropertyValue("Name", value); } }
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
            get { return base.DynamicObject.DynamicObjectType.Properties.Contains("ApproverId_Id") ? this.GetPropertyValue<long>("ApproverId_Id") : 0; }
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

        /// <summary>
        /// 禁用人
        /// </summary>
        public virtual long ForbidderId
        {
            get { return base.DynamicObject.DynamicObjectType.Properties.Contains("ForbidderID_Id") ? this.GetPropertyValue<long>("ForbidderID_Id") : 0; }
            set { if (base.DynamicObject.DynamicObjectType.Properties.Contains("ForbidderID_Id")) { base.SetPropertyValue("ForbidderID_Id", value); } }
        }

        /// <summary>
        /// 禁用日期
        /// </summary>
        public virtual DateTime? ForbidDate
        {
            get { return base.DynamicObject.DynamicObjectType.Properties.Contains("ForbidDate") ? this.GetPropertyValue<DateTime?>("ForbidDate") : null; }
            set { if (base.DynamicObject.DynamicObjectType.Properties.Contains("ForbidDate")) { base.SetPropertyValue("ForbidDate", value); } }
        }

        /// <summary>
        /// 禁用状态
        /// </summary>
        public virtual string ForbidStatus
        {
            get { return base.DynamicObject.DynamicObjectType.Properties.Contains("ForbidStatus") ? base.GetPropertyValue<string>("ForbidStatus") : string.Empty; }
            set { if (base.DynamicObject.DynamicObjectType.Properties.Contains("ForbidStatus")) { base.SetPropertyValue("ForbidStatus", value); } }
        }
    }
}