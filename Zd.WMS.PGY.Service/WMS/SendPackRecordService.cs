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
    public class SendPackRecordService : BaseService
    {
        public SendPackRecordService(Context context) : base(context, FormConstants.WMS_SendPackRecord)
        {
        }

        public virtual SendPackRecord CreateSendPackRecord()
        {
            return new SendPackRecord(new DynamicObject(this.BusinessInfo.GetDynamicObjectType()), this.Context);
        }

        public virtual SendPackRecord LoadById(long pkId)
        {
            if (pkId > 0)
            {
                DynamicObject dynamicObject = base.LoadSingle(pkId);
                if (dynamicObject != null)
                {
                    return new SendPackRecord(dynamicObject, this.Context);
                }
            }
            return null;
        }

        public virtual List<SendPackRecord> LoadByIdList(List<long> pkIdList)
        {
            if (pkIdList != null && pkIdList.Count > 0)
            {
                DynamicObject[] dynamicObjectCollection = base.LoadByFilterString($"FID IN ({string.Join(",", pkIdList)})");
                if (dynamicObjectCollection != null && dynamicObjectCollection.Length > 0)
                {
                    return InstanceHelper.BatchInstanceModel<SendPackRecord>(dynamicObjectCollection, this.Context);
                }
            }
            return new List<SendPackRecord>();
        }

        public virtual HttpResult AddSendPackRecordTransaction(SendPackRecordInput input)
        {
            HttpResult httpResult = new HttpResult();
            if (input == null) throw new ValidateException("发货包装记录信息不能为空！");
            if (!(input.OrgId > 0)) throw new ValidateException("业务组织信息不能为空！");
            if (!(input.BarcodeDataList != null && input.BarcodeDataList.Count > 0)) throw new ValidateException("扫描条码信息不能为空！");

            using (KDTransactionScope transactionScope = new KDTransactionScope(TransactionScopeOption.Required))
            {
                try
                {
                    DateTime dateTime = DateTime.Now;
                    SendPackRecord record = this.CreateSendPackRecord();
                    record.Date = dateTime;
                    record.OrgId = input.OrgId;
                    record.CreateDate = dateTime;
                    record.CreatorId = input.OperatorId;
                    record.DocumentStatus = DocumentStatusEnum.暂存;
                    record.SendPackRecordEntityList.Clear();
                    record = this.AddSendPackRecordEntityList(record, input.BarcodeDataList);
                    if (input.OperatorId > 0) this.Context.UserId = input.OperatorId;
                    IOperationResult operationResult = new SendPackRecordService(this.Context).Save(record.DynamicObject);
                    if (!(operationResult != null && operationResult.OperateResult()))
                        throw new ValidateException(operationResult == null ? "新增发货包装记录失败！" : operationResult.ErrorMessage());
                    long pkId = operationResult.SuccessDataEnity.FirstOrDefault().GetPropertyValue<long>("ID");
                    if (!(pkId > 0)) throw new ValidateException("新增发货包装记录失败！");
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

        private SendPackRecord AddSendPackRecordEntityList(SendPackRecord record, List<SendPackRecordBarcodeDataDto> barcodeDataList)
        {
            if (record != null && barcodeDataList != null && barcodeDataList.Count > 0)
            {
                foreach (SendPackRecordBarcodeDataDto barcodeData in barcodeDataList)
                {
                    SendPackRecordEntity entity = record.CreateSendPackRecordEntity();
                    entity.Seq = (record.SendPackRecordEntityList.Count > 0 ? record.SendPackRecordEntityList.Max(p => p.Seq) : 0) + 1;
                    entity.BARCODEID = (int)barcodeData.BarcodeId;
                    entity.MATERIALID = (int)barcodeData.MaterialId;
                    entity.UNITID = (int)barcodeData.UnitId;
                    entity.QTY = barcodeData.Qty;
                    entity.LOTTEXT = barcodeData.LotText;
                    record.SendPackRecordEntityList.Add(entity);
                }
            }
            return record;
        }
    }
}
