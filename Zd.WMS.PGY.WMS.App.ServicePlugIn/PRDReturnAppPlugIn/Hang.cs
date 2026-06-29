using Kingdee.BOS.Core.DynamicForm.PlugIn.Args;
using Kingdee.BOS.Core.DynamicForm.PlugIn;
using Kingdee.BOS.Core.Validation;
using Kingdee.BOS.Core;
using Kingdee.BOS.Orm.DataEntity;
using System;
using System.ComponentModel;
using System.Linq;
using Zd.WMS.PGY.Core;
using Zd.WMS.PGY.Model.WMS;
using Zd.WMS.PGY.Service.WMS;

namespace Zd.WMS.PGY.WMS.App.ServicePlugIn.PRDReturnAppPlugIn
{
    /// <summary>
    /// 生产退料申请 挂起操作插件
    /// </summary>
    [Description("生产退料申请 挂起操作插件")]
    public class Hang : AbstractOperationServicePlugIn
    {
        public override void OnPreparePropertys(PreparePropertysEventArgs e)
        {
            foreach (var field in this.BusinessInfo.GetFieldList())
            {
                e.FieldKeys.Add(field.Key);
            }
        }

        public override void BeforeExecuteOperationTransaction(BeforeExecuteOperationTransaction e)
        {
            foreach (ExtendedDataEntity exDataEntity in e.SelectedRows)
            {
                PRDReturnApp app = new PRDReturnApp(exDataEntity.DataEntity, this.Context);

                string status = app.Status;

                //数据状态必须是已审核，业务状态不能是挂起/关闭
                if (!app.DocumentStatus.Equals(DocumentStatusEnum.已审核, StringComparison.OrdinalIgnoreCase)
                    || status.Equals(((int)BillStatusEnum.挂起).ToString(), StringComparison.OrdinalIgnoreCase)
                    || status.Equals(((int)BillStatusEnum.关闭).ToString(), StringComparison.OrdinalIgnoreCase))
                {
                    ValidationErrorInfo errorInfo = new ValidationErrorInfo("", "1", 0, 0,
                        "0",
                        $"生产退料申请：{app.BillNo} 的数据状态不是已审核 或者 当前业务状态已是挂起/关闭状态，不允许进行挂起操作！",
                        "失败",
                        ErrorLevel.Error);
                    this.OperationResult.ValidationErrors.Add(errorInfo);
                }
            }

            if (this.OperationResult.ValidationErrors.Count > 0)
            {
                e.Cancel = true;
            }
        }

        public override void BeginOperationTransaction(BeginOperationTransactionArgs e)
        {
            PRDReturnAppService service = new PRDReturnAppService(this.Context);

            foreach (DynamicObject entity in e.DataEntitys)
            {
                PRDReturnApp app = new PRDReturnApp(entity, this.Context);

                //更新业务状态：当前状态 -> 挂起
                service.UpdateStatus(
                    app.Id,
                    app.Status,
                    ((int)BillStatusEnum.挂起).ToString(),
                    OperateDirectionEnum.正向);
            }
        }
    }
}
