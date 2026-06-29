using Kingdee.BOS;
using Kingdee.BOS.Core.DynamicForm.PlugIn;
using Kingdee.BOS.Core.DynamicForm.PlugIn.Args;
using System;
using System.ComponentModel;
using Zd.WMS.PGY.Model.WMS;

namespace Zd.WMS.PGY.WMS.Business.PlugIn
{
    /// <summary>
    /// 生产领料记录 表单插件
    /// </summary>
    [HotUpdate]
    [Description("生产领料记录 表单插件")]
    public class PRDPickMtrlEdit : AbstractBillPlugIn
    {
        /// <summary>
        /// 绑定数据后处理
        /// </summary>
        /// <param name="e">事件参数</param>
        public override void AfterBindData(EventArgs e)
        {
            base.AfterBindData(e);
        }

        /// <summary>
        /// 数据改变事件处理
        /// </summary>
        /// <param name="e">数据改变事件参数</param>
        public override void DataChanged(DataChangedEventArgs e)
        {
            base.DataChanged(e);
        }

        /// <summary>
        /// 按钮点击事件处理
        /// </summary>
        /// <param name="e">按钮点击事件参数</param>
        public override void ButtonClick(ButtonClickEventArgs e)
        {
            base.ButtonClick(e);
        }
    }
}
