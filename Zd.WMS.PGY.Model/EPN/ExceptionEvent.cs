using Kingdee.BOS.Orm.DataEntity;
using Zd.WMS.PGY.Model.Base;
using Kingdee.BOS;

namespace Zd.WMS.PGY.Model.EPN
{
    /// <summary>
    /// 异常事件
    /// </summary>
    public class ExceptionEvent : BaseData
    {
        public ExceptionEvent(DynamicObject entity, Context context) : base(entity, context)
        {
        }

        /// <summary>
        /// 补充说明
        /// </summary>      
        public string Remark
        {
            get { return base.GetPropertyValue<string>("Remark"); }
            set { base.SetPropertyValue("Remark", value); }
        }
    }
}