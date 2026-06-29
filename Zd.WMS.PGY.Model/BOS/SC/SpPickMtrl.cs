using Kingdee.BOS.Orm.DataEntity;
using Zd.WMS.PGY.Model.Base;
using Kingdee.BOS;
using Zd.WMS.PGY.Model.BOS.BD;

namespace Zd.WMS.PGY.Model.BOS.SC
{
    /// <summary>
    /// 简单生产领料 
    /// </summary>  
    public class SpPickMtrl : Bill
    {
        public SpPickMtrl(DynamicObject entity, Context context) : base(entity, context)
        {
        }

        /// <summary>
        /// 领料部门 
        /// </summary>
        public Department MESPickingDept
        {
            get { return this.MESPickingDeptId > 0 ? this.GetPropertyModel<Department>("MESPickingDeptId") : null; }
            set { base.SetPropertyValue("MESPickingDeptId", value?.DynamicObject); }
        }

        /// <summary>
        /// 领料部门id
        /// </summary>      
        public long MESPickingDeptId
        {
            get { return this.GetPropertyValue<long>("MESPickingDeptId_Id"); }
            set { this.SetPropertyValue("MESPickingDeptId_Id", value); }
        }

        /// <summary>
        /// 领料部门编码
        /// </summary>      
        public string MESPickingDeptNumber
        {
            get { return this.MESPickingDeptId > 0 && this.MESPickingDept != null ? this.MESPickingDept.Number : string.Empty; }
        }

        /// <summary>
        /// 领料部门名称
        /// </summary>      
        public string MESPickingDeptName
        {
            get { return this.MESPickingDeptId > 0 && this.MESPickingDept != null ? this.MESPickingDept.Name : string.Empty; }
        }

        /// <summary>
        /// 明细信息
        /// </summary>      
        public ItemList<SpPickMtrlEntity> SpPickMtrlEntityList
        {
            get { return new ItemList<SpPickMtrlEntity>(this.GetPropertyValue<DynamicObjectCollection>("Entity"), this.Context); }
        }

        /// <summary>
        /// 创建明细信息
        /// </summary>      
        public SpPickMtrlEntity CreateSpPickMtrlEntity()
        {
            return new SpPickMtrlEntity(new DynamicObject(SpPickMtrlEntityList.DynamicCollectionItemPropertyType), this.Context);
        }
    }
}