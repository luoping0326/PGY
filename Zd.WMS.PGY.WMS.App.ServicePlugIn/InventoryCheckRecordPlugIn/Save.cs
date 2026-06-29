using Kingdee.BOS;
using Kingdee.BOS.App.Data;
using Kingdee.BOS.Core;
using Kingdee.BOS.Core.Bill;
using Kingdee.BOS.Core.DependencyRules;
using Kingdee.BOS.Core.DynamicForm;
using Kingdee.BOS.Core.DynamicForm.PlugIn.Args;
using Kingdee.BOS.Core.DynamicForm.PlugIn;
using Kingdee.BOS.Orm.DataEntity;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using Zd.WMS.PGY.Core;
using Zd.WMS.PGY.Model.WMS;
using Zd.WMS.PGY.Service.Base;
using Zd.WMS.PGY.Util;
using Kingdee.BOS.App;

namespace Zd.WMS.PGY.WMS.App.ServicePlugIn.InventoryCheckRecordPlugIn
{
    [Description("物料盘点记录 保存插件")]
    public class Save : AbstractOperationServicePlugIn
    {
        /// <summary>
        /// 获取所有字段属性（确保保存时字段值不丢失）
        /// </summary>
        public override void OnPreparePropertys(PreparePropertysEventArgs e)
        {
            ElementsHelper.OnPreparePropertysGetAllElementsKey(this.BusinessInfo, e);
        }

        /// <summary>
        /// 事务开始前，将条码明细按物料/单位/批号/仓库/作业分录等维度汇总，生成物料明细
        /// </summary>
        public override void BeginOperationTransaction(BeginOperationTransactionArgs e)
        {
            foreach (DynamicObject entity in e.DataEntitys)
            {
                InventoryCheckRecord inventoryCheckRecord = new InventoryCheckRecord(entity, this.Context);

                // 有条码数据时，汇总生成物料明细行
                if (inventoryCheckRecord.InventoryCheckRecordEntityList != null && inventoryCheckRecord.InventoryCheckRecordEntityList.Count() > 0)
                {
                    // 按物料、单位、批号、仓库、库位、辅助属性、货主、保管者、作业分录分组汇总
                    var grouped = from p in inventoryCheckRecord.InventoryCheckRecordEntityList
                                  group p by new
                                  {
                                      p.BarCodeMaterialId,
                                      p.BarCodeUnitId,
                                      p.BarCodeLotText,
                                      p.BarCodeStockId,
                                      p.BarCodeStockLocId,
                                      p.BarCodeAuxPropId,
                                      p.BarCodeOwnerTypeId,
                                      p.BarCodeOwnerId,
                                      p.BarCodeKeeperTypeId,
                                      p.BarCodeKeeperId,
                                      p.STKStockCountInputEntryId
                                  } into g
                                  select new
                                  {
                                      Key = g.Key,
                                      SumQty = g.Sum(p => p.Qty),  // 汇总实盘数量
                                  };

                    // 遍历分组结果，生成物料明细
                    foreach (var item in grouped)
                    {
                        InventoryCheckRecordMaterialEntity materialEntity = inventoryCheckRecord.CreateInventoryCheckRecordMaterialEntity();
                        materialEntity.IsMaterialCheck = false;
                        materialEntity.MaterialId = item.Key.BarCodeMaterialId;
                        materialEntity.UnitId = item.Key.BarCodeUnitId;
                        materialEntity.LotText = item.Key.BarCodeLotText;
                        materialEntity.StockId = item.Key.BarCodeStockId;
                        materialEntity.StockLocId = item.Key.BarCodeStockLocId;
                        materialEntity.AuxPropId = item.Key.BarCodeAuxPropId;
                        materialEntity.OwnerTypeId = item.Key.BarCodeOwnerTypeId;
                        materialEntity.OwnerId = item.Key.BarCodeOwnerId;
                        materialEntity.KeeperTypeId = item.Key.BarCodeKeeperTypeId;
                        materialEntity.KeeperId = item.Key.BarCodeKeeperId;
                        materialEntity.STKStockCountInputEntryId = item.Key.STKStockCountInputEntryId;  // ERP盘点作业分录内码
                        materialEntity.GeneralCheckQty = item.SumQty;  // 汇总后的盘点数量

                        inventoryCheckRecord.InventoryCheckRecordMaterialEntityList.Add(materialEntity);
                    }
                }
            }
        }

        /// <summary>
        /// 事务结束后，按盘点作业分录内码匹配，反写ERP盘点作业的盘点数量
        /// </summary>
        public override void EndOperationTransaction(EndOperationTransactionArgs e)
        {
            foreach (DynamicObject dynamicObject in e.DataEntitys)
            {
                // 获取当前盘点记录模型
                InventoryCheckRecord inventoryCheckRecord = new InventoryCheckRecord(dynamicObject, this.Context);

                // 汇总每条物料分录的实盘数量，按盘点作业分录内码分组
                var entryQtyMap = inventoryCheckRecord.InventoryCheckRecordMaterialEntityList
                    .Where(p => p.STKStockCountInputEntryId > 0 && p.GeneralCheckQty > 0)
                    .GroupBy(p => p.STKStockCountInputEntryId)
                    .ToDictionary(g => g.Key, g => g.Sum(p => p.GeneralCheckQty));

                if (entryQtyMap.Count == 0)
                {
                    // 无关联的盘点作业分录，跳过反写
                    continue;
                }

                // 查询盘点作业分录表，获取这些分录所属的单据头内码（支持跨单据）
                string entryIdCsv = string.Join(",", entryQtyMap.Keys);
                string sql = $@"/*dialect*/SELECT DISTINCT FID FROM T_STK_STKCOUNTINPUTENTRY WHERE FENTRYID IN ({entryIdCsv})";
                DynamicObjectCollection headerIdResults = DBUtils.ExecuteDynamicObject(this.Context, sql);

                if (headerIdResults == null || headerIdResults.Count == 0)
                {
                    continue;
                }

                foreach (var headerResult in headerIdResults)
                {
                    long headerId = headerResult.GetPropertyValue<long>("FID");

                    // 加载ERP盘点作业单据
                    BaseService stockCountInputService = new BaseService(this.Context, FormConstants.STK_StockCountInput);
                    DynamicObject stockCountInputDo = stockCountInputService.LoadSingle(headerId);

                    if (stockCountInputDo == null)
                    {
                        continue;
                    }

                    // 创建BillView以使用字段更新服务（触发值更新、合法性校验等）
                    IBillView targetBillView = BillViewHelper.CreateBillView(this.Context, FormConstants.STK_StockCountInput);
                    targetBillView.Model.DataObject = stockCountInputDo;

                    // 获取盘点作业的物料明细集合
                    DynamicObjectCollection entryDatas = (DynamicObjectCollection)targetBillView.Model.DataObject["StkCountInputEntry"];

                    if (entryDatas == null || entryDatas.Count == 0)
                    {
                        continue;
                    }

                    // 倒序遍历分录，通过分录内码匹配并更新盘点数量
                    for (int i = entryDatas.Count - 1; i >= 0; i--)
                    {
                        DynamicObject entryDataItem = entryDatas[i];

                        // 获取盘点作业分录内码（对应 T_STK_STKCOUNTINPUTENTRY.FENTRYID）
                        long entryRowId = entryDataItem.GetPropertyValue<long>("ID");

                        // 在映射字典中查找是否有对应的实盘数量
                        if (!entryQtyMap.TryGetValue(entryRowId, out decimal generalCheckQty))
                        {
                            continue;
                        }

                        // 获取盘点作业分录当前的盘点数量
                        decimal currentCountQty = entryDataItem.GetPropertyValue<decimal>("CountQty");

                        // 更新盘点数量 = 原数量 + 实盘数量（累加式反写，支持多次扫码）
                        targetBillView.Model.SetValue("FCountQty", currentCountQty + generalCheckQty, i);
                        targetBillView.InvokeFieldUpdateService("FCountQty", i);
                        targetBillView.RuleContainer.RaiseDataChanged("FCountQty", entryDataItem, new BOSActionExecuteContext(targetBillView));
                    }

                    // 保存盘点作业（仅保存数据，不触发工作流变更）
                    stockCountInputService.SaveDataOnly(targetBillView.Model.DataObject);
                }
            }
        }
    }
}
