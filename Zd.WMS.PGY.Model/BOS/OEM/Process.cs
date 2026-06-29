using Kingdee.BOS.Orm.DataEntity;
using Zd.WMS.PGY.Model.Base;
using Kingdee.BOS;
using System;
using Zd.WMS.PGY.Model.BOS.BD;

namespace Zd.WMS.PGY.Model.BOS.OEM
{
    /// <summary>
    /// 工序（作业）
    /// </summary>
    public class Process : BaseData
    {
        public Process(DynamicObject entity, Context context) : base(entity, context)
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
        /// 组织编码
        /// </summary>      
        public string UseOrgNumber
        {
            get { return this.UseOrgId > 0 && this != null ? this.UseOrg.Number : string.Empty; }
        }

        /// <summary>
        /// 组织名称
        /// </summary>      
        public string UseOrgName
        {
            get { return this.UseOrgId > 0 && this != null ? this.UseOrg.Name : string.Empty; }
        }

    }
}