using Kingdee.BOS;
using Kingdee.BOS.Core;
using Kingdee.BOS.Core.DynamicForm.PlugIn;
using Kingdee.BOS.Core.DynamicForm.PlugIn.Args;
using Kingdee.BOS.Orm.DataEntity;
using Kingdee.BOS.Util;
using System;
using System.ComponentModel;
using Zd.WMS.PGY.Model.WMS;
using Zd.WMS.PGY.Util;

namespace Zd.WMS.PGY.WMS.App.ServicePlugIn.PRDPickMtrlPlugIn
{
    /// <summary>
    /// 生产领料记录 反审核插件
    /// </summary>
    [HotUpdate]
    [Description("生产领料记录 反审核插件")]
    public class UnAudit : AbstractOperationServicePlugIn
    {
        /// <summary>
        /// 准备属性，获取所有元素键
        /// </summary>
        /// <param name="e">准备属性事件参数</param>
        public override void OnPreparePropertys(PreparePropertysEventArgs e)
        {
            ElementsHelper.OnPreparePropertysGetAllElementsKey(this.BusinessInfo, e);
        }

        /// <summary>
        /// 结束操作事务处理
        /// </summary>
        /// <param name="e">结束操作事务事件参数</param>
        public override void EndOperationTransaction(EndOperationTransactionArgs e)
        {
            foreach (DynamicObject dynamicObject in e.DataEntitys)
            {
                PRDPickMtrl record = new PRDPickMtrl(dynamicObject, this.Context);
            }
        }
    }
}
