
using Kingdee.BOS.Orm.DataEntity;
using Zd.WMS.PGY.Model.Base;
using Kingdee.BOS;

namespace Zd.WMS.PGY.Model.BOS.BD
{
    /// <summary>
    /// 员工->岗位信息单据体
    /// </summary>
    public class PostEntity : Entry
    {
        public PostEntity(DynamicObject entity, Context context) : base(entity, context)
        {
        }

        /// <summary>
        /// 岗位内码
        /// </summary>
        public long PostId
        {
            get { return base.GetPropertyValue<long>("Post_Id"); }
            set { base.SetPropertyValue("Post_Id", value); }
        }

    }
}