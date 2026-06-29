using Kingdee.BOS;
using Kingdee.BOS.App.Data;
using Kingdee.BOS.Core.DynamicForm;
using Kingdee.BOS.Orm.DataEntity;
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
    /// 采购退料记录（WMS）
    /// </summary>

    public class PURMRBRecordService : BaseService
    {

        /// <summary>
        /// 构造函数
        /// </summary>
        /// <param name="context">上下文对象</param>
        public PURMRBRecordService(Context context) : base(context, FormConstants.WMS_PURMRBRecord)
        {
        }
        /// <summary>
        /// 创建PURMRBRecord
        /// </summary>
        /// <returns></returns>
        public virtual PURMRBRecord CreatePURMRBRecord()
        {
            return new PURMRBRecord(new DynamicObject(this.BusinessInfo.GetDynamicObjectType()), this.Context);
        }
        /// <summary>
        /// 加载ById
        /// </summary>
        /// <param name="pkId">主键内码</param>
        /// <returns></returns>
        public virtual PURMRBRecord LoadById(long pkId)
        {
            if (pkId > 0)
            {
                DynamicObject dynamicObject = base.LoadSingle(pkId);

                if (dynamicObject != null)
                {
                    return new PURMRBRecord(dynamicObject, this.Context);
                }
            }

            return null;
        }

        /// <summary>
        /// 加载ByIdList
        /// </summary>
        /// <param name="pkIdList">pkIdList</param>
        /// <returns></returns>
        public virtual List<PURMRBRecord> LoadByIdList(List<long> pkIdList)
        {
            if (pkIdList != null && pkIdList.Count > 0)
            {
                DynamicObject[] dynamicObjectCollection = base.LoadByFilterString($"FID IN ({string.Join(",", pkIdList)})");

                if (dynamicObjectCollection != null && dynamicObjectCollection.Length > 0)
                {
                    return InstanceHelper.BatchInstanceModel<PURMRBRecord>(dynamicObjectCollection, this.Context);
                }
            }

            return new List<PURMRBRecord>();
        }

        /// <summary>
        /// 新增采购退料记录
        /// </summary>
        /// <param name="input"></param>
        /// <returns></returns>
        public virtual HttpResult AddPURMRBRecordTransacation(PURMRBRecordInput input)
        {
            HttpResult httpResult = new HttpResult();

            if (input == null)
            {
                throw new ValidateException("采购退料信息不能为空！");
            }

            if (!(input.OrgId > 0))
            {
                throw new ValidateException("业务组织信息不能为空！");
            }

            if (!(input.OperatorId > 0))
            {
                throw new ValidateException("操作用户信息不能为空！");
            }

            if (!(input.BarcodeDataList != null && input.BarcodeDataList.Count > 0))
            {
                throw new ValidateException("扫描条码信息不能为空！");
            }

            using (KDTransactionScope transactionScope = new KDTransactionScope(TransactionScopeOption.Required))
            {
                try
                {
                    DateTime dateTime = DateTime.Now;

                    PURMRBRecord record = this.CreatePURMRBRecord();

                    record.Date = dateTime;
                    record.OrgId = input.OrgId;

                    record.CreateDate = dateTime;
                    record.CreatorId = input.OperatorId;
                    record.DocumentStatus = DocumentStatusEnum.暂存;

                    record.OperateTime = dateTime;
                    record.OperatorId = input.OperatorId;

                    record.PURMRBRecordEntityList.Clear();

                    record = this.AddPURMRBRecordEntityList(record, input.BarcodeDataList);

                    if (input.OperatorId > 0)
                    {
                        this.Context.UserId = input.OperatorId;
                    }
                    PURMRBRecordService service = new PURMRBRecordService(this.Context);
                    //新增采购退料记录
                    IOperationResult operationResult = service.Save(record.DynamicObject);

                    if (!(operationResult != null && operationResult.OperateResult()))
                    {
                        throw new ValidateException(operationResult == null ? "新增采购退料记录失败！" : operationResult.ErrorMessage());
                    }

                    long pkId = operationResult.SuccessDataEnity.FirstOrDefault().GetPropertyValue<long>("ID");

                    if (!(pkId > 0))
                    {
                        throw new ValidateException("新增采购退料记录失败！");
                    }

                    httpResult.data = pkId;

                    transactionScope.Complete();

                    httpResult.success = true;
                }
                catch (ValidateException ex)
                {
                    throw ex;
                }
                catch (Exception ex)
                {
                    throw ex;
                }
                finally
                {
                    transactionScope.Dispose();
                }
            }

            return httpResult;
        }

        /// <summary>
        /// 新增采购退料记录->明细信息集合
        /// </summary>
        /// <param name="record"></param>
        /// <param name="barcodeDataList"></param>
        /// <returns></returns>
        private PURMRBRecord AddPURMRBRecordEntityList(PURMRBRecord record, List<PURMRBBarcodeDataDto> barcodeDataList)
        {
            if (record != null && barcodeDataList != null && barcodeDataList.Count > 0)
            {
                foreach (PURMRBBarcodeDataDto barcodeData in barcodeDataList)
                {
                    //生成行数据
                    PURMRBRecordEntity entity = record.CreatePURMRBRecordEntity();

                    entity.Seq = (record.PURMRBRecordEntityList.Count > 0 ? record.PURMRBRecordEntityList.Max(p => p.Seq) : 0) + 1;
                    entity.BarcodeId = barcodeData.BarcodeId;
                    entity.MaterialId = barcodeData.MaterialId;
                    entity.UnitId = barcodeData.UnitId;
                    entity.LotText = barcodeData.LotText;
                    entity.IsChecked = false;
                    entity.InStockId = barcodeData.InStockId;
                    entity.InStockLocId = barcodeData.InStockLocId;
                    entity.Qty = barcodeData.Qty;
                    entity.KeeperId = barcodeData.KeeperId;
                    entity.KeeperTypeId = barcodeData.KeeperTypeId;
                    entity.ERPSourceBillType = barcodeData.SourceBillType;
                    entity.ERPSourceBillId = barcodeData.SourceBillId;
                    entity.ERPSourceEntryId = barcodeData.SourceEntryId;
                    entity.ERPSourceBillNo = barcodeData.SourceBillNo;

                    record.PURMRBRecordEntityList.Add(entity);
                }
            }

            return record;
        }

    }
}
