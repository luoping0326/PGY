using Kingdee.BOS;
using Kingdee.BOS.Orm.DataEntity;
using Zd.WMS.PGY.Model.Base;
using Zd.WMS.PGY.Model.BOS.BD;

namespace Zd.WMS.PGY.Model.BOS.OEM
{
    public class EqumCategory : BaseData
    {
        public EqumCategory(DynamicObject entity, Context context) : base(entity, context)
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

        /// <summary>
        /// 设备类型单据体
        /// </summary>      
        public ItemList<EqumCategoryEntity> EqumCategoryEntityList
        {
            get { return new ItemList<EqumCategoryEntity>(base.GetPropertyValue<DynamicObjectCollection>("Entity"), this.Context); }
        }

        /// <summary>
        /// 创建设备类型单据体
        /// </summary>      
        public EqumCategoryEntity EqumCategoryEntity()
        {
            return new EqumCategoryEntity(new DynamicObject(EqumCategoryEntityList.DynamicCollectionItemPropertyType), this.Context);
        }
    }
}
