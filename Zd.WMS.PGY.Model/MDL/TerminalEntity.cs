using Kingdee.BOS.Orm.DataEntity;
using Zd.WMS.PGY.Model.Base;
using Kingdee.BOS;

namespace Zd.WMS.PGY.Model.MDL
{
    /// <summary>
    /// 操作终端->终端功能
    /// </summary>  
    public class TerminalEntity : Entry
    {
        public TerminalEntity(DynamicObject entity, Context context) : base(entity, context)
        {
        }

        /// <summary>
        /// 终端功能内码
        /// </summary>
        public long TerminalFunId
        {
            get { return base.GetPropertyValue<long>("TerminalFunId_Id"); }
            set { base.SetPropertyValue("TerminalFunId_Id", value); }
        }

        /// <summary>
        /// 终端功能信息
        /// </summary>
        public TerminalFun TerminalFun
        {
            private get { return this.TerminalFunId > 0 ? base.GetPropertyModel<TerminalFun>("TerminalFunId") : null; }
            set { base.SetPropertyValue("TerminalFunId", value?.DynamicObject); }
        }

        /// <summary>
        /// 终端功能编码
        /// </summary>
        public string TerminalFunNumber
        {
            get { return this.TerminalFunId > 0 && this.TerminalFun != null ? this.TerminalFun.Number : string.Empty; }
        }

        /// <summary>
        /// 终端功能名称
        /// </summary>
        public string TerminalFunName
        {
            get { return this.TerminalFunId > 0 && this.TerminalFun != null ? this.TerminalFun.Name : string.Empty; }
        }

        /// <summary>
        /// 终端功能路由
        /// </summary>
        public string TerminalFunIcon
        {
            get { return this.TerminalFunId > 0 && this.TerminalFun != null ? this.TerminalFun.Icon : string.Empty; }
        }

        /// <summary>
        /// 终端功能路由
        /// </summary>
        public string TerminalFunRoute
        {
            get { return this.TerminalFunId > 0 && this.TerminalFun != null ? this.TerminalFun.Route : string.Empty; }
        }

        /// <summary>
        /// 终端功能描述
        /// </summary>
        public string FunDescription
        {
            get { return base.GetPropertyValue<string>("FunDescription"); }
            set { base.SetPropertyValue("FunDescription", value); }
        }
    }
}