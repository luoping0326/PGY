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
    public class ArrPackRecordService : BaseService
    {
        public ArrPackRecordService(Context context) : base(context, FormConstants.WMS_ArrPackRecord)
        {
        }

        public virtual ArrPackRecord CreateArrPackRecord()
        {
            return new ArrPackRecord(new DynamicObject(this.BusinessInfo.GetDynamicObjectType()), this.Context);
        }

        public virtual ArrPackRecord LoadById(long pkId)
        {
            if (pkId > 0)
            {
                DynamicObject dynamicObject = base.LoadSingle(pkId);
                if (dynamicObject != null)
                {
                    return new ArrPackRecord(dynamicObject, this.Context);
                }
            }
            return null;
        }

        public virtual List<ArrPackRecord> LoadByIdList(List<long> pkIdList)
        {
            if (pkIdList != null && pkIdList.Count > 0)
            {
                DynamicObject[] dynamicObjectCollection = base.LoadByFilterString($"FID IN ({string.Join(",", pkIdList)})");
                if (dynamicObjectCollection != null && dynamicObjectCollection.Length > 0)
                {
                    return InstanceHelper.BatchInstanceModel<ArrPackRecord>(dynamicObjectCollection, this.Context);
                }
            }
            return new List<ArrPackRecord>();
        }

        public virtual HttpResult AddArrPackRecordTransaction(ArrPackRecordInput input)
        {
            HttpResult httpResult = new HttpResult();
            if (input == null) throw new ValidateException("到货包装记录信息不能为空！");
            if (!(input.OrgId > 0)) throw new ValidateException("业务组织信息不能为空！");
            if (!(input.BarcodeDataList != null && input.BarcodeDataList.Count > 0)) throw new ValidateException("扫描条码信息不能为空！");

            using (KDTransactionScope transactionScope = new KDTransactionScope(TransactionScopeOption.Required))
            {
                try
                {
                    DateTime dateTime = DateTime.Now;
                    ArrPackRecord record = this.CreateArrPackRecord();
                    record.Date = dateTime;
                    record.OrgId = input.OrgId;
                    record.CreateDate = dateTime;
                    record.CreatorId = input.OperatorId;
                    record.DocumentStatus = DocumentStatusEnum.暂存;
                    record.ArrPackRecordEntityList.Clear();
                    record = this.AddArrPackRecordEntityList(record, input.BarcodeDataList);
                    if (input.OperatorId > 0) this.Context.UserId = input.OperatorId;
                    IOperationResult operationResult = new ArrPackRecordService(this.Context).Save(record.DynamicObject);
                    if (!(operationResult != null && operationResult.OperateResult()))
                        throw new ValidateException(operationResult == null ? "新增到货包装记录失败！" : operationResult.ErrorMessage());
                    long pkId = operationResult.SuccessDataEnity.FirstOrDefault().GetPropertyValue<long>("ID");
                    if (!(pkId > 0)) throw new ValidateException("新增到货包装记录失败！");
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

        private ArrPackRecord AddArrPackRecordEntityList(ArrPackRecord record, List<ArrPackRecordBarcodeDataDto> barcodeDataList)
        {
            if (record != null && barcodeDataList != null && barcodeDataList.Count > 0)
            {
                foreach (ArrPackRecordBarcodeDataDto barcodeData in barcodeDataList)
                {
                    ArrPackRecordEntity entity = record.CreateArrPackRecordEntity();
                    entity.Seq = (record.ArrPackRecordEntityList.Count > 0 ? record.ArrPackRecordEntityList.Max(p => p.Seq) : 0) + 1;
                    entity.BARCODEID = (int)barcodeData.BarcodeId;
                    entity.MATERIALID = (int)barcodeData.MaterialId;
                    entity.UNITID = (int)barcodeData.UnitId;
                    entity.QTY = barcodeData.Qty;
                    entity.LOTTEXT = barcodeData.LotText;
                    record.ArrPackRecordEntityList.Add(entity);
                }
            }
            return record;
        }
    }
}
