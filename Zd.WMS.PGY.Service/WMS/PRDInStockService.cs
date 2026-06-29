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
    public class PRDInStockService : BaseService
    {
        public PRDInStockService(Context context) : base(context, FormConstants.WMS_PRDInStock)
        {
        }

        public virtual PRDInStock CreatePRDInStock()
        {
            return new PRDInStock(new DynamicObject(this.BusinessInfo.GetDynamicObjectType()), this.Context);
        }

        public virtual PRDInStock LoadById(long pkId)
        {
            if (pkId > 0)
            {
                DynamicObject dynamicObject = base.LoadSingle(pkId);
                if (dynamicObject != null)
                {
                    return new PRDInStock(dynamicObject, this.Context);
                }
            }
            return null;
        }

        public virtual List<PRDInStock> LoadByIdList(List<long> pkIdList)
        {
            if (pkIdList != null && pkIdList.Count > 0)
            {
                DynamicObject[] dynamicObjectCollection = base.LoadByFilterString($"FID IN ({string.Join(",", pkIdList)})");
                if (dynamicObjectCollection != null && dynamicObjectCollection.Length > 0)
                {
                    return InstanceHelper.BatchInstanceModel<PRDInStock>(dynamicObjectCollection, this.Context);
                }
            }
            return new List<PRDInStock>();
        }

        public virtual HttpResult AddPRDInStockTransaction(PRDInStockInput input)
        {
            HttpResult httpResult = new HttpResult();
            if (input == null) throw new ValidateException("生产入库信息不能为空！");
            if (!(input.OrgId > 0)) throw new ValidateException("业务组织信息不能为空！");
            if (!(input.OperatorId > 0)) throw new ValidateException("操作用户信息不能为空！");
            if (!(input.BarcodeDataList != null && input.BarcodeDataList.Count > 0)) throw new ValidateException("扫描条码信息不能为空！");

            using (KDTransactionScope transactionScope = new KDTransactionScope(TransactionScopeOption.Required))
            {
                try
                {
                    DateTime dateTime = DateTime.Now;
                    PRDInStock record = this.CreatePRDInStock();
                    record.Date = dateTime;
                    record.OrgId = input.OrgId;
                    record.CreateDate = dateTime;
                    record.CreatorId = input.OperatorId;
                    record.DocumentStatus = DocumentStatusEnum.暂存;
                    record.OperateTime = dateTime;
                    record.OperatorId = input.OperatorId;

                    record.PRDInStockEntityList.Clear();
                    record = this.AddPRDInStockEntityList(record, input.BarcodeDataList);
                    if (input.OperatorId > 0) this.Context.UserId = input.OperatorId;
                    IOperationResult operationResult = new PRDInStockService(this.Context).Save(record.DynamicObject);
                    if (!(operationResult != null && operationResult.OperateResult()))
                        throw new ValidateException(operationResult == null ? "新增生产入库失败！" : operationResult.ErrorMessage());
                    long pkId = operationResult.SuccessDataEnity.FirstOrDefault().GetPropertyValue<long>("ID");
                    if (!(pkId > 0)) throw new ValidateException("新增生产入库失败！");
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

        private PRDInStock AddPRDInStockEntityList(PRDInStock record, List<PRDInStockBarcodeDataDto> barcodeDataList)
        {
            if (record != null && barcodeDataList != null && barcodeDataList.Count > 0)
            {
                foreach (PRDInStockBarcodeDataDto barcodeData in barcodeDataList)
                {
                    PRDInStockEntity entity = record.CreatePRDInStockEntity();
                    entity.Seq = (record.PRDInStockEntityList.Count > 0 ? record.PRDInStockEntityList.Max(p => p.Seq) : 0) + 1;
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
                    record.PRDInStockEntityList.Add(entity);
                }
            }
            return record;
        }
    }
}
