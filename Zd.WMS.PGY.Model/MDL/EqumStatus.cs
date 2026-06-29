using Kingdee.BOS;
using Kingdee.BOS.Orm.DataEntity;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Zd.WMS.PGY.Model.Base;
using Zd.WMS.PGY.Model.BOS.BD;
using Zd.WMS.PGY.Model.BOS.OEM;

namespace Zd.WMS.PGY.Model.MDL
{
    public partial class EqumStatus : BaseData
    {
        /// <summary>
        /// 设备状态码
        /// </summary>
        /// <param name="entity"></param>
        /// <param name="context"></param>
        public EqumStatus(DynamicObject entity, Context context) : base(entity, context)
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
        /// 设备类别 
        /// </summary>
        public EqumCategory EqumCategory
        {
            get { return this.EqumCategoryId > 0 ? this.GetPropertyModel<EqumCategory>("EqumCategoryId") : null; }
            set { base.SetPropertyValue("EqumCategoryId", value?.DynamicObject); }
        }

        /// <summary>
        /// 设备类别 id
        /// </summary>      
        public long EqumCategoryId
        {
            get { return this.GetPropertyValue<long>("EqumCategoryId_Id"); }
            set { this.SetPropertyValue("EqumCategoryId_Id", value); }
        }

        /// <summary>
        /// 设备类别编码
        /// </summary>      
        public string EqumCategoryNumber
        {
            get { return this.EqumCategoryId > 0 && this.EqumCategory != null ? this.EqumCategory.Number : string.Empty; }
        }

        /// <summary>
        /// 设备类别名称
        /// </summary>      
        public string EqumCategoryName
        {
            get { return this.EqumCategoryId > 0 && this.EqumCategory != null ? this.EqumCategory.Name : string.Empty; }
        }


        /// <summary>
        /// 设备状态码单据体
        /// </summary>      
        public ItemList<EqumStatusEntity> EqumStatusEntityList
        {
            get { return new ItemList<EqumStatusEntity>(base.GetPropertyValue<DynamicObjectCollection>("Entity"), this.Context); }
        }

        /// <summary>
        /// 创建设备状态码单据体
        /// </summary>      
        public EqumStatusEntity CreateEqumStatusEntity()
        {
            return new EqumStatusEntity(new DynamicObject(EqumStatusEntityList.DynamicCollectionItemPropertyType), this.Context);
        }
    }
}
