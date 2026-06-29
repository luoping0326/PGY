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

    public class PRDFeedMtrlRecordService : BaseService
    {

        /// <summary>
        /// 构造函数
        /// </summary>
        /// <param name="context">上下文对象</param>
        public PRDFeedMtrlRecordService(Context context) : base(context, FormConstants.WMS_PRDFeedMtrlRecord) { }

        public virtual PRDFeedMtrlRecord CreatePRDFeedMtrlRecord()
        {
            return new PRDFeedMtrlRecord(new DynamicObject(this.BusinessInfo.GetDynamicObjectType()), this.Context);
        }

        /// <summary>
        /// 加载ById
        /// </summary>
        /// <param name="pkId">主键内码</param>
        /// <returns></returns>
        public virtual PRDFeedMtrlRecord LoadById(long pkId)
        {
            if (pkId > 0)
            {
                DynamicObject dynamicObject = base.LoadSingle(pkId);
                if (dynamicObject != null)
                {
                    return new PRDFeedMtrlRecord(dynamicObject, this.Context);
                }
            }
            return null;
        }

        /// <summary>
        /// 加载ByIdList
        /// </summary>
        /// <param name="pkIdList">pkIdList</param>
        /// <returns></returns>
        public virtual List<PRDFeedMtrlRecord> LoadByIdList(List<long> pkIdList)
        {
            if (pkIdList != null && pkIdList.Count > 0)
            {
                DynamicObject[] dynamicObjectCollection = base.LoadByFilterString($"FID IN ({string.Join(",", pkIdList)})");
                if (dynamicObjectCollection != null && dynamicObjectCollection.Length > 0)
                {
                    return InstanceHelper.BatchInstanceModel<PRDFeedMtrlRecord>(dynamicObjectCollection, this.Context);
                }
            }
            return new List<PRDFeedMtrlRecord>();
        }

        /// <summary>
        /// 转换ToOutputDto
        /// </summary>
        /// <param name="record">record</param>
        /// <returns></returns>
        public virtual PRDFeedMtrlRecordOutput ConvertToOutputDto(PRDFeedMtrlRecord record)
        {
            if (record == null)
            {
                return null;
            }
            return new PRDFeedMtrlRecordOutput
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
        /// 添加PRDFeedMtrlRecordTransacation
        /// </summary>
        /// <param name="input">input</param>
        /// <returns></returns>
        public virtual HttpResult AddPRDFeedMtrlRecordTransacation(PRDFeedMtrlRecordInput input)
        {
            HttpResult httpResult = new HttpResult();

            if (input == null)
            {
                throw new ValidateException("生产补料信息不能为空！");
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
                    PRDFeedMtrlRecord record = this.CreatePRDFeedMtrlRecord();

                    record.Date = dateTime;
                    record.OrgId = input.OrgId;
                    record.CreateDate = dateTime;
                    record.CreatorId = input.OperatorId;
                    record.DocumentStatus = DocumentStatusEnum.暂存;
                    record.OperateTime = dateTime;
                    record.OperatorId = input.OperatorId;
                    record.PRDFeedMtrlRecordEntityList.Clear();

                    record = this.AddPRDFeedMtrlRecordEntityList(record, input.BarcodeDataList);

                    if (input.OperatorId > 0)
                    {
                        this.Context.UserId = input.OperatorId;
                    }

                    IOperationResult operationResult = base.Save(record.DynamicObject);

                    if (!(operationResult != null && operationResult.OperateResult()))
                    {
                        throw new ValidateException(operationResult == null ? "新增生产补料记录失败！" : operationResult.ErrorMessage());
                    }

                    long pkId = operationResult.SuccessDataEnity.FirstOrDefault().GetPropertyValue<long>("ID");
                    if (!(pkId > 0))
                    {
                        throw new ValidateException("新增生产补料记录失败！");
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
        /// 添加PRDFeedMtrlRecordEntityList
        /// </summary>
        /// <param name="record">record</param>
        /// <param name="barcodeDataList">barcodeDataList</param>
        /// <returns></returns>
        private PRDFeedMtrlRecord AddPRDFeedMtrlRecordEntityList(PRDFeedMtrlRecord record, List<PRDFeedMtrlRecordBarcodeDataDto> barcodeDataList)
        {
            if (record != null && barcodeDataList != null && barcodeDataList.Count > 0)
            {
                foreach (PRDFeedMtrlRecordBarcodeDataDto barcodeData in barcodeDataList)
                {
                    PRDFeedMtrlRecordEntity entity = record.CreatePRDFeedMtrlRecordEntity();
                    entity.Seq = (record.PRDFeedMtrlRecordEntityList.Count > 0 ? record.PRDFeedMtrlRecordEntityList.Max(p => p.Seq) : 0) + 1;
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

                    record.PRDFeedMtrlRecordEntityList.Add(entity);
                }
            }
            return record;
        }
    }
}
