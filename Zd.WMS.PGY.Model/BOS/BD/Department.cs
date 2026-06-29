using Kingdee.BOS.Orm.DataEntity;
using Zd.WMS.PGY.Model.Base;
using Kingdee.BOS;

namespace Zd.WMS.PGY.Model.BOS.BD
{
    /// <summary>
    /// 部门 
    /// </summary>  
    public class Department : BaseData
    {
        public Department(DynamicObject entity, Context context) : base(entity, context)
        {
        }


        /// <summary>
        /// 助记码
        /// </summary>
        public string HelpCode
        {
            get { return base.GetPropertyValue<string>("HelpCode"); }
            set { base.SetPropertyValue("HelpCode", value); }
        }

        /// <summary>
        /// 部门全称
        /// </summary>
        public string FullName
        {
            get { return base.GetPropertyValue<LocaleValue>("FullName")[2052]; }
            set { base.SetPropertyValue("FullName", value); }
        }

        /// <summary>
        /// 车间
        /// </summary>
        public bool IsStock
        {
            get { return base.GetPropertyValue<bool>("IsStock"); }
            set { base.SetPropertyValue("IsStock", value); }
        }
    }
}