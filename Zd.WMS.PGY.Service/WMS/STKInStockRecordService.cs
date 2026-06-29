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
using Zd.WMS.PGY.Model.BOS.BD;
using Zd.WMS.PGY.Model.MNT;
using Zd.WMS.PGY.Model.WMS;
using Zd.WMS.PGY.Service.Base;
using Zd.WMS.PGY.Service.PTM;
using Zd.WMS.PGY.Util;

namespace Zd.WMS.PGY.Service.WMS
{
    /// <summary>
    /// 采购入库记录（WMS）
    /// </summary>

    public class STKInStockRecordService : BaseService
    {

        /// <summary>
        /// 构造函数
        /// </summary>
        /// <param name="context">上下文对象</param>
        public STKInStockRecordService(Context context) : base(context, FormConstants.WMS_STKInStock)
        {
        }
        /// <summary>
        /// 创建STKInStockRecord
        /// </summary>
        /// <returns></returns>
        public virtual STKInStockRecord CreateSTKInStockRecord()
        {
            return new STKInStockRecord(new DynamicObject(this.BusinessInfo.GetDynamicObjectType()), this.Context);
        }
        /// <summary>
        /// 加载ById
        /// </summary>
        /// <param name="pkId">主键内码</param>
        /// <returns></returns>
        public virtual STKInStockRecord LoadById(long pkId)
        {
            if (pkId > 0)
            {
                DynamicObject dynamicObject = base.LoadSingle(pkId);

                if (dynamicObject != null)
                {
                    return new STKInStockRecord(dynamicObject, this.Context);
                }
            }

            return null;
        }

        /// <summary>
        /// 加载ByIdList
        /// </summary>
        /// <param name="pkIdList">pkIdList</param>
        /// <returns></returns>
        public virtual List<STKInStockRecord> LoadByIdList(List<long> pkIdList)
        {
            if (pkIdList != null && pkIdList.Count > 0)
            {
                DynamicObject[] dynamicObjectCollection = base.LoadByFilterString($"FID IN ({string.Join(",", pkIdList)})");

                if (dynamicObjectCollection != null && dynamicObjectCollection.Length > 0)
                {
                    return InstanceHelper.BatchInstanceModel<STKInStockRecord>(dynamicObjectCollection, this.Context);
                }
            }

            return new List<STKInStockRecord>();
        }

        /// <summary>
        /// 新增采购入库记录
        /// </summary>
        /// <param name="input"></param>
        /// <returns></returns>
        public virtual HttpResult AddSTKInStockRecordTransacation(STKInStockRecordInput input)
        {
            HttpResult httpResult = new HttpResult();

            if (input == null)
            {
                throw new ValidateException("采购入库信息不能为空！");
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

                    STKInStockRecord record = this.CreateSTKInStockRecord();

                    record.Date = dateTime;
                    record.OrgId = input.OrgId;

                    record.CreateDate = dateTime;
                    record.CreatorId = input.OperatorId;
                    record.DocumentStatus = DocumentStatusEnum.暂存;

                    record.OperateTime = dateTime;
                    record.OperatorId = input.OperatorId;


                    record.STKInStockRecordEntityList.Clear();

                    List<STKInStockBarcodeDataDto> barcodeList = input.BarcodeDataList.Where(p => !string.IsNullOrWhiteSpace(p.BarcodeNumber) && p.BarcodeId == 0).ToList();

                    if(barcodeList != null && barcodeList.Count > 0)
                    {
                        this.CreateBarcodeList(barcodeList, input.OrgId);
                    }

                    record = this.AddSTKInStockRecordEntityList(record, input.BarcodeDataList);

                    if (input.OperatorId > 0)
                    {
                        this.Context.UserId = input.OperatorId;
                    }
                    STKInStockRecordService service = new STKInStockRecordService(this.Context);
                    //新增采购入库记录
                    IOperationResult operationResult = service.Save(record.DynamicObject);

                    if (!(operationResult != null && operationResult.OperateResult()))
                    {
                        throw new ValidateException(operationResult == null ? "新增采购入库记录失败！" : operationResult.ErrorMessage());
                    }

                    long pkId = operationResult.SuccessDataEnity.FirstOrDefault().GetPropertyValue<long>("ID");

                    if (!(pkId > 0))
                    {
                        throw new ValidateException("新增采购入库记录失败！");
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
        /// 创建BarcodeList
        /// </summary>
        /// <param name="barcodeList">barcodeList</param>
        /// <returns></returns>
        public virtual void CreateBarcodeList(List<STKInStockBarcodeDataDto> barcodeList,long orgId)
        {
            if (barcodeList != null && barcodeList.Count > 0)
            {
                BarcodeService barcodeService = new BarcodeService(this.Context);

                DateTime dateTime = DateTime.Now;

                List<Barcode> newDataList = new List<Barcode>();

                foreach (BarcodeInput barcodeData in barcodeList)
                {
                    Barcode newData = barcodeService.CreateBarcode();
                    newData.CreateOrgId = orgId;
                    newData.UseOrgId = orgId;
                    newData.CurOrgId = orgId;
                    newData.Number = barcodeData.BarcodeNumber;
                    newData.StockId = barcodeData.InStockId;
                    newData.StockLocId = barcodeData.InStockLocId;
                    newData.MaterialId = barcodeData.MaterialId;
                    newData.UnitId = barcodeData.UnitId;

                    newData.OrgUnitId = barcodeData.UnitId;
                    newData.OrgMaterialId = barcodeData.MaterialId;

                    newData.LotText = barcodeData.LotText;
                    newData.BarcodeType = barcodeData.BarcodeType;

                    newData.Qty = barcodeData.Qty;
                    newData.OrgQty = barcodeData.Qty;

                    newData.ProduceDate = barcodeData.ProduceDate;
                    newData.ExpiryDate = barcodeData.ExpiryDate;

                    newData.OwnerTypeId = barcodeData.OwnerTypeId;
                    newData.OwnerId = barcodeData.OwnerId;
                    newData.KeeperTypeId = barcodeData.KeeperTypeId;
                    newData.KeeperId = barcodeData.KeeperId;

                    newData.BoxNumber = barcodeData.BoxNumber;
                    newData.PalletNumber = barcodeData.PalletNumber;

                    newData.CreateDate = dateTime;
                    newData.CreatorId = this.Context.UserId;
                    newData.DocumentStatus = DocumentStatusEnum.暂存;
                    newData.ForbidStatus = ForbidStatusEnum.否;
                    newDataList.Add(newData);
                }

                IOperationResult operationResult = barcodeService.SaveAndAudit(newDataList.Select(p => p.DynamicObject).ToArray());
                operationResult.CheckResult();

                DynamicObject[] successEntities = operationResult.SuccessDataEnity.ToArray();
                for (int i = 0; i < successEntities.Length; i++)
                {
                    long barcodeId = successEntities[i].GetPropertyValue<long>("ID");
                    if (barcodeId > 0)
                    {
                        barcodeList[i].BarcodeId = barcodeId;
                    }
                }
            }
        }

        /// <summary>
        /// 新增采购入库记录->明细信息集合
        /// </summary>
        /// <param name="record"></param>
        /// <param name="barcodeDataList"></param>
        /// <returns></returns>
        private STKInStockRecord AddSTKInStockRecordEntityList(STKInStockRecord record, List<STKInStockBarcodeDataDto> barcodeDataList)
        {
            if (record != null && barcodeDataList != null && barcodeDataList.Count > 0)
            {
                foreach (STKInStockBarcodeDataDto barcodeData in barcodeDataList)
                {
                    //生成行数据
                    STKInStockRecordEntity entity = record.CreateSTKInStockRecordEntity();

                    entity.Seq = (record.STKInStockRecordEntityList.Count > 0 ? record.STKInStockRecordEntityList.Max(p => p.Seq) : 0) + 1;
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

                    record.STKInStockRecordEntityList.Add(entity);
                }
            }

            return record;
        }

    }
}
