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
    public class TransferDirectService : BaseService
    {
        public TransferDirectService(Context context) : base(context, FormConstants.WMS_TransferDirect)
        {
        }

        public virtual TransferDirect CreateTransferDirect()
        {
            return new TransferDirect(new DynamicObject(this.BusinessInfo.GetDynamicObjectType()), this.Context);
        }

        public virtual TransferDirect LoadById(long pkId)
        {
            if (pkId > 0)
            {
                DynamicObject dynamicObject = base.LoadSingle(pkId);
                if (dynamicObject != null)
                {
                    return new TransferDirect(dynamicObject, this.Context);
                }
            }
            return null;
        }

        public virtual List<TransferDirect> LoadByIdList(List<long> pkIdList)
        {
            if (pkIdList != null && pkIdList.Count > 0)
            {
                DynamicObject[] dynamicObjectCollection = base.LoadByFilterString($"FID IN ({string.Join(",", pkIdList)})");
                if (dynamicObjectCollection != null && dynamicObjectCollection.Length > 0)
                {
                    return InstanceHelper.BatchInstanceModel<TransferDirect>(dynamicObjectCollection, this.Context);
                }
            }
            return new List<TransferDirect>();
        }

        public virtual HttpResult AddTransferDirectTransaction(TransferDirectInput input)
        {
            HttpResult httpResult = new HttpResult();
            if (input == null) throw new ValidateException("直接调拨信息不能为空！");
            if (!(input.OrgId > 0)) throw new ValidateException("业务组织信息不能为空！");
            if (!(input.OperatorId > 0)) throw new ValidateException("操作用户信息不能为空！");
            if (!(input.BarcodeDataList != null && input.BarcodeDataList.Count > 0)) throw new ValidateException("扫描条码信息不能为空！");

            using (KDTransactionScope transactionScope = new KDTransactionScope(TransactionScopeOption.Required))
            {
                try
                {
                    DateTime dateTime = DateTime.Now;
                    TransferDirect record = this.CreateTransferDirect();
                    record.Date = dateTime;
                    record.OrgId = input.OrgId;
                    record.CreateDate = dateTime;
                    record.CreatorId = input.OperatorId;
                    record.DocumentStatus = DocumentStatusEnum.暂存;
                    record.OperateTime = dateTime;
                    record.OperatorId = input.OperatorId;

                    record.TransferDirectEntityList.Clear();
                    record = this.AddTransferDirectEntityList(record, input.BarcodeDataList);
                    if (input.OperatorId > 0) this.Context.UserId = input.OperatorId;
                    IOperationResult operationResult = new TransferDirectService(this.Context).Save(record.DynamicObject);
                    if (!(operationResult != null && operationResult.OperateResult()))
                        throw new ValidateException(operationResult == null ? "新增直接调拨失败！" : operationResult.ErrorMessage());
                    long pkId = operationResult.SuccessDataEnity.FirstOrDefault().GetPropertyValue<long>("ID");
                    if (!(pkId > 0)) throw new ValidateException("新增直接调拨失败！");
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

        private TransferDirect AddTransferDirectEntityList(TransferDirect record, List<TransferDirectBarcodeDataDto> barcodeDataList)
        {
            if (record != null && barcodeDataList != null && barcodeDataList.Count > 0)
            {
                foreach (TransferDirectBarcodeDataDto barcodeData in barcodeDataList)
                {
                    TransferDirectEntity entity = record.CreateTransferDirectEntity();
                    entity.Seq = (record.TransferDirectEntityList.Count > 0 ? record.TransferDirectEntityList.Max(p => p.Seq) : 0) + 1;
                    entity.BarcodeId = barcodeData.BarcodeId;
                    entity.MaterialId = barcodeData.MaterialId;
                    entity.UnitId = barcodeData.UnitId;
                    entity.LotText = barcodeData.LotText;
                    entity.InStockId = barcodeData.InStockId;
                    entity.InStockLocId = barcodeData.InStockLocId;
                    entity.Qty = barcodeData.Qty;
                    entity.KeeperId = barcodeData.KeeperId;
                    entity.KeeperTypeId = barcodeData.KeeperTypeId;
                    entity.ERPSourceBillType = barcodeData.SourceBillType;
                    entity.ERPSourceBillId = barcodeData.SourceBillId;
                    entity.ERPSourceEntryId = barcodeData.SourceEntryId;
                    entity.ERPSourceBillNo = barcodeData.SourceBillNo;
                    record.TransferDirectEntityList.Add(entity);
                }
            }
            return record;
        }
    }
}
