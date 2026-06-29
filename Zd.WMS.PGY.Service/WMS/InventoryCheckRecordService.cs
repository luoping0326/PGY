using Kingdee.BOS;
using Kingdee.BOS.App.Data;
using Kingdee.BOS.Core.DynamicForm;
using Kingdee.BOS.Orm.DataEntity;
using Kingdee.BOS.ServiceHelper;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Transactions;
using Zd.WMS.PGY.Core;
using Zd.WMS.PGY.Dto;
using Zd.WMS.PGY.Dto.WMS;
using Zd.WMS.PGY.Model.WMS;
using Zd.WMS.PGY.Service.Base;
using Zd.WMS.PGY.Util;

namespace Zd.WMS.PGY.Service.WMS
{
    /// <summary>
    /// 盘点记录服务
    /// </summary>
    public class InventoryCheckRecordService : BaseService
    {
        /// <summary>
        /// 构造函数
        /// </summary>
        /// <param name="context">上下文对象</param>
        public InventoryCheckRecordService(Context context) : base(context, FormConstants.WMS_InventoryCheck)
        {
        }

        /// <summary>
        /// 创建盘点记录
        /// </summary>
        /// <returns>盘点记录模型实例</returns>
        public virtual InventoryCheckRecord CreateInventoryCheckRecord()
        {
            // 根据表单元数据动态创建单据对象
            return new InventoryCheckRecord(new DynamicObject(this.BusinessInfo.GetDynamicObjectType()), this.Context);
        }

        /// <summary>
        /// 根据内码加载盘点记录
        /// </summary>
        /// <param name="pkId">主键内码</param>
        /// <returns>盘点记录模型实例，未找到时返回 null</returns>
        public virtual InventoryCheckRecord LoadById(long pkId)
        {
            if (pkId > 0)
            {
                // 调用基类方法加载单个单据
                DynamicObject dynamicObject = base.LoadSingle(pkId);
                if (dynamicObject != null)
                {
                    // 将动态对象转换为强类型模型
                    return new InventoryCheckRecord(dynamicObject, this.Context);
                }
            }

            return null;
        }

        /// <summary>
        /// 根据内码集合加载盘点记录列表
        /// </summary>
        /// <param name="pkIdList">主键内码集合</param>
        /// <returns>盘点记录模型列表</returns>
        public virtual List<InventoryCheckRecord> LoadByIdList(List<long> pkIdList)
        {
            if (pkIdList != null && pkIdList.Count > 0)
            {
                // 拼接过滤条件，批量查询单据
                DynamicObject[] dynamicObjectCollection = base.LoadByFilterString($"FID IN ({string.Join(",", pkIdList)})");
                if (dynamicObjectCollection != null && dynamicObjectCollection.Length > 0)
                {
                    // 批量转换为强类型模型
                    return InstanceHelper.BatchInstanceModel<InventoryCheckRecord>(dynamicObjectCollection, this.Context);
                }
            }

            return new List<InventoryCheckRecord>();
        }

        /// <summary>
        /// 新增盘点记录（含事务、保存、审核）
        /// </summary>
        /// <param name="input">盘点记录入参</param>
        /// <returns>操作结果</returns>
        public virtual HttpResult AddInventoryCheckRecordTransacation(InventoryCheckRecordInput input)
        {
            HttpResult httpResult = new HttpResult();

            try
            {
                DateTime now = DateTime.Now;
                // 创建盘点记录主单据对象
                InventoryCheckRecord record = this.CreateInventoryCheckRecord();

                // 设置单据头信息
                record.OrgId = input.OrgId;                                   // 组织
                record.Date = now;                                            // 业务日期
                record.CreateDate = now;                                      // 创建日期
                record.CreatorId = input.OperatorId;                          // 创建人
                record.DocumentStatus = DocumentStatusEnum.暂存;               // 单据状态：暂存

                // 遍历条码数据，填充条码明细
                if (input.BarcodeDataList != null && input.BarcodeDataList.Count > 0)
                {
                    foreach (BarcodeDataDto barcodeData in input.BarcodeDataList)
                    {
                        InventoryCheckRecordEntity entity = record.CreateInventoryCheckRecordEntity();
                        entity.IsBarcodeCheck = false;                        // 未扫码盘点
                        entity.BarCodeMaterialId = barcodeData.MaterialId;    // 物料
                        entity.BarCodeUnitId = barcodeData.UnitId;            // 单位
                        entity.BarCodeLotText = barcodeData.LotText;          // 批号
                        entity.BarCodeStockId = barcodeData.StockId;          // 仓库
                        entity.BarCodeStockLocId = barcodeData.StockLocId;    // 库位
                        entity.BarCodeAuxPropId = barcodeData.AuxPropId;      // 辅助属性
                        entity.Qty = barcodeData.Qty;                         // 实盘数量
                        entity.OldQty = barcodeData.Qty;                      // 账存数量（初始与实盘一致）
                        if (barcodeData.StockCountInputEntryId > 0)
                        {
                            entity.STKStockCountInputEntryId = barcodeData.StockCountInputEntryId;  // ERP盘点作业分录内码
                        }
                        record.InventoryCheckRecordEntityList.Add(entity);
                    }
                }

                // 切换上下文用户为操作人
                if (input.OperatorId > 0)
                {
                    this.Context.UserId = input.OperatorId;
                }

                // 开启数据库事务
                using (KDTransactionScope transactionScope = new KDTransactionScope(TransactionScopeOption.Required))
                {
                    // 保存单据
                    IOperationResult operationResult = base.Save(record.DynamicObject);
                    if (!(operationResult != null && operationResult.OperateResult()))
                    {
                        throw new ValidateException(operationResult == null ? "新增盘点记录失败" : operationResult.ErrorMessage());
                    }

                    // 获取新单据内码
                    long pkId = operationResult.SuccessDataEnity.FirstOrDefault().GetPropertyValue<long>("ID");

                    // 审核单据
                    if (pkId > 0)
                    {
                        IOperationResult auditResult = base.Audit(pkId);
                        if (!(auditResult != null && auditResult.OperateResult()))
                        {
                            throw new ValidateException(auditResult == null ? "审核盘点记录失败" : auditResult.ErrorMessage());
                        }
                    }

                    // 提交事务
                    transactionScope.Complete();
                }

                httpResult.success = true;
                httpResult.message = "保存成功";
            }
            catch (ValidateException ex)
            {
                // 业务校验异常，返回友好提示
                httpResult.success = false;
                httpResult.message = ex.Message;
            }
            catch (Exception ex)
            {
                // 系统异常，返回详细错误信息
                httpResult.success = false;
                httpResult.message = ex.Message + ex.StackTrace;
            }

            return httpResult;
        }
    }
}
