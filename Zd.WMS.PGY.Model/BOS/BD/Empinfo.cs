using Kingdee.BOS.Orm.DataEntity;
using Zd.WMS.PGY.Model.Base;
using Kingdee.BOS;
using System.Linq;

namespace Zd.WMS.PGY.Model.BOS.BD
{
    /// <summary>
    /// 员工 
    /// </summary>  
    public class Empinfo : BaseData
    {
        public Empinfo(DynamicObject entity, Context context) : base(entity, context)
        {
        }


        /// <summary>
        /// 员工编号
        /// </summary>
        public override string Number
        {
            get { return base.GetPropertyValue<string>("FStaffNumber"); }
            set { base.SetPropertyValue("FStaffNumber", value); }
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
        /// 登录密码
        /// </summary>
        public string Password
        {
            get { return base.GetPropertyValue<string>("Password"); }
            set { base.SetPropertyValue("Password", value); }
        }


        /// <summary>
        /// 绑定用户内码
        /// </summary>
        public long UserId
        {
            get { return base.GetPropertyValue<long>("MESUserId_Id"); }
            set { base.SetPropertyValue("MESUserId_Id", value); }
        }

        /// <summary>
        /// 绑定用户信息
        /// </summary>
        public User User
        {
            private get { return this.UserId > 0 ? base.GetPropertyModel<User>("MESUserId") : null; }
            set { base.SetPropertyValue("MESUserId", value?.DynamicObject); }
        }

        /// <summary>
        /// 绑定用户名称
        /// </summary>
        public string UserName
        {
            get { return (this.UserId > 0 && this.User != null) ? this.User.Name : string.Empty; }
        }


        /// <summary>
        /// 绑定部门内码
        /// </summary>
        public long DeptId
        {
            get { return base.GetPropertyValue<long>("DeptId_Id"); }
            set { base.SetPropertyValue("DeptId_Id", value); }
        }

        /// <summary>
        /// 制造部门信息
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
            get { return (this.DeptId > 0 && this.Department != null) ? this.Department.Number : string.Empty; }
        }

        /// <summary>
        /// 绑定部门名称
        /// </summary>
        public string DeptName
        {
            get { return (this.DeptId > 0 && this.Department != null) ? this.Department.Name : string.Empty; }
        }

        /// <summary>
        /// MES员工
        /// </summary>
        public bool IsMES
        {
            get { return base.GetPropertyValue<bool>("IsMES"); }
            set { base.SetPropertyValue("IsMES", value); }
        }


        /// <summary>
        /// 岗位信息
        /// </summary>
        public ItemList<PostEntity> PostEntityList
        {
            get { return new ItemList<PostEntity>(base.GetPropertyValue<DynamicObjectCollection>("PostEntity"), this.Context); }
        }

        /// <summary>
        /// 创建岗位信息
        /// </summary>
        public PostEntity CreatePostEntity()
        {
            return new PostEntity(new DynamicObject(PostEntityList.DynamicCollectionItemPropertyType), this.Context);
        }
    }
}