using Kingdee.BOS.Orm.DataEntity;
using Zd.WMS.PGY.Model.Base;
using Kingdee.BOS;

namespace Zd.WMS.PGY.Model.BOS.BD
{
    /// <summary>
    /// 供应商
    /// </summary>
    public class Supplier : BaseData
    {
        public Supplier(DynamicObject entity, Context context) : base(entity, context)
        {
        }


        /// <summary>
        /// 注册编码
        /// </summary>
        public string RegNumber
        {
            get { return base.GetPropertyValue<string>("RegNumber"); }
            set { base.SetPropertyValue("RegNumber", value); }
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