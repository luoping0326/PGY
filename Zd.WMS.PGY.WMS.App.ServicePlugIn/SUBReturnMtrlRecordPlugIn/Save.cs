using Kingdee.BOS;
using Kingdee.BOS.Core;
using Kingdee.BOS.Core.DynamicForm.PlugIn;
using Kingdee.BOS.Core.DynamicForm.PlugIn.Args;
using Kingdee.BOS.Core.Validation;
using Kingdee.BOS.Orm.DataEntity;
using System;
using System.ComponentModel;
using System.Linq;
using Zd.WMS.PGY.Core;
using Zd.WMS.PGY.Model.WMS;
using Zd.WMS.PGY.Util;

namespace Zd.WMS.PGY.WMS.App.ServicePlugIn.SUBReturnMtrlRecordPlugIn
{
    /// <summary>
    /// 委外退料记录 保存插件
    /// </summary>
    [Description("委外退料记录 保存插件")]
    public class Save : AbstractOperationServicePlugIn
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
        /// 执行操作事务前校验明细信息
        /// </summary>
        /// <param name="e">执行操作事务前事件参数</param>
        public override void BeforeExecuteOperationTransaction(BeforeExecuteOperationTransaction e)
        {
            foreach (ExtendedDataEntity extendedDataEntity in e.SelectedRows)
            {
                SUBReturnMtrlRecord record = new SUBReturnMtrlRecord(extendedDataEntity.DataEntity, this.Context);

                if (record == null || record.SUBReturnMtrlRecordEntityList.Count() == 0)
                {
                    this.OperationResult.ValidationErrors.Add(new ValidationErrorInfo("", "1", 0, 0, "0", "明细信息不能为空！", "失败", ErrorLevel.Error));
                }
            }

            if (this.OperationResult.ValidationErrors.Count() > 0)
            {
                e.Cancel = true;
            }
        }

        /// <summary>
        /// 结束操作事务处理
        /// </summary>
        /// <param name="e">结束操作事务事件参数</param>
        public override void EndOperationTransaction(EndOperationTransactionArgs e)
        {
            foreach (DynamicObject dynamicObject in e.DataEntitys)
            {
                SUBReturnMtrlRecord record = new SUBReturnMtrlRecord(dynamicObject, this.Context);
            }
        }
    }
}
