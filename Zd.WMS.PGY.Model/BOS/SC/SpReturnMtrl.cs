using Kingdee.BOS.Orm.DataEntity;
using Zd.WMS.PGY.Model.Base;
using Kingdee.BOS;

namespace Zd.WMS.PGY.Model.BOS.SC
{
    /// <summary>
    /// 简单生产退料
    /// </summary>  
    public class SpReturnMtrl : Bill
    {
        public SpReturnMtrl(DynamicObject entity, Context context) : base(entity, context)
        {
        }


        /// <summary>
        /// 明细信息
        /// </summary>      
        public ItemList<SpReturnMtrlEntity> SpReturnMtrlEntityList
        {
            get { return new ItemList<SpReturnMtrlEntity>(this.GetPropertyValue<DynamicObjectCollection>("Entity"), this.Context); }
        }

        /// <summary>
        /// 创建明细信息
        /// </summary>      
        public SpReturnMtrlEntity CreateSpReturnMtrlEntity()
        {
            return new SpReturnMtrlEntity(new DynamicObject(SpReturnMtrlEntityList.DynamicCollectionItemPropertyType), this.Context);
        }
    }
}