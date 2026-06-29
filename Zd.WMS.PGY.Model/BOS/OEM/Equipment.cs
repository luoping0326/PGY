using Kingdee.BOS;
using Kingdee.BOS.Orm.DataEntity;
using Zd.WMS.PGY.Core;
using Zd.WMS.PGY.Model.Base;
using Zd.WMS.PGY.Model.BOS.BD;

namespace Zd.WMS.PGY.Model.BOS.OEM
{
    /// <summary>
    /// 设备 
    /// </summary>  
    public partial class Equipment : BaseData
    {
        public Equipment(DynamicObject entity, Context context) : base(entity, context)
        {
        }

        /// <summary>
        /// 使用组织信息
        /// </summary>
        public Organization UseOrg
        {
            private get { return base.UseOrgId > 0 ? base.GetPropertyModel<Organization>("UseOrgId") : null; }
            set { base.SetPropertyValue("UseOrgId", value?.DynamicObject); }
        }

        /// <summary>
        /// 使用组织编码
        /// </summary>
        public string UseOrgNumber
        {
            get { return (base.UseOrgId > 0 && this.UseOrg != null) ? this.UseOrg.Number : string.Empty; }
        }

        /// <summary>
        /// 使用组织名称
        /// </summary>
        public string UseOrgName
        {
            get { return (base.UseOrgId > 0 && this.UseOrg != null) ? this.UseOrg.Name : string.Empty; }
        }

        /// <summary>
        /// 当前状态
        /// </summary>
        public string CurrentStatus
        {
            get { return base.GetPropertyValue<string>("CurrentStatus"); }
            set { base.SetPropertyValue("CurrentStatus", value); }
        }

        /// <summary>
        /// 当前状态名称
        /// </summary>
        public string CurrentStatusName
        {
            get { return string.IsNullOrWhiteSpace(this.CurrentStatus) ? string.Empty : MFG_EquipmentStatusEnum.GetName(this.CurrentStatus); }
        }

        /// <summary>
        /// 使用部门 
        /// </summary>
        public Department Department
        {
            get { return this.DeptId > 0 ? this.GetPropertyModel<Department>("UseDeptId") : null; }
            set { base.SetPropertyValue("UseDeptId", value?.DynamicObject); }
        }

        /// <summary>
        /// 使用部门 id
        /// </summary>      
        public long DeptId
        {
            get { return this.GetPropertyValue<long>("UseDeptId_Id"); }
            set { this.SetPropertyValue("UseDeptId_Id", value); }
        }

        /// <summary>
        /// 使用部门编码
        /// </summary>      
        public string DeptNumber
        {
            get { return this.DeptId > 0 && this.Department != null ? this.Department.Number : string.Empty; }
        }

        /// <summary>
        /// 使用部门名称
        /// </summary>      
        public string DeptName
        {
            get { return this.DeptId > 0 && this.Department != null ? this.Department.Name : string.Empty; }
        }

        /// <summary>
        /// 设备分类 
        /// </summary>
        public EqumCategory EqumCategory
        {
            get { return this.EqumCategoryId > 0 ? this.GetPropertyModel<EqumCategory>("EqumCategory") : null; }
            set { base.SetPropertyValue("EqumCategory", value?.DynamicObject); }
        }

        /// <summary>
        /// 设备分类 id
        /// </summary>      
        public long EqumCategoryId
        {
            get { return this.GetPropertyValue<long>("EqumCategory_Id"); }
            set { this.SetPropertyValue("EqumCategory_Id", value); }
        }

        /// <summary>
        /// 设备分类编码
        /// </summary>      
        public string EqumCategoryNumber
        {
            get { return this.EqumCategoryId > 0 && this.EqumCategory != null ? this.EqumCategory.Number : string.Empty; }
        }

        /// <summary>
        /// 设备分类名称
        /// </summary>      
        public string EqumCategoryName
        {
            get { return this.EqumCategoryId > 0 && this.EqumCategory != null ? this.EqumCategory.Name : string.Empty; }
        }

        /// <summary>
        /// 描述
        /// </summary>      
        public string Description
        {
            get { return this.GetPropertyValue<LocaleValue>("Description")[2052]; }
            set { this.SetPropertyValue("Description", value); }
        }
    }
}
