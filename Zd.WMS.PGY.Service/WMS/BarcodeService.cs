using Kingdee.BOS;
using Kingdee.BOS.App.Data;
using Kingdee.BOS.Core.Bill;
using Kingdee.BOS.Core.DynamicForm;
using Kingdee.BOS.Orm.DataEntity;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Transactions;
using Zd.WMS.PGY.Core;
using Zd.WMS.PGY.Dto;
using Zd.WMS.PGY.Dto.PTM;
using Zd.WMS.PGY.Dto.WMS;
using Zd.WMS.PGY.Model.BOS.BD;
using Zd.WMS.PGY.Model.WMS;
using Zd.WMS.PGY.Service.Base;
using Zd.WMS.PGY.Service.BOS;
using Zd.WMS.PGY.Service.PTM;
using Zd.WMS.PGY.Util;

namespace Zd.WMS.PGY.Service.WMS
{
    /// <summary>
    /// 条码服务（WMS）
    /// </summary>

    public class BarcodeService : BaseService
    {

        /// <summary>
        /// 构造函数
        /// </summary>
        /// <param name="context">上下文对象</param>
        public BarcodeService(Context context) : base(context, FormConstants.WMS_Barcode)
        {
        }
        /// <summary>
        /// 创建Barcode
        /// </summary>
        /// <returns></returns>
        public virtual Barcode CreateBarcode()
        {
            return new Barcode(new DynamicObject(this.BusinessInfo.GetDynamicObjectType()), this.Context);
        }
        /// <summary>
        /// 加载ById
        /// </summary>
        /// <param name="pkId">主键内码</param>
        /// <returns></returns>
        public virtual Barcode LoadById(long pkId)
        {
            if (pkId > 0)
            {
                DynamicObject dynamicObject = base.LoadSingle(pkId);

                if (dynamicObject != null)
                {
                    return new Barcode(dynamicObject, this.Context);
                }
            }

            return null;
        }

        /// <summary>
        /// 加载ByNumber
        /// </summary>
        /// <param name="orgId">orgId</param>
        /// <param name="number">number</param>
        /// <returns></returns>
        public virtual Barcode LoadByNumber(long orgId,string number)
        {
            if (orgId > 0 && !string.IsNullOrWhiteSpace(number))
            {
                DynamicObject[] dynamicObjectCollection = base.LoadByFilterString($"FUSEORGID = {orgId} AND FNUMBER = '{number}'");

                if (dynamicObjectCollection != null && dynamicObjectCollection.Length > 0)
                {
                    return new Barcode(dynamicObjectCollection[0], this.Context);
                }
            }

            return null;
        }

        /// <summary>
        /// 加载ByIdList
        /// </summary>
        /// <param name="pkIdList">pkIdList</param>
        /// <returns></returns>
        public virtual List<Barcode> LoadByIdList(List<long> pkIdList)
        {
            if (pkIdList != null && pkIdList.Count > 0)
            {
                DynamicObject[] dynamicObjectCollection = base.LoadByFilterString($"FID IN ({string.Join(",", pkIdList)})");

                if (dynamicObjectCollection != null && dynamicObjectCollection.Length > 0)
                {
                    return InstanceHelper.BatchInstanceModel<Barcode>(dynamicObjectCollection, this.Context);
                }
            }

            return new List<Barcode>();
        }

        /// <summary>
        /// 根据源单类型、源单Id、源单行Id集合和条码Id集合加载条码信息
        /// </summary>
        /// <param name="sourceBillType"></param>
        /// <param name="sourceBillId"></param>
        /// <param name="sourceEntryIds"></param>
        /// <param name="materialBarcodeIdList"></param>
        /// <returns></returns>
        public virtual List<Barcode> LoadListBySource(string sourceBillType, long sourceBillId, List<long> sourceEntryIds, List<long> materialBarcodeIdList)
        {
            string filterString = $" FSOURCEBILLTYPE = '{sourceBillType}' AND  FSOURCEBILLID = {sourceBillId} ";

            if (sourceEntryIds != null && sourceEntryIds.Count > 0)
            {
                filterString += $" AND FSOURCEBILLENTRYID IN ({string.Join(",", sourceEntryIds)}) ";
            }

            if (materialBarcodeIdList != null && materialBarcodeIdList.Count > 0)
            {
                filterString += $" AND FID IN ({string.Join(",", materialBarcodeIdList)}) ";
            }

            DynamicObject[] dynamicObjectCollection = base.LoadByFilterString(filterString);

            if (dynamicObjectCollection != null && dynamicObjectCollection.Length > 0)
            {
                return InstanceHelper.BatchInstanceModel<Barcode>(dynamicObjectCollection, this.Context);
            }

            return new List<Barcode>();
        }

        /// <summary>
        /// 转换ModelToOutputDto
        /// </summary>
        /// <param name="barcode">条码</param>
        /// <returns></returns>
        public virtual BarcodeOutput ConvertModelToOutputDto(Barcode barcode)
        {
            if (barcode != null)
            {
                return new BarcodeOutput
                {
                    Id = barcode.Id,
                    Number = barcode.Number,
                    Name = barcode.Name,
                    UseOrgId = barcode.UseOrgId,

                    StockId = barcode.StockId,
                    StockNumber = barcode.StockNumber,
                    StockName = barcode.StockName,
                    StockLocId = barcode.StockLocId,

                    MaterialId = barcode.MaterialId,
                    MaterialNumber = barcode.MaterialNumber,
                    MaterialName = barcode.MaterialName,

                    AuxPropId = barcode.AuxPropId,

                    UnitId = barcode.UnitId,
                    UnitNumber = barcode.UnitNumber,
                    UnitName = barcode.UnitName,

                    LotText = barcode.LotText,

                    InStockQty = barcode.InStockQty,
                    InStockAuxQty = barcode.InStockAuxQty,
                    OutStockQty = barcode.OutStockQty,
                    ReturnQty = barcode.ReturnQty,
                    Qty = barcode.Qty,
                    InventoryQty = barcode.InventoryQty,

                    ProduceDate = barcode.ProduceDate,
                    ExpiryDate = barcode.ExpiryDate,

                    OwnerTypeId = barcode.OwnerTypeId,
                    OwnerId = barcode.OwnerId,
                    KeeperTypeId = barcode.KeeperTypeId,
                    KeeperId = barcode.KeeperId,

                    CreateDate = barcode.CreateDate,
                    DocumentStatus = barcode.DocumentStatus
                };
            }

            return null;
        }

        /// <summary>
        /// 新增条码
		/// </summary>
		/// <param name="input"></param>
		/// <returns></returns>
		public virtual HttpResult CreateBarcodeTransacation(BarcodeInput input)
        {
            HttpResult httpResult = new HttpResult();

            if (input == null)
            {
                throw new ValidateException("包装信息不能为空！");
            }

            using (KDTransactionScope transactionScope = new KDTransactionScope(TransactionScopeOption.Required))
            {
                try
                {
                    MaterialService materialService = new MaterialService(this.Context);
                    DateTime dateTime = DateTime.Now;

                    if(!string.IsNullOrWhiteSpace(input.OrgNumber))
                    {
                        input.OrgId = GetOrgIdByOrgNo(input.OrgNumber);
                    }

                    if (input.OrgId <= 0)
                    {
                        throw new ValidateException("组织机构信息不存在！");
                    }

                    Barcode record = this.CreateBarcode();

                    record.CreateOrgId = input.OrgId;
                    record.UseOrgId = input.OrgId;
                    record.CurOrgId = input.OrgId;
                    record.StockId = input.InStockId;
                    record.StockLocId = input.InStockLocId;
                    record.MaterialId = input.MaterialId;

                    Material material = materialService.LoadByNumber(input.OrgId, input.MaterialNumber);

                    if (material != null)
                    {
                        record.UnitId = material.BaseUnitId;
                        record.MaterialId = material.Id;

                        record.OrgUnitId = material.BaseUnitId;
                        record.OrgMaterialId = material.Id;
                    }

                    record.AuxPropId = input.AuxPropId;
                    record.UnitId = input.UnitId;
                    record.LotText = input.LotText;
                    record.BarcodeType = input.BarcodeType;

                    record.Qty = input.Qty;
                    record.OrgQty = input.Qty;

                    record.ProduceDate = input.ProduceDate;
                    record.ExpiryDate = input.ExpiryDate;

                    record.OwnerTypeId = input.OwnerTypeId;
                    record.OwnerId = input.OwnerId;
                    record.KeeperTypeId = input.KeeperTypeId;
                    record.KeeperId = input.KeeperId;

                    record.BoxNumber = input.BoxNumber;
                    record.PalletNumber = input.PalletNumber;

                    record.CreateDate = dateTime;
                    record.CreatorId = this.Context.UserId;
                    record.DocumentStatus = DocumentStatusEnum.暂存;
                    record.ForbidStatus = ForbidStatusEnum.否;

                    //新增条码
                    IOperationResult operationResult = this.SaveAndAudit(record.DynamicObject);

                    if (!(operationResult != null && operationResult.OperateResult()))
                    {
                        throw new ValidateException(operationResult == null ? "新增条码失败！" : operationResult.ErrorMessage());
                    }

                    long pkId = operationResult.SuccessDataEnity.FirstOrDefault().GetPropertyValue<long>("ID");

                    if (!(pkId > 0))
                    {
                        throw new ValidateException("新增条码失败！");
                    }

                    httpResult.data = ConvertModelToOutputDto(LoadById(pkId));
                    httpResult.message = string.Empty;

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
        /// 转换ModelToOutputDto
        /// </summary>
        /// <param name="list">list</param>
        /// <returns></returns>
        public virtual List<BarcodeOutput> ConvertModelToOutputDto(List<BarcodeEntity> list)
        {
            if (list != null && list.Count > 0)
            {
                return list.Select(p => this.ConvertModelToOutputDto(new Barcode(p.DynamicObject, this.Context))).ToList();
            }

            return new List<BarcodeOutput>();
        }

        /// <summary>
        /// 根据条码内码集合获取物料条码信息集合
        /// </summary>
        /// <param name="materialBarcodeIdList"></param>
        /// <returns></returns>
        public virtual DynamicObjectCollection GetMaterialBarcodeInfoByIdList(List<long> materialBarcodeIdList)
        {
            if (materialBarcodeIdList != null && materialBarcodeIdList.Count() > 0)
            {
                string sql = string.Format($@"/*dialect*/
SELECT FID,
       FNUMBER,
       FORGQTY,
       FQTY,
       FSTATUS,
       FDOCUMENTSTATUS
FROM   WMS_ZD_BARCODE 
WHERE  FID IN ({string.Join(",", materialBarcodeIdList)}) ;");

                return DBUtils.ExecuteDynamicObject(this.Context, sql);
            }

            return null;
        }
        /// <summary>
        /// 删除物料条码
        /// </summary>
        /// <param name="ids"></param>
        /// <returns></returns>
        public virtual void DeleteByBarcodeList(DynamicObjectCollection materialBarcodeList)
        {
            IOperationResult operationResult = null;

            if (materialBarcodeList != null && materialBarcodeList.Count() > 0)
            {
                List<DynamicObject> auditMaterialBarcodeList = materialBarcodeList.Where(t => t.GetPropertyValue<string>("FDOCUMENTSTATUS").Equals(DocumentStatusEnum.已审核, StringComparison.OrdinalIgnoreCase)).ToList();

                if (auditMaterialBarcodeList != null && auditMaterialBarcodeList.Count() > 0)
                {
                    operationResult = this.UnAudit(auditMaterialBarcodeList.Select(t => t.GetPropertyValue<long>("FID")).ToList());
                    operationResult.CheckResult();
                }

                List<DynamicObject> submitMaterialBarcodeList = materialBarcodeList.Where(t => t.GetPropertyValue<string>("FDOCUMENTSTATUS").Equals(DocumentStatusEnum.审核中, StringComparison.OrdinalIgnoreCase)).ToList();

                if (submitMaterialBarcodeList != null && submitMaterialBarcodeList.Count() > 0)
                {
                    operationResult = this.UnSubmit(submitMaterialBarcodeList.Select(t => t.GetPropertyValue<long>("FID")).ToList());
                    operationResult.CheckResult();
                }

                operationResult = this.Delete(materialBarcodeList.Select(t => t.GetPropertyValue<long>("FID")).ToList());
                operationResult.CheckResult();
            }
        }
    }
}
