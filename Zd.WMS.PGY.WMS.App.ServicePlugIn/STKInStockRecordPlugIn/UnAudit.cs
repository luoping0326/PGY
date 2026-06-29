using Kingdee.BOS;
using Kingdee.BOS.App.Data;
using Kingdee.BOS.Core;
using Kingdee.BOS.Core.Bill;
using Kingdee.BOS.Core.DependencyRules;
using Kingdee.BOS.Core.DynamicForm;
using Kingdee.BOS.Core.DynamicForm.PlugIn;
using Kingdee.BOS.Core.DynamicForm.PlugIn.Args;
using Kingdee.BOS.Core.Validation;
using Kingdee.BOS.Orm.DataEntity;
using Kingdee.BOS.Util;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using Zd.WMS.PGY.Core;
using Zd.WMS.PGY.Dto;
using Zd.WMS.PGY.Dto.WMS;
using Zd.WMS.PGY.Model.WMS;
using Zd.WMS.PGY.Service.Base;
using Zd.WMS.PGY.Service.WMS;
using Zd.WMS.PGY.Util;

namespace Zd.WMS.PGY.WMS.App.ServicePlugIn.STKInStockRecordPlugIn
{
    [HotUpdate]
    [Description("采购入库记录 反审核插件")]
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
        /// 执行操作事务前校验已生成ERP单据则禁止反审核
        /// </summary>
        /// <param name="e">执行操作事务前事件参数</param>
        public override void BeforeExecuteOperationTransaction(BeforeExecuteOperationTransaction e)
        {
            foreach (ExtendedDataEntity extendedDataEntity in e.SelectedRows)
            {
                STKInStockRecord stkInStockRecord = new STKInStockRecord(extendedDataEntity.DataEntity, this.Context);

                if (stkInStockRecord == null || stkInStockRecord.STKInStockRecordEntityList.Count() == 0)
                {
                    List<long> targetIdList = stkInStockRecord.STKInStockRecordEntityList.Where(p => p.ERPTargetBillId > 0).Select(p => p.ERPTargetBillId).Distinct().ToList();

                    if (targetIdList != null && targetIdList.Count > 0)
                    {
                        string sql = $@"/*dialect*/SELECT COUNT(1) from t_STK_InStock WHERE  ERPTargetBillId IN ({string.Join(",", targetIdList)})";

                        int count = DBUtils.ExecuteScalar<int>(this.Context, sql, 0);

                        if (count > 0)
                        {
                            this.OperationResult.ValidationErrors.Add(new ValidationErrorInfo("", "1", 0, 0, "0", $"单据编号为 {stkInStockRecord.BillNo} 的记录已生成ERP单据，不能反审核！", "失败", ErrorLevel.Error));
                        }
                    }
                }
            }

            if (this.OperationResult.ValidationErrors.Count() > 0)
            {
                e.Cancel = true;
            }
        }

        /// <summary>
        /// 结束操作事务，清除目标单信息
        /// </summary>
        /// <param name="e">结束操作事务事件参数</param>
        public override void EndOperationTransaction(EndOperationTransactionArgs e)
        {
            List<STKInStockRecord> recordList = e.DataEntitys.Select(p => new STKInStockRecord(p, this.Context)).ToList();

            if (recordList != null && recordList.Count > 0)
            {
                foreach (STKInStockRecord record in recordList)
                {
                    if (record.STKInStockRecordEntityList != null && record.STKInStockRecordEntityList.Count > 0)
                    {
                        foreach (STKInStockRecordEntity entity in record.STKInStockRecordEntityList)
                        {
                            entity.ERPTargetBillId = 0;
                            entity.ERPTargetBillNo = string.Empty;
                            entity.ERPTargetBillType = string.Empty;
                            entity.ERPTargetEntryId = 0;
                        }
                    }
                }
            }
        }
    }
}
