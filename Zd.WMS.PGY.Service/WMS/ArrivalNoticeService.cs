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
    public class ArrivalNoticeService : BaseService
    {
        public ArrivalNoticeService(Context context) : base(context, FormConstants.WMS_ArrivalNotice)
        {
        }

        public virtual ArrivalNotice CreateArrivalNotice()
        {
            return new ArrivalNotice(new DynamicObject(this.BusinessInfo.GetDynamicObjectType()), this.Context);
        }

        public virtual ArrivalNotice LoadById(long pkId)
        {
            if (pkId > 0)
            {
                DynamicObject dynamicObject = base.LoadSingle(pkId);
                if (dynamicObject != null)
                {
                    return new ArrivalNotice(dynamicObject, this.Context);
                }
            }
            return null;
        }

        public virtual List<ArrivalNotice> LoadByIdList(List<long> pkIdList)
        {
            if (pkIdList != null && pkIdList.Count > 0)
            {
                DynamicObject[] dynamicObjectCollection = base.LoadByFilterString($"FID IN ({string.Join(",", pkIdList)})");
                if (dynamicObjectCollection != null && dynamicObjectCollection.Length > 0)
                {
                    return InstanceHelper.BatchInstanceModel<ArrivalNotice>(dynamicObjectCollection, this.Context);
                }
            }
            return new List<ArrivalNotice>();
        }

        public virtual HttpResult AddArrivalNoticeTransaction(ArrivalNoticeInput input)
        {
            HttpResult httpResult = new HttpResult();
            if (input == null) throw new ValidateException("到货通知信息不能为空！");
            if (!(input.OrgId > 0)) throw new ValidateException("业务组织信息不能为空！");
            if (!(input.BarcodeDataList != null && input.BarcodeDataList.Count > 0)) throw new ValidateException("扫描条码信息不能为空！");

            using (KDTransactionScope transactionScope = new KDTransactionScope(TransactionScopeOption.Required))
            {
                try
                {
                    DateTime dateTime = DateTime.Now;
                    ArrivalNotice record = this.CreateArrivalNotice();
                    record.Date = dateTime;
                    record.OrgId = input.OrgId;
                    record.CreateDate = dateTime;
                    record.CreatorId = input.OperatorId;
                    record.DocumentStatus = DocumentStatusEnum.暂存;
                    record.ArrivalNoticeEntityList.Clear();
                    record = this.AddArrivalNoticeEntityList(record, input.BarcodeDataList);
                    if (input.OperatorId > 0) this.Context.UserId = input.OperatorId;
                    IOperationResult operationResult = new ArrivalNoticeService(this.Context).Save(record.DynamicObject);
                    if (!(operationResult != null && operationResult.OperateResult()))
                        throw new ValidateException(operationResult == null ? "新增到货通知失败！" : operationResult.ErrorMessage());
                    long pkId = operationResult.SuccessDataEnity.FirstOrDefault().GetPropertyValue<long>("ID");
                    if (!(pkId > 0)) throw new ValidateException("新增到货通知失败！");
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

        private ArrivalNotice AddArrivalNoticeEntityList(ArrivalNotice record, List<ArrivalNoticeBarcodeDataDto> barcodeDataList)
        {
            if (record != null && barcodeDataList != null && barcodeDataList.Count > 0)
            {
                foreach (ArrivalNoticeBarcodeDataDto barcodeData in barcodeDataList)
                {
                    ArrivalNoticeEntity entity = record.CreateArrivalNoticeEntity();
                    entity.Seq = (record.ArrivalNoticeEntityList.Count > 0 ? record.ArrivalNoticeEntityList.Max(p => p.Seq) : 0) + 1;
                    entity.MATERIALID = (int)barcodeData.MaterialId;
                    entity.LOTTEXT = barcodeData.LotText;
                    record.ArrivalNoticeEntityList.Add(entity);
                }
            }
            return record;
        }
    }
}
