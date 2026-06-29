using Kingdee.BOS;
using Kingdee.BOS.App.Data;
using Kingdee.BOS.Core.DynamicForm;
using Kingdee.BOS.Orm.DataEntity;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Transactions;
using Zd.WMS.PGY.Core;
using Zd.WMS.PGY.Dto;
using Zd.WMS.PGY.Dto.PTM;
using Zd.WMS.PGY.Dto.WMS;
using Zd.WMS.PGY.Model.WMS;
using Zd.WMS.PGY.Service.Base;
using Zd.WMS.PGY.Util;

namespace Zd.WMS.PGY.Service.WMS
{

    public class PRDReturnMtrlRecordService : BaseService
    {

        /// <summary>
        /// 构造函数
        /// </summary>
        /// <param name="context">上下文对象</param>
        public PRDReturnMtrlRecordService(Context context) : base(context, FormConstants.WMS_PRDReturnMtrlRecord) { }

        public virtual PRDReturnMtrlRecord CreatePRDReturnMtrlRecord()
        {
            return new PRDReturnMtrlRecord(new DynamicObject(this.BusinessInfo.GetDynamicObjectType()), this.Context);
        }

        /// <summary>
        /// 加载ById
        /// </summary>
        /// <param name="pkId">主键内码</param>
        /// <returns></returns>
        public virtual PRDReturnMtrlRecord LoadById(long pkId)
        {
            if (pkId > 0)
            {
                DynamicObject dynamicObject = base.LoadSingle(pkId);
                if (dynamicObject != null)
                {
                    return new PRDReturnMtrlRecord(dynamicObject, this.Context);
                }
            }
            return null;
        }

        /// <summary>
        /// 加载ByIdList
        /// </summary>
        /// <param name="pkIdList">pkIdList</param>
        /// <returns></returns>
        public virtual List<PRDReturnMtrlRecord> LoadByIdList(List<long> pkIdList)
        {
            if (pkIdList != null && pkIdList.Count > 0)
            {
                DynamicObject[] dynamicObjectCollection = base.LoadByFilterString($"FID IN ({string.Join(",", pkIdList)})");
                if (dynamicObjectCollection != null && dynamicObjectCollection.Length > 0)
                {
                    return InstanceHelper.BatchInstanceModel<PRDReturnMtrlRecord>(dynamicObjectCollection, this.Context);
                }
            }
            return new List<PRDReturnMtrlRecord>();
        }

        /// <summary>
        /// 转换ToOutputDto
        /// </summary>
        /// <param name="record">record</param>
        /// <returns></returns>
        public virtual PRDReturnMtrlRecordOutput ConvertToOutputDto(PRDReturnMtrlRecord record)
        {
            if (record == null)
            {
                return null;
            }
            return new PRDReturnMtrlRecordOutput
            {
                Date = record.Date,
                OrgId = record.OrgId,
                DocumentStatus = record.DocumentStatus,
                OperateTime = record.OperateTime,
                OperatorId = record.OperatorId,
                OperatorNumber = record.OperatorNumber,
                OperatorName = record.OperatorName
            };
        }

        /// <summary>
        /// 添加PRDReturnMtrlRecordTransacation
        /// </summary>
        /// <param name="input">input</param>
        /// <returns></returns>
        public virtual HttpResult AddPRDReturnMtrlRecordTransacation(PRDReturnMtrlRecordInput input)
        {
            HttpResult httpResult = new HttpResult();

            if (input == null)
            {
                throw new ValidateException("生产退料信息不能为空！");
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
                    PRDReturnMtrlRecord record = this.CreatePRDReturnMtrlRecord();

                    record.Date = dateTime;
                    record.OrgId = input.OrgId;
                    record.CreateDate = dateTime;
                    record.CreatorId = input.OperatorId;
                    record.DocumentStatus = DocumentStatusEnum.暂存;
                    record.OperateTime = dateTime;
                    record.OperatorId = input.OperatorId;
                    record.PRDReturnMtrlRecordEntityList.Clear();

                    record = this.AddPRDReturnMtrlRecordEntityList(record, input.BarcodeDataList);

                    if (input.OperatorId > 0)
                    {
                        this.Context.UserId = input.OperatorId;
                    }

                    IOperationResult operationResult = base.Save(record.DynamicObject);

                    if (!(operationResult != null && operationResult.OperateResult()))
                    {
                        throw new ValidateException(operationResult == null ? "新增生产退料记录失败！" : operationResult.ErrorMessage());
                    }

                    long pkId = operationResult.SuccessDataEnity.FirstOrDefault().GetPropertyValue<long>("ID");
                    if (!(pkId > 0))
                    {
                        throw new ValidateException("新增生产退料记录失败！");
                    }

                    httpResult.data = pkId;
                    transactionScope.Complete();
                    httpResult.success = true;
                }
                catch (ValidateException ex) { throw ex; }
                catch (Exception ex) { throw ex; }
                finally { transactionScope.Dispose(); }
            }
            return httpResult;
        }

        /// <summary>
        /// 添加PRDReturnMtrlRecordEntityList
        /// </summary>
        /// <param name="record">record</param>
        /// <param name="barcodeDataList">barcodeDataList</param>
        /// <returns></returns>
        private PRDReturnMtrlRecord AddPRDReturnMtrlRecordEntityList(PRDReturnMtrlRecord record, List<PRDReturnMtrlRecordBarcodeDataDto> barcodeDataList)
        {
            if (record != null && barcodeDataList != null && barcodeDataList.Count > 0)
            {
                foreach (PRDReturnMtrlRecordBarcodeDataDto barcodeData in barcodeDataList)
                {
                    PRDReturnMtrlRecordEntity entity = record.CreatePRDReturnMtrlRecordEntity();
                    entity.Seq = (record.PRDReturnMtrlRecordEntityList.Count > 0 ? record.PRDReturnMtrlRecordEntityList.Max(p => p.Seq) : 0) + 1;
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
                    entity.ERPSourceBillNo = barcodeData.SourceBillNo;
                    entity.ERPSourceBillId = barcodeData.SourceBillId;
                    entity.ERPSourceEntryId = barcodeData.SourceEntryId;

                    record.PRDReturnMtrlRecordEntityList.Add(entity);
                }
            }
            return record;
        }
    }
}
