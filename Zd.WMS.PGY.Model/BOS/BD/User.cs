using Kingdee.BOS.Orm.DataEntity;
using Zd.WMS.PGY.Model.Base;
using Kingdee.BOS;

namespace Zd.WMS.PGY.Model.BOS.BD
{
    /// <summary>
    /// 用户
    /// </summary>
    public class User : BaseData
    {
        public User(DynamicObject entity, Context context) : base(entity, context)
        {
        }


        /// <summary>
        /// 用户帐号
        /// </summary>
        public override string Number
        {
            get { return base.GetPropertyValue<string>("UserAccount"); }
            set { base.SetPropertyValue("UserAccount", value); }
        }

        /// <summary>
        /// 用户名称
        /// </summary>
        public override string Name
        {
            get { return base.GetPropertyValue<string>("Name"); }
            set { base.SetPropertyValue("Name", value); }
        }
    }
}