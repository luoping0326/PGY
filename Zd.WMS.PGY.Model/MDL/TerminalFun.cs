using Kingdee.BOS.Orm.DataEntity;
using Zd.WMS.PGY.Model.Base;
using Kingdee.BOS;
using System;
using Zd.WMS.PGY.Model.BOS.BD;
using Zd.WMS.PGY.Core;

namespace Zd.WMS.PGY.Model.MDL
{
    /// <summary>
    /// 终端功能 
    /// </summary>  
    public class TerminalFun : BaseData
    {
        public TerminalFun(DynamicObject entity, Context context) : base(entity, context)
        {
        }

        /// <summary>
        /// 功能图标
        /// </summary>
        public string Icon
        {
            get { return base.GetPropertyValue<string>("Icon"); }
            set { base.SetPropertyValue("Icon", value); }
        }

        /// <summary>
        /// 功能路由
        /// </summary>
        public string Route
        {
            get { return base.GetPropertyValue<string>("Route"); }
            set { base.SetPropertyValue("Route", value); }
        }
    }
}