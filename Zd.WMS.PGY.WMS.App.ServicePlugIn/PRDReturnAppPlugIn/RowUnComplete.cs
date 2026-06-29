using Kingdee.BOS;
using Kingdee.BOS.Core.DynamicForm.PlugIn;
using Kingdee.BOS.Core.DynamicForm.PlugIn.Args;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using Zd.WMS.PGY.Core;
using Zd.WMS.PGY.Model.WMS;
using Zd.WMS.PGY.Service.WMS;
using Zd.WMS.PGY.Util;

namespace Zd.WMS.PGY.WMS.App.ServicePlugIn.PRDReturnAppPlugIn
{
    [Description("生产退料申请 反结束执行操作插件")]
    public class RowUnComplete : AbstractOperationServicePlugIn
    {
        public override void OnPreparePropertys(PreparePropertysEventArgs e)
        {
            ElementsHelper.OnPreparePropertysGetAllElementsKey(this.BusinessInfo, e);
        }

        public override void BeforeExecuteOperationTransaction(BeforeExecuteOperationTransaction e)
        {
            long returnDetailId = this.Option.GetVariableValue<long>("returnDetailId");
            List<long> returnDetailEntryIdList = this.Option.GetVariableValue<List<long>>("returnDetailEntryIdList");

            if (returnDetailEntryIdList == null || returnDetailEntryIdList.Count == 0)
            {
                throw new KDBusinessException("", "未获取到当前指定的行！");
            }

            PRDReturnAppService service = new PRDReturnAppService(this.Context);
            PRDReturnApp returnDetail = service.LoadById(returnDetailId);

            if (returnDetail == null)
            {
                throw new KDBusinessException("", "未获取到当前指定的生产退料申请！");
            }

            if (returnDetail.Status.Equals(((int)BillStatusEnum.挂起).ToString(), StringComparison.OrdinalIgnoreCase)
                || returnDetail.Status.Equals(((int)BillStatusEnum.关闭).ToString(), StringComparison.OrdinalIgnoreCase))
            {
                throw new KDBusinessException("", $"单据编号：{returnDetail.BillNo} 的当前业务状态是 挂起 或者 关闭，不允许进行操作！");
            }

            var currEntityList = returnDetail.EntityList
                .Where(t => returnDetailEntryIdList.Contains(t.Id)).ToList();

            if (currEntityList == null || currEntityList.Count == 0)
            {
                throw new KDBusinessException("", "未获取到当前指定的生产退料申请源单信息行！");
            }

            var invalidEntityList = currEntityList
                .Where(t => string.IsNullOrWhiteSpace(t.CompleteType) || t.CompleteType.Equals("0")).ToList();

            if (invalidEntityList.Count > 0)
            {
                throw new KDBusinessException("",
                    $"当前指定的生产退料申请的明细信息数据行中，第{string.Join(",", invalidEntityList.Select(t => t.Seq))} 行 的 结束类型 不是 人工结束，不允许进行操作！");
            }
        }

        public override void BeginOperationTransaction(BeginOperationTransactionArgs e)
        {
            long returnDetailId = this.Option.GetVariableValue<long>("returnDetailId");
            List<long> returnDetailEntryIdList = this.Option.GetVariableValue<List<long>>("returnDetailEntryIdList");

            PRDReturnAppService service = new PRDReturnAppService(this.Context);
            service.UpdateEntryCompleteStatus(returnDetailId, returnDetailEntryIdList, OperateDirectionEnum.反向);
            service.UpdateHeadStatusByEntryStatus(new List<long> { returnDetailId });
        }
    }
}
