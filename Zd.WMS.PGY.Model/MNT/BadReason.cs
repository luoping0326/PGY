using Kingdee.BOS.Orm.DataEntity;
using Zd.WMS.PGY.Model.Base;
using Kingdee.BOS;
using System;
using Zd.WMS.PGY.Model.BOS.BD;
using Zd.WMS.PGY.Core;
using Zd.WMS.PGY.Model.BOS.OEM;

namespace Zd.WMS.PGY.Model.NNT
{
    /// <summary>
    /// 不良原因 
    /// </summary>  
    public class BadReason : BaseData
    {
        public BadReason(DynamicObject entity, Context context) : base(entity, context)
        {
        }


        /// <summary>
        /// 不良原因描述
        /// </summary>
        public string Remark
        {
            get { return base.GetPropertyValue<string>("Remark"); }
            set { base.SetPropertyValue("Remark", value); }
        }

        /// <summary>
        /// 绑定车间内码
        /// </summary>
        public long DeptId
        {
            get { return base.GetPropertyValue<long>("DeptId_Id"); }
            set { base.SetPropertyValue("DeptId_Id", value); }
        }

        /// <summary>
        /// 绑定部门信息
        /// </summary>
        public Department Department
        {
            private get { return this.DeptId > 0 ? base.GetPropertyModel<Department>("DeptId") : null; }
            set { base.SetPropertyValue("DeptId", value?.DynamicObject); }
        }

        /// <summary>
        /// 绑定部门编码
        /// </summary>
        public string DeptNumber
        {
            get { return this.DeptId > 0 && this.Department != null ? this.Department.Number : string.Empty; }
        }

        /// <summary>
        /// 绑定部门名称
        /// </summary>
        public string DeptName
        {
            get { return this.DeptId > 0 && this.Department != null ? this.Department.Name : string.Empty; }
        }

        /// <summary>
        /// 不良分类内码
        /// </summary>
        public long BadReasonTypeId
        {
            get { return base.GetPropertyValue<long>("BadReasonTypeId_Id"); }
            set { base.SetPropertyValue("BadReasonTypeId_Id", value); }
        }

        /// <summary>
        /// 不良分类信息
        /// </summary>
        public BadReasonType BadReasonType
        {
            private get { return this.BadReasonTypeId > 0 ? base.GetPropertyModel<BadReasonType>("BadReasonTypeId") : null; }
            set { base.SetPropertyValue("BadReasonTypeId", value?.DynamicObject); }
        }

        /// <summary>
        /// 不良分类编码
        /// </summary>
        public string BadReasonTypeNumber
        {
            get { return this.BadReasonTypeId > 0 && this.BadReasonType != null ? this.BadReasonType.Number : string.Empty; }
        }

        /// <summary>
        /// 不良分类名称
        /// </summary>
        public string BadReasonTypeName
        {
            get { return this.BadReasonTypeId > 0 && this.BadReasonType != null ? this.BadReasonType.Name : string.Empty; }
        }

    }
}