using Kingdee.BOS.Orm.DataEntity;
using Zd.WMS.PGY.Model.Base;
using Kingdee.BOS;

namespace Zd.WMS.PGY.Model.BOS.BD
{
    /// <summary>
    /// 物料->辅助属性列表
    /// </summary>
    public class MaterialAuxPtyEntity : Entry
    {
        public MaterialAuxPtyEntity(DynamicObject entity, Context context) : base(entity, context)
        {
        }


        /// <summary>
        /// 启用
        /// </summary>      
        public bool IsEnable1
        {
            get { return base.GetPropertyValue<bool>("IsEnable1"); }
            set { base.SetPropertyValue("IsEnable1", value); }
        }
    }
}