using Kingdee.BOS.Orm.DataEntity;
using Zd.WMS.PGY.Model.Base;
using Kingdee.BOS;

namespace Zd.WMS.PGY.Model.BOS.BD
{
    /// <summary>
    /// 客户
    /// </summary>
    public class Customer : BaseData
    {
        public Customer(DynamicObject entity, Context context) : base(entity, context)
        {
        }


        /// <summary>
        /// 简称
        /// </summary>
        public string ShortName
        {
            get { return base.GetPropertyValue<LocaleValue>("ShortName") == null ? string.Empty : base.GetPropertyValue<LocaleValue>("ShortName")[2052]; }
            set { base.SetPropertyValue("ShortName", value); }
        }
    }
}