using Kingdee.BOS.Orm.DataEntity;
using Kingdee.BOS;
using Zd.WMS.PGY.Model.Base;

namespace Zd.WMS.PGY.Model.BOS.OEM
{
    /// <summary>
    /// 工序计划->工序序列
    /// </summary>
    public class SFCOperationPlanningEntity : Entry
    {
        public SFCOperationPlanningEntity(DynamicObject entity, Context context) : base(entity, context)
        {
        }


        /// <summary>
        /// 工序列表子单据体
        /// </summary>      
        public ItemList<SFCOperationPlanningSubEntity> SFCOperationPlanningSubEntityList
        {
            get { return new ItemList<SFCOperationPlanningSubEntity>(base.GetPropertyValue<DynamicObjectCollection>("SubEntity"), this.Context); }
        }

        /// <summary>
        /// 创建工序列表子单据体
        /// </summary>      
        public SFCOperationPlanningSubEntity CreateSFCOperationPlanningSubEntity()
        {
            return new SFCOperationPlanningSubEntity(new DynamicObject(SFCOperationPlanningSubEntityList.DynamicCollectionItemPropertyType), this.Context);
        }
    }
}