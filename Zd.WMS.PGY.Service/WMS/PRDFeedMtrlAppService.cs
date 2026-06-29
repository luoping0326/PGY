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
    public class PRDFeedMtrlAppService : BaseService
    {
        public PRDFeedMtrlAppService(Context context) : base(context, FormConstants.WMS_PRDFeedMtrlApp)
        {
        }

        public virtual PRDFeedMtrlApp CreatePRDFeedMtrlApp()
        {
            return new PRDFeedMtrlApp(new DynamicObject(this.BusinessInfo.GetDynamicObjectType()), this.Context);
        }

        public virtual PRDFeedMtrlApp LoadById(long pkId)
        {
            if (pkId > 0)
            {
                DynamicObject dynamicObject = base.LoadSingle(pkId);
                if (dynamicObject != null)
                {
                    return new PRDFeedMtrlApp(dynamicObject, this.Context);
                }
            }
            return null;
        }

        public virtual List<PRDFeedMtrlApp> LoadByIdList(List<long> pkIdList)
        {
            if (pkIdList != null && pkIdList.Count > 0)
            {
                DynamicObject[] dynamicObjectCollection = base.LoadByFilterString($"FID IN ({string.Join(",", pkIdList)})");
                if (dynamicObjectCollection != null && dynamicObjectCollection.Length > 0)
                {
                    return InstanceHelper.BatchInstanceModel<PRDFeedMtrlApp>(dynamicObjectCollection, this.Context);
                }
            }
            return new List<PRDFeedMtrlApp>();
        }

        public virtual HttpResult AddPRDFeedMtrlAppTransaction(PRDFeedMtrlAppInput input)
        {
            HttpResult httpResult = new HttpResult();
            if (input == null) throw new ValidateException("生产补料申请信息不能为空！");
            if (!(input.OrgId > 0)) throw new ValidateException("业务组织信息不能为空！");
            if (!(input.BarcodeDataList != null && input.BarcodeDataList.Count > 0)) throw new ValidateException("扫描条码信息不能为空！");

            using (KDTransactionScope transactionScope = new KDTransactionScope(TransactionScopeOption.Required))
            {
                try
                {
                    DateTime dateTime = DateTime.Now;
                    PRDFeedMtrlApp record = this.CreatePRDFeedMtrlApp();
                    record.Date = dateTime;
                    record.OrgId = input.OrgId;
                    record.CreateDate = dateTime;
                    record.CreatorId = input.OperatorId;
                    record.DocumentStatus = DocumentStatusEnum.暂存;
                    record.PRDFeedMtrlAppEntityList.Clear();
                    record = this.AddPRDFeedMtrlAppEntityList(record, input.BarcodeDataList);
                    if (input.OperatorId > 0) this.Context.UserId = input.OperatorId;
                    IOperationResult operationResult = new PRDFeedMtrlAppService(this.Context).Save(record.DynamicObject);
                    if (!(operationResult != null && operationResult.OperateResult()))
                        throw new ValidateException(operationResult == null ? "新增生产补料申请失败！" : operationResult.ErrorMessage());
                    long pkId = operationResult.SuccessDataEnity.FirstOrDefault().GetPropertyValue<long>("ID");
                    if (!(pkId > 0)) throw new ValidateException("新增生产补料申请失败！");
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

        private PRDFeedMtrlApp AddPRDFeedMtrlAppEntityList(PRDFeedMtrlApp record, List<PRDFeedMtrlAppBarcodeDataDto> barcodeDataList)
        {
            if (record != null && barcodeDataList != null && barcodeDataList.Count > 0)
            {
                foreach (PRDFeedMtrlAppBarcodeDataDto barcodeData in barcodeDataList)
                {
                    PRDFeedMtrlAppEntity entity = record.CreatePRDFeedMtrlAppEntity();
                    entity.Seq = (record.PRDFeedMtrlAppEntityList.Count > 0 ? record.PRDFeedMtrlAppEntityList.Max(p => p.Seq) : 0) + 1;
                    entity.MATERIALID = (int)barcodeData.MaterialId;
                    entity.UNITID = (int)barcodeData.UnitId;
                    entity.LOTTEXT = barcodeData.LotText;
                    entity.STOCKID = (int)barcodeData.InStockId;
                    entity.STOCKLOCID = barcodeData.InStockLocId;
                    entity.AUXPROPID = barcodeData.AuxPropId;
                    entity.OWNERTYPEID = barcodeData.OwnerTypeId;
                    entity.OWNERID = barcodeData.OwnerId;
                    entity.KEEPERTYPEID = barcodeData.KeeperTypeId;
                    entity.KEEPERID = barcodeData.KeeperId;
                    entity.SOURCEBILLTYPE = barcodeData.SourceBillType;
                    entity.SOURCEBILLNO = barcodeData.SourceBillNo;
                    entity.ERPSOURCEBILLID = (int)barcodeData.SourceBillId;
                    entity.ERPSOURCEENTRYID = (int)barcodeData.SourceEntryId;
                    entity.ERPSOURCEBILLNO = barcodeData.SourceBillNo;
                    entity.QTY = barcodeData.Qty;
                    record.PRDFeedMtrlAppEntityList.Add(entity);
                }
            }
            return record;
        }
    }
}
