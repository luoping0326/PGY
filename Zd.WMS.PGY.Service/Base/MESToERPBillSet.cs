using Kingdee.BOS;
using Kingdee.BOS.App;
using Kingdee.BOS.App.Data;
using Kingdee.BOS.Contracts;
using Kingdee.BOS.Core.Bill;
using Kingdee.BOS.Core.DependencyRules;
using Kingdee.BOS.Core.Metadata.FieldElement;
using Kingdee.BOS.Log;
using Kingdee.BOS.Orm.DataEntity;
using Kingdee.BOS.ServiceHelper;
using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Zd.WMS.PGY.Core;
using Zd.WMS.PGY.Dto;
using Zd.WMS.PGY.Util;

namespace Zd.WMS.PGY.Service.Base
{

    public class MESToERPBillSet
    {
        private Context _Context;
        private BaseService _MaterialRepo;
        private BaseService _StockRepo;
        private BaseService _LotRepo;

        /// <summary>
        /// 构造函数
        /// </summary>
        /// <param name="context">上下文对象</param>
        public MESToERPBillSet(Context context)
        {
            this._Context = context;

            this._MaterialRepo = new BaseService(context, FormConstants.BD_Material);
            this._StockRepo = new BaseService(context, FormConstants.BD_Stock);
            this._LotRepo = new BaseService(context, FormConstants.BD_BatchMainFile);
        }

        #region 新方法，组织dto，循环调用选单的方式新增行，不用修改目标单 复制分录 操作
        /// <summary>
        /// 生成ERP出入库单据
        /// </summary>
        /// <param name="billView">生成的单据billView</param>
        /// <param name="_Context"></param>
        /// <param name="mesToERPBillSetDtoList">用于生成单张单据的详细信息列表</param>
        /// <param name="srcEntryKey">源单关联单据体</param>
        /// <param name="ruleId">单据转换id</param>
        /// <returns></returns>
        public virtual IBillView InOrOutStockSetByDtoList
        (
            IBillView billView
            , ERPBillInfoDto billInfo
            , List<MESToERPBillSetDto> mesToERPBillSetDtoList
            , string srcEntryKey = ""
            , string ruleId = "")
        {
            if (mesToERPBillSetDtoList == null || mesToERPBillSetDtoList.Count() == 0)
            {
                return billView;
            }

            foreach (MESToERPBillSetDto item in mesToERPBillSetDtoList)
            {
                if (item.MaterialId > 0)
                {
                    DynamicObject material = this._MaterialRepo.LoadSingle(item.MaterialId);

                    if (material != null
                        && (material.GetPropertyValue<DynamicObjectCollection>("MaterialStock")[0].GetPropertyValue<bool>("IsBatchManage")) == false)
                    {
                        item.LotText = string.Empty;
                    }

                    if (material != null
                        && (material.GetPropertyValue<DynamicObjectCollection>("MaterialStock")[0].GetPropertyValue<bool>("IsKFPeriod")) == false)
                    {
                        item.ProduceDate = null;
                        item.ExpiryDate = null;
                    }
                }

                if (item.StockId > 0)
                {
                    DynamicObject stock = this._StockRepo.LoadSingle(item.StockId);

                    if (stock != null
                        && stock.GetPropertyValue<bool>("IsOpenLocation") == false)
                    {
                        item.StockLocId = 0;
                    }
                }

                if (item.StockId2 > 0)
                {
                    DynamicObject stock = this._StockRepo.LoadSingle(item.StockId2);

                    if (stock != null
                        && stock.GetPropertyValue<bool>("IsOpenLocation") == false)
                    {
                        item.StockLocId2 = 0;
                    }
                }
            }

            var billEntrySetList = mesToERPBillSetDtoList.GroupBy
            (
                data => new
                {
                    ERPSourceBillFormId = data.ERPSourceBillFormId,
                    ERPSourceBillId = data.ERPSourceBillId,
                    ERPSourceBillEntryId = data.ERPSourceEntryId,
                    ERPTargetBillFormId = data.ERPTargetBillFormId,
                    MaterialId = data.MaterialId,
                    UnitId = data.UnitId,
                    AuxPropId = data.AuxPropId,
                    LotText = data.LotText,
                    StockId = data.StockId,
                    StockLocId = data.StockLocId,
                    StockId2 = data.StockId2,
                    StockLocId2 = data.StockLocId2,
                    ReturnType = data.ReturnType,
                    ReturnReasonId = data.ReturnReasonId,
                    FeedReasonId = data.FeedReasonId,
                    InStockType = data.InStockType,
                    SALReturnType = data.SALReturnType,
                    WorkOrderId = data.WorkOrderId,
                    WorkOrderBillNo = data.WorkOrderBillNo,
                    ProduceDate = data.ProduceDate,
                    ExpiryDate = data.ExpiryDate
                }
            ).Select(data => (new
            {
                GbyData = data.Key,
                MustQty = data.Sum(t => t.MustQty),
                Qty = data.Sum(t => t.Qty)
            }
            )).ToList();

            for (int i = 0; i < billView.Model.GetEntryRowCount(billInfo.ID_Entry); i++)
            {
                if (billView.Model.GetValue(billInfo.ID_Material, i) == null)
                {
                    billView.Model.DeleteEntryRow(billInfo.ID_Entry, i);
                }
            }

            int rowComeFrom = 0;

            foreach (var billEntrySet in billEntrySetList)
            {
                string erpSourceBillFormId = billEntrySet.GbyData.ERPSourceBillFormId;
                long erpSourceBillId = billEntrySet.GbyData.ERPSourceBillId;
                long erpSourceBillEntryId = billEntrySet.GbyData.ERPSourceBillEntryId;
                string erpTargetBillFormId = billEntrySet.GbyData.ERPTargetBillFormId;

                long materialId = billEntrySet.GbyData.MaterialId;
                long unitId = billEntrySet.GbyData.UnitId;
                long auxPropId = billEntrySet.GbyData.AuxPropId;
                string lotText = billEntrySet.GbyData.LotText;

                long stockId = billEntrySet.GbyData.StockId;
                long stockLocId = billEntrySet.GbyData.StockLocId;
                long stockId2 = billEntrySet.GbyData.StockId2;
                long stockLocId2 = billEntrySet.GbyData.StockLocId2;

                string returnType = billEntrySet.GbyData.ReturnType;
                string returnReasonId = billEntrySet.GbyData.ReturnReasonId;
                string feedReasonId = billEntrySet.GbyData.FeedReasonId;
                string inStockType = billEntrySet.GbyData.InStockType;
                string salReturnType = billEntrySet.GbyData.SALReturnType;

                long workOrderId = billEntrySet.GbyData.WorkOrderId;
                string workOrderBillNo = billEntrySet.GbyData.WorkOrderBillNo;

                DateTime? produceDate = billEntrySet.GbyData.ProduceDate;
                DateTime? expiryDate = billEntrySet.GbyData.ExpiryDate;

                decimal mustQty = billEntrySet.MustQty;
                decimal qty = billEntrySet.Qty;

                if (!string.IsNullOrWhiteSpace(erpSourceBillFormId)
                    && erpSourceBillId > 0
                    && erpSourceBillEntryId > 0
                    && !string.IsNullOrWhiteSpace(erpTargetBillFormId))
                {
                    int oldMaxCount = billView.Model.GetEntryRowCount(billInfo.ID_Entry);

                    BillConvertHelper.Draw(_Context, erpSourceBillId.ToString(), erpSourceBillFormId, erpTargetBillFormId, billView.Model.DataObject, erpSourceBillEntryId.ToString(), srcEntryKey, ruleId);

                    int currMaxCount = billView.Model.GetEntryRowCount(billInfo.ID_Entry);

                    if (currMaxCount - oldMaxCount > 1)
                    {
                        DynamicObjectCollection parentEntryData = (DynamicObjectCollection)billView.Model.DataObject[billInfo.Entity_Entry];

                        for (int i = currMaxCount - 1; i > oldMaxCount; i--)
                        {
                            parentEntryData.Remove(parentEntryData[i]);
                        }
                    }

                    rowComeFrom = (int)RowComeFromEnum.Draw;
                }
                else
                {
                    billView.Model.CreateNewEntryRow(billInfo.ID_Entry);

                    rowComeFrom = (int)RowComeFromEnum.Create;
                }

                int maxCount = billView.Model.GetEntryRowCount(billInfo.ID_Entry);

                billView.Model.SetEntryCurrentRowIndex(billInfo.ID_Entry, maxCount - 1);

                DynamicObject parentEntryDataRow = billView.Model.DataObject.GetPropertyValue<DynamicObjectCollection>(billInfo.Entity_Entry)
                        .ToList().Where(row => Convert.ToInt32(row["Seq"]) == maxCount).FirstOrDefault();

                if (rowComeFrom == (int)RowComeFromEnum.Create)
                {
                    //物料
                    billView.Model.SetItemValueByID(billInfo.ID_Material, materialId, maxCount - 1);
                    billView.InvokeFieldUpdateService(billInfo.ID_Material, maxCount - 1);
                    billView.RuleContainer.RaiseDataChanged(billInfo.ID_Material, parentEntryDataRow, new BOSActionExecuteContext(billView));
                }

                if (!string.IsNullOrWhiteSpace(returnType))
                {
                    //退料类型
                    billView.Model.SetValue(billInfo.ID_ReturnType, returnType, maxCount - 1);
                    billView.InvokeFieldUpdateService(billInfo.ID_ReturnType, maxCount - 1);
                    billView.RuleContainer.RaiseDataChanged(billInfo.ID_ReturnType, parentEntryDataRow, new BOSActionExecuteContext(billView));
                }

                if (!string.IsNullOrWhiteSpace(returnReasonId))
                {
                    //退料原因
                    billView.Model.SetItemValueByID(billInfo.ID_ReturnReason, returnReasonId, maxCount - 1);
                    billView.InvokeFieldUpdateService(billInfo.ID_ReturnReason, maxCount - 1);
                    billView.RuleContainer.RaiseDataChanged(billInfo.ID_ReturnReason, parentEntryDataRow, new BOSActionExecuteContext(billView));
                }

                if (!string.IsNullOrWhiteSpace(feedReasonId))
                {
                    //补料原因
                    billView.Model.SetItemValueByID(billInfo.ID_FeedReason, feedReasonId, maxCount - 1);
                    billView.InvokeFieldUpdateService(billInfo.ID_FeedReason, maxCount - 1);
                    billView.RuleContainer.RaiseDataChanged(billInfo.ID_FeedReason, parentEntryDataRow, new BOSActionExecuteContext(billView));
                }

                if (!string.IsNullOrWhiteSpace(salReturnType))
                {
                    //退货类型
                    billView.Model.SetItemValueByID(billInfo.ID_SALReturnType, salReturnType, maxCount - 1);
                    billView.InvokeFieldUpdateService(billInfo.ID_SALReturnType, maxCount - 1);
                    billView.RuleContainer.RaiseDataChanged(billInfo.ID_SALReturnType, parentEntryDataRow, new BOSActionExecuteContext(billView));
                }

                if (!string.IsNullOrWhiteSpace(inStockType))
                {
                    //入库类型
                    billView.Model.SetItemValueByID(billInfo.ID_InStockType, inStockType, maxCount - 1);
                    billView.InvokeFieldUpdateService(billInfo.ID_InStockType, maxCount - 1);
                    billView.RuleContainer.RaiseDataChanged(billInfo.ID_InStockType, parentEntryDataRow, new BOSActionExecuteContext(billView));
                }

                //单位
                billView.Model.SetItemValueByID(billInfo.ID_Unit, unitId, maxCount - 1);
                billView.InvokeFieldUpdateService(billInfo.ID_Unit, maxCount - 1);
                billView.RuleContainer.RaiseDataChanged(billInfo.ID_Unit, parentEntryDataRow, new BOSActionExecuteContext(billView));

                //辅助属性
                if (auxPropId > 0)
                {
                    RelatedFlexGroupField fldAuxProp = billView.BusinessInfo.GetField(billInfo.ID_AuxProp) as RelatedFlexGroupField;
                    IViewService viewService = ServiceHelper.GetService<IViewService>();
                    DynamicObject[] auxPropObjs = viewService.LoadFromCache(_Context,
                        new object[] { auxPropId },
                        fldAuxProp.RefFormDynamicObjectType);

                    billView.Model.DataObject.GetPropertyValue<DynamicObjectCollection>(billInfo.Entity_Entry)[maxCount - 1][billInfo.Entity_AuxProp + "_Id"] = auxPropId;
                    billView.Model.DataObject.GetPropertyValue<DynamicObjectCollection>(billInfo.Entity_Entry)[maxCount - 1][billInfo.Entity_AuxProp] = auxPropObjs == null || auxPropObjs.Count() == 0 ? null : auxPropObjs[0];

                    billView.InvokeFieldUpdateService(billInfo.ID_AuxProp, maxCount - 1);
                    billView.RuleContainer.RaiseDataChanged(billInfo.ID_AuxProp, parentEntryDataRow, new BOSActionExecuteContext(billView));
                }

                //批号
                if (!string.IsNullOrEmpty(lotText) && !string.IsNullOrWhiteSpace(lotText))
                {
                    LotField field = billView.Model.BillBusinessInfo.GetField(billInfo.ID_Lot) as LotField;

                    if (field.InputModel == LotField.Enum_InputModel.OnlySelect)
                    {
                        DynamicObject[] lotList = this._LotRepo.LoadByFilterString(string.Format($"FMaterialID = (SELECT ISNULL(FMASTERID,0) FROM T_BD_MATERIAL WHERE FMATERIALID = {materialId}) and FNumber = '{lotText}' and FCreateOrgId = '{billView.Model.DataObject.GetPropertyValue<long>(billInfo.Entity_Org + "_Id")}' and FBIZTYPE = 1 "));

                        if (lotList != null && lotList.Count() > 0)
                        {
                            billView.Model.SetValue(billInfo.ID_Lot, lotList[0].GetPropertyValue<long>("Id"), maxCount - 1);
                        }
                        else
                        {
                            billView.Model.SetValue(billInfo.ID_Lot, 0, maxCount - 1);
                        }
                    }
                    else
                    {
                        billView.Model.SetValue(billInfo.ID_Lot, lotText, maxCount - 1);
                    }

                    billView.InvokeFieldUpdateService(billInfo.ID_Lot, maxCount - 1);
                    billView.RuleContainer.RaiseDataChanged(billInfo.ID_Lot, parentEntryDataRow, new BOSActionExecuteContext(billView));
                }
                else
                {
                    LotField field = billView.Model.BillBusinessInfo.GetField(billInfo.ID_Lot) as LotField;

                    if (field.InputModel == LotField.Enum_InputModel.OnlySelect)
                    {
                        billView.Model.SetValue(billInfo.ID_Lot, 0, maxCount - 1);
                    }
                    else
                    {
                        billView.Model.SetValue(billInfo.ID_Lot, lotText, maxCount - 1);
                    }

                    billView.InvokeFieldUpdateService(billInfo.ID_Lot, maxCount - 1);
                    billView.RuleContainer.RaiseDataChanged(billInfo.ID_Lot, parentEntryDataRow, new BOSActionExecuteContext(billView));
                }

                //仓库
                if (stockId > 0)
                {
                    billView.Model.SetItemValueByID(billInfo.ID_Stock, stockId, maxCount - 1);
                    billView.InvokeFieldUpdateService(billInfo.ID_Stock, maxCount - 1);
                    billView.RuleContainer.RaiseDataChanged(billInfo.ID_Stock, parentEntryDataRow, new BOSActionExecuteContext(billView));
                }
                //仓位
                if (stockLocId > 0)
                {
                    billView.Model.SetItemValueByID(billInfo.ID_StockLoc, stockLocId, maxCount - 1);
                    billView.InvokeFieldUpdateService(billInfo.ID_StockLoc, maxCount - 1);
                    billView.RuleContainer.RaiseDataChanged(billInfo.ID_StockLoc, parentEntryDataRow, new BOSActionExecuteContext(billView));
                }

                if (stockId2 > 0)
                {
                    //调入仓库
                    billView.Model.SetItemValueByID(billInfo.ID_Stock2, stockId2, maxCount - 1);
                    billView.InvokeFieldUpdateService(billInfo.ID_Stock2, maxCount - 1);
                    billView.RuleContainer.RaiseDataChanged(billInfo.ID_Stock2, parentEntryDataRow, new BOSActionExecuteContext(billView));
                }

                if (stockLocId2 > 0)
                {
                    //调入仓位
                    billView.Model.SetItemValueByID(billInfo.ID_StockLoc2, stockLocId2, maxCount - 1);
                    billView.InvokeFieldUpdateService(billInfo.ID_StockLoc2, maxCount - 1);
                    billView.RuleContainer.RaiseDataChanged(billInfo.ID_StockLoc2, parentEntryDataRow, new BOSActionExecuteContext(billView));
                }

                //实际换算率
                //if (billInfo.Entity_RealConvertRatio != string.Empty)
                //{
                //    billView.Model.SetValue(billInfo.ID_RealConvertRatio, realConvertRatio, seq - 1);
                //}

                //应收数量
                billView.Model.SetValue(billInfo.ID_MustQty, mustQty, maxCount - 1);
                billView.InvokeFieldUpdateService(billInfo.ID_MustQty, maxCount - 1);
                billView.RuleContainer.RaiseDataChanged(billInfo.ID_MustQty, parentEntryDataRow, new BOSActionExecuteContext(billView));

                //实收数量
                billView.Model.SetValue(billInfo.ID_Qty, qty, maxCount - 1);
                billView.InvokeFieldUpdateService(billInfo.ID_Qty, maxCount - 1);
                billView.RuleContainer.RaiseDataChanged(billInfo.ID_Qty, parentEntryDataRow, new BOSActionExecuteContext(billView));

                if (workOrderId > 0)
                {
                    //生产工单内码
                    billView.Model.SetValue(billInfo.ID_WorkOrderId, workOrderId, maxCount - 1);
                    billView.InvokeFieldUpdateService(billInfo.ID_WorkOrderId, maxCount - 1);
                    billView.RuleContainer.RaiseDataChanged(billInfo.ID_WorkOrderId, parentEntryDataRow, new BOSActionExecuteContext(billView));
                }

                if (!string.IsNullOrWhiteSpace(workOrderBillNo))
                {
                    //生产工单编号
                    billView.Model.SetValue(billInfo.ID_WorkOrderBillNo, workOrderBillNo, maxCount - 1);
                    billView.InvokeFieldUpdateService(billInfo.ID_WorkOrderBillNo, maxCount - 1);
                    billView.RuleContainer.RaiseDataChanged(billInfo.ID_WorkOrderBillNo, parentEntryDataRow, new BOSActionExecuteContext(billView));
                }

                if (produceDate != null && produceDate.HasValue)
                {
                    //生产日期
                    billView.Model.SetValue(billInfo.ID_ProduceDate, produceDate, maxCount - 1);
                    billView.InvokeFieldUpdateService(billInfo.ID_ProduceDate, maxCount - 1);
                    billView.RuleContainer.RaiseDataChanged(billInfo.ID_ProduceDate, parentEntryDataRow, new BOSActionExecuteContext(billView));
                }

                if (expiryDate != null && expiryDate.HasValue)
                {
                    //有效期至
                    billView.Model.SetValue(billInfo.ID_ExpiryDate, expiryDate, maxCount - 1);
                    billView.InvokeFieldUpdateService(billInfo.ID_ExpiryDate, maxCount - 1);
                    billView.RuleContainer.RaiseDataChanged(billInfo.ID_ExpiryDate, parentEntryDataRow, new BOSActionExecuteContext(billView));
                }
            }

            DynamicObjectCollection parentEntryData2 = (DynamicObjectCollection)billView.Model.DataObject[billInfo.Entity_Entry];

            if (parentEntryData2.Count() > 0)
            {
                DynamicObject parentEntryDataItem = null;
                int iAllCount = 0;
                iAllCount = parentEntryData2.Count;
                for (int i = iAllCount - 1; i >= 0; i--)
                {
                    parentEntryDataItem = parentEntryData2[i];

                    long parentEntryRowId = parentEntryDataItem.GetPropertyValue<long>("ID");

                    long parentEntryMaterialId = parentEntryDataItem.GetPropertyValue<long>(billInfo.Entity_Material + "_Id");
                    long parentEntryStockId = parentEntryDataItem.GetPropertyValue<long>(billInfo.Entity_Stock + "_Id");
                    long parentEntryStockLocId = parentEntryDataItem.GetPropertyValue<long>(billInfo.Entity_StockLoc + "_Id");
                    long parentEntryUnitId = parentEntryDataItem.GetPropertyValue<long>(billInfo.Entity_Unit + "_Id");
                    long parentEntryLotId = parentEntryDataItem.GetPropertyValue<long>(billInfo.Entity_Lot + "_Id");
                    string parentEntryLotText = (parentEntryDataItem.GetPropertyValue<string>(billInfo.Entity_Lot + "_Text") == null
                        || string.IsNullOrWhiteSpace(parentEntryDataItem.GetPropertyValue<string>(billInfo.Entity_Lot + "_Text")))
                        ? string.Empty : parentEntryDataItem.GetPropertyValue<string>(billInfo.Entity_Lot + "_Text");

                    decimal parentEntryQty = parentEntryDataItem.GetPropertyValue<decimal>(billInfo.Entity_Qty);

                    DateTime? parentProduceDate = (parentEntryDataItem.GetPropertyValue<DateTime?>(billInfo.Entity_ProduceDate) == null
                                                    || !parentEntryDataItem.GetPropertyValue<DateTime?>(billInfo.Entity_ProduceDate).HasValue
                                                    || parentEntryDataItem.GetPropertyValue<DateTime?>(billInfo.Entity_ProduceDate) == DateTime.MinValue)
                                                  ? null : parentEntryDataItem.GetPropertyValue<DateTime?>(billInfo.Entity_ProduceDate);
                    DateTime? parentExpiryDate = (parentEntryDataItem.GetPropertyValue<DateTime?>(billInfo.Entity_ExpiryDate) == null
                                                    || !parentEntryDataItem.GetPropertyValue<DateTime?>(billInfo.Entity_ExpiryDate).HasValue
                                                    || parentEntryDataItem.GetPropertyValue<DateTime?>(billInfo.Entity_ExpiryDate) == DateTime.MinValue)
                                                  ? null : parentEntryDataItem.GetPropertyValue<DateTime?>(billInfo.Entity_ExpiryDate);

                    List<MESToERPBillSetDto> scanBarCodeEntryData = mesToERPBillSetDtoList
                        .Where(data => data.MaterialId == parentEntryMaterialId
                                    && (
                                            (string.IsNullOrEmpty(data.LotText)
                                            || string.IsNullOrWhiteSpace(data.LotText)
                                            ) ? string.Empty : data.LotText
                                        ) == parentEntryLotText
                                    && data.UnitId == parentEntryUnitId
                                    && data.StockId == parentEntryStockId
                                    && data.StockLocId == parentEntryStockLocId
                                    && (
                                            (data.ProduceDate == null || !data.ProduceDate.HasValue || data.ProduceDate == DateTime.MinValue) ? null : data.ProduceDate
                                       )
                                        == parentProduceDate
                                    && (
                                            (data.ExpiryDate == null || !data.ExpiryDate.HasValue || data.ExpiryDate == DateTime.MinValue) ? null : data.ExpiryDate
                                       )
                                        == parentExpiryDate).ToList();

                    if (scanBarCodeEntryData == null || scanBarCodeEntryData.Count() == 0)
                    {
                        parentEntryData2.Remove(parentEntryDataItem);
                    }
                }
            }

            DynamicObjectCollection parentEntryData3 = (DynamicObjectCollection)billView.Model.DataObject[billInfo.Entity_Entry];

            if (parentEntryData3 != null && parentEntryData3.Count() > 0)
            {
                for (int i = 0; i < parentEntryData3.Count(); i++)
                {
                    parentEntryData3[i].SetPropertyValue("Seq", i + 1);
                }
            }
            else
            {
                return null;
            }

            billView.UpdateView(billInfo.ID_Entry);

            return billView;
        }

        /// <summary>
        /// 手工方式生成生产补料单（生产补料记录源单类型为生产订单的）
        /// </summary>
        /// <param name="billView">生成的单据billView</param>
        /// <param name="_Context"></param>
        /// <param name="mesToERPBillSetDtoList">用于生成单张单据的详细信息列表</param>
        /// <returns></returns>
        public virtual IBillView SpecialOutStockSetForPRDFeedMtrlByDtoListAndPRDMO
        (
            IBillView billView
            , ERPBillInfoDto billInfo
            , List<MESToERPBillSetDto> mesToERPBillSetDtoList)
        {
            if (mesToERPBillSetDtoList == null || mesToERPBillSetDtoList.Count() == 0)
            {
                return billView;
            }

            foreach (MESToERPBillSetDto item in mesToERPBillSetDtoList)
            {
                if (item.MaterialId > 0)
                {
                    DynamicObject material = this._MaterialRepo.LoadSingle(item.MaterialId);

                    if (material != null
                        && (material.GetPropertyValue<DynamicObjectCollection>("MaterialStock")[0].GetPropertyValue<bool>("IsBatchManage")) == false)
                    {
                        item.LotText = string.Empty;
                    }

                    if (material != null
                        && (material.GetPropertyValue<DynamicObjectCollection>("MaterialStock")[0].GetPropertyValue<bool>("IsKFPeriod")) == false)
                    {
                        item.ProduceDate = null;
                        item.ExpiryDate = null;
                    }
                }

                if (item.StockId > 0)
                {
                    DynamicObject stock = this._StockRepo.LoadSingle(item.StockId);

                    if (stock != null
                        && stock.GetPropertyValue<bool>("IsOpenLocation") == false)
                    {
                        item.StockLocId = 0;
                    }
                }

                if (item.StockId2 > 0)
                {
                    DynamicObject stock = this._StockRepo.LoadSingle(item.StockId2);

                    if (stock != null
                        && stock.GetPropertyValue<bool>("IsOpenLocation") == false)
                    {
                        item.StockLocId2 = 0;
                    }
                }
            }

            var billEntrySetList = mesToERPBillSetDtoList.GroupBy
            (
                data => new
                {
                    ERPSourceBillFormId = data.ERPSourceBillFormId,
                    ERPSourceBillId = data.ERPSourceBillId,
                    ERPSourceBillNo = data.ERPSourceBillNo,
                    ERPSourceBillEntryId = data.ERPSourceEntryId,
                    ERPTargetBillFormId = data.ERPTargetBillFormId,
                    MaterialId = data.MaterialId,
                    UnitId = data.UnitId,
                    AuxPropId = data.AuxPropId,
                    LotText = data.LotText,
                    StockId = data.StockId,
                    StockLocId = data.StockLocId,
                    StockId2 = data.StockId2,
                    StockLocId2 = data.StockLocId2,
                    FeedReasonId = data.FeedReasonId,
                    WorkOrderId = data.WorkOrderId,
                    WorkOrderBillNo = data.WorkOrderBillNo,
                    ProduceDate = data.ProduceDate,
                    ExpiryDate = data.ExpiryDate
                }
            ).Select(data => (new
            {
                GbyData = data.Key,
                MustQty = data.Sum(t => t.MustQty),
                Qty = data.Sum(t => t.Qty)
            }
            )).ToList();

            for (int i = 0; i < billView.Model.GetEntryRowCount(billInfo.ID_Entry); i++)
            {
                if (billView.Model.GetValue(billInfo.ID_Material, i) == null)
                {
                    billView.Model.DeleteEntryRow(billInfo.ID_Entry, i);
                }
            }

            foreach (var billEntrySet in billEntrySetList)
            {
                string erpSourceBillFormId = billEntrySet.GbyData.ERPSourceBillFormId;
                long erpSourceBillId = billEntrySet.GbyData.ERPSourceBillId;
                string erpSourceBillNo = billEntrySet.GbyData.ERPSourceBillNo;
                long erpSourceBillEntryId = billEntrySet.GbyData.ERPSourceBillEntryId;
                string erpTargetBillFormId = billEntrySet.GbyData.ERPTargetBillFormId;

                long materialId = billEntrySet.GbyData.MaterialId;
                long unitId = billEntrySet.GbyData.UnitId;
                long auxPropId = billEntrySet.GbyData.AuxPropId;
                string lotText = billEntrySet.GbyData.LotText;

                long stockId = billEntrySet.GbyData.StockId;
                long stockLocId = billEntrySet.GbyData.StockLocId;
                long stockId2 = billEntrySet.GbyData.StockId2;
                long stockLocId2 = billEntrySet.GbyData.StockLocId2;

                string feedReasonId = billEntrySet.GbyData.FeedReasonId;

                long workOrderId = billEntrySet.GbyData.WorkOrderId;
                string workOrderBillNo = billEntrySet.GbyData.WorkOrderBillNo;

                DateTime? produceDate = billEntrySet.GbyData.ProduceDate;
                DateTime? expiryDate = billEntrySet.GbyData.ExpiryDate;

                decimal mustQty = billEntrySet.MustQty;
                decimal qty = billEntrySet.Qty;

                billView.Model.CreateNewEntryRow(billInfo.ID_Entry);

                int maxCount = billView.Model.GetEntryRowCount(billInfo.ID_Entry);

                billView.Model.SetEntryCurrentRowIndex(billInfo.ID_Entry, maxCount - 1);

                DynamicObject parentEntryDataRow = billView.Model.DataObject.GetPropertyValue<DynamicObjectCollection>(billInfo.Entity_Entry)
                       .ToList().Where(row => Convert.ToInt32(row["Seq"]) == maxCount).FirstOrDefault();

                //物料
                billView.Model.SetItemValueByID(billInfo.ID_Material, materialId, maxCount - 1);
                billView.InvokeFieldUpdateService(billInfo.ID_Material, maxCount - 1);
                billView.RuleContainer.RaiseDataChanged(billInfo.ID_Material, parentEntryDataRow, new BOSActionExecuteContext(billView));

                //单位
                billView.Model.SetItemValueByID(billInfo.ID_Unit, unitId, maxCount - 1);
                billView.InvokeFieldUpdateService(billInfo.ID_Unit, maxCount - 1);
                billView.RuleContainer.RaiseDataChanged(billInfo.ID_Unit, parentEntryDataRow, new BOSActionExecuteContext(billView));

                //辅助属性
                if (auxPropId > 0)
                {
                    RelatedFlexGroupField fldAuxProp = billView.BusinessInfo.GetField(billInfo.ID_AuxProp) as RelatedFlexGroupField;
                    IViewService viewService = ServiceHelper.GetService<IViewService>();
                    DynamicObject[] auxPropObjs = viewService.LoadFromCache(_Context,
                        new object[] { auxPropId },
                        fldAuxProp.RefFormDynamicObjectType);

                    billView.Model.DataObject.GetPropertyValue<DynamicObjectCollection>(billInfo.Entity_Entry)[maxCount - 1][billInfo.Entity_AuxProp + "_Id"] = auxPropId;
                    billView.Model.DataObject.GetPropertyValue<DynamicObjectCollection>(billInfo.Entity_Entry)[maxCount - 1][billInfo.Entity_AuxProp] = auxPropObjs == null || auxPropObjs.Count() == 0 ? null : auxPropObjs[0];

                    billView.InvokeFieldUpdateService(billInfo.ID_AuxProp, maxCount - 1);
                    billView.RuleContainer.RaiseDataChanged(billInfo.ID_AuxProp, parentEntryDataRow, new BOSActionExecuteContext(billView));
                }

                //批号
                if (!string.IsNullOrEmpty(lotText) && !string.IsNullOrWhiteSpace(lotText))
                {
                    LotField field = billView.Model.BillBusinessInfo.GetField(billInfo.ID_Lot) as LotField;

                    if (field.InputModel == LotField.Enum_InputModel.OnlySelect)
                    {
                        DynamicObject[] lotList = this._LotRepo.LoadByFilterString(string.Format($"FMaterialID = (SELECT ISNULL(FMASTERID,0) FROM T_BD_MATERIAL WHERE FMATERIALID = {materialId}) and FNumber = '{lotText}' and FCreateOrgId = '{billView.Model.DataObject.GetPropertyValue<long>(billInfo.Entity_Org + "_Id")}' and FBIZTYPE = 1 "));

                        if (lotList != null && lotList.Count() > 0)
                        {
                            billView.Model.SetValue(billInfo.ID_Lot, lotList[0].GetPropertyValue<long>("Id"), maxCount - 1);
                        }
                        else
                        {
                            billView.Model.SetValue(billInfo.ID_Lot, 0, maxCount - 1);
                        }
                    }
                    else
                    {
                        billView.Model.SetValue(billInfo.ID_Lot, lotText, maxCount - 1);
                    }

                    billView.InvokeFieldUpdateService(billInfo.ID_Lot, maxCount - 1);
                    billView.RuleContainer.RaiseDataChanged(billInfo.ID_Lot, parentEntryDataRow, new BOSActionExecuteContext(billView));
                }
                else
                {
                    LotField field = billView.Model.BillBusinessInfo.GetField(billInfo.ID_Lot) as LotField;

                    if (field.InputModel == LotField.Enum_InputModel.OnlySelect)
                    {
                        billView.Model.SetValue(billInfo.ID_Lot, 0, maxCount - 1);
                    }
                    else
                    {
                        billView.Model.SetValue(billInfo.ID_Lot, lotText, maxCount - 1);
                    }

                    billView.InvokeFieldUpdateService(billInfo.ID_Lot, maxCount - 1);
                    billView.RuleContainer.RaiseDataChanged(billInfo.ID_Lot, parentEntryDataRow, new BOSActionExecuteContext(billView));
                }

                //仓库
                if (stockId > 0)
                {
                    billView.Model.SetItemValueByID(billInfo.ID_Stock, stockId, maxCount - 1);
                    billView.InvokeFieldUpdateService(billInfo.ID_Stock, maxCount - 1);
                    billView.RuleContainer.RaiseDataChanged(billInfo.ID_Stock, parentEntryDataRow, new BOSActionExecuteContext(billView));
                }
                //仓位
                if (stockLocId > 0)
                {
                    billView.Model.SetItemValueByID(billInfo.ID_StockLoc, stockLocId, maxCount - 1);
                    billView.InvokeFieldUpdateService(billInfo.ID_StockLoc, maxCount - 1);
                    billView.RuleContainer.RaiseDataChanged(billInfo.ID_StockLoc, parentEntryDataRow, new BOSActionExecuteContext(billView));
                }

                //实际换算率
                //if (billInfo.Entity_RealConvertRatio != string.Empty)
                //{
                //    billView.Model.SetValue(billInfo.ID_RealConvertRatio, realConvertRatio, seq - 1);
                //}

                //应收数量
                billView.Model.SetValue(billInfo.ID_MustQty, mustQty, maxCount - 1);
                billView.InvokeFieldUpdateService(billInfo.ID_MustQty, maxCount - 1);
                billView.RuleContainer.RaiseDataChanged(billInfo.ID_MustQty, parentEntryDataRow, new BOSActionExecuteContext(billView));

                //实收数量
                billView.Model.SetValue(billInfo.ID_Qty, qty, maxCount - 1);
                billView.InvokeFieldUpdateService(billInfo.ID_Qty, maxCount - 1);
                billView.RuleContainer.RaiseDataChanged(billInfo.ID_Qty, parentEntryDataRow, new BOSActionExecuteContext(billView));

                if (!string.IsNullOrWhiteSpace(erpSourceBillNo) && erpSourceBillId > 0 && erpSourceBillEntryId > 0)
                {
                    //生产订单编号
                    billView.Model.SetValue("FMoBillNo", erpSourceBillNo, maxCount - 1);
                    billView.InvokeFieldUpdateService("FMoBillNo", maxCount - 1);
                    billView.RuleContainer.RaiseDataChanged("FMoBillNo", parentEntryDataRow, new BOSActionExecuteContext(billView));

                    //生产订单内码
                    billView.Model.SetValue("FMoId", erpSourceBillId, maxCount - 1);
                    billView.InvokeFieldUpdateService("FMoId", maxCount - 1);
                    billView.RuleContainer.RaiseDataChanged("FMoId", parentEntryDataRow, new BOSActionExecuteContext(billView));

                    //生产订单行内码
                    billView.Model.SetValue("FMoEntryId", erpSourceBillEntryId, maxCount - 1);
                    billView.InvokeFieldUpdateService("FMoEntryId", maxCount - 1);
                    billView.RuleContainer.RaiseDataChanged("FMoEntryId", parentEntryDataRow, new BOSActionExecuteContext(billView));

                    DynamicObject moInfoAndPPBOMInfoByMOIdAndMOEntryId = this.GetPRDMOInfoAndPPBOMInfoByMOIdAndMOEntryId
                        (billView.Model.DataObject.GetPropertyValue<long>(billInfo.Entity_Org + "_Id"), erpSourceBillId, erpSourceBillEntryId);

                    if (moInfoAndPPBOMInfoByMOIdAndMOEntryId != null)
                    {
                        //车间
                        billView.Model.SetValue("FEntryWorkShopId", moInfoAndPPBOMInfoByMOIdAndMOEntryId.GetPropertyValue<long>("WorkShopId"), maxCount - 1);
                        billView.InvokeFieldUpdateService("FEntryWorkShopId", maxCount - 1);
                        billView.RuleContainer.RaiseDataChanged("FEntryWorkShopId", parentEntryDataRow, new BOSActionExecuteContext(billView));

                        //生产订单行号
                        billView.Model.SetValue("FMoEntrySeq", moInfoAndPPBOMInfoByMOIdAndMOEntryId.GetPropertyValue<int>("MOSeq"), maxCount - 1);
                        billView.InvokeFieldUpdateService("FMoEntrySeq", maxCount - 1);
                        billView.RuleContainer.RaiseDataChanged("FMoEntrySeq", parentEntryDataRow, new BOSActionExecuteContext(billView));

                        //系统源单编号
                        billView.Model.SetValue("FEntrySrcBillNo", moInfoAndPPBOMInfoByMOIdAndMOEntryId.GetPropertyValue<string>("PPBOMBillNo"), maxCount - 1);
                        billView.InvokeFieldUpdateService("FEntrySrcBillNo", maxCount - 1);
                        billView.RuleContainer.RaiseDataChanged("FEntrySrcBillNo", parentEntryDataRow, new BOSActionExecuteContext(billView));

                        //系统源单内码
                        billView.Model.SetValue("FEntrySrcInterId", moInfoAndPPBOMInfoByMOIdAndMOEntryId.GetPropertyValue<long>("PPBOMId"), maxCount - 1);
                        billView.InvokeFieldUpdateService("FEntrySrcInterId", maxCount - 1);
                        billView.RuleContainer.RaiseDataChanged("FEntrySrcInterId", parentEntryDataRow, new BOSActionExecuteContext(billView));

                        //用料清单编号
                        billView.Model.SetValue("FPPBomBillNo", moInfoAndPPBOMInfoByMOIdAndMOEntryId.GetPropertyValue<string>("PPBOMBillNo"), maxCount - 1);
                        billView.InvokeFieldUpdateService("FPPBomBillNo", maxCount - 1);
                        billView.RuleContainer.RaiseDataChanged("FPPBomBillNo", parentEntryDataRow, new BOSActionExecuteContext(billView));

                        //产品编码
                        billView.Model.SetValue("FParentMaterialId", moInfoAndPPBOMInfoByMOIdAndMOEntryId.GetPropertyValue<long>("MOMaterialId"), maxCount - 1);
                        billView.InvokeFieldUpdateService("FParentMaterialId", maxCount - 1);
                        billView.RuleContainer.RaiseDataChanged("FParentMaterialId", parentEntryDataRow, new BOSActionExecuteContext(billView));

                        //产品货主类型
                        billView.Model.SetValue("FParentOwnerTypeId", moInfoAndPPBOMInfoByMOIdAndMOEntryId.GetPropertyValue<string>("MOInStockOwnerTypeId"), maxCount - 1);
                        billView.InvokeFieldUpdateService("FParentOwnerTypeId", maxCount - 1);
                        billView.RuleContainer.RaiseDataChanged("FParentOwnerTypeId", parentEntryDataRow, new BOSActionExecuteContext(billView));

                        //产品货主
                        billView.Model.SetValue("FParentOwnerId", moInfoAndPPBOMInfoByMOIdAndMOEntryId.GetPropertyValue<string>("MOInStockOwnerId"), maxCount - 1);
                        billView.InvokeFieldUpdateService("FParentOwnerId", maxCount - 1);
                        billView.RuleContainer.RaiseDataChanged("FParentOwnerId", parentEntryDataRow, new BOSActionExecuteContext(billView));
                    }
                }

                if (!string.IsNullOrWhiteSpace(feedReasonId))
                {
                    //补料原因
                    billView.Model.SetValue(billInfo.ID_FeedReason, feedReasonId, maxCount - 1);
                    billView.InvokeFieldUpdateService(billInfo.ID_FeedReason, maxCount - 1);
                    billView.RuleContainer.RaiseDataChanged(billInfo.ID_FeedReason, parentEntryDataRow, new BOSActionExecuteContext(billView));
                }

                if (workOrderId > 0)
                {
                    //生产工单内码
                    billView.Model.SetValue(billInfo.ID_WorkOrderId, workOrderId, maxCount - 1);
                    billView.InvokeFieldUpdateService(billInfo.ID_WorkOrderId, maxCount - 1);
                    billView.RuleContainer.RaiseDataChanged(billInfo.ID_WorkOrderId, parentEntryDataRow, new BOSActionExecuteContext(billView));
                }

                if (!string.IsNullOrWhiteSpace(workOrderBillNo))
                {
                    //生产工单编号
                    billView.Model.SetValue(billInfo.ID_WorkOrderBillNo, workOrderBillNo, maxCount - 1);
                    billView.InvokeFieldUpdateService(billInfo.ID_WorkOrderBillNo, maxCount - 1);
                    billView.RuleContainer.RaiseDataChanged(billInfo.ID_WorkOrderBillNo, parentEntryDataRow, new BOSActionExecuteContext(billView));
                }

                if (produceDate != null && produceDate.HasValue)
                {
                    //生产日期
                    billView.Model.SetValue(billInfo.ID_ProduceDate, produceDate, maxCount - 1);
                    billView.InvokeFieldUpdateService(billInfo.ID_ProduceDate, maxCount - 1);
                    billView.RuleContainer.RaiseDataChanged(billInfo.ID_ProduceDate, parentEntryDataRow, new BOSActionExecuteContext(billView));
                }

                if (expiryDate != null && expiryDate.HasValue)
                {
                    //有效期至
                    billView.Model.SetValue(billInfo.ID_ExpiryDate, expiryDate, maxCount - 1);
                    billView.InvokeFieldUpdateService(billInfo.ID_ExpiryDate, maxCount - 1);
                    billView.RuleContainer.RaiseDataChanged(billInfo.ID_ExpiryDate, parentEntryDataRow, new BOSActionExecuteContext(billView));
                }
            }

            DynamicObjectCollection parentEntryData2 = (DynamicObjectCollection)billView.Model.DataObject[billInfo.Entity_Entry];

            if (parentEntryData2.Count() > 0)
            {
                DynamicObject parentEntryDataItem = null;
                int iAllCount = 0;
                iAllCount = parentEntryData2.Count;

                for (int i = iAllCount - 1; i >= 0; i--)
                {
                    parentEntryDataItem = parentEntryData2[i];

                    long parentEntryRowId = parentEntryDataItem.GetPropertyValue<long>("ID");

                    long parentEntryMaterialId = parentEntryDataItem.GetPropertyValue<long>(billInfo.Entity_Material + "_Id");
                    long parentEntryStockId = parentEntryDataItem.GetPropertyValue<long>(billInfo.Entity_Stock + "_Id");
                    long parentEntryStockLocId = parentEntryDataItem.GetPropertyValue<long>(billInfo.Entity_StockLoc + "_Id");
                    long parentEntryUnitId = parentEntryDataItem.GetPropertyValue<long>(billInfo.Entity_Unit + "_Id");
                    long parentEntryLotId = parentEntryDataItem.GetPropertyValue<long>(billInfo.Entity_Lot + "_Id");
                    string parentEntryLotText = (parentEntryDataItem.GetPropertyValue<string>(billInfo.Entity_Lot + "_Text") == null
                        || string.IsNullOrWhiteSpace(parentEntryDataItem.GetPropertyValue<string>(billInfo.Entity_Lot + "_Text")))
                        ? string.Empty : parentEntryDataItem.GetPropertyValue<string>(billInfo.Entity_Lot + "_Text");

                    string feedReasonId = parentEntryDataItem.GetPropertyValue<string>(billInfo.Entity_FeedReason + "_Id");
                    decimal parentEntryQty = parentEntryDataItem.GetPropertyValue<decimal>(billInfo.Entity_Qty);

                    DateTime? parentProduceDate = (parentEntryDataItem.GetPropertyValue<DateTime?>(billInfo.Entity_ProduceDate) == null
                                                    || !parentEntryDataItem.GetPropertyValue<DateTime?>(billInfo.Entity_ProduceDate).HasValue
                                                    || parentEntryDataItem.GetPropertyValue<DateTime?>(billInfo.Entity_ProduceDate) == DateTime.MinValue)
                                                  ? null : parentEntryDataItem.GetPropertyValue<DateTime?>(billInfo.Entity_ProduceDate);
                    DateTime? parentExpiryDate = (parentEntryDataItem.GetPropertyValue<DateTime?>(billInfo.Entity_ExpiryDate) == null
                                                    || !parentEntryDataItem.GetPropertyValue<DateTime?>(billInfo.Entity_ExpiryDate).HasValue
                                                    || parentEntryDataItem.GetPropertyValue<DateTime?>(billInfo.Entity_ExpiryDate) == DateTime.MinValue)
                                                  ? null : parentEntryDataItem.GetPropertyValue<DateTime?>(billInfo.Entity_ExpiryDate);

                    List<MESToERPBillSetDto> scanBarCodeEntryData = mesToERPBillSetDtoList
                        .Where(data => data.MaterialId == parentEntryMaterialId
                                    && (
                                            (string.IsNullOrEmpty(data.LotText)
                                            || string.IsNullOrWhiteSpace(data.LotText)
                                            ) ? string.Empty : data.LotText
                                        ) == parentEntryLotText
                                    && data.UnitId == parentEntryUnitId
                                    && data.StockId == parentEntryStockId
                                    && data.StockLocId == parentEntryStockLocId
                                    && data.FeedReasonId.Equals(feedReasonId, StringComparison.OrdinalIgnoreCase)
                                    && (
                                            (data.ProduceDate == null || !data.ProduceDate.HasValue || data.ProduceDate == DateTime.MinValue) ? null : data.ProduceDate
                                       )
                                        == parentProduceDate
                                    && (
                                            (data.ExpiryDate == null || !data.ExpiryDate.HasValue || data.ExpiryDate == DateTime.MinValue) ? null : data.ExpiryDate
                                       )
                                        == parentExpiryDate).ToList();

                    if (scanBarCodeEntryData == null || scanBarCodeEntryData.Count() == 0 || parentEntryQty == 0)
                    {
                        parentEntryData2.Remove(parentEntryDataItem);
                    }
                }
            }

            DynamicObjectCollection parentEntryData3 = (DynamicObjectCollection)billView.Model.DataObject[billInfo.Entity_Entry];

            if (parentEntryData3 != null && parentEntryData3.Count() > 0)
            {
                for (int i = 0; i < parentEntryData3.Count(); i++)
                {
                    parentEntryData3[i].SetPropertyValue("Seq", i + 1);
                }
            }
            else
            {
                return null;
            }

            billView.UpdateView(billInfo.ID_Entry);

            return billView;
        }

        /// <summary>
        /// 手工方式生成委外补料单（委外补料记录源单类型为生产订单的）
        /// </summary>
        /// <param name="billView">生成的单据billView</param>
        /// <param name="_Context"></param>
        /// <param name="mesToERPBillSetDtoList">用于生成单张单据的详细信息列表</param>
        /// <returns></returns>
        public virtual IBillView SpecialOutStockSetForSUBFeedMtrlByDtoList
        (
            IBillView billView
            , ERPBillInfoDto billInfo
            , List<MESToERPBillSetDto> mesToERPBillSetDtoList)
        {
            if (mesToERPBillSetDtoList == null || mesToERPBillSetDtoList.Count() == 0)
            {
                return billView;
            }

            foreach (MESToERPBillSetDto item in mesToERPBillSetDtoList)
            {
                if (item.MaterialId > 0)
                {
                    DynamicObject material = this._MaterialRepo.LoadSingle(item.MaterialId);

                    if (material != null
                        && (material.GetPropertyValue<DynamicObjectCollection>("MaterialStock")[0].GetPropertyValue<bool>("IsBatchManage")) == false)
                    {
                        item.LotText = string.Empty;
                    }

                    if (material != null
                        && (material.GetPropertyValue<DynamicObjectCollection>("MaterialStock")[0].GetPropertyValue<bool>("IsKFPeriod")) == false)
                    {
                        item.ProduceDate = null;
                        item.ExpiryDate = null;
                    }
                }

                if (item.StockId > 0)
                {
                    DynamicObject stock = this._StockRepo.LoadSingle(item.StockId);

                    if (stock != null
                        && stock.GetPropertyValue<bool>("IsOpenLocation") == false)
                    {
                        item.StockLocId = 0;
                    }
                }

                if (item.StockId2 > 0)
                {
                    DynamicObject stock = this._StockRepo.LoadSingle(item.StockId2);

                    if (stock != null
                        && stock.GetPropertyValue<bool>("IsOpenLocation") == false)
                    {
                        item.StockLocId2 = 0;
                    }
                }
            }

            var billEntrySetList = mesToERPBillSetDtoList.GroupBy
            (
                data => new
                {
                    ERPSourceBillFormId = data.ERPSourceBillFormId,
                    ERPSourceBillId = data.ERPSourceBillId,
                    ERPSourceBillNo = data.ERPSourceBillNo,
                    ERPSourceBillEntryId = data.ERPSourceEntryId,
                    ERPTargetBillFormId = data.ERPTargetBillFormId,
                    MaterialId = data.MaterialId,
                    UnitId = data.UnitId,
                    AuxPropId = data.AuxPropId,
                    LotText = data.LotText,
                    StockId = data.StockId,
                    StockLocId = data.StockLocId,
                    StockId2 = data.StockId2,
                    StockLocId2 = data.StockLocId2,
                    FeedReasonId = data.FeedReasonId,
                    ProduceDate = data.ProduceDate,
                    ExpiryDate = data.ExpiryDate
                }
            ).Select(data => (new
            {
                GbyData = data.Key,
                MustQty = data.Sum(t => t.MustQty),
                Qty = data.Sum(t => t.Qty)
            }
            )).ToList();

            for (int i = 0; i < billView.Model.GetEntryRowCount(billInfo.ID_Entry); i++)
            {
                if (billView.Model.GetValue(billInfo.ID_Material, i) == null)
                {
                    billView.Model.DeleteEntryRow(billInfo.ID_Entry, i);
                }
            }

            foreach (var billEntrySet in billEntrySetList)
            {
                string erpSourceBillFormId = billEntrySet.GbyData.ERPSourceBillFormId;
                long erpSourceBillId = billEntrySet.GbyData.ERPSourceBillId;
                string erpSourceBillNo = billEntrySet.GbyData.ERPSourceBillNo;
                long erpSourceBillEntryId = billEntrySet.GbyData.ERPSourceBillEntryId;
                string erpTargetBillFormId = billEntrySet.GbyData.ERPTargetBillFormId;

                long materialId = billEntrySet.GbyData.MaterialId;
                long unitId = billEntrySet.GbyData.UnitId;
                long auxPropId = billEntrySet.GbyData.AuxPropId;
                string lotText = billEntrySet.GbyData.LotText;

                long stockId = billEntrySet.GbyData.StockId;
                long stockLocId = billEntrySet.GbyData.StockLocId;
                long stockId2 = billEntrySet.GbyData.StockId2;
                long stockLocId2 = billEntrySet.GbyData.StockLocId2;

                string feedReasonId = billEntrySet.GbyData.FeedReasonId;

                DateTime? produceDate = billEntrySet.GbyData.ProduceDate;
                DateTime? expiryDate = billEntrySet.GbyData.ExpiryDate;

                decimal mustQty = billEntrySet.MustQty;
                decimal qty = billEntrySet.Qty;

                billView.Model.CreateNewEntryRow(billInfo.ID_Entry);

                int maxCount = billView.Model.GetEntryRowCount(billInfo.ID_Entry);

                billView.Model.SetEntryCurrentRowIndex(billInfo.ID_Entry, maxCount - 1);

                DynamicObject parentEntryDataRow = billView.Model.DataObject.GetPropertyValue<DynamicObjectCollection>(billInfo.Entity_Entry)
                       .ToList().Where(row => Convert.ToInt32(row["Seq"]) == maxCount).FirstOrDefault();

                //物料
                billView.Model.SetItemValueByID(billInfo.ID_Material, materialId, maxCount - 1);
                billView.InvokeFieldUpdateService(billInfo.ID_Material, maxCount - 1);
                billView.RuleContainer.RaiseDataChanged(billInfo.ID_Material, parentEntryDataRow, new BOSActionExecuteContext(billView));

                //单位
                billView.Model.SetItemValueByID(billInfo.ID_Unit, unitId, maxCount - 1);
                billView.InvokeFieldUpdateService(billInfo.ID_Unit, maxCount - 1);
                billView.RuleContainer.RaiseDataChanged(billInfo.ID_Unit, parentEntryDataRow, new BOSActionExecuteContext(billView));

                //辅助属性
                if (auxPropId > 0)
                {
                    RelatedFlexGroupField fldAuxProp = billView.BusinessInfo.GetField(billInfo.ID_AuxProp) as RelatedFlexGroupField;
                    IViewService viewService = ServiceHelper.GetService<IViewService>();
                    DynamicObject[] auxPropObjs = viewService.LoadFromCache(_Context,
                        new object[] { auxPropId },
                        fldAuxProp.RefFormDynamicObjectType);

                    billView.Model.DataObject.GetPropertyValue<DynamicObjectCollection>(billInfo.Entity_Entry)[maxCount - 1][billInfo.Entity_AuxProp + "_Id"] = auxPropId;
                    billView.Model.DataObject.GetPropertyValue<DynamicObjectCollection>(billInfo.Entity_Entry)[maxCount - 1][billInfo.Entity_AuxProp] = auxPropObjs == null || auxPropObjs.Count() == 0 ? null : auxPropObjs[0];

                    billView.InvokeFieldUpdateService(billInfo.ID_AuxProp, maxCount - 1);
                    billView.RuleContainer.RaiseDataChanged(billInfo.ID_AuxProp, parentEntryDataRow, new BOSActionExecuteContext(billView));
                }

                //批号
                if (!string.IsNullOrEmpty(lotText) && !string.IsNullOrWhiteSpace(lotText))
                {
                    LotField field = billView.Model.BillBusinessInfo.GetField(billInfo.ID_Lot) as LotField;

                    if (field.InputModel == LotField.Enum_InputModel.OnlySelect)
                    {
                        DynamicObject[] lotList = this._LotRepo.LoadByFilterString(string.Format($"FMaterialID = (SELECT ISNULL(FMASTERID,0) FROM T_BD_MATERIAL WHERE FMATERIALID = {materialId}) and FNumber = '{lotText}' and FCreateOrgId = '{billView.Model.DataObject.GetPropertyValue<long>(billInfo.Entity_Org + "_Id")}' and FBIZTYPE = 1 "));

                        if (lotList != null && lotList.Count() > 0)
                        {
                            billView.Model.SetValue(billInfo.ID_Lot, lotList[0].GetPropertyValue<long>("Id"), maxCount - 1);
                        }
                        else
                        {
                            billView.Model.SetValue(billInfo.ID_Lot, 0, maxCount - 1);
                        }
                    }
                    else
                    {
                        billView.Model.SetValue(billInfo.ID_Lot, lotText, maxCount - 1);
                    }

                    billView.InvokeFieldUpdateService(billInfo.ID_Lot, maxCount - 1);
                    billView.RuleContainer.RaiseDataChanged(billInfo.ID_Lot, parentEntryDataRow, new BOSActionExecuteContext(billView));
                }
                else
                {
                    LotField field = billView.Model.BillBusinessInfo.GetField(billInfo.ID_Lot) as LotField;

                    if (field.InputModel == LotField.Enum_InputModel.OnlySelect)
                    {
                        billView.Model.SetValue(billInfo.ID_Lot, 0, maxCount - 1);
                    }
                    else
                    {
                        billView.Model.SetValue(billInfo.ID_Lot, lotText, maxCount - 1);
                    }

                    billView.InvokeFieldUpdateService(billInfo.ID_Lot, maxCount - 1);
                    billView.RuleContainer.RaiseDataChanged(billInfo.ID_Lot, parentEntryDataRow, new BOSActionExecuteContext(billView));
                }

                //仓库
                if (stockId > 0)
                {
                    billView.Model.SetItemValueByID(billInfo.ID_Stock, stockId, maxCount - 1);
                    billView.InvokeFieldUpdateService(billInfo.ID_Stock, maxCount - 1);
                    billView.RuleContainer.RaiseDataChanged(billInfo.ID_Stock, parentEntryDataRow, new BOSActionExecuteContext(billView));
                }
                //仓位
                if (stockLocId > 0)
                {
                    billView.Model.SetItemValueByID(billInfo.ID_StockLoc, stockLocId, maxCount - 1);
                    billView.InvokeFieldUpdateService(billInfo.ID_StockLoc, maxCount - 1);
                    billView.RuleContainer.RaiseDataChanged(billInfo.ID_StockLoc, parentEntryDataRow, new BOSActionExecuteContext(billView));
                }

                //实际换算率
                //if (billInfo.Entity_RealConvertRatio != string.Empty)
                //{
                //    billView.Model.SetValue(billInfo.ID_RealConvertRatio, realConvertRatio, seq - 1);
                //}

                //应收数量
                billView.Model.SetValue(billInfo.ID_MustQty, mustQty, maxCount - 1);
                billView.InvokeFieldUpdateService(billInfo.ID_MustQty, maxCount - 1);
                billView.RuleContainer.RaiseDataChanged(billInfo.ID_MustQty, parentEntryDataRow, new BOSActionExecuteContext(billView));

                //实收数量
                billView.Model.SetValue(billInfo.ID_Qty, qty, maxCount - 1);
                billView.InvokeFieldUpdateService(billInfo.ID_Qty, maxCount - 1);
                billView.RuleContainer.RaiseDataChanged(billInfo.ID_Qty, parentEntryDataRow, new BOSActionExecuteContext(billView));

                if (!string.IsNullOrWhiteSpace(erpSourceBillNo) && erpSourceBillId > 0 && erpSourceBillEntryId > 0)
                {
                    //委外订单
                    billView.Model.SetValue("FSUBReqBillNo", erpSourceBillNo, maxCount - 1);
                    billView.InvokeFieldUpdateService("FSUBReqBillNo", maxCount - 1);
                    billView.RuleContainer.RaiseDataChanged("FSUBReqBillNo", parentEntryDataRow, new BOSActionExecuteContext(billView));

                    //委外订单ID
                    billView.Model.SetValue("FSUBReqId", erpSourceBillId, maxCount - 1);
                    billView.InvokeFieldUpdateService("FSUBReqId", maxCount - 1);
                    billView.RuleContainer.RaiseDataChanged("FSUBReqId", parentEntryDataRow, new BOSActionExecuteContext(billView));

                    //委外订单分录ID
                    billView.Model.SetValue("FSubReqEntryId", erpSourceBillEntryId, maxCount - 1);
                    billView.InvokeFieldUpdateService("FSubReqEntryId", maxCount - 1);
                    billView.RuleContainer.RaiseDataChanged("FSubReqEntryId", parentEntryDataRow, new BOSActionExecuteContext(billView));

                    DynamicObject subReqOrderInfoAndSUBPPBOMInfoBySUBReqOrderIdAndSUBReqOrderEntryId = this.GetSUBReqOrderInfoAndSUBPPBOMInfoBySUBReqOrderIdAndSUBReqOrderEntryId
                        (billView.Model.DataObject.GetPropertyValue<long>(billInfo.Entity_Org + "_Id"), erpSourceBillId, erpSourceBillEntryId);

                    if (subReqOrderInfoAndSUBPPBOMInfoBySUBReqOrderIdAndSUBReqOrderEntryId != null)
                    {
                        //委外订单行号
                        billView.Model.SetValue("FSUBReqEntrySeq", subReqOrderInfoAndSUBPPBOMInfoBySUBReqOrderIdAndSUBReqOrderEntryId.GetPropertyValue<int>("MOSeq"), maxCount - 1);
                        billView.InvokeFieldUpdateService("FSUBReqEntrySeq", maxCount - 1);
                        billView.RuleContainer.RaiseDataChanged("FSUBReqEntrySeq", parentEntryDataRow, new BOSActionExecuteContext(billView));

                        //源单编号
                        billView.Model.SetValue("FSrcBillNo", subReqOrderInfoAndSUBPPBOMInfoBySUBReqOrderIdAndSUBReqOrderEntryId.GetPropertyValue<string>("PPBOMBillNo"), maxCount - 1);
                        billView.InvokeFieldUpdateService("FSrcBillNo", maxCount - 1);
                        billView.RuleContainer.RaiseDataChanged("FSrcBillNo", parentEntryDataRow, new BOSActionExecuteContext(billView));

                        //源单内码
                        billView.Model.SetValue("FSrcBillId", subReqOrderInfoAndSUBPPBOMInfoBySUBReqOrderIdAndSUBReqOrderEntryId.GetPropertyValue<long>("PPBOMId"), maxCount - 1);
                        billView.InvokeFieldUpdateService("FSrcBillId", maxCount - 1);
                        billView.RuleContainer.RaiseDataChanged("FSrcBillId", parentEntryDataRow, new BOSActionExecuteContext(billView));

                        //委外用料清单编号
                        billView.Model.SetValue("FPPBOMBillNo", subReqOrderInfoAndSUBPPBOMInfoBySUBReqOrderIdAndSUBReqOrderEntryId.GetPropertyValue<string>("PPBOMBillNo"), maxCount - 1);
                        billView.InvokeFieldUpdateService("FPPBOMBillNo", maxCount - 1);
                        billView.RuleContainer.RaiseDataChanged("FPPBOMBillNo", parentEntryDataRow, new BOSActionExecuteContext(billView));

                        //产品编码
                        billView.Model.SetValue("FParentMaterialId", subReqOrderInfoAndSUBPPBOMInfoBySUBReqOrderIdAndSUBReqOrderEntryId.GetPropertyValue<long>("MOMaterialId"), maxCount - 1);
                        billView.InvokeFieldUpdateService("FParentMaterialId", maxCount - 1);
                        billView.RuleContainer.RaiseDataChanged("FParentMaterialId", parentEntryDataRow, new BOSActionExecuteContext(billView));

                        //产品货主类型
                        billView.Model.SetValue("FParentOwnerTypeId", subReqOrderInfoAndSUBPPBOMInfoBySUBReqOrderIdAndSUBReqOrderEntryId.GetPropertyValue<string>("MOInStockOwnerTypeId"), maxCount - 1);
                        billView.InvokeFieldUpdateService("FParentOwnerTypeId", maxCount - 1);
                        billView.RuleContainer.RaiseDataChanged("FParentOwnerTypeId", parentEntryDataRow, new BOSActionExecuteContext(billView));

                        //产品货主
                        billView.Model.SetValue("FParentOwnerId", subReqOrderInfoAndSUBPPBOMInfoBySUBReqOrderIdAndSUBReqOrderEntryId.GetPropertyValue<string>("MOInStockOwnerId"), maxCount - 1);
                        billView.InvokeFieldUpdateService("FParentOwnerId", maxCount - 1);
                        billView.RuleContainer.RaiseDataChanged("FParentOwnerId", parentEntryDataRow, new BOSActionExecuteContext(billView));
                    }
                }

                if (!string.IsNullOrWhiteSpace(feedReasonId))
                {
                    //补料原因
                    billView.Model.SetValue(billInfo.ID_FeedReason, feedReasonId, maxCount - 1);
                    billView.InvokeFieldUpdateService(billInfo.ID_FeedReason, maxCount - 1);
                    billView.RuleContainer.RaiseDataChanged(billInfo.ID_FeedReason, parentEntryDataRow, new BOSActionExecuteContext(billView));
                }

                if (produceDate != null && produceDate.HasValue)
                {
                    //生产日期
                    billView.Model.SetValue(billInfo.ID_ProduceDate, produceDate, maxCount - 1);
                    billView.InvokeFieldUpdateService(billInfo.ID_ProduceDate, maxCount - 1);
                    billView.RuleContainer.RaiseDataChanged(billInfo.ID_ProduceDate, parentEntryDataRow, new BOSActionExecuteContext(billView));
                }

                if (expiryDate != null && expiryDate.HasValue)
                {
                    //有效期至
                    billView.Model.SetValue(billInfo.ID_ExpiryDate, expiryDate, maxCount - 1);
                    billView.InvokeFieldUpdateService(billInfo.ID_ExpiryDate, maxCount - 1);
                    billView.RuleContainer.RaiseDataChanged(billInfo.ID_ExpiryDate, parentEntryDataRow, new BOSActionExecuteContext(billView));
                }
            }

            DynamicObjectCollection parentEntryData2 = (DynamicObjectCollection)billView.Model.DataObject[billInfo.Entity_Entry];

            if (parentEntryData2.Count() > 0)
            {
                DynamicObject parentEntryDataItem = null;
                int iAllCount = 0;
                iAllCount = parentEntryData2.Count;
                for (int i = iAllCount - 1; i >= 0; i--)
                {
                    parentEntryDataItem = parentEntryData2[i];

                    long parentEntryRowId = parentEntryDataItem.GetPropertyValue<long>("ID");

                    long parentEntryMaterialId = parentEntryDataItem.GetPropertyValue<long>(billInfo.Entity_Material + "_Id");
                    long parentEntryStockId = parentEntryDataItem.GetPropertyValue<long>(billInfo.Entity_Stock + "_Id");
                    long parentEntryStockLocId = parentEntryDataItem.GetPropertyValue<long>(billInfo.Entity_StockLoc + "_Id");
                    long parentEntryUnitId = parentEntryDataItem.GetPropertyValue<long>(billInfo.Entity_Unit + "_Id");
                    long parentEntryLotId = parentEntryDataItem.GetPropertyValue<long>(billInfo.Entity_Lot + "_Id");
                    string parentEntryLotText = (parentEntryDataItem.GetPropertyValue<string>(billInfo.Entity_Lot + "_Text") == null
                        || string.IsNullOrWhiteSpace(parentEntryDataItem.GetPropertyValue<string>(billInfo.Entity_Lot + "_Text")))
                        ? string.Empty : parentEntryDataItem.GetPropertyValue<string>(billInfo.Entity_Lot + "_Text");

                    string feedReasonId = parentEntryDataItem.GetPropertyValue<string>(billInfo.Entity_FeedReason + "_Id");

                    decimal parentEntryQty = parentEntryDataItem.GetPropertyValue<decimal>(billInfo.Entity_Qty);

                    DateTime? parentProduceDate = (parentEntryDataItem.GetPropertyValue<DateTime?>(billInfo.Entity_ProduceDate) == null
                                                    || !parentEntryDataItem.GetPropertyValue<DateTime?>(billInfo.Entity_ProduceDate).HasValue
                                                    || parentEntryDataItem.GetPropertyValue<DateTime?>(billInfo.Entity_ProduceDate) == DateTime.MinValue)
                                                  ? null : parentEntryDataItem.GetPropertyValue<DateTime?>(billInfo.Entity_ProduceDate);
                    DateTime? parentExpiryDate = (parentEntryDataItem.GetPropertyValue<DateTime?>(billInfo.Entity_ExpiryDate) == null
                                                    || !parentEntryDataItem.GetPropertyValue<DateTime?>(billInfo.Entity_ExpiryDate).HasValue
                                                    || parentEntryDataItem.GetPropertyValue<DateTime?>(billInfo.Entity_ExpiryDate) == DateTime.MinValue)
                                                  ? null : parentEntryDataItem.GetPropertyValue<DateTime?>(billInfo.Entity_ExpiryDate);

                    List<MESToERPBillSetDto> scanBarCodeEntryData = mesToERPBillSetDtoList
                        .Where(data => data.MaterialId == parentEntryMaterialId
                                    && (
                                            (string.IsNullOrEmpty(data.LotText)
                                            || string.IsNullOrWhiteSpace(data.LotText)
                                            ) ? string.Empty : data.LotText
                                        ) == parentEntryLotText
                                    && data.UnitId == parentEntryUnitId
                                    && data.StockId == parentEntryStockId
                                    && data.StockLocId == parentEntryStockLocId
                                    && data.FeedReasonId.Equals(feedReasonId, StringComparison.OrdinalIgnoreCase)
                                    && (
                                            (data.ProduceDate == null || !data.ProduceDate.HasValue || data.ProduceDate == DateTime.MinValue) ? null : data.ProduceDate
                                       )
                                        == parentProduceDate
                                    && (
                                            (data.ExpiryDate == null || !data.ExpiryDate.HasValue || data.ExpiryDate == DateTime.MinValue) ? null : data.ExpiryDate
                                       )
                                        == parentExpiryDate).ToList();

                    if (scanBarCodeEntryData == null || scanBarCodeEntryData.Count() == 0 || parentEntryQty == 0)
                    {
                        parentEntryData2.Remove(parentEntryDataItem);
                    }
                }
            }

            DynamicObjectCollection parentEntryData3 = (DynamicObjectCollection)billView.Model.DataObject[billInfo.Entity_Entry];

            if (parentEntryData3 != null && parentEntryData3.Count() > 0)
            {
                for (int i = 0; i < parentEntryData3.Count(); i++)
                {
                    parentEntryData3[i].SetPropertyValue("Seq", i + 1);
                }
            }
            else
            {
                return null;
            }

            billView.UpdateView(billInfo.ID_Entry);

            return billView;
        }

        /// <summary>
        /// 生成ERP调拨单据
        /// </summary>
        /// <param name="billView">生成的单据billView</param>
        /// <param name="_Context"></param>
        /// <param name="mesToERPBillSetDtoList">用于生成单张单据的详细信息列表</param>
        /// <returns></returns>
        public virtual IBillView TransferSetByDtoList
        (
            IBillView billView
            , ERPBillInfoDto billInfo
            , List<MESToERPBillSetDto> mesToERPBillSetDtoList
            , string srcEntryKey = ""
            , string ruleId = "")
        {
            foreach (MESToERPBillSetDto item in mesToERPBillSetDtoList)
            {
                if (item.MaterialId > 0)
                {
                    DynamicObject material = this._MaterialRepo.LoadSingle(item.MaterialId);

                    if (material != null
                        && (material.GetPropertyValue<DynamicObjectCollection>("MaterialStock")[0].GetPropertyValue<bool>("IsBatchManage")) == false)
                    {
                        item.LotText = string.Empty;
                    }

                    if (material != null
                        && (material.GetPropertyValue<DynamicObjectCollection>("MaterialStock")[0].GetPropertyValue<bool>("IsKFPeriod")) == false)
                    {
                        item.ProduceDate = null;
                        item.ExpiryDate = null;
                    }
                }

                if (item.StockId > 0)
                {
                    DynamicObject stock = this._StockRepo.LoadSingle(item.StockId);

                    if (stock != null
                        && stock.GetPropertyValue<bool>("IsOpenLocation") == false)
                    {
                        item.StockLocId = 0;
                    }
                }

                if (item.StockId2 > 0)
                {
                    DynamicObject stock = this._StockRepo.LoadSingle(item.StockId2);

                    if (stock != null
                        && stock.GetPropertyValue<bool>("IsOpenLocation") == false)
                    {
                        item.StockLocId2 = 0;
                    }
                }
            }

            var billEntrySetList = mesToERPBillSetDtoList.GroupBy
            (
                data => new
                {
                    ERPSourceBillFormId = data.ERPSourceBillFormId,
                    ERPSourceBillId = data.ERPSourceBillId,
                    ERPSourceBillEntryId = data.ERPSourceEntryId,
                    ERPTargetBillFormId = data.ERPTargetBillFormId,
                    MaterialId = data.MaterialId,
                    UnitId = data.UnitId,
                    AuxPropId = data.AuxPropId,
                    LotText = data.LotText,
                    StockId = data.StockId,
                    StockLocId = data.StockLocId,
                    StockId2 = data.StockId2,
                    StockLocId2 = data.StockLocId2,
                    ProduceDate = data.ProduceDate,
                    ExpiryDate = data.ExpiryDate
                }
            ).Select(data => (new
            {
                GbyData = data.Key,
                MustQty = data.Sum(t => t.MustQty),
                Qty = data.Sum(t => t.Qty)
            }
            )).ToList();

            for (int i = 0; i < billView.Model.GetEntryRowCount(billInfo.ID_Entry); i++)
            {
                if (billView.Model.GetValue(billInfo.ID_Material, i) == null)
                {
                    billView.Model.DeleteEntryRow(billInfo.ID_Entry, i);
                }
            }

            int rowComeFrom = 0;

            foreach (var billEntrySet in billEntrySetList)
            {
                string erpSourceBillFormId = billEntrySet.GbyData.ERPSourceBillFormId;
                long erpSourceBillId = billEntrySet.GbyData.ERPSourceBillId;
                long erpSourceBillEntryId = billEntrySet.GbyData.ERPSourceBillEntryId;
                string erpTargetBillFormId = billEntrySet.GbyData.ERPTargetBillFormId;

                long materialId = billEntrySet.GbyData.MaterialId;
                long unitId = billEntrySet.GbyData.UnitId;
                long auxPropId = billEntrySet.GbyData.AuxPropId;
                string lotText = billEntrySet.GbyData.LotText;

                long stockId = billEntrySet.GbyData.StockId;
                long stockLocId = billEntrySet.GbyData.StockLocId;
                long stockId2 = billEntrySet.GbyData.StockId2;
                long stockLocId2 = billEntrySet.GbyData.StockLocId2;

                DateTime? produceDate = billEntrySet.GbyData.ProduceDate;
                DateTime? expiryDate = billEntrySet.GbyData.ExpiryDate;

                decimal mustQty = billEntrySet.MustQty;
                decimal qty = billEntrySet.Qty;

                if (!string.IsNullOrWhiteSpace(erpSourceBillFormId)
                    && erpSourceBillId > 0
                    && erpSourceBillEntryId > 0
                    && !string.IsNullOrWhiteSpace(erpTargetBillFormId))
                {
                    int oldMaxCount = billView.Model.GetEntryRowCount(billInfo.ID_Entry);

                    BillConvertHelper.Draw(_Context, erpSourceBillId.ToString(), erpSourceBillFormId, erpTargetBillFormId, billView.Model.DataObject, erpSourceBillEntryId.ToString(), srcEntryKey, ruleId);

                    int currMaxCount = billView.Model.GetEntryRowCount(billInfo.ID_Entry);

                    if (currMaxCount - oldMaxCount > 1)
                    {
                        DynamicObjectCollection parentEntryData = (DynamicObjectCollection)billView.Model.DataObject[billInfo.Entity_Entry];

                        for (int i = currMaxCount - 1; i > oldMaxCount; i--)
                        {
                            parentEntryData.Remove(parentEntryData[i]);
                        }
                    }

                    rowComeFrom = (int)RowComeFromEnum.Draw;
                }
                else
                {
                    billView.Model.CreateNewEntryRow(billInfo.ID_Entry);

                    rowComeFrom = (int)RowComeFromEnum.Create;
                }

                int maxCount = billView.Model.GetEntryRowCount(billInfo.ID_Entry);

                billView.Model.SetEntryCurrentRowIndex(billInfo.ID_Entry, maxCount - 1);

                DynamicObject parentEntryDataRow = billView.Model.DataObject.GetPropertyValue<DynamicObjectCollection>(billInfo.Entity_Entry)
                       .ToList().Where(row => Convert.ToInt32(row["Seq"]) == maxCount).FirstOrDefault();

                if (rowComeFrom == (int)RowComeFromEnum.Create)
                {
                    //物料
                    billView.Model.SetItemValueByID(billInfo.ID_Material, materialId, maxCount - 1);
                    billView.InvokeFieldUpdateService(billInfo.ID_Material, maxCount - 1);
                    billView.RuleContainer.RaiseDataChanged(billInfo.ID_Material, parentEntryDataRow, new BOSActionExecuteContext(billView));
                }

                //单位
                billView.Model.SetItemValueByID(billInfo.ID_Unit, unitId, maxCount - 1);
                billView.InvokeFieldUpdateService(billInfo.ID_Unit, maxCount - 1);
                billView.RuleContainer.RaiseDataChanged(billInfo.ID_Unit, parentEntryDataRow, new BOSActionExecuteContext(billView));

                //辅助属性
                if (auxPropId > 0)
                {
                    RelatedFlexGroupField fldAuxProp = billView.BusinessInfo.GetField(billInfo.ID_AuxProp) as RelatedFlexGroupField;
                    IViewService viewService = ServiceHelper.GetService<IViewService>();
                    DynamicObject[] auxPropObjs = viewService.LoadFromCache(_Context,
                        new object[] { auxPropId },
                        fldAuxProp.RefFormDynamicObjectType);

                    billView.Model.DataObject.GetPropertyValue<DynamicObjectCollection>(billInfo.Entity_Entry)[maxCount - 1][billInfo.Entity_AuxProp + "_Id"] = auxPropId;
                    billView.Model.DataObject.GetPropertyValue<DynamicObjectCollection>(billInfo.Entity_Entry)[maxCount - 1][billInfo.Entity_AuxProp] = auxPropObjs == null || auxPropObjs.Count() == 0 ? null : auxPropObjs[0];
                }
                else
                {
                    billView.Model.DataObject.GetPropertyValue<DynamicObjectCollection>(billInfo.Entity_Entry)[maxCount - 1][billInfo.Entity_AuxProp + "_Id"] = auxPropId;
                    billView.Model.DataObject.GetPropertyValue<DynamicObjectCollection>(billInfo.Entity_Entry)[maxCount - 1][billInfo.Entity_AuxProp] = null;
                }
                billView.InvokeFieldUpdateService(billInfo.ID_AuxProp, maxCount - 1);
                billView.RuleContainer.RaiseDataChanged(billInfo.ID_AuxProp, parentEntryDataRow, new BOSActionExecuteContext(billView));

                //批号
                if (!string.IsNullOrEmpty(lotText) && !string.IsNullOrWhiteSpace(lotText))
                {
                    LotField field = billView.Model.BillBusinessInfo.GetField(billInfo.ID_Lot) as LotField;

                    if (field.InputModel == LotField.Enum_InputModel.OnlySelect)
                    {
                        DynamicObject[] lotList = this._LotRepo.LoadByFilterString(string.Format($"FMaterialID = (SELECT ISNULL(FMASTERID,0) FROM T_BD_MATERIAL WHERE FMATERIALID = {materialId}) and FNumber = '{lotText}' and FCreateOrgId = '{billView.Model.DataObject.GetPropertyValue<long>(billInfo.Entity_Org + "_Id")}' and FBIZTYPE = 1 "));

                        if (lotList != null && lotList.Count() > 0)
                        {
                            billView.Model.SetValue(billInfo.ID_Lot, lotList[0].GetPropertyValue<long>("Id"), maxCount - 1);
                        }
                        else
                        {
                            billView.Model.SetValue(billInfo.ID_Lot, 0, maxCount - 1);
                        }
                    }
                    else
                    {
                        billView.Model.SetValue(billInfo.ID_Lot, lotText, maxCount - 1);
                    }

                    billView.InvokeFieldUpdateService(billInfo.ID_Lot, maxCount - 1);
                    billView.RuleContainer.RaiseDataChanged(billInfo.ID_Lot, parentEntryDataRow, new BOSActionExecuteContext(billView));
                }
                else
                {
                    LotField field = billView.Model.BillBusinessInfo.GetField(billInfo.ID_Lot) as LotField;

                    if (field.InputModel == LotField.Enum_InputModel.OnlySelect)
                    {
                        billView.Model.SetValue(billInfo.ID_Lot, 0, maxCount - 1);
                    }
                    else
                    {
                        billView.Model.SetValue(billInfo.ID_Lot, lotText, maxCount - 1);
                    }

                    billView.InvokeFieldUpdateService(billInfo.ID_Lot, maxCount - 1);
                    billView.RuleContainer.RaiseDataChanged(billInfo.ID_Lot, parentEntryDataRow, new BOSActionExecuteContext(billView));
                }

                //仓库
                if (stockId > 0)
                {
                    billView.Model.SetItemValueByID(billInfo.ID_Stock, stockId, maxCount - 1);
                    billView.InvokeFieldUpdateService(billInfo.ID_Stock, maxCount - 1);
                    billView.RuleContainer.RaiseDataChanged(billInfo.ID_Stock, parentEntryDataRow, new BOSActionExecuteContext(billView));
                }
                //仓位
                if (stockLocId > 0)
                {
                    billView.Model.SetItemValueByID(billInfo.ID_StockLoc, stockLocId, maxCount - 1);
                    billView.InvokeFieldUpdateService(billInfo.ID_StockLoc, maxCount - 1);
                    billView.RuleContainer.RaiseDataChanged(billInfo.ID_StockLoc, parentEntryDataRow, new BOSActionExecuteContext(billView));
                }

                //实际换算率
                //if (billInfo.Entity_RealConvertRatio != string.Empty)
                //{
                //    billView.Model.SetValue(billInfo.ID_RealConvertRatio, realConvertRatio, seq - 1);
                //}

                //应收数量
                billView.Model.SetValue(billInfo.ID_MustQty, mustQty, maxCount - 1);
                billView.InvokeFieldUpdateService(billInfo.ID_MustQty, maxCount - 1);
                billView.RuleContainer.RaiseDataChanged(billInfo.ID_MustQty, parentEntryDataRow, new BOSActionExecuteContext(billView));

                //实收数量
                billView.Model.SetValue(billInfo.ID_Qty, qty, maxCount - 1);
                billView.InvokeFieldUpdateService(billInfo.ID_Qty, maxCount - 1);
                billView.RuleContainer.RaiseDataChanged(billInfo.ID_Qty, parentEntryDataRow, new BOSActionExecuteContext(billView));

                if (stockId2 > 0)
                {
                    //调入仓库
                    billView.Model.SetItemValueByID(billInfo.ID_Stock2, stockId2, maxCount - 1);
                    billView.InvokeFieldUpdateService(billInfo.ID_Stock2, maxCount - 1);
                    billView.RuleContainer.RaiseDataChanged(billInfo.ID_Stock2, parentEntryDataRow, new BOSActionExecuteContext(billView));
                }

                if (stockLocId2 > 0)
                {
                    //调入仓位
                    billView.Model.SetItemValueByID(billInfo.ID_StockLoc2, stockLocId2, maxCount - 1);
                    billView.InvokeFieldUpdateService(billInfo.ID_StockLoc2, maxCount - 1);
                    billView.RuleContainer.RaiseDataChanged(billInfo.ID_StockLoc2, parentEntryDataRow, new BOSActionExecuteContext(billView));
                }

                if (produceDate != null && produceDate.HasValue)
                {
                    //生产日期
                    billView.Model.SetValue(billInfo.ID_ProduceDate, produceDate, maxCount - 1);
                    billView.InvokeFieldUpdateService(billInfo.ID_ProduceDate, maxCount - 1);
                    billView.RuleContainer.RaiseDataChanged(billInfo.ID_ProduceDate, parentEntryDataRow, new BOSActionExecuteContext(billView));
                }

                if (expiryDate != null && expiryDate.HasValue)
                {
                    //有效期至
                    billView.Model.SetValue(billInfo.ID_ExpiryDate, expiryDate, maxCount - 1);
                    billView.InvokeFieldUpdateService(billInfo.ID_ExpiryDate, maxCount - 1);
                    billView.RuleContainer.RaiseDataChanged(billInfo.ID_ExpiryDate, parentEntryDataRow, new BOSActionExecuteContext(billView));
                }
            }

            DynamicObjectCollection parentEntryData2 = (DynamicObjectCollection)billView.Model.DataObject[billInfo.Entity_Entry];

            if (parentEntryData2.Count() > 0)
            {
                DynamicObject parentEntryDataItem = null;
                int iAllCount = 0;
                iAllCount = parentEntryData2.Count;
                for (int i = iAllCount - 1; i >= 0; i--)
                {
                    parentEntryDataItem = parentEntryData2[i];

                    long parentEntryRowId = parentEntryDataItem.GetPropertyValue<long>("ID");

                    long parentEntryMaterialId = parentEntryDataItem.GetPropertyValue<long>(billInfo.Entity_Material + "_Id");
                    long parentEntryStockId = parentEntryDataItem.GetPropertyValue<long>(billInfo.Entity_Stock + "_Id");
                    long parentEntryStockLocId = parentEntryDataItem.GetPropertyValue<long>(billInfo.Entity_StockLoc + "_Id");
                    long parentEntryUnitId = parentEntryDataItem.GetPropertyValue<long>(billInfo.Entity_Unit + "_Id");
                    long parentEntryLotId = parentEntryDataItem.GetPropertyValue<long>(billInfo.Entity_Lot + "_Id");
                    long parentEntryAuxPropId = parentEntryDataItem.GetPropertyValue<long>(billInfo.Entity_AuxProp + "_Id");
                    string parentEntryLotText = (parentEntryDataItem.GetPropertyValue<string>(billInfo.Entity_Lot + "_Text") == null
                        || string.IsNullOrWhiteSpace(parentEntryDataItem.GetPropertyValue<string>(billInfo.Entity_Lot + "_Text")))
                        ? string.Empty : parentEntryDataItem.GetPropertyValue<string>(billInfo.Entity_Lot + "_Text");
                    long parentEntryInStockId = parentEntryDataItem.GetPropertyValue<long>(billInfo.Entity_Stock2 + "_Id");
                    long parentEntryInStockLocId = parentEntryDataItem.GetPropertyValue<long>(billInfo.Entity_StockLoc2 + "_Id");

                    decimal parentEntryQty = parentEntryDataItem.GetPropertyValue<decimal>(billInfo.Entity_Qty);

                    DateTime? parentProduceDate = (parentEntryDataItem.GetPropertyValue<DateTime?>(billInfo.Entity_ProduceDate) == null
                                                    || !parentEntryDataItem.GetPropertyValue<DateTime?>(billInfo.Entity_ProduceDate).HasValue
                                                    || parentEntryDataItem.GetPropertyValue<DateTime?>(billInfo.Entity_ProduceDate) == DateTime.MinValue)
                                                  ? null : parentEntryDataItem.GetPropertyValue<DateTime?>(billInfo.Entity_ProduceDate);
                    DateTime? parentExpiryDate = (parentEntryDataItem.GetPropertyValue<DateTime?>(billInfo.Entity_ExpiryDate) == null
                                                    || !parentEntryDataItem.GetPropertyValue<DateTime?>(billInfo.Entity_ExpiryDate).HasValue
                                                    || parentEntryDataItem.GetPropertyValue<DateTime?>(billInfo.Entity_ExpiryDate) == DateTime.MinValue)
                                                  ? null : parentEntryDataItem.GetPropertyValue<DateTime?>(billInfo.Entity_ExpiryDate);

                    List<MESToERPBillSetDto> scanBarCodeEntryData = mesToERPBillSetDtoList
                         .Where(data => data.MaterialId == parentEntryMaterialId
                                && data.UnitId == parentEntryUnitId
                                && data.AuxPropId == parentEntryAuxPropId
                                && data.StockId == parentEntryStockId
                                && data.StockLocId == parentEntryStockLocId
                                && data.StockId2 == parentEntryInStockId
                                && data.StockLocId2 == parentEntryInStockLocId
                                && (
                                        (string.IsNullOrEmpty(data.LotText)
                                        || string.IsNullOrWhiteSpace(data.LotText)
                                        ) ? string.Empty : data.LotText
                                   ) == parentEntryLotText
                                && (
                                        (data.ProduceDate == null || !data.ProduceDate.HasValue || data.ProduceDate == DateTime.MinValue) ? null : data.ProduceDate
                                   ) == parentProduceDate
                                && (
                                        (data.ExpiryDate == null || !data.ExpiryDate.HasValue || data.ExpiryDate == DateTime.MinValue) ? null : data.ExpiryDate
                                   ) == parentExpiryDate).ToList();

                    if (scanBarCodeEntryData == null || scanBarCodeEntryData.Count() == 0 || parentEntryQty == 0)
                    {
                        parentEntryData2.Remove(parentEntryDataItem);
                    }
                }
            }

            DynamicObjectCollection parentEntryData3 = (DynamicObjectCollection)billView.Model.DataObject[billInfo.Entity_Entry];

            if (parentEntryData3 != null && parentEntryData3.Count() > 0)
            {
                for (int i = 0; i < parentEntryData3.Count(); i++)
                {
                    parentEntryData3[i].SetPropertyValue("Seq", i + 1);
                }
            }
            else
            {
                return null;
            }

            billView.UpdateView(billInfo.ID_Entry);

            return billView;
        }

        /// <summary>
        /// 生成ERP调拨单据
        /// </summary>
        /// <param name="billView">生成的单据billView</param>
        /// <param name="_Context"></param>
        /// <param name="mesToERPBillSetDtoList">用于生成单张单据的详细信息列表</param>
        /// <returns></returns>
        public virtual IBillView SpecialTransferSetByDtoListForNoDraw
        (
            IBillView billView
            , ERPBillInfoDto billInfo
            , List<MESToERPBillSetDto> mesToERPBillSetDtoList
            , string srcEntryKey = ""
            , string ruleId = "")
        {
            foreach (MESToERPBillSetDto item in mesToERPBillSetDtoList)
            {
                if (item.MaterialId > 0)
                {
                    DynamicObject material = this._MaterialRepo.LoadSingle(item.MaterialId);

                    if (material != null
                        && (material.GetPropertyValue<DynamicObjectCollection>("MaterialStock")[0].GetPropertyValue<bool>("IsBatchManage")) == false)
                    {
                        item.LotText = string.Empty;
                    }

                    if (material != null
                        && (material.GetPropertyValue<DynamicObjectCollection>("MaterialStock")[0].GetPropertyValue<bool>("IsKFPeriod")) == false)
                    {
                        item.ProduceDate = null;
                        item.ExpiryDate = null;
                    }
                }

                if (item.StockId > 0)
                {
                    DynamicObject stock = this._StockRepo.LoadSingle(item.StockId);

                    if (stock != null
                        && stock.GetPropertyValue<bool>("IsOpenLocation") == false)
                    {
                        item.StockLocId = 0;
                    }
                }

                if (item.StockId2 > 0)
                {
                    DynamicObject stock = this._StockRepo.LoadSingle(item.StockId2);

                    if (stock != null
                        && stock.GetPropertyValue<bool>("IsOpenLocation") == false)
                    {
                        item.StockLocId2 = 0;
                    }
                }
            }

            var billEntrySetList = mesToERPBillSetDtoList.GroupBy
            (
                data => new
                {
                    ERPSourceBillFormId = data.ERPSourceBillFormId,
                    ERPSourceBillId = data.ERPSourceBillId,
                    ERPSourceBillEntryId = data.ERPSourceEntryId,
                    ERPSourceBillNo = data.ERPSourceBillNo,
                    ERPSourceEntrySeq = data.ERPSourceEntrySeq,
                    ERPTargetBillFormId = data.ERPTargetBillFormId,
                    MaterialId = data.MaterialId,
                    UnitId = data.UnitId,
                    AuxPropId = data.AuxPropId,
                    LotText = data.LotText,
                    StockId = data.StockId,
                    StockLocId = data.StockLocId,
                    StockId2 = data.StockId2,
                    StockLocId2 = data.StockLocId2,
                    ProduceDate = data.ProduceDate,
                    ExpiryDate = data.ExpiryDate,
                }
            ).Select(data => (new
            {
                GbyData = data.Key,
                MustQty = data.Sum(t => t.MustQty),
                Qty = data.Sum(t => t.Qty)
            }
            )).ToList();

            for (int i = 0; i < billView.Model.GetEntryRowCount(billInfo.ID_Entry); i++)
            {
                if (billView.Model.GetValue(billInfo.ID_Material, i) == null)
                {
                    billView.Model.DeleteEntryRow(billInfo.ID_Entry, i);
                }
            }

            int rowComeFrom = 0;

            foreach (var billEntrySet in billEntrySetList)
            {
                string erpSourceBillFormId = billEntrySet.GbyData.ERPSourceBillFormId;
                long erpSourceBillId = billEntrySet.GbyData.ERPSourceBillId;
                long erpSourceBillEntryId = billEntrySet.GbyData.ERPSourceBillEntryId;
                string erpSourceBillNo = billEntrySet.GbyData.ERPSourceBillNo;
                long erpSourceEntrySeq = billEntrySet.GbyData.ERPSourceEntrySeq;

                string erpTargetBillFormId = billEntrySet.GbyData.ERPTargetBillFormId;

                long materialId = billEntrySet.GbyData.MaterialId;
                long unitId = billEntrySet.GbyData.UnitId;
                long auxPropId = billEntrySet.GbyData.AuxPropId;
                string lotText = billEntrySet.GbyData.LotText;

                long stockId = billEntrySet.GbyData.StockId;
                long stockLocId = billEntrySet.GbyData.StockLocId;
                long stockId2 = billEntrySet.GbyData.StockId2;
                long stockLocId2 = billEntrySet.GbyData.StockLocId2;

                DateTime? produceDate = billEntrySet.GbyData.ProduceDate;
                DateTime? expiryDate = billEntrySet.GbyData.ExpiryDate;

                decimal mustQty = billEntrySet.MustQty;
                decimal qty = billEntrySet.Qty;

                billView.Model.CreateNewEntryRow(billInfo.ID_Entry);

                rowComeFrom = (int)RowComeFromEnum.Create;
                int maxCount = billView.Model.GetEntryRowCount(billInfo.ID_Entry);

                billView.Model.SetEntryCurrentRowIndex(billInfo.ID_Entry, maxCount - 1);

                DynamicObject parentEntryDataRow = billView.Model.DataObject.GetPropertyValue<DynamicObjectCollection>(billInfo.Entity_Entry)
                       .ToList().Where(row => Convert.ToInt32(row["Seq"]) == maxCount).FirstOrDefault();

                if (rowComeFrom == (int)RowComeFromEnum.Create)
                {
                    //物料
                    billView.Model.SetItemValueByID(billInfo.ID_Material, materialId, maxCount - 1);
                    billView.InvokeFieldUpdateService(billInfo.ID_Material, maxCount - 1);
                    billView.RuleContainer.RaiseDataChanged(billInfo.ID_Material, parentEntryDataRow, new BOSActionExecuteContext(billView));
                }

                //单位
                billView.Model.SetItemValueByID(billInfo.ID_Unit, unitId, maxCount - 1);
                billView.InvokeFieldUpdateService(billInfo.ID_Unit, maxCount - 1);
                billView.RuleContainer.RaiseDataChanged(billInfo.ID_Unit, parentEntryDataRow, new BOSActionExecuteContext(billView));

                //辅助属性
                if (auxPropId > 0)
                {
                    RelatedFlexGroupField fldAuxProp = billView.BusinessInfo.GetField(billInfo.ID_AuxProp) as RelatedFlexGroupField;
                    IViewService viewService = ServiceHelper.GetService<IViewService>();
                    DynamicObject[] auxPropObjs = viewService.LoadFromCache(_Context,
                        new object[] { auxPropId },
                        fldAuxProp.RefFormDynamicObjectType);

                    billView.Model.DataObject.GetPropertyValue<DynamicObjectCollection>(billInfo.Entity_Entry)[maxCount - 1][billInfo.Entity_AuxProp + "_Id"] = auxPropId;
                    billView.Model.DataObject.GetPropertyValue<DynamicObjectCollection>(billInfo.Entity_Entry)[maxCount - 1][billInfo.Entity_AuxProp] = auxPropObjs == null || auxPropObjs.Count() == 0 ? null : auxPropObjs[0];
                }
                else
                {
                    billView.Model.DataObject.GetPropertyValue<DynamicObjectCollection>(billInfo.Entity_Entry)[maxCount - 1][billInfo.Entity_AuxProp + "_Id"] = auxPropId;
                    billView.Model.DataObject.GetPropertyValue<DynamicObjectCollection>(billInfo.Entity_Entry)[maxCount - 1][billInfo.Entity_AuxProp] = null;
                }
                billView.InvokeFieldUpdateService(billInfo.ID_AuxProp, maxCount - 1);
                billView.RuleContainer.RaiseDataChanged(billInfo.ID_AuxProp, parentEntryDataRow, new BOSActionExecuteContext(billView));

                //批号
                if (!string.IsNullOrEmpty(lotText) && !string.IsNullOrWhiteSpace(lotText))
                {
                    LotField field = billView.Model.BillBusinessInfo.GetField(billInfo.ID_Lot) as LotField;

                    if (field.InputModel == LotField.Enum_InputModel.OnlySelect)
                    {
                        DynamicObject[] lotList = this._LotRepo.LoadByFilterString(string.Format($"FMaterialID = (SELECT ISNULL(FMASTERID,0) FROM T_BD_MATERIAL WHERE FMATERIALID = {materialId}) and FNumber = '{lotText}' and FCreateOrgId = '{billView.Model.DataObject.GetPropertyValue<long>(billInfo.Entity_Org + "_Id")}' and FBIZTYPE = 1 "));

                        if (lotList != null && lotList.Count() > 0)
                        {
                            billView.Model.SetValue(billInfo.ID_Lot, lotList[0].GetPropertyValue<long>("Id"), maxCount - 1);
                        }
                        else
                        {
                            billView.Model.SetValue(billInfo.ID_Lot, 0, maxCount - 1);
                        }
                    }
                    else
                    {
                        billView.Model.SetValue(billInfo.ID_Lot, lotText, maxCount - 1);
                    }

                    billView.InvokeFieldUpdateService(billInfo.ID_Lot, maxCount - 1);
                    billView.RuleContainer.RaiseDataChanged(billInfo.ID_Lot, parentEntryDataRow, new BOSActionExecuteContext(billView));
                }
                else
                {
                    LotField field = billView.Model.BillBusinessInfo.GetField(billInfo.ID_Lot) as LotField;

                    if (field.InputModel == LotField.Enum_InputModel.OnlySelect)
                    {
                        billView.Model.SetValue(billInfo.ID_Lot, 0, maxCount - 1);
                    }
                    else
                    {
                        billView.Model.SetValue(billInfo.ID_Lot, lotText, maxCount - 1);
                    }

                    billView.InvokeFieldUpdateService(billInfo.ID_Lot, maxCount - 1);
                    billView.RuleContainer.RaiseDataChanged(billInfo.ID_Lot, parentEntryDataRow, new BOSActionExecuteContext(billView));
                }

                //仓库
                if (stockId > 0)
                {
                    billView.Model.SetItemValueByID(billInfo.ID_Stock, stockId, maxCount - 1);
                    billView.InvokeFieldUpdateService(billInfo.ID_Stock, maxCount - 1);
                    billView.RuleContainer.RaiseDataChanged(billInfo.ID_Stock, parentEntryDataRow, new BOSActionExecuteContext(billView));
                }
                //仓位
                if (stockLocId > 0)
                {
                    billView.Model.SetItemValueByID(billInfo.ID_StockLoc, stockLocId, maxCount - 1);
                    billView.InvokeFieldUpdateService(billInfo.ID_StockLoc, maxCount - 1);
                    billView.RuleContainer.RaiseDataChanged(billInfo.ID_StockLoc, parentEntryDataRow, new BOSActionExecuteContext(billView));
                }

                //实际换算率
                //if (billInfo.Entity_RealConvertRatio != string.Empty)
                //{
                //    billView.Model.SetValue(billInfo.ID_RealConvertRatio, realConvertRatio, seq - 1);
                //}

                //应收数量
                billView.Model.SetValue(billInfo.ID_MustQty, mustQty, maxCount - 1);
                billView.InvokeFieldUpdateService(billInfo.ID_MustQty, maxCount - 1);
                billView.RuleContainer.RaiseDataChanged(billInfo.ID_MustQty, parentEntryDataRow, new BOSActionExecuteContext(billView));

                //实收数量
                billView.Model.SetValue(billInfo.ID_Qty, qty, maxCount - 1);
                billView.InvokeFieldUpdateService(billInfo.ID_Qty, maxCount - 1);
                billView.RuleContainer.RaiseDataChanged(billInfo.ID_Qty, parentEntryDataRow, new BOSActionExecuteContext(billView));

                if (stockId2 > 0)
                {
                    //调入仓库
                    billView.Model.SetItemValueByID(billInfo.ID_Stock2, stockId2, maxCount - 1);
                    billView.InvokeFieldUpdateService(billInfo.ID_Stock2, maxCount - 1);
                    billView.RuleContainer.RaiseDataChanged(billInfo.ID_Stock2, parentEntryDataRow, new BOSActionExecuteContext(billView));
                }

                if (stockLocId2 > 0)
                {
                    //调入仓位
                    billView.Model.SetItemValueByID(billInfo.ID_StockLoc2, stockLocId2, maxCount - 1);
                    billView.InvokeFieldUpdateService(billInfo.ID_StockLoc2, maxCount - 1);
                    billView.RuleContainer.RaiseDataChanged(billInfo.ID_StockLoc2, parentEntryDataRow, new BOSActionExecuteContext(billView));
                }

                if (produceDate != null && produceDate.HasValue)
                {
                    //生产日期
                    billView.Model.SetValue(billInfo.ID_ProduceDate, produceDate, maxCount - 1);
                    billView.InvokeFieldUpdateService(billInfo.ID_ProduceDate, maxCount - 1);
                    billView.RuleContainer.RaiseDataChanged(billInfo.ID_ProduceDate, parentEntryDataRow, new BOSActionExecuteContext(billView));
                }

                if (expiryDate != null && expiryDate.HasValue)
                {
                    //有效期至
                    billView.Model.SetValue(billInfo.ID_ExpiryDate, expiryDate, maxCount - 1);
                    billView.InvokeFieldUpdateService(billInfo.ID_ExpiryDate, maxCount - 1);
                    billView.RuleContainer.RaiseDataChanged(billInfo.ID_ExpiryDate, parentEntryDataRow, new BOSActionExecuteContext(billView));
                }

                //ERP源单类型
                billView.Model.SetValue("FERPSourceBillType", erpSourceBillFormId, maxCount - 1);
                //ERP源单编号
                billView.Model.SetValue("FERPSourceBillNo", erpSourceBillNo, maxCount - 1);
                //ERP源单内码
                billView.Model.SetValue("FERPSourceBillId", erpSourceBillId, maxCount - 1);
                //ERP源单行号
                billView.Model.SetValue("FERPSourceEntrySeq", erpSourceEntrySeq, maxCount - 1);
                //ERP源单行内码
                billView.Model.SetValue("FERPSourceEntryId", erpSourceBillEntryId, maxCount - 1);
            }

            DynamicObjectCollection parentEntryData2 = (DynamicObjectCollection)billView.Model.DataObject[billInfo.Entity_Entry];

            if (parentEntryData2.Count() > 0)
            {
                DynamicObject parentEntryDataItem = null;
                int iAllCount = 0;
                iAllCount = parentEntryData2.Count;
                for (int i = iAllCount - 1; i >= 0; i--)
                {
                    parentEntryDataItem = parentEntryData2[i];

                    long parentEntryRowId = parentEntryDataItem.GetPropertyValue<long>("ID");

                    long parentEntryMaterialId = parentEntryDataItem.GetPropertyValue<long>(billInfo.Entity_Material + "_Id");
                    long parentEntryStockId = parentEntryDataItem.GetPropertyValue<long>(billInfo.Entity_Stock + "_Id");
                    long parentEntryStockLocId = parentEntryDataItem.GetPropertyValue<long>(billInfo.Entity_StockLoc + "_Id");
                    long parentEntryUnitId = parentEntryDataItem.GetPropertyValue<long>(billInfo.Entity_Unit + "_Id");
                    long parentEntryLotId = parentEntryDataItem.GetPropertyValue<long>(billInfo.Entity_Lot + "_Id");
                    long parentEntryAuxPropId = parentEntryDataItem.GetPropertyValue<long>(billInfo.Entity_AuxProp + "_Id");
                    string parentEntryLotText = (parentEntryDataItem.GetPropertyValue<string>(billInfo.Entity_Lot + "_Text") == null
                        || string.IsNullOrWhiteSpace(parentEntryDataItem.GetPropertyValue<string>(billInfo.Entity_Lot + "_Text")))
                        ? string.Empty : parentEntryDataItem.GetPropertyValue<string>(billInfo.Entity_Lot + "_Text");
                    long parentEntryInStockId = parentEntryDataItem.GetPropertyValue<long>(billInfo.Entity_Stock2 + "_Id");
                    long parentEntryInStockLocId = parentEntryDataItem.GetPropertyValue<long>(billInfo.Entity_StockLoc2 + "_Id");

                    long parentERPSourceBillId = parentEntryDataItem.GetPropertyValue<long>("ERPSourceBillId");
                    long parentERPSourceBillEntryId = parentEntryDataItem.GetPropertyValue<long>("ERPSourceEntryId");

                    decimal parentEntryQty = parentEntryDataItem.GetPropertyValue<decimal>(billInfo.Entity_Qty);

                    DateTime? parentProduceDate = (parentEntryDataItem.GetPropertyValue<DateTime?>(billInfo.Entity_ProduceDate) == null
                                                    || !parentEntryDataItem.GetPropertyValue<DateTime?>(billInfo.Entity_ProduceDate).HasValue
                                                    || parentEntryDataItem.GetPropertyValue<DateTime?>(billInfo.Entity_ProduceDate) == DateTime.MinValue)
                                                  ? null : parentEntryDataItem.GetPropertyValue<DateTime?>(billInfo.Entity_ProduceDate);
                    DateTime? parentExpiryDate = (parentEntryDataItem.GetPropertyValue<DateTime?>(billInfo.Entity_ExpiryDate) == null
                                                    || !parentEntryDataItem.GetPropertyValue<DateTime?>(billInfo.Entity_ExpiryDate).HasValue
                                                    || parentEntryDataItem.GetPropertyValue<DateTime?>(billInfo.Entity_ExpiryDate) == DateTime.MinValue)
                                                  ? null : parentEntryDataItem.GetPropertyValue<DateTime?>(billInfo.Entity_ExpiryDate);

                    List<MESToERPBillSetDto> scanBarCodeEntryData = mesToERPBillSetDtoList
                         .Where(data => data.MaterialId == parentEntryMaterialId
                                && data.UnitId == parentEntryUnitId
                                && data.AuxPropId == parentEntryAuxPropId
                                && data.StockId == parentEntryStockId
                                && data.StockLocId == parentEntryStockLocId
                                && data.StockId2 == parentEntryInStockId
                                && data.StockLocId2 == parentEntryInStockLocId
                                && (
                                        (string.IsNullOrEmpty(data.LotText)
                                        || string.IsNullOrWhiteSpace(data.LotText)
                                        ) ? string.Empty : data.LotText
                                   ) == parentEntryLotText
                                && (
                                        (data.ProduceDate == null || !data.ProduceDate.HasValue || data.ProduceDate == DateTime.MinValue) ? null : data.ProduceDate
                                   ) == parentProduceDate
                                && (
                                        (data.ExpiryDate == null || !data.ExpiryDate.HasValue || data.ExpiryDate == DateTime.MinValue) ? null : data.ExpiryDate
                                   ) == parentExpiryDate
                                && data.ERPSourceBillId == parentERPSourceBillId
                                && data.ERPSourceEntryId == parentERPSourceBillEntryId).ToList();

                    if (scanBarCodeEntryData == null || scanBarCodeEntryData.Count() == 0 || parentEntryQty == 0)
                    {
                        parentEntryData2.Remove(parentEntryDataItem);
                    }
                }
            }

            DynamicObjectCollection parentEntryData3 = (DynamicObjectCollection)billView.Model.DataObject[billInfo.Entity_Entry];

            if (parentEntryData3 != null && parentEntryData3.Count() > 0)
            {
                for (int i = 0; i < parentEntryData3.Count(); i++)
                {
                    parentEntryData3[i].SetPropertyValue("Seq", i + 1);
                }
            }
            else
            {
                return null;
            }

            billView.UpdateView(billInfo.ID_Entry);

            return billView;
        }

        #region 注释的方法

        /// <summary>
        /// 生成ERP生产退料单/委外退料单
        /// </summary>
        /// <param name="billView">生成的单据billView</param>
        /// <param name="_Context"></param>
        /// <param name="mesToERPBillSetDtoList">用于生成单张单据的详细信息列表</param>
        /// <param name="srcEntryKey">源单关联单据体</param>
        /// <param name="ruleId">单据转换id</param>
        /// <returns></returns>
        //[Obsolete("SpecialInStockSetByDtoListForReturnMtrl() is deprecated, Please use InOrOutStockSetByDtoList() instead.", true)]
        //public virtual IBillView SpecialInStockSetByDtoListForReturnMtrl
        //(
        //    IBillView billView
        //    , ERPBillInfoDto billInfo
        //    , List<MESToERPBillSetDto> mesToERPBillSetDtoList
        //    , string srcEntryKey = ""
        //    , string ruleId = "")
        //{
        //    if (mesToERPBillSetDtoList == null || mesToERPBillSetDtoList.Count() == 0)
        //    {
        //        return billView;
        //    }

        //    foreach (MESToERPBillSetDto item in mesToERPBillSetDtoList)
        //    {
        //        if (item.MaterialId > 0)
        //        {
        //            DynamicObject material = this._MaterialRepo.LoadSingle(item.MaterialId);

        //            if (material != null
        //                && (material.GetPropertyValue<DynamicObjectCollection>("MaterialStock")[0].GetPropertyValue<bool>("IsBatchManage")) == false)
        //            {
        //                item.LotText = string.Empty;
        //            }
        //        }

        //        if (item.StockId > 0)
        //        {
        //            DynamicObject stock = this._StockRepo.LoadSingle(item.StockId);

        //            if (stock != null
        //                && stock.GetPropertyValue<bool>("IsOpenLocation") == false)
        //            {
        //                item.StockLocId = 0;
        //            }
        //        }

        //        if (item.StockId2 > 0)
        //        {
        //            DynamicObject stock = this._StockRepo.LoadSingle(item.StockId2);

        //            if (stock != null
        //                && stock.GetPropertyValue<bool>("IsOpenLocation") == false)
        //            {
        //                item.StockLocId2 = 0;
        //            }
        //        }
        //    }

        //    var billEntrySetList = mesToERPBillSetDtoList.GroupBy
        //    (
        //        data => new
        //        {
        //            ERPSourceBillFormId = data.ERPSourceBillFormId,
        //            ERPSourceBillId = data.ERPSourceBillId,
        //            ERPSourceBillEntryId = data.ERPSourceEntryId,
        //            ERPTargetBillFormId = data.ERPTargetBillFormId,
        //            MaterialId = data.MaterialId,
        //            UnitId = data.UnitId,
        //            AuxPropId = data.AuxPropId,
        //            LotText = data.LotText,
        //            StockId = data.StockId,
        //            StockLocId = data.StockLocId,
        //            StockId2 = data.StockId2,
        //            StockLocId2 = data.StockLocId2,
        //            ReturnType = data.ReturnType,
        //        }
        //    ).Select(data => (new
        //    {
        //        GbyData = data.Key,
        //        Qty = data.Sum(t => t.Qty)
        //    }
        //    )).ToList();

        //    for (int i = 0; i < billView.Model.GetEntryRowCount(billInfo.ID_Entry); i++)
        //    {
        //        if (billView.Model.GetValue(billInfo.ID_Material, i) == null)
        //        {
        //            billView.Model.DeleteEntryRow(billInfo.ID_Entry, i);
        //        }
        //    }

        //    int rowComeFrom = 0;

        //    foreach (var billEntrySet in billEntrySetList)
        //    {
        //        string erpSourceBillFormId = billEntrySet.GbyData.ERPSourceBillFormId;
        //        long erpSourceBillId = billEntrySet.GbyData.ERPSourceBillId;
        //        long erpSourceBillEntryId = billEntrySet.GbyData.ERPSourceBillEntryId;
        //        string erpTargetBillFormId = billEntrySet.GbyData.ERPTargetBillFormId;
        //        long materialId = billEntrySet.GbyData.MaterialId;
        //        long unitId = billEntrySet.GbyData.UnitId;
        //        long auxPropId = billEntrySet.GbyData.AuxPropId;
        //        string lotText = billEntrySet.GbyData.LotText;
        //        long stockId = billEntrySet.GbyData.StockId;
        //        long stockLocId = billEntrySet.GbyData.StockLocId;
        //        long stockId2 = billEntrySet.GbyData.StockId2;
        //        long stockLocId2 = billEntrySet.GbyData.StockLocId2;
        //        string returnType = billEntrySet.GbyData.ReturnType;
        //        decimal qty = billEntrySet.Qty;

        //        if (!string.IsNullOrWhiteSpace(erpSourceBillFormId)
        //            && erpSourceBillId > 0
        //            && erpSourceBillEntryId > 0
        //            && !string.IsNullOrWhiteSpace(erpTargetBillFormId))
        //        {
        //            int oldMaxCount = billView.Model.GetEntryRowCount(billInfo.ID_Entry);

        //            BillConvertHelper.Draw(_Context, erpSourceBillId.ToString(), erpSourceBillFormId, erpTargetBillFormId, billView.Model.DataObject, erpSourceBillEntryId.ToString(), srcEntryKey, ruleId);

        //            int currMaxCount = billView.Model.GetEntryRowCount(billInfo.ID_Entry);

        //            if (currMaxCount - oldMaxCount > 1)
        //            {
        //                DynamicObjectCollection parentEntryData = (DynamicObjectCollection)billView.Model.DataObject[billInfo.Entity_Entry];

        //                for (int i = currMaxCount - 1; i > oldMaxCount; i--)
        //                {
        //                    parentEntryData.Remove(parentEntryData[i]);
        //                }
        //            }

        //            rowComeFrom = (int)RowComeFromEnum.Draw;
        //        }
        //        else
        //        {
        //            billView.Model.CreateNewEntryRow(billInfo.ID_Entry);

        //            rowComeFrom = (int)RowComeFromEnum.Create;
        //        }

        //        int maxCount = billView.Model.GetEntryRowCount(billInfo.ID_Entry);

        //        billView.Model.SetEntryCurrentRowIndex(billInfo.ID_Entry, maxCount - 1);

        //        DynamicObject parentEntryDataRow = billView.Model.DataObject.GetPropertyValue<DynamicObjectCollection>(billInfo.Entity_Entry)
        //                .ToList().Where(row => Convert.ToInt32(row["Seq"]) == maxCount).FirstOrDefault();

        //        if (rowComeFrom == (int)RowComeFromEnum.Create)
        //        {
        //            //物料
        //            billView.Model.SetItemValueByID(billInfo.ID_Material, materialId, maxCount - 1);
        //            billView.InvokeFieldUpdateService(billInfo.ID_Material, maxCount - 1);
        //            billView.RuleContainer.RaiseDataChanged(billInfo.ID_Material, parentEntryDataRow, new BOSActionExecuteContext(billView));
        //        }

        //        //单位
        //        billView.Model.SetItemValueByID(billInfo.ID_Unit, unitId, maxCount - 1);
        //        billView.InvokeFieldUpdateService(billInfo.ID_Unit, maxCount - 1);
        //        billView.RuleContainer.RaiseDataChanged(billInfo.ID_Unit, parentEntryDataRow, new BOSActionExecuteContext(billView));

        //        //辅助属性
        //        if (auxPropId > 0)
        //        {
        //            RelatedFlexGroupField fldAuxProp = billView.BusinessInfo.GetField(billInfo.ID_AuxProp) as RelatedFlexGroupField;
        //            IViewService viewService = ServiceHelper.GetService<IViewService>();
        //            DynamicObject[] auxPropObjs = viewService.LoadFromCache(_Context,
        //                new object[] { auxPropId },
        //                fldAuxProp.RefFormDynamicObjectType);

        //            billView.Model.DataObject.GetPropertyValue<DynamicObjectCollection>(billInfo.Entity_Entry)[maxCount - 1][billInfo.Entity_AuxProp + "_Id"] = auxPropId;
        //            billView.Model.DataObject.GetPropertyValue<DynamicObjectCollection>(billInfo.Entity_Entry)[maxCount - 1][billInfo.Entity_AuxProp] = auxPropObjs == null || auxPropObjs.Count() == 0 ? null : auxPropObjs[0];

        //            billView.InvokeFieldUpdateService(billInfo.ID_AuxProp, maxCount - 1);
        //            billView.RuleContainer.RaiseDataChanged(billInfo.ID_AuxProp, parentEntryDataRow, new BOSActionExecuteContext(billView));
        //        }

        //        //批号
        //                if (!string.IsNullOrEmpty(lotText) && !string.IsNullOrWhiteSpace(lotText))
        //                {
        //                    LotField field = billView.Model.BillBusinessInfo.GetField(billInfo.ID_Lot) as LotField;

        //                    if (field.InputModel == LotField.Enum_InputModel.OnlySelect)
        //                    {
        //                        DynamicObject[] lotList = this._LotRepo.LoadByFilterString(string.Format($"FMaterialID = (SELECT ISNULL(FMASTERID,0) FROM T_BD_MATERIAL WHERE FMATERIALID = {materialId}) and FNumber = '{lotText}' and FCreateOrgId = '{billView.Model.DataObject.GetPropertyValue<long>(billInfo.Entity_Org + "_Id")}' and FBIZTYPE = 1 "));

        //                        if (lotList != null && lotList.Count() > 0)
        //                        {
        //                            billView.Model.SetValue(billInfo.ID_Lot, lotList[0].GetPropertyValue<long>("Id"), maxCount - 1);
        //                        }
        //                        else
        //                        {
        //                            billView.Model.SetValue(billInfo.ID_Lot, 0, maxCount - 1);
        //                        }
        //                    }
        //                    else
        //{
        //    billView.Model.SetValue(billInfo.ID_Lot, lotText, maxCount - 1);
        //}

        //billView.InvokeFieldUpdateService(billInfo.ID_Lot, maxCount - 1);
        //billView.RuleContainer.RaiseDataChanged(billInfo.ID_Lot, parentEntryDataRow, new BOSActionExecuteContext(billView));
        //                }
        //                else
        //{
        //    LotField field = billView.Model.BillBusinessInfo.GetField(billInfo.ID_Lot) as LotField;

        //    if (field.InputModel == LotField.Enum_InputModel.OnlySelect)
        //    {
        //        billView.Model.SetValue(billInfo.ID_Lot, 0, maxCount - 1);
        //    }
        //    else
        //    {
        //        billView.Model.SetValue(billInfo.ID_Lot, lotText, maxCount - 1);
        //    }

        //    billView.InvokeFieldUpdateService(billInfo.ID_Lot, maxCount - 1);
        //    billView.RuleContainer.RaiseDataChanged(billInfo.ID_Lot, parentEntryDataRow, new BOSActionExecuteContext(billView));
        //}

        //        //仓库
        //        if (stockId > 0)
        //        {
        //            billView.Model.SetItemValueByID(billInfo.ID_Stock, stockId, maxCount - 1);
        //            billView.InvokeFieldUpdateService(billInfo.ID_Stock, maxCount - 1);
        //            billView.RuleContainer.RaiseDataChanged(billInfo.ID_Stock, parentEntryDataRow, new BOSActionExecuteContext(billView));
        //        }
        //        //仓位
        //        if (stockLocId > 0)
        //        {
        //            billView.Model.SetItemValueByID(billInfo.ID_StockLoc, stockLocId, maxCount - 1);
        //            billView.InvokeFieldUpdateService(billInfo.ID_StockLoc, maxCount - 1);
        //            billView.RuleContainer.RaiseDataChanged(billInfo.ID_StockLoc, parentEntryDataRow, new BOSActionExecuteContext(billView));
        //        }

        //        if (stockId2 > 0)
        //        {
        //            //调入仓库
        //            billView.Model.SetItemValueByID(billInfo.ID_Stock2, stockId2, maxCount - 1);
        //            billView.InvokeFieldUpdateService(billInfo.ID_Stock2, maxCount - 1);
        //            billView.RuleContainer.RaiseDataChanged(billInfo.ID_Stock2, parentEntryDataRow, new BOSActionExecuteContext(billView));
        //        }

        //        if (stockLocId2 > 0)
        //        {
        //            //调入仓位
        //            billView.Model.SetItemValueByID(billInfo.ID_StockLoc2, stockLocId2, maxCount - 1);
        //            billView.InvokeFieldUpdateService(billInfo.ID_StockLoc2, maxCount - 1);
        //            billView.RuleContainer.RaiseDataChanged(billInfo.ID_StockLoc2, parentEntryDataRow, new BOSActionExecuteContext(billView));
        //        }

        //        //申请数量
        //        billView.Model.SetValue(billInfo.ID_MustQty, qty, maxCount - 1);
        //        billView.InvokeFieldUpdateService(billInfo.ID_MustQty, maxCount - 1);
        //        billView.RuleContainer.RaiseDataChanged(billInfo.ID_MustQty, parentEntryDataRow, new BOSActionExecuteContext(billView));

        //        //实退数量
        //        billView.Model.SetValue(billInfo.ID_Qty, qty, maxCount - 1);
        //        billView.InvokeFieldUpdateService(billInfo.ID_Qty, maxCount - 1);
        //        billView.RuleContainer.RaiseDataChanged(billInfo.ID_Qty, parentEntryDataRow, new BOSActionExecuteContext(billView));

        //        //退料类型
        //        billView.Model.SetValue("FReturnType", returnType, maxCount - 1);
        //        billView.InvokeFieldUpdateService("FReturnType", maxCount - 1);
        //        billView.RuleContainer.RaiseDataChanged("FReturnType", parentEntryDataRow, new BOSActionExecuteContext(billView));
        //    }

        //    DynamicObjectCollection parentEntryData2 = (DynamicObjectCollection)billView.Model.DataObject[billInfo.Entity_Entry];

        //    if (parentEntryData2.Count() > 0)
        //    {
        //        DynamicObject parentEntryDataItem = null;
        //        int iAllCount = 0;
        //        iAllCount = parentEntryData2.Count;
        //        for (int i = iAllCount - 1; i >= 0; i--)
        //        {
        //            parentEntryDataItem = parentEntryData2[i];

        //            long parentEntryRowId = parentEntryDataItem.GetPropertyValue<long>("ID");

        //            long parentEntryMaterialId = parentEntryDataItem.GetPropertyValue<long>(billInfo.Entity_Material + "_Id");
        //            long parentEntryStockId = parentEntryDataItem.GetPropertyValue<long>(billInfo.Entity_Stock + "_Id");
        //            long parentEntryStockLocId = parentEntryDataItem.GetPropertyValue<long>(billInfo.Entity_StockLoc + "_Id");
        //            long parentEntryUnitId = parentEntryDataItem.GetPropertyValue<long>(billInfo.Entity_Unit + "_Id");
        //            long parentEntryLotId = parentEntryDataItem.GetPropertyValue<long>(billInfo.Entity_Lot + "_Id");
        //            string parentEntryLotText = (parentEntryDataItem.GetPropertyValue<string>(billInfo.Entity_Lot + "_Text") == null
        //                || string.IsNullOrWhiteSpace(parentEntryDataItem.GetPropertyValue<string>(billInfo.Entity_Lot + "_Text")))
        //                ? string.Empty : parentEntryDataItem.GetPropertyValue<string>(billInfo.Entity_Lot + "_Text");

        //            string returnType = parentEntryDataItem.GetPropertyValue<string>("ReturnType");
        //            decimal parentEntryQty = parentEntryDataItem.GetPropertyValue<decimal>(billInfo.Entity_Qty);

        //            List<MESToERPBillSetDto> scanBarCodeEntryData = mesToERPBillSetDtoList
        //                .Where(data => data.MaterialId == parentEntryMaterialId
        //                && (
        //                        (string.IsNullOrEmpty(data.LotText)
        //                        || string.IsNullOrWhiteSpace(data.LotText)
        //                        ) ? string.Empty : data.LotText
        //                    ) == parentEntryLotText
        //                && data.UnitId == parentEntryUnitId
        //                && data.StockId == parentEntryStockId
        //                && data.StockLocId == parentEntryStockLocId
        //                && data.ReturnType.Equals(returnType, StringComparison.OrdinalIgnoreCase)).ToList();

        //            if (scanBarCodeEntryData == null || scanBarCodeEntryData.Count() == 0 || parentEntryQty == 0)
        //            {
        //                parentEntryData2.Remove(parentEntryDataItem);
        //            }
        //        }
        //    }

        //    DynamicObjectCollection parentEntryData3 = (DynamicObjectCollection)billView.Model.DataObject[billInfo.Entity_Entry];

        //    if (parentEntryData3 != null && parentEntryData3.Count() > 0)
        //    {
        //        for (int i = 0; i < parentEntryData3.Count(); i++)
        //        {
        //            parentEntryData3[i].SetPropertyValue("Seq", i + 1);
        //        }
        //    }
        //    else
        //    {
        //        return null;
        //    }

        //    billView.UpdateView(billInfo.ID_Entry);

        //    return billView;
        //}

        /// <summary>
        /// 生成ERP销售退货单（退货类型为辅助资料）
        /// </summary>
        /// <param name="billView">生成的单据billView</param>
        /// <param name="_Context"></param>
        /// <param name="mesToERPBillSetDtoList">用于生成单张单据的详细信息列表</param>
        /// <param name="srcEntryKey">源单关联单据体</param>
        /// <param name="ruleId">单据转换id</param>
        /// <returns></returns>
        //[Obsolete("SpecialInStockSetByDtoListForSALReturnMtrl() is deprecated, Please use InOrOutStockSetByDtoList() instead.", true)]
        //public virtual IBillView SpecialInStockSetByDtoListForSALReturnMtrl
        //(
        //    IBillView billView
        //    , ERPBillInfoDto billInfo
        //    , List<MESToERPBillSetDto> mesToERPBillSetDtoList
        //    , string srcEntryKey = ""
        //    , string ruleId = "")
        //{
        //    if (mesToERPBillSetDtoList == null || mesToERPBillSetDtoList.Count() == 0)
        //    {
        //        return billView;
        //    }

        //    foreach (MESToERPBillSetDto item in mesToERPBillSetDtoList)
        //    {
        //        if (item.MaterialId > 0)
        //        {
        //            DynamicObject material = this._MaterialRepo.LoadSingle(item.MaterialId);

        //            if (material != null
        //                && (material.GetPropertyValue<DynamicObjectCollection>("MaterialStock")[0].GetPropertyValue<bool>("IsBatchManage")) == false)
        //            {
        //                item.LotText = string.Empty;
        //            }
        //        }

        //        if (item.StockId > 0)
        //        {
        //            DynamicObject stock = this._StockRepo.LoadSingle(item.StockId);

        //            if (stock != null
        //                && stock.GetPropertyValue<bool>("IsOpenLocation") == false)
        //            {
        //                item.StockLocId = 0;
        //            }
        //        }

        //        if (item.StockId2 > 0)
        //        {
        //            DynamicObject stock = this._StockRepo.LoadSingle(item.StockId2);

        //            if (stock != null
        //                && stock.GetPropertyValue<bool>("IsOpenLocation") == false)
        //            {
        //                item.StockLocId2 = 0;
        //            }
        //        }
        //    }

        //    var billEntrySetList = mesToERPBillSetDtoList.GroupBy
        //    (
        //        data => new
        //        {
        //            ERPSourceBillFormId = data.ERPSourceBillFormId,
        //            ERPSourceBillId = data.ERPSourceBillId,
        //            ERPSourceBillEntryId = data.ERPSourceEntryId,
        //            ERPTargetBillFormId = data.ERPTargetBillFormId,
        //            MaterialId = data.MaterialId,
        //            UnitId = data.UnitId,
        //            AuxPropId = data.AuxPropId,
        //            LotText = data.LotText,
        //            StockId = data.StockId,
        //            StockLocId = data.StockLocId,
        //            StockId2 = data.StockId2,
        //            StockLocId2 = data.StockLocId2,
        //            ReturnType = data.ReturnType,
        //        }
        //    ).Select(data => (new
        //    {
        //        GbyData = data.Key,
        //        Qty = data.Sum(t => t.Qty)
        //    }
        //    )).ToList();

        //    for (int i = 0; i < billView.Model.GetEntryRowCount(billInfo.ID_Entry); i++)
        //    {
        //        if (billView.Model.GetValue(billInfo.ID_Material, i) == null)
        //        {
        //            billView.Model.DeleteEntryRow(billInfo.ID_Entry, i);
        //        }
        //    }

        //    int rowComeFrom = 0;

        //    foreach (var billEntrySet in billEntrySetList)
        //    {
        //        string erpSourceBillFormId = billEntrySet.GbyData.ERPSourceBillFormId;
        //        long erpSourceBillId = billEntrySet.GbyData.ERPSourceBillId;
        //        long erpSourceBillEntryId = billEntrySet.GbyData.ERPSourceBillEntryId;
        //        string erpTargetBillFormId = billEntrySet.GbyData.ERPTargetBillFormId;
        //        long materialId = billEntrySet.GbyData.MaterialId;
        //        long unitId = billEntrySet.GbyData.UnitId;
        //        long auxPropId = billEntrySet.GbyData.AuxPropId;
        //        string lotText = billEntrySet.GbyData.LotText;
        //        long stockId = billEntrySet.GbyData.StockId;
        //        long stockLocId = billEntrySet.GbyData.StockLocId;
        //        long stockId2 = billEntrySet.GbyData.StockId2;
        //        long stockLocId2 = billEntrySet.GbyData.StockLocId2;
        //        string returnType = billEntrySet.GbyData.ReturnType;
        //        decimal qty = billEntrySet.Qty;

        //        if (!string.IsNullOrWhiteSpace(erpSourceBillFormId)
        //            && erpSourceBillId > 0
        //            && erpSourceBillEntryId > 0
        //            && !string.IsNullOrWhiteSpace(erpTargetBillFormId))
        //        {
        //            int oldMaxCount = billView.Model.GetEntryRowCount(billInfo.ID_Entry);

        //            BillConvertHelper.Draw(_Context, erpSourceBillId.ToString(), erpSourceBillFormId, erpTargetBillFormId, billView.Model.DataObject, erpSourceBillEntryId.ToString(), srcEntryKey, ruleId);

        //            int currMaxCount = billView.Model.GetEntryRowCount(billInfo.ID_Entry);

        //            if (currMaxCount - oldMaxCount > 1)
        //            {
        //                DynamicObjectCollection parentEntryData = (DynamicObjectCollection)billView.Model.DataObject[billInfo.Entity_Entry];

        //                for (int i = currMaxCount - 1; i > oldMaxCount; i--)
        //                {
        //                    parentEntryData.Remove(parentEntryData[i]);
        //                }
        //            }

        //            rowComeFrom = (int)RowComeFromEnum.Draw;
        //        }
        //        else
        //        {
        //            billView.Model.CreateNewEntryRow(billInfo.ID_Entry);

        //            rowComeFrom = (int)RowComeFromEnum.Create;
        //        }

        //        int maxCount = billView.Model.GetEntryRowCount(billInfo.ID_Entry);

        //        billView.Model.SetEntryCurrentRowIndex(billInfo.ID_Entry, maxCount - 1);

        //        DynamicObject parentEntryDataRow = billView.Model.DataObject.GetPropertyValue<DynamicObjectCollection>(billInfo.Entity_Entry)
        //                .ToList().Where(row => Convert.ToInt32(row["Seq"]) == maxCount).FirstOrDefault();

        //        if (rowComeFrom == (int)RowComeFromEnum.Create)
        //        {
        //            //物料
        //            billView.Model.SetItemValueByID(billInfo.ID_Material, materialId, maxCount - 1);
        //            billView.InvokeFieldUpdateService(billInfo.ID_Material, maxCount - 1);
        //            billView.RuleContainer.RaiseDataChanged(billInfo.ID_Material, parentEntryDataRow, new BOSActionExecuteContext(billView));
        //        }

        //        //单位
        //        billView.Model.SetItemValueByID(billInfo.ID_Unit, unitId, maxCount - 1);
        //        billView.InvokeFieldUpdateService(billInfo.ID_Unit, maxCount - 1);
        //        billView.RuleContainer.RaiseDataChanged(billInfo.ID_Unit, parentEntryDataRow, new BOSActionExecuteContext(billView));

        //        //辅助属性
        //        if (auxPropId > 0)
        //        {
        //            RelatedFlexGroupField fldAuxProp = billView.BusinessInfo.GetField(billInfo.ID_AuxProp) as RelatedFlexGroupField;
        //            IViewService viewService = ServiceHelper.GetService<IViewService>();
        //            DynamicObject[] auxPropObjs = viewService.LoadFromCache(_Context,
        //                new object[] { auxPropId },
        //                fldAuxProp.RefFormDynamicObjectType);

        //            billView.Model.DataObject.GetPropertyValue<DynamicObjectCollection>(billInfo.Entity_Entry)[maxCount - 1][billInfo.Entity_AuxProp + "_Id"] = auxPropId;
        //            billView.Model.DataObject.GetPropertyValue<DynamicObjectCollection>(billInfo.Entity_Entry)[maxCount - 1][billInfo.Entity_AuxProp] = auxPropObjs == null || auxPropObjs.Count() == 0 ? null : auxPropObjs[0];

        //            billView.InvokeFieldUpdateService(billInfo.ID_AuxProp, maxCount - 1);
        //            billView.RuleContainer.RaiseDataChanged(billInfo.ID_AuxProp, parentEntryDataRow, new BOSActionExecuteContext(billView));
        //        }

        //批号
        //                if (!string.IsNullOrEmpty(lotText) && !string.IsNullOrWhiteSpace(lotText))
        //                {
        //                    LotField field = billView.Model.BillBusinessInfo.GetField(billInfo.ID_Lot) as LotField;

        //                    if (field.InputModel == LotField.Enum_InputModel.OnlySelect)
        //                    {
        //                        DynamicObject[] lotList = this._LotRepo.LoadByFilterString(string.Format($"FMaterialID = (SELECT ISNULL(FMASTERID,0) FROM T_BD_MATERIAL WHERE FMATERIALID = {materialId}) and FNumber = '{lotText}' and FCreateOrgId = '{billView.Model.DataObject.GetPropertyValue<long>(billInfo.Entity_Org + "_Id")}' and FBIZTYPE = 1 "));

        //                        if (lotList != null && lotList.Count() > 0)
        //                        {
        //                            billView.Model.SetValue(billInfo.ID_Lot, lotList[0].GetPropertyValue<long>("Id"), maxCount - 1);
        //                        }
        //                        else
        //                        {
        //                            billView.Model.SetValue(billInfo.ID_Lot, 0, maxCount - 1);
        //                        }
        //                    }
        //                    else
        //{
        //    billView.Model.SetValue(billInfo.ID_Lot, lotText, maxCount - 1);
        //}

        //billView.InvokeFieldUpdateService(billInfo.ID_Lot, maxCount - 1);
        //billView.RuleContainer.RaiseDataChanged(billInfo.ID_Lot, parentEntryDataRow, new BOSActionExecuteContext(billView));
        //                }
        //                else
        //{
        //    LotField field = billView.Model.BillBusinessInfo.GetField(billInfo.ID_Lot) as LotField;

        //    if (field.InputModel == LotField.Enum_InputModel.OnlySelect)
        //    {
        //        billView.Model.SetValue(billInfo.ID_Lot, 0, maxCount - 1);
        //    }
        //    else
        //    {
        //        billView.Model.SetValue(billInfo.ID_Lot, lotText, maxCount - 1);
        //    }

        //    billView.InvokeFieldUpdateService(billInfo.ID_Lot, maxCount - 1);
        //    billView.RuleContainer.RaiseDataChanged(billInfo.ID_Lot, parentEntryDataRow, new BOSActionExecuteContext(billView));
        //}

        //        //仓库
        //        if (stockId > 0)
        //        {
        //            billView.Model.SetItemValueByID(billInfo.ID_Stock, stockId, maxCount - 1);
        //            billView.InvokeFieldUpdateService(billInfo.ID_Stock, maxCount - 1);
        //            billView.RuleContainer.RaiseDataChanged(billInfo.ID_Stock, parentEntryDataRow, new BOSActionExecuteContext(billView));
        //        }
        //        //仓位
        //        if (stockLocId > 0)
        //        {
        //            billView.Model.SetItemValueByID(billInfo.ID_StockLoc, stockLocId, maxCount - 1);
        //            billView.InvokeFieldUpdateService(billInfo.ID_StockLoc, maxCount - 1);
        //            billView.RuleContainer.RaiseDataChanged(billInfo.ID_StockLoc, parentEntryDataRow, new BOSActionExecuteContext(billView));
        //        }

        //        if (stockId2 > 0)
        //        {
        //            //调入仓库
        //            billView.Model.SetItemValueByID(billInfo.ID_Stock2, stockId2, maxCount - 1);
        //            billView.InvokeFieldUpdateService(billInfo.ID_Stock2, maxCount - 1);
        //            billView.RuleContainer.RaiseDataChanged(billInfo.ID_Stock2, parentEntryDataRow, new BOSActionExecuteContext(billView));
        //        }

        //        if (stockLocId2 > 0)
        //        {
        //            //调入仓位
        //            billView.Model.SetItemValueByID(billInfo.ID_StockLoc2, stockLocId2, maxCount - 1);
        //            billView.InvokeFieldUpdateService(billInfo.ID_StockLoc2, maxCount - 1);
        //            billView.RuleContainer.RaiseDataChanged(billInfo.ID_StockLoc2, parentEntryDataRow, new BOSActionExecuteContext(billView));
        //        }

        //        //申请数量
        //        billView.Model.SetValue(billInfo.ID_MustQty, qty, maxCount - 1);
        //        billView.InvokeFieldUpdateService(billInfo.ID_MustQty, maxCount - 1);
        //        billView.RuleContainer.RaiseDataChanged(billInfo.ID_MustQty, parentEntryDataRow, new BOSActionExecuteContext(billView));

        //        //实退数量
        //        billView.Model.SetValue(billInfo.ID_Qty, qty, maxCount - 1);
        //        billView.InvokeFieldUpdateService(billInfo.ID_Qty, maxCount - 1);
        //        billView.RuleContainer.RaiseDataChanged(billInfo.ID_Qty, parentEntryDataRow, new BOSActionExecuteContext(billView));

        //        //退料类型
        //        billView.Model.SetValue("FReturnType", returnType, maxCount - 1);
        //        billView.InvokeFieldUpdateService("FReturnType", maxCount - 1);
        //        billView.RuleContainer.RaiseDataChanged("FReturnType", parentEntryDataRow, new BOSActionExecuteContext(billView));
        //    }

        //    DynamicObjectCollection parentEntryData2 = (DynamicObjectCollection)billView.Model.DataObject[billInfo.Entity_Entry];

        //    if (parentEntryData2.Count() > 0)
        //    {
        //        DynamicObject parentEntryDataItem = null;
        //        int iAllCount = 0;
        //        iAllCount = parentEntryData2.Count;
        //        for (int i = iAllCount - 1; i >= 0; i--)
        //        {
        //            parentEntryDataItem = parentEntryData2[i];

        //            long parentEntryRowId = parentEntryDataItem.GetPropertyValue<long>("ID");

        //            long parentEntryMaterialId = parentEntryDataItem.GetPropertyValue<long>(billInfo.Entity_Material + "_Id");
        //            long parentEntryStockId = parentEntryDataItem.GetPropertyValue<long>(billInfo.Entity_Stock + "_Id");
        //            long parentEntryStockLocId = parentEntryDataItem.GetPropertyValue<long>(billInfo.Entity_StockLoc + "_Id");
        //            long parentEntryUnitId = parentEntryDataItem.GetPropertyValue<long>(billInfo.Entity_Unit + "_Id");
        //            long parentEntryLotId = parentEntryDataItem.GetPropertyValue<long>(billInfo.Entity_Lot + "_Id");
        //            string parentEntryLotText = (parentEntryDataItem.GetPropertyValue<string>(billInfo.Entity_Lot + "_Text") == null
        //                || string.IsNullOrWhiteSpace(parentEntryDataItem.GetPropertyValue<string>(billInfo.Entity_Lot + "_Text")))
        //                ? string.Empty : parentEntryDataItem.GetPropertyValue<string>(billInfo.Entity_Lot + "_Text");

        //            string returnType = parentEntryDataItem.GetPropertyValue<string>("ReturnType_Id");
        //            decimal parentEntryQty = parentEntryDataItem.GetPropertyValue<decimal>(billInfo.Entity_Qty);

        //            List<MESToERPBillSetDto> scanBarCodeEntryData = mesToERPBillSetDtoList
        //                .Where(data => data.MaterialId == parentEntryMaterialId
        //                && (
        //                        (string.IsNullOrEmpty(data.LotText)
        //                        || string.IsNullOrWhiteSpace(data.LotText)
        //                        ) ? string.Empty : data.LotText
        //                    ) == parentEntryLotText
        //                && data.UnitId == parentEntryUnitId
        //                && data.StockId == parentEntryStockId
        //                && data.StockLocId == parentEntryStockLocId
        //                && data.ReturnType.Equals(returnType, StringComparison.OrdinalIgnoreCase)).ToList();

        //            if (scanBarCodeEntryData == null || scanBarCodeEntryData.Count() == 0 || parentEntryQty == 0)
        //            {
        //                parentEntryData2.Remove(parentEntryDataItem);
        //            }
        //        }
        //    }

        //    DynamicObjectCollection parentEntryData3 = (DynamicObjectCollection)billView.Model.DataObject[billInfo.Entity_Entry];

        //    if (parentEntryData3 != null && parentEntryData3.Count() > 0)
        //    {
        //        for (int i = 0; i < parentEntryData3.Count(); i++)
        //        {
        //            parentEntryData3[i].SetPropertyValue("Seq", i + 1);
        //        }
        //    }
        //    else
        //    {
        //        return null;
        //    }

        //    billView.UpdateView(billInfo.ID_Entry);

        //    return billView;
        //}

        /// <summary>
        /// 生成ERP出入库单据(生产入库)
        /// </summary>
        /// <param name="billView">生成的单据billView</param>
        /// <param name="_Context"></param>
        /// <param name="mesToERPBillSetDtoList">用于生成单张单据的详细信息列表</param>
        /// <param name="srcEntryKey">源单关联单据体</param>
        /// <param name="ruleId">单据转换id</param>
        /// <returns></returns>
        //[Obsolete("SpecialInStockSetForPRDInStockByDtoList() is deprecated, Please use InOrOutStockSetByDtoList() instead.", true)]
        //public virtual IBillView SpecialInStockSetForPRDInStockByDtoList
        //(
        //    IBillView billView
        //    , ERPBillInfoDto billInfo
        //    , List<MESToERPBillSetDto> mesToERPBillSetDtoList
        //    , string srcEntryKey = ""
        //    , string ruleId = "")
        //{
        //    if (mesToERPBillSetDtoList == null || mesToERPBillSetDtoList.Count() == 0)
        //    {
        //        return billView;
        //    }

        //    foreach (MESToERPBillSetDto item in mesToERPBillSetDtoList)
        //    {
        //        if (item.MaterialId > 0)
        //        {
        //            DynamicObject material = this._MaterialRepo.LoadSingle(item.MaterialId);

        //            if (material != null
        //                && (material.GetPropertyValue<DynamicObjectCollection>("MaterialStock")[0].GetPropertyValue<bool>("IsBatchManage")) == false)
        //            {
        //                item.LotText = string.Empty;
        //            }
        //        }

        //        if (item.StockId > 0)
        //        {
        //            DynamicObject stock = this._StockRepo.LoadSingle(item.StockId);

        //            if (stock != null
        //                && stock.GetPropertyValue<bool>("IsOpenLocation") == false)
        //            {
        //                item.StockLocId = 0;
        //            }
        //        }

        //        if (item.StockId2 > 0)
        //        {
        //            DynamicObject stock = this._StockRepo.LoadSingle(item.StockId2);

        //            if (stock != null
        //                && stock.GetPropertyValue<bool>("IsOpenLocation") == false)
        //            {
        //                item.StockLocId2 = 0;
        //            }
        //        }
        //    }

        //    var billEntrySetList = mesToERPBillSetDtoList.GroupBy
        //    (
        //        data => new
        //        {
        //            ERPSourceBillFormId = data.ERPSourceBillFormId,
        //            ERPSourceBillId = data.ERPSourceBillId,
        //            ERPSourceBillEntryId = data.ERPSourceEntryId,
        //            ERPTargetBillFormId = data.ERPTargetBillFormId,
        //            InStockType = data.InStockType,
        //            MaterialId = data.MaterialId,
        //            UnitId = data.UnitId,
        //            AuxPropId = data.AuxPropId,
        //            LotText = data.LotText,
        //            StockId = data.StockId,
        //            StockLocId = data.StockLocId,
        //            StockId2 = data.StockId2,
        //            StockLocId2 = data.StockLocId2,
        //        }
        //    ).Select(data => (new
        //    {
        //        GbyData = data.Key,
        //        Qty = data.Sum(t => t.Qty)
        //    }
        //    )).ToList();

        //    for (int i = 0; i < billView.Model.GetEntryRowCount(billInfo.ID_Entry); i++)
        //    {
        //        if (billView.Model.GetValue(billInfo.ID_Material, i) == null)
        //        {
        //            billView.Model.DeleteEntryRow(billInfo.ID_Entry, i);
        //        }
        //    }

        //    int rowComeFrom = 0;

        //    foreach (var billEntrySet in billEntrySetList)
        //    {
        //        string erpSourceBillFormId = billEntrySet.GbyData.ERPSourceBillFormId;
        //        long erpSourceBillId = billEntrySet.GbyData.ERPSourceBillId;
        //        long erpSourceBillEntryId = billEntrySet.GbyData.ERPSourceBillEntryId;
        //        string erpTargetBillFormId = billEntrySet.GbyData.ERPTargetBillFormId;
        //        string inStockType = billEntrySet.GbyData.InStockType;
        //        long materialId = billEntrySet.GbyData.MaterialId;
        //        long unitId = billEntrySet.GbyData.UnitId;
        //        long auxPropId = billEntrySet.GbyData.AuxPropId;
        //        string lotText = billEntrySet.GbyData.LotText;
        //        long stockId = billEntrySet.GbyData.StockId;
        //        long stockLocId = billEntrySet.GbyData.StockLocId;
        //        long stockId2 = billEntrySet.GbyData.StockId2;
        //        long stockLocId2 = billEntrySet.GbyData.StockLocId2;
        //        decimal qty = billEntrySet.Qty;

        //        if (!string.IsNullOrWhiteSpace(erpSourceBillFormId)
        //            && erpSourceBillId > 0
        //            && !string.IsNullOrWhiteSpace(erpTargetBillFormId))
        //        {
        //            int oldMaxCount = billView.Model.GetEntryRowCount(billInfo.ID_Entry);

        //            BillConvertHelper.Draw(_Context, erpSourceBillId.ToString(), erpSourceBillFormId, erpTargetBillFormId, billView.Model.DataObject, (erpSourceBillEntryId == 0 ? "" : erpSourceBillEntryId.ToString()), srcEntryKey, ruleId);

        //            int currMaxCount = billView.Model.GetEntryRowCount(billInfo.ID_Entry);

        //            if (currMaxCount - oldMaxCount > 1)
        //            {
        //                DynamicObjectCollection parentEntryData = (DynamicObjectCollection)billView.Model.DataObject[billInfo.Entity_Entry];

        //                for (int i = currMaxCount - 1; i > oldMaxCount; i--)
        //                {
        //                    parentEntryData.Remove(parentEntryData[i]);
        //                }
        //            }

        //            rowComeFrom = (int)RowComeFromEnum.Draw;
        //        }
        //        else
        //        {
        //            billView.Model.CreateNewEntryRow(billInfo.ID_Entry);

        //            rowComeFrom = (int)RowComeFromEnum.Create;
        //        }

        //        int maxCount = billView.Model.GetEntryRowCount(billInfo.ID_Entry);

        //        billView.Model.SetEntryCurrentRowIndex(billInfo.ID_Entry, maxCount - 1);

        //        DynamicObject parentEntryDataRow = billView.Model.DataObject.GetPropertyValue<DynamicObjectCollection>(billInfo.Entity_Entry)
        //                .ToList().Where(row => Convert.ToInt32(row["Seq"]) == maxCount).FirstOrDefault();

        //        if (rowComeFrom == (int)RowComeFromEnum.Create)
        //        {
        //            //物料
        //            billView.Model.SetItemValueByID(billInfo.ID_Material, materialId, maxCount - 1);
        //            billView.InvokeFieldUpdateService(billInfo.ID_Material, maxCount - 1);
        //            billView.RuleContainer.RaiseDataChanged(billInfo.ID_Material, parentEntryDataRow, new BOSActionExecuteContext(billView));
        //        }

        //        if (!string.IsNullOrWhiteSpace(inStockType))
        //        {
        //            //入库类型
        //            billView.Model.SetValue("FInStockType", inStockType, maxCount - 1);
        //            billView.InvokeFieldUpdateService("FInStockType", maxCount - 1);
        //            billView.RuleContainer.RaiseDataChanged("FInStockType", parentEntryDataRow, new BOSActionExecuteContext(billView));
        //        }

        //        //单位
        //        billView.Model.SetItemValueByID(billInfo.ID_Unit, unitId, maxCount - 1);
        //        billView.InvokeFieldUpdateService(billInfo.ID_Unit, maxCount - 1);
        //        billView.RuleContainer.RaiseDataChanged(billInfo.ID_Unit, parentEntryDataRow, new BOSActionExecuteContext(billView));

        //        //辅助属性
        //        if (auxPropId > 0)
        //        {
        //            RelatedFlexGroupField fldAuxProp = billView.BusinessInfo.GetField(billInfo.ID_AuxProp) as RelatedFlexGroupField;
        //            IViewService viewService = ServiceHelper.GetService<IViewService>();
        //            DynamicObject[] auxPropObjs = viewService.LoadFromCache(_Context,
        //                new object[] { auxPropId },
        //                fldAuxProp.RefFormDynamicObjectType);

        //            billView.Model.DataObject.GetPropertyValue<DynamicObjectCollection>(billInfo.Entity_Entry)[maxCount - 1][billInfo.Entity_AuxProp + "_Id"] = auxPropId;
        //            billView.Model.DataObject.GetPropertyValue<DynamicObjectCollection>(billInfo.Entity_Entry)[maxCount - 1][billInfo.Entity_AuxProp] = auxPropObjs == null || auxPropObjs.Count() == 0 ? null : auxPropObjs[0];

        //            billView.InvokeFieldUpdateService(billInfo.ID_AuxProp, maxCount - 1);
        //            billView.RuleContainer.RaiseDataChanged(billInfo.ID_AuxProp, parentEntryDataRow, new BOSActionExecuteContext(billView));
        //        }

        //批号
        //                if (!string.IsNullOrEmpty(lotText) && !string.IsNullOrWhiteSpace(lotText))
        //                {
        //                    LotField field = billView.Model.BillBusinessInfo.GetField(billInfo.ID_Lot) as LotField;

        //                    if (field.InputModel == LotField.Enum_InputModel.OnlySelect)
        //                    {
        //                        DynamicObject[] lotList = this._LotRepo.LoadByFilterString(string.Format($"FMaterialID = (SELECT ISNULL(FMASTERID,0) FROM T_BD_MATERIAL WHERE FMATERIALID = {materialId}) and FNumber = '{lotText}' and FCreateOrgId = '{billView.Model.DataObject.GetPropertyValue<long>(billInfo.Entity_Org + "_Id")}' and FBIZTYPE = 1 "));

        //                        if (lotList != null && lotList.Count() > 0)
        //                        {
        //                            billView.Model.SetValue(billInfo.ID_Lot, lotList[0].GetPropertyValue<long>("Id"), maxCount - 1);
        //                        }
        //                        else
        //                        {
        //                            billView.Model.SetValue(billInfo.ID_Lot, 0, maxCount - 1);
        //                        }
        //                    }
        //                    else
        //{
        //    billView.Model.SetValue(billInfo.ID_Lot, lotText, maxCount - 1);
        //}

        //billView.InvokeFieldUpdateService(billInfo.ID_Lot, maxCount - 1);
        //billView.RuleContainer.RaiseDataChanged(billInfo.ID_Lot, parentEntryDataRow, new BOSActionExecuteContext(billView));
        //                }
        //                else
        //{
        //    LotField field = billView.Model.BillBusinessInfo.GetField(billInfo.ID_Lot) as LotField;

        //    if (field.InputModel == LotField.Enum_InputModel.OnlySelect)
        //    {
        //        billView.Model.SetValue(billInfo.ID_Lot, 0, maxCount - 1);
        //    }
        //    else
        //    {
        //        billView.Model.SetValue(billInfo.ID_Lot, lotText, maxCount - 1);
        //    }

        //    billView.InvokeFieldUpdateService(billInfo.ID_Lot, maxCount - 1);
        //    billView.RuleContainer.RaiseDataChanged(billInfo.ID_Lot, parentEntryDataRow, new BOSActionExecuteContext(billView));
        //}

        //        //仓库
        //        if (stockId > 0)
        //        {
        //            billView.Model.SetItemValueByID(billInfo.ID_Stock, stockId, maxCount - 1);
        //            billView.InvokeFieldUpdateService(billInfo.ID_Stock, maxCount - 1);
        //            billView.RuleContainer.RaiseDataChanged(billInfo.ID_Stock, parentEntryDataRow, new BOSActionExecuteContext(billView));
        //        }
        //        //仓位
        //        if (stockLocId > 0)
        //        {
        //            billView.Model.SetItemValueByID(billInfo.ID_StockLoc, stockLocId, maxCount - 1);
        //            billView.InvokeFieldUpdateService(billInfo.ID_StockLoc, maxCount - 1);
        //            billView.RuleContainer.RaiseDataChanged(billInfo.ID_StockLoc, parentEntryDataRow, new BOSActionExecuteContext(billView));
        //        }

        //        if (stockId2 > 0)
        //        {
        //            //调入仓库
        //            billView.Model.SetItemValueByID(billInfo.ID_Stock2, stockId2, maxCount - 1);
        //            billView.InvokeFieldUpdateService(billInfo.ID_Stock2, maxCount - 1);
        //            billView.RuleContainer.RaiseDataChanged(billInfo.ID_Stock2, parentEntryDataRow, new BOSActionExecuteContext(billView));
        //        }

        //        if (stockLocId2 > 0)
        //        {
        //            //调入仓位
        //            billView.Model.SetItemValueByID(billInfo.ID_StockLoc2, stockLocId2, maxCount - 1);
        //            billView.InvokeFieldUpdateService(billInfo.ID_StockLoc2, maxCount - 1);
        //            billView.RuleContainer.RaiseDataChanged(billInfo.ID_StockLoc2, parentEntryDataRow, new BOSActionExecuteContext(billView));
        //        }

        //        //实际换算率
        //        //if (billInfo.Entity_RealConvertRatio != string.Empty)
        //        //{
        //        //    billView.Model.SetValue(billInfo.ID_RealConvertRatio, realConvertRatio, seq - 1);
        //        //}

        //        //应收数量
        //        billView.Model.SetValue(billInfo.ID_MustQty, qty, maxCount - 1);
        //        billView.InvokeFieldUpdateService(billInfo.ID_MustQty, maxCount - 1);
        //        billView.RuleContainer.RaiseDataChanged(billInfo.ID_MustQty, parentEntryDataRow, new BOSActionExecuteContext(billView));

        //        //实收数量
        //        billView.Model.SetValue(billInfo.ID_Qty, qty, maxCount - 1);
        //        billView.InvokeFieldUpdateService(billInfo.ID_Qty, maxCount - 1);
        //        billView.RuleContainer.RaiseDataChanged(billInfo.ID_Qty, parentEntryDataRow, new BOSActionExecuteContext(billView));
        //    }

        //    DynamicObjectCollection parentEntryData2 = (DynamicObjectCollection)billView.Model.DataObject[billInfo.Entity_Entry];

        //    if (parentEntryData2.Count() > 0)
        //    {
        //        DynamicObject parentEntryDataItem = null;
        //        int iAllCount = 0;
        //        iAllCount = parentEntryData2.Count;
        //        for (int i = iAllCount - 1; i >= 0; i--)
        //        {
        //            parentEntryDataItem = parentEntryData2[i];

        //            long parentEntryRowId = parentEntryDataItem.GetPropertyValue<long>("ID");

        //            long parentEntryMaterialId = parentEntryDataItem.GetPropertyValue<long>(billInfo.Entity_Material + "_Id");
        //            long parentEntryStockId = parentEntryDataItem.GetPropertyValue<long>(billInfo.Entity_Stock + "_Id");
        //            long parentEntryStockLocId = parentEntryDataItem.GetPropertyValue<long>(billInfo.Entity_StockLoc + "_Id");
        //            long parentEntryUnitId = parentEntryDataItem.GetPropertyValue<long>(billInfo.Entity_Unit + "_Id");
        //            long parentEntryLotId = parentEntryDataItem.GetPropertyValue<long>(billInfo.Entity_Lot + "_Id");
        //            string parentEntryLotText = (parentEntryDataItem.GetPropertyValue<string>(billInfo.Entity_Lot + "_Text") == null
        //                || string.IsNullOrWhiteSpace(parentEntryDataItem.GetPropertyValue<string>(billInfo.Entity_Lot + "_Text")))
        //                ? string.Empty : parentEntryDataItem.GetPropertyValue<string>(billInfo.Entity_Lot + "_Text");

        //            decimal parentEntryQty = parentEntryDataItem.GetPropertyValue<decimal>(billInfo.Entity_Qty);

        //            string parentEntryInStockType = parentEntryDataItem.GetPropertyValue<string>("InStockType");

        //            List<MESToERPBillSetDto> scanBarCodeEntryData = mesToERPBillSetDtoList
        //                .Where(data => data.MaterialId == parentEntryMaterialId
        //                && (
        //                        (string.IsNullOrEmpty(data.LotText)
        //                        || string.IsNullOrWhiteSpace(data.LotText)
        //                        ) ? string.Empty : data.LotText
        //                    ) == parentEntryLotText
        //                && data.UnitId == parentEntryUnitId
        //                && data.StockId == parentEntryStockId
        //                && data.StockLocId == parentEntryStockLocId
        //                && data.InStockType == parentEntryInStockType).ToList();

        //            if (scanBarCodeEntryData == null || scanBarCodeEntryData.Count() == 0 || parentEntryQty == 0)
        //            {
        //                parentEntryData2.Remove(parentEntryDataItem);
        //            }
        //        }
        //    }

        //    DynamicObjectCollection parentEntryData3 = (DynamicObjectCollection)billView.Model.DataObject[billInfo.Entity_Entry];

        //    if (parentEntryData3 != null && parentEntryData3.Count() > 0)
        //    {
        //        for (int i = 0; i < parentEntryData3.Count(); i++)
        //        {
        //            parentEntryData3[i].SetPropertyValue("Seq", i + 1);
        //        }
        //    }
        //    else
        //    {
        //        return null;
        //    }

        //    billView.UpdateView(billInfo.ID_Entry);

        //    return billView;
        //}

        /// <summary>
        /// 生成ERP生产补料单（退补料原因为辅助资料）
        /// </summary>
        /// <param name="billView">生成的单据billView</param>
        /// <param name="_Context"></param>
        /// <param name="mesToERPBillSetDtoList">用于生成单张单据的详细信息列表</param>
        /// <param name="srcEntryKey">源单关联单据体</param>
        /// <param name="ruleId">单据转换id</param>
        /// <returns></returns>
        //[Obsolete("SpecialOutStockSetForPRDFeedMtrlByDtoList() is deprecated, Please use InOrOutStockSetByDtoList() instead.", true)]
        //public virtual IBillView SpecialOutStockSetForPRDFeedMtrlByDtoList
        //(
        //    IBillView billView
        //    , ERPBillInfoDto billInfo
        //    , List<MESToERPBillSetDto> mesToERPBillSetDtoList
        //    , string srcEntryKey = ""
        //    , string ruleId = "")
        //{
        //    if (mesToERPBillSetDtoList == null || mesToERPBillSetDtoList.Count() == 0)
        //    {
        //        return billView;
        //    }

        //    foreach (MESToERPBillSetDto item in mesToERPBillSetDtoList)
        //    {
        //        if (item.MaterialId > 0)
        //        {
        //            DynamicObject material = this._MaterialRepo.LoadSingle(item.MaterialId);

        //            if (material != null
        //                && (material.GetPropertyValue<DynamicObjectCollection>("MaterialStock")[0].GetPropertyValue<bool>("IsBatchManage")) == false)
        //            {
        //                item.LotText = string.Empty;
        //            }
        //        }

        //        if (item.StockId > 0)
        //        {
        //            DynamicObject stock = this._StockRepo.LoadSingle(item.StockId);

        //            if (stock != null
        //                && stock.GetPropertyValue<bool>("IsOpenLocation") == false)
        //            {
        //                item.StockLocId = 0;
        //            }
        //        }

        //        if (item.StockId2 > 0)
        //        {
        //            DynamicObject stock = this._StockRepo.LoadSingle(item.StockId2);

        //            if (stock != null
        //                && stock.GetPropertyValue<bool>("IsOpenLocation") == false)
        //            {
        //                item.StockLocId2 = 0;
        //            }
        //        }
        //    }

        //    var billEntrySetList = mesToERPBillSetDtoList.GroupBy
        //    (
        //        data => new
        //        {
        //            ERPSourceBillFormId = data.ERPSourceBillFormId,
        //            ERPSourceBillId = data.ERPSourceBillId,
        //            ERPSourceBillEntryId = data.ERPSourceEntryId,
        //            ERPTargetBillFormId = data.ERPTargetBillFormId,
        //            MaterialId = data.MaterialId,
        //            UnitId = data.UnitId,
        //            AuxPropId = data.AuxPropId,
        //            LotText = data.LotText,
        //            StockId = data.StockId,
        //            StockLocId = data.StockLocId,
        //            StockId2 = data.StockId2,
        //            StockLocId2 = data.StockLocId2,
        //            FeedReasonId = data.FeedReasonId,
        //        }
        //    ).Select(data => (new
        //    {
        //        GbyData = data.Key,
        //        Qty = data.Sum(t => t.Qty)
        //    }
        //    )).ToList();

        //    for (int i = 0; i < billView.Model.GetEntryRowCount(billInfo.ID_Entry); i++)
        //    {
        //        if (billView.Model.GetValue(billInfo.ID_Material, i) == null)
        //        {
        //            billView.Model.DeleteEntryRow(billInfo.ID_Entry, i);
        //        }
        //    }

        //    int rowComeFrom = 0;

        //    foreach (var billEntrySet in billEntrySetList)
        //    {
        //        string erpSourceBillFormId = billEntrySet.GbyData.ERPSourceBillFormId;
        //        long erpSourceBillId = billEntrySet.GbyData.ERPSourceBillId;
        //        long erpSourceBillEntryId = billEntrySet.GbyData.ERPSourceBillEntryId;
        //        string erpTargetBillFormId = billEntrySet.GbyData.ERPTargetBillFormId;
        //        long materialId = billEntrySet.GbyData.MaterialId;
        //        long unitId = billEntrySet.GbyData.UnitId;
        //        long auxPropId = billEntrySet.GbyData.AuxPropId;
        //        string lotText = billEntrySet.GbyData.LotText;
        //        long stockId = billEntrySet.GbyData.StockId;
        //        long stockLocId = billEntrySet.GbyData.StockLocId;
        //        long stockId2 = billEntrySet.GbyData.StockId2;
        //        long stockLocId2 = billEntrySet.GbyData.StockLocId2;
        //        string feedReasonId = billEntrySet.GbyData.FeedReasonId;
        //        decimal qty = billEntrySet.Qty;

        //        if (!string.IsNullOrWhiteSpace(erpSourceBillFormId)
        //            && erpSourceBillId > 0
        //            && erpSourceBillEntryId > 0
        //            && !string.IsNullOrWhiteSpace(erpTargetBillFormId))
        //        {
        //            int oldMaxCount = billView.Model.GetEntryRowCount(billInfo.ID_Entry);

        //            BillConvertHelper.Draw(_Context, erpSourceBillId.ToString(), erpSourceBillFormId, erpTargetBillFormId, billView.Model.DataObject, erpSourceBillEntryId.ToString(), srcEntryKey, ruleId);

        //            int currMaxCount = billView.Model.GetEntryRowCount(billInfo.ID_Entry);

        //            if (currMaxCount - oldMaxCount > 1)
        //            {
        //                DynamicObjectCollection parentEntryData = (DynamicObjectCollection)billView.Model.DataObject[billInfo.Entity_Entry];

        //                for (int i = currMaxCount - 1; i > oldMaxCount; i--)
        //                {
        //                    parentEntryData.Remove(parentEntryData[i]);
        //                }
        //            }

        //            rowComeFrom = (int)RowComeFromEnum.Draw;
        //        }
        //        else
        //        {
        //            billView.Model.CreateNewEntryRow(billInfo.ID_Entry);

        //            rowComeFrom = (int)RowComeFromEnum.Create;
        //        }

        //        int maxCount = billView.Model.GetEntryRowCount(billInfo.ID_Entry);

        //        billView.Model.SetEntryCurrentRowIndex(billInfo.ID_Entry, maxCount - 1);

        //        DynamicObject parentEntryDataRow = billView.Model.DataObject.GetPropertyValue<DynamicObjectCollection>(billInfo.Entity_Entry)
        //                .ToList().Where(row => Convert.ToInt32(row["Seq"]) == maxCount).FirstOrDefault();

        //        if (rowComeFrom == (int)RowComeFromEnum.Create)
        //        {
        //            //物料
        //            billView.Model.SetItemValueByID(billInfo.ID_Material, materialId, maxCount - 1);
        //            billView.InvokeFieldUpdateService(billInfo.ID_Material, maxCount - 1);
        //            billView.RuleContainer.RaiseDataChanged(billInfo.ID_Material, parentEntryDataRow, new BOSActionExecuteContext(billView));
        //        }

        //        //单位
        //        billView.Model.SetItemValueByID(billInfo.ID_Unit, unitId, maxCount - 1);
        //        billView.InvokeFieldUpdateService(billInfo.ID_Unit, maxCount - 1);
        //        billView.RuleContainer.RaiseDataChanged(billInfo.ID_Unit, parentEntryDataRow, new BOSActionExecuteContext(billView));

        //        //辅助属性
        //        if (auxPropId > 0)
        //        {
        //            RelatedFlexGroupField fldAuxProp = billView.BusinessInfo.GetField(billInfo.ID_AuxProp) as RelatedFlexGroupField;
        //            IViewService viewService = ServiceHelper.GetService<IViewService>();
        //            DynamicObject[] auxPropObjs = viewService.LoadFromCache(_Context,
        //                new object[] { auxPropId },
        //                fldAuxProp.RefFormDynamicObjectType);

        //            billView.Model.DataObject.GetPropertyValue<DynamicObjectCollection>(billInfo.Entity_Entry)[maxCount - 1][billInfo.Entity_AuxProp + "_Id"] = auxPropId;
        //            billView.Model.DataObject.GetPropertyValue<DynamicObjectCollection>(billInfo.Entity_Entry)[maxCount - 1][billInfo.Entity_AuxProp] = auxPropObjs == null || auxPropObjs.Count() == 0 ? null : auxPropObjs[0];

        //            billView.InvokeFieldUpdateService(billInfo.ID_AuxProp, maxCount - 1);
        //            billView.RuleContainer.RaiseDataChanged(billInfo.ID_AuxProp, parentEntryDataRow, new BOSActionExecuteContext(billView));
        //        }

        //批号
        //                if (!string.IsNullOrEmpty(lotText) && !string.IsNullOrWhiteSpace(lotText))
        //                {
        //                    LotField field = billView.Model.BillBusinessInfo.GetField(billInfo.ID_Lot) as LotField;

        //                    if (field.InputModel == LotField.Enum_InputModel.OnlySelect)
        //                    {
        //                        DynamicObject[] lotList = this._LotRepo.LoadByFilterString(string.Format($"FMaterialID = (SELECT ISNULL(FMASTERID,0) FROM T_BD_MATERIAL WHERE FMATERIALID = {materialId}) and FNumber = '{lotText}' and FCreateOrgId = '{billView.Model.DataObject.GetPropertyValue<long>(billInfo.Entity_Org + "_Id")}' and FBIZTYPE = 1 "));

        //                        if (lotList != null && lotList.Count() > 0)
        //                        {
        //                            billView.Model.SetValue(billInfo.ID_Lot, lotList[0].GetPropertyValue<long>("Id"), maxCount - 1);
        //                        }
        //                        else
        //                        {
        //                            billView.Model.SetValue(billInfo.ID_Lot, 0, maxCount - 1);
        //                        }
        //                    }
        //                    else
        //{
        //    billView.Model.SetValue(billInfo.ID_Lot, lotText, maxCount - 1);
        //}

        //billView.InvokeFieldUpdateService(billInfo.ID_Lot, maxCount - 1);
        //billView.RuleContainer.RaiseDataChanged(billInfo.ID_Lot, parentEntryDataRow, new BOSActionExecuteContext(billView));
        //                }
        //                else
        //{
        //    LotField field = billView.Model.BillBusinessInfo.GetField(billInfo.ID_Lot) as LotField;

        //    if (field.InputModel == LotField.Enum_InputModel.OnlySelect)
        //    {
        //        billView.Model.SetValue(billInfo.ID_Lot, 0, maxCount - 1);
        //    }
        //    else
        //    {
        //        billView.Model.SetValue(billInfo.ID_Lot, lotText, maxCount - 1);
        //    }

        //    billView.InvokeFieldUpdateService(billInfo.ID_Lot, maxCount - 1);
        //    billView.RuleContainer.RaiseDataChanged(billInfo.ID_Lot, parentEntryDataRow, new BOSActionExecuteContext(billView));
        //}

        //        //仓库
        //        if (stockId > 0)
        //        {
        //            billView.Model.SetItemValueByID(billInfo.ID_Stock, stockId, maxCount - 1);
        //            billView.InvokeFieldUpdateService(billInfo.ID_Stock, maxCount - 1);
        //            billView.RuleContainer.RaiseDataChanged(billInfo.ID_Stock, parentEntryDataRow, new BOSActionExecuteContext(billView));
        //        }
        //        //仓位
        //        if (stockLocId > 0)
        //        {
        //            billView.Model.SetItemValueByID(billInfo.ID_StockLoc, stockLocId, maxCount - 1);
        //            billView.InvokeFieldUpdateService(billInfo.ID_StockLoc, maxCount - 1);
        //            billView.RuleContainer.RaiseDataChanged(billInfo.ID_StockLoc, parentEntryDataRow, new BOSActionExecuteContext(billView));
        //        }

        //        if (stockId2 > 0)
        //        {
        //            //调入仓库
        //            billView.Model.SetItemValueByID(billInfo.ID_Stock2, stockId2, maxCount - 1);
        //            billView.InvokeFieldUpdateService(billInfo.ID_Stock2, maxCount - 1);
        //            billView.RuleContainer.RaiseDataChanged(billInfo.ID_Stock2, parentEntryDataRow, new BOSActionExecuteContext(billView));
        //        }

        //        if (stockLocId2 > 0)
        //        {
        //            //调入仓位
        //            billView.Model.SetItemValueByID(billInfo.ID_StockLoc2, stockLocId2, maxCount - 1);
        //            billView.InvokeFieldUpdateService(billInfo.ID_StockLoc2, maxCount - 1);
        //            billView.RuleContainer.RaiseDataChanged(billInfo.ID_StockLoc2, parentEntryDataRow, new BOSActionExecuteContext(billView));
        //        }

        //        //申请数量
        //        billView.Model.SetValue(billInfo.ID_MustQty, qty, maxCount - 1);
        //        billView.InvokeFieldUpdateService(billInfo.ID_MustQty, maxCount - 1);
        //        billView.RuleContainer.RaiseDataChanged(billInfo.ID_MustQty, parentEntryDataRow, new BOSActionExecuteContext(billView));

        //        //实退数量
        //        billView.Model.SetValue(billInfo.ID_Qty, qty, maxCount - 1);
        //        billView.InvokeFieldUpdateService(billInfo.ID_Qty, maxCount - 1);
        //        billView.RuleContainer.RaiseDataChanged(billInfo.ID_Qty, parentEntryDataRow, new BOSActionExecuteContext(billView));

        //        if (!string.IsNullOrWhiteSpace(feedReasonId))
        //        {
        //            //补料原因
        //            billView.Model.SetValue("FFeedReasonId", feedReasonId, maxCount - 1);
        //            billView.InvokeFieldUpdateService("FFeedReasonId", maxCount - 1);
        //            billView.RuleContainer.RaiseDataChanged("FFeedReasonId", parentEntryDataRow, new BOSActionExecuteContext(billView));
        //        }
        //    }

        //    DynamicObjectCollection parentEntryData2 = (DynamicObjectCollection)billView.Model.DataObject[billInfo.Entity_Entry];

        //    if (parentEntryData2.Count() > 0)
        //    {
        //        DynamicObject parentEntryDataItem = null;
        //        int iAllCount = 0;
        //        iAllCount = parentEntryData2.Count;

        //        for (int i = iAllCount - 1; i >= 0; i--)
        //        {
        //            parentEntryDataItem = parentEntryData2[i];

        //            long parentEntryRowId = parentEntryDataItem.GetPropertyValue<long>("ID");

        //            long parentEntryMaterialId = parentEntryDataItem.GetPropertyValue<long>(billInfo.Entity_Material + "_Id");
        //            long parentEntryStockId = parentEntryDataItem.GetPropertyValue<long>(billInfo.Entity_Stock + "_Id");
        //            long parentEntryStockLocId = parentEntryDataItem.GetPropertyValue<long>(billInfo.Entity_StockLoc + "_Id");
        //            long parentEntryUnitId = parentEntryDataItem.GetPropertyValue<long>(billInfo.Entity_Unit + "_Id");
        //            long parentEntryLotId = parentEntryDataItem.GetPropertyValue<long>(billInfo.Entity_Lot + "_Id");
        //            string parentEntryLotText = (parentEntryDataItem.GetPropertyValue<string>(billInfo.Entity_Lot + "_Text") == null
        //                || string.IsNullOrWhiteSpace(parentEntryDataItem.GetPropertyValue<string>(billInfo.Entity_Lot + "_Text")))
        //                ? string.Empty : parentEntryDataItem.GetPropertyValue<string>(billInfo.Entity_Lot + "_Text");

        //            string feedReasonId = string.IsNullOrWhiteSpace(parentEntryDataItem.GetPropertyValue<string>("FeedReasonId_Id"))
        //                ? string.Empty : parentEntryDataItem.GetPropertyValue<string>("FeedReasonId_Id");
        //            decimal parentEntryQty = parentEntryDataItem.GetPropertyValue<decimal>(billInfo.Entity_Qty);

        //            List<MESToERPBillSetDto> scanBarCodeEntryData = mesToERPBillSetDtoList
        //                .Where(data => data.MaterialId == parentEntryMaterialId
        //                && (
        //                        (string.IsNullOrEmpty(data.LotText)
        //                        || string.IsNullOrWhiteSpace(data.LotText)
        //                        ) ? string.Empty : data.LotText
        //                    ) == parentEntryLotText
        //                && data.UnitId == parentEntryUnitId
        //                && data.StockId == parentEntryStockId
        //                && data.StockLocId == parentEntryStockLocId
        //                && (
        //                        string.IsNullOrWhiteSpace(data.FeedReasonId) ? string.Empty : data.FeedReasonId
        //                    ) == feedReasonId).ToList();

        //            if (scanBarCodeEntryData == null || scanBarCodeEntryData.Count() == 0 || parentEntryQty == 0)
        //            {
        //                parentEntryData2.Remove(parentEntryDataItem);
        //            }
        //        }
        //    }

        //    DynamicObjectCollection parentEntryData3 = (DynamicObjectCollection)billView.Model.DataObject[billInfo.Entity_Entry];

        //    if (parentEntryData3 != null && parentEntryData3.Count() > 0)
        //    {
        //        for (int i = 0; i < parentEntryData3.Count(); i++)
        //        {
        //            parentEntryData3[i].SetPropertyValue("Seq", i + 1);
        //        }
        //    }
        //    else
        //    {
        //        return null;
        //    }

        //    billView.UpdateView(billInfo.ID_Entry);

        //    return billView;
        //}

        #endregion

        #endregion

        #region  以前由后端匹配源单数据进行数量分配，现已不用，由前端分配好后提交
        /// <summary>
        /// 根据MES出入库记录单据体数据，分组汇总后，为新建一张ERP出入库目标单创建 List<MESToERPBillSetDto>
        /// </summary>
        /// <param name="erpSourceFormId">ERP源单单据标识</param>
        /// <param name="erpTargetFormId">ERP目标单单据标识</param>
        /// <param name="erpSourceBillEntryInfoDtoList">ERP源单单据体信息集合</param>
        /// <param name="mesRecordEntryInfoDtoList">MES出入库记录单据体信息集合</param>
        /// <returns></returns>
        public virtual List<MESToERPBillSetDto> CreateNewMESToERPBillSetDtoListForOneInOrOutERPBill
                (
                    string erpSourceFormId
                    , string erpTargetFormId
                    , List<ERPSourceBillEntryInfoDto> erpSourceBillEntryInfoDtoList
                    , List<MESRecordEntryInfoDto> mesRecordEntryInfoDtoList)
        {
            List<MESToERPBillSetDto> mesToERPBillSetDtoList = new List<MESToERPBillSetDto>();

            if (erpSourceBillEntryInfoDtoList != null && erpSourceBillEntryInfoDtoList.Count() > 0
                && mesRecordEntryInfoDtoList != null && mesRecordEntryInfoDtoList.Count() > 0)
            {
                foreach (MESRecordEntryInfoDto mesRecordEntryInfoDto in mesRecordEntryInfoDtoList)
                {
                    decimal currMESRecordEntryQty = mesRecordEntryInfoDto.Qty;

                    List<ERPSourceBillEntryInfoDto> erpSourceBillEntryInfoDtoListFindAll = erpSourceBillEntryInfoDtoList
                        .FindAll(t => t.MaterialId == mesRecordEntryInfoDto.MaterialId
                                    && t.UnitId == mesRecordEntryInfoDto.UnitId
                                    && t.AuxPropId == mesRecordEntryInfoDto.AuxPropId
                                    && t.LotText == mesRecordEntryInfoDto.LotText
                                    && t.StockId == mesRecordEntryInfoDto.StockId
                                    && t.StockLocId == mesRecordEntryInfoDto.StockLocId);

                    if (erpSourceBillEntryInfoDtoListFindAll == null || erpSourceBillEntryInfoDtoListFindAll.Count() == 0)
                    {
                        erpSourceBillEntryInfoDtoListFindAll = erpSourceBillEntryInfoDtoList
                        .FindAll(t => t.MaterialId == mesRecordEntryInfoDto.MaterialId
                                    && t.UnitId == mesRecordEntryInfoDto.UnitId
                                    && t.AuxPropId == mesRecordEntryInfoDto.AuxPropId
                                    && t.LotText == mesRecordEntryInfoDto.LotText
                                    && t.StockId == mesRecordEntryInfoDto.StockId);

                        if (erpSourceBillEntryInfoDtoListFindAll == null || erpSourceBillEntryInfoDtoListFindAll.Count() == 0)
                        {
                            erpSourceBillEntryInfoDtoListFindAll = erpSourceBillEntryInfoDtoList
                            .FindAll(t => t.MaterialId == mesRecordEntryInfoDto.MaterialId
                                        && t.UnitId == mesRecordEntryInfoDto.UnitId
                                        && t.AuxPropId == mesRecordEntryInfoDto.AuxPropId
                                        && t.LotText == mesRecordEntryInfoDto.LotText);

                            if (erpSourceBillEntryInfoDtoListFindAll == null || erpSourceBillEntryInfoDtoListFindAll.Count() == 0)
                            {
                                erpSourceBillEntryInfoDtoListFindAll = erpSourceBillEntryInfoDtoList
                                    .FindAll(t => t.MaterialId == mesRecordEntryInfoDto.MaterialId
                                                && t.UnitId == mesRecordEntryInfoDto.UnitId
                                                && (t.AuxPropId == mesRecordEntryInfoDto.AuxPropId
                                                    || t.LotText == mesRecordEntryInfoDto.LotText));

                                if (erpSourceBillEntryInfoDtoListFindAll == null || erpSourceBillEntryInfoDtoListFindAll.Count() == 0)
                                {
                                    erpSourceBillEntryInfoDtoListFindAll = erpSourceBillEntryInfoDtoList
                                        .FindAll(t => t.MaterialId == mesRecordEntryInfoDto.MaterialId);
                                }
                            }
                        }
                    }

                    if (erpSourceBillEntryInfoDtoListFindAll == null || erpSourceBillEntryInfoDtoListFindAll.Count() == 0)
                    {
                        throw new ValidateException(string.Format($@"编码为 {mesRecordEntryInfoDto.BarcodeNumber} 的条码 未匹配到源单数据，无法生成ERP出入库单据！"));
                    }

                    erpSourceBillEntryInfoDtoListFindAll = erpSourceBillEntryInfoDtoListFindAll
                            .Where(t => t.Qty > 0).ToList()
                            .OrderBy(t => t.Seq).ToList();

                    if (erpSourceBillEntryInfoDtoListFindAll != null && erpSourceBillEntryInfoDtoListFindAll.Count() > 0)
                    {
                        for (int i = 0; i < erpSourceBillEntryInfoDtoListFindAll.Count(); i++)
                        {
                            if (i < erpSourceBillEntryInfoDtoListFindAll.Count() - 1)
                            {
                                int j = 0;

                                while (currMESRecordEntryQty > 0
                                    && j < erpSourceBillEntryInfoDtoListFindAll.Count() - 1)
                                {
                                    if (erpSourceBillEntryInfoDtoListFindAll[j].Qty > 0)
                                    {
                                        MESToERPBillSetDto mesToERPBillSetDto = new MESToERPBillSetDto();
                                        mesToERPBillSetDto.ERPSourceBillFormId = erpSourceFormId;
                                        mesToERPBillSetDto.ERPSourceBillId = erpSourceBillEntryInfoDtoListFindAll[j].ERPBillId;
                                        mesToERPBillSetDto.ERPSourceEntryId = erpSourceBillEntryInfoDtoListFindAll[j].ERPBillEntryId;
                                        mesToERPBillSetDto.ERPTargetBillFormId = erpTargetFormId;
                                        mesToERPBillSetDto.MaterialId = mesRecordEntryInfoDto.MaterialId;
                                        mesToERPBillSetDto.UnitId = mesRecordEntryInfoDto.UnitId;
                                        mesToERPBillSetDto.AuxPropId = mesRecordEntryInfoDto.AuxPropId;
                                        mesToERPBillSetDto.LotText = mesRecordEntryInfoDto.LotText;
                                        mesToERPBillSetDto.StockId = mesRecordEntryInfoDto.StockId;
                                        mesToERPBillSetDto.StockLocId = mesRecordEntryInfoDto.StockLocId;
                                        mesToERPBillSetDto.StockId2 = mesRecordEntryInfoDto.StockId2;
                                        mesToERPBillSetDto.StockLocId2 = mesRecordEntryInfoDto.StockLocId2;
                                        mesToERPBillSetDto.ReturnType = mesRecordEntryInfoDto.ReturnType;
                                        mesToERPBillSetDto.FeedReasonId = mesRecordEntryInfoDto.FeedReasonId;
                                        mesToERPBillSetDto.MustQty = erpSourceBillEntryInfoDtoListFindAll[j].Qty >= currMESRecordEntryQty ? currMESRecordEntryQty : erpSourceBillEntryInfoDtoListFindAll[j].Qty;
                                        mesToERPBillSetDto.Qty = erpSourceBillEntryInfoDtoListFindAll[j].Qty >= currMESRecordEntryQty ? currMESRecordEntryQty : erpSourceBillEntryInfoDtoListFindAll[j].Qty;

                                        mesToERPBillSetDtoList.Add(mesToERPBillSetDto);

                                        erpSourceBillEntryInfoDtoListFindAll[j].Qty -= mesToERPBillSetDto.Qty;
                                        currMESRecordEntryQty -= mesToERPBillSetDto.Qty;

                                        j++;
                                    }
                                    else
                                    {
                                        j++;

                                        continue;
                                    }
                                }
                            }
                            else
                            {
                                while (currMESRecordEntryQty > 0)
                                {
                                    if (erpSourceBillEntryInfoDtoListFindAll[i].Qty > 0)
                                    {
                                        MESToERPBillSetDto mesToERPBillSetDto = new MESToERPBillSetDto();
                                        mesToERPBillSetDto.ERPSourceBillFormId = erpSourceFormId;
                                        mesToERPBillSetDto.ERPSourceBillId = erpSourceBillEntryInfoDtoListFindAll[i].ERPBillId;
                                        mesToERPBillSetDto.ERPSourceEntryId = erpSourceBillEntryInfoDtoListFindAll[i].ERPBillEntryId;
                                        mesToERPBillSetDto.ERPTargetBillFormId = erpTargetFormId;
                                        mesToERPBillSetDto.MaterialId = mesRecordEntryInfoDto.MaterialId;
                                        mesToERPBillSetDto.UnitId = mesRecordEntryInfoDto.UnitId;
                                        mesToERPBillSetDto.AuxPropId = mesRecordEntryInfoDto.AuxPropId;
                                        mesToERPBillSetDto.LotText = mesRecordEntryInfoDto.LotText;
                                        mesToERPBillSetDto.StockId = mesRecordEntryInfoDto.StockId;
                                        mesToERPBillSetDto.StockLocId = mesRecordEntryInfoDto.StockLocId;
                                        mesToERPBillSetDto.StockId2 = mesRecordEntryInfoDto.StockId2;
                                        mesToERPBillSetDto.StockLocId2 = mesRecordEntryInfoDto.StockLocId2;
                                        mesToERPBillSetDto.ReturnType = mesRecordEntryInfoDto.ReturnType;
                                        mesToERPBillSetDto.FeedReasonId = mesRecordEntryInfoDto.FeedReasonId;
                                        mesToERPBillSetDto.MustQty = erpSourceBillEntryInfoDtoListFindAll[i].Qty >= currMESRecordEntryQty ? currMESRecordEntryQty : erpSourceBillEntryInfoDtoListFindAll[i].Qty;
                                        mesToERPBillSetDto.Qty = erpSourceBillEntryInfoDtoListFindAll[i].Qty >= currMESRecordEntryQty ? currMESRecordEntryQty : erpSourceBillEntryInfoDtoListFindAll[i].Qty;

                                        mesToERPBillSetDtoList.Add(mesToERPBillSetDto);

                                        erpSourceBillEntryInfoDtoListFindAll[i].Qty -= mesToERPBillSetDto.Qty;
                                        currMESRecordEntryQty -= mesToERPBillSetDto.Qty;
                                    }
                                    else
                                    {
                                        MESToERPBillSetDto mesToERPBillSetDto = new MESToERPBillSetDto();
                                        mesToERPBillSetDto.ERPSourceBillFormId = erpSourceFormId;
                                        mesToERPBillSetDto.ERPSourceBillId = erpSourceBillEntryInfoDtoListFindAll[i].ERPBillId;
                                        mesToERPBillSetDto.ERPSourceEntryId = erpSourceBillEntryInfoDtoListFindAll[i].ERPBillEntryId;
                                        mesToERPBillSetDto.ERPTargetBillFormId = erpTargetFormId;
                                        mesToERPBillSetDto.MaterialId = mesRecordEntryInfoDto.MaterialId;
                                        mesToERPBillSetDto.UnitId = mesRecordEntryInfoDto.UnitId;
                                        mesToERPBillSetDto.AuxPropId = mesRecordEntryInfoDto.AuxPropId;
                                        mesToERPBillSetDto.LotText = mesRecordEntryInfoDto.LotText;
                                        mesToERPBillSetDto.StockId = mesRecordEntryInfoDto.StockId;
                                        mesToERPBillSetDto.StockLocId = mesRecordEntryInfoDto.StockLocId;
                                        mesToERPBillSetDto.StockId2 = mesRecordEntryInfoDto.StockId2;
                                        mesToERPBillSetDto.StockLocId2 = mesRecordEntryInfoDto.StockLocId2;
                                        mesToERPBillSetDto.ReturnType = mesRecordEntryInfoDto.ReturnType;
                                        mesToERPBillSetDto.FeedReasonId = mesRecordEntryInfoDto.FeedReasonId;
                                        mesToERPBillSetDto.MustQty = currMESRecordEntryQty;
                                        mesToERPBillSetDto.Qty = currMESRecordEntryQty;

                                        mesToERPBillSetDtoList.Add(mesToERPBillSetDto);

                                        erpSourceBillEntryInfoDtoListFindAll[i].Qty -= mesToERPBillSetDto.Qty;
                                        currMESRecordEntryQty -= mesToERPBillSetDto.Qty;
                                    }
                                }

                                i++;
                            }
                        }
                    }
                    else
                    {
                        erpSourceBillEntryInfoDtoListFindAll = erpSourceBillEntryInfoDtoListFindAll
                            .Where(t => t.Qty <= 0).ToList()
                            .OrderBy(t => t.Seq).ToList();

                        if (erpSourceBillEntryInfoDtoListFindAll != null && erpSourceBillEntryInfoDtoListFindAll.Count() > 0)
                        {
                            MESToERPBillSetDto mesToERPBillSetDto = new MESToERPBillSetDto();
                            mesToERPBillSetDto.ERPSourceBillFormId = erpSourceFormId;
                            mesToERPBillSetDto.ERPSourceBillId = erpSourceBillEntryInfoDtoListFindAll[0].ERPBillId;
                            mesToERPBillSetDto.ERPSourceEntryId = erpSourceBillEntryInfoDtoListFindAll[0].ERPBillEntryId;
                            mesToERPBillSetDto.ERPTargetBillFormId = erpTargetFormId;
                            mesToERPBillSetDto.MaterialId = mesRecordEntryInfoDto.MaterialId;
                            mesToERPBillSetDto.UnitId = mesRecordEntryInfoDto.UnitId;
                            mesToERPBillSetDto.AuxPropId = mesRecordEntryInfoDto.AuxPropId;
                            mesToERPBillSetDto.LotText = mesRecordEntryInfoDto.LotText;
                            mesToERPBillSetDto.StockId = mesRecordEntryInfoDto.StockId;
                            mesToERPBillSetDto.StockLocId = mesRecordEntryInfoDto.StockLocId;
                            mesToERPBillSetDto.StockId2 = mesRecordEntryInfoDto.StockId2;
                            mesToERPBillSetDto.StockLocId2 = mesRecordEntryInfoDto.StockLocId2;
                            mesToERPBillSetDto.ReturnType = mesRecordEntryInfoDto.ReturnType;
                            mesToERPBillSetDto.FeedReasonId = mesRecordEntryInfoDto.FeedReasonId;
                            mesToERPBillSetDto.MustQty = currMESRecordEntryQty;
                            mesToERPBillSetDto.Qty = currMESRecordEntryQty;

                            mesToERPBillSetDtoList.Add(mesToERPBillSetDto);
                        }
                    }
                }
            }

            return mesToERPBillSetDtoList;
        }

        #endregion

        /// <summary>
		/// 根据生产订单内码、生产订单行内码，取生产订单行号及对应的生产用料清单内码和编号
		/// </summary>
		/// <param name="orgId"></param>
		/// <param name="moId"></param>
		/// <param name="moEntryId"></param>
		/// <returns></returns>
		private DynamicObject GetPRDMOInfoAndPPBOMInfoByMOIdAndMOEntryId(long orgId, long moId, long moEntryId)
        {
            if (orgId > 0 && moId > 0 && moEntryId > 0)
            {
                string sql = string.Format(@"/*dialect*/
SELECT A.FID                 AS MOId,
       A.FENTRYID            AS MOEntryId,
       A.FSEQ                AS MOSeq,
       A.FMATERIALID         AS MOMaterialId,
	   A.FWORKSHOPID         AS WorkShopId,
       C.FID                 AS PPBOMId,
       C.FBILLNO             AS PPBOMBillNo,
       D.FINSTOCKOWNERTYPEID AS MOInStockOwnerTypeId,
       D.FINSTOCKOWNERID     AS MOInStockOwnerId
FROM   T_PRD_MOENTRY A
       LEFT JOIN T_PRD_MO B
              ON B.FID = A.FID
       LEFT JOIN T_PRD_PPBOM C
              ON A.FID = C.FMOID
                 AND A.FENTRYID = C.FMOENTRYID
       LEFT JOIN T_PRD_MOENTRY_A D
              ON D.FID = A.FID
                 AND D.FENTRYID = A.FENTRYID
WHERE  B.FPRDORGID = '{0}'
       AND A.FID = '{1}'
       AND A.FENTRYID = '{2}' 
", orgId, moId, moEntryId);

                DynamicObjectCollection dynamicObjects = DBUtils.ExecuteDynamicObject(this._Context, sql);

                if (dynamicObjects != null && dynamicObjects.Count() > 0)
                {
                    return dynamicObjects[0];
                }
                else
                {
                    return null;
                }
            }

            return null;
        }

        /// <summary>
		/// 根据委外订单内码、委外订单行内码，取委外订单行号及对应的委外用料清单内码和编号
		/// </summary>
		/// <param name="orgId"></param>
		/// <param name="subReqOrderId"></param>
		/// <param name="subReqOrderEntryId"></param>
		/// <returns></returns>
		private DynamicObject GetSUBReqOrderInfoAndSUBPPBOMInfoBySUBReqOrderIdAndSUBReqOrderEntryId(long orgId, long subReqOrderId, long subReqOrderEntryId)
        {
            if (orgId > 0 && subReqOrderId > 0 && subReqOrderEntryId > 0)
            {
                string sql = string.Format($@"/*dialect*/
SELECT A.FID                 AS MOId,
       A.FENTRYID            AS MOEntryId,
       A.FSEQ                AS MOSeq,
       A.FMATERIALID         AS MOMaterialId,
       C.FID                 AS PPBOMId,
       C.FBILLNO             AS PPBOMBillNo,
       D.FINSTOCKOWNERTYPEID AS MOInStockOwnerTypeId,
       D.FINSTOCKOWNERID     AS MOInStockOwnerId
FROM   T_SUB_REQORDERENTRY A
       LEFT JOIN T_SUB_REQORDER B
              ON B.FID = A.FID
       LEFT JOIN T_SUB_PPBOM C
              ON A.FID = C.FSUBREQID
                 AND A.FENTRYID = C.FSUBREQENTRYID
       LEFT JOIN T_SUB_REQORDERENTRY_A D
              ON D.FID = A.FID
                 AND D.FENTRYID = A.FENTRYID
WHERE  B.FSUBORGID = '{orgId}'
       AND A.FID = '{subReqOrderId}'
       AND A.FENTRYID = '{subReqOrderEntryId}' 
");

                DynamicObjectCollection dynamicObjects = DBUtils.ExecuteDynamicObject(this._Context, sql);

                if (dynamicObjects != null && dynamicObjects.Count() > 0)
                {
                    return dynamicObjects[0];
                }
                else
                {
                    return null;
                }
            }

            return null;
        }


        #region 盘盈单/盘亏单

        /// <summary>
        /// 针对盘盈单/盘亏单的设置方法（在 InOrOutStockSetByDtoList 基础上补充货主、保管者等字段）
        /// </summary>
        /// <param name="billView">生成的目标单据 billView</param>
        /// <param name="billInfo">ERP 单据字段映射信息</param>
        /// <param name="mesToERPBillSetDtoList">单据明细数据列表</param>
        /// <returns>填充数据后的 billView</returns>
        public virtual IBillView StockCountSetByDtoList
        (
            IBillView billView
            , ERPBillInfoDto billInfo
            , List<MESToERPBillSetDto> mesToERPBillSetDtoList
        )
        {
            // 先复用 InOrOutStockSetByDtoList 设置基础字段（物料、单位、批号、仓库、仓位、数量等）
            billView = this.InOrOutStockSetByDtoList(billView, billInfo, mesToERPBillSetDtoList);

            if (billView == null)
            {
                return null;
            }

            // 补充设置盘盈单/盘亏单特有的字段（货主类型、货主、保管者类型、保管者、库存状态）
            DynamicObjectCollection entryDatas = billView.Model.DataObject.GetPropertyValue<DynamicObjectCollection>(billInfo.Entity_Entry);

            if (entryDatas != null && entryDatas.Count() > 0 && mesToERPBillSetDtoList != null)
            {
                for (int i = 0; i < entryDatas.Count(); i++)
                {
                    DynamicObject entryRow = entryDatas[i];

                    if (entryRow == null) continue;

                    long materialId = entryRow.GetPropertyValue<long>(billInfo.Entity_Material + "_Id");
                    long stockId = entryRow.GetPropertyValue<long>(billInfo.Entity_Stock + "_Id");
                    long stockLocId = entryRow.GetPropertyValue<long>(billInfo.Entity_StockLoc + "_Id");
                    long unitId = entryRow.GetPropertyValue<long>(billInfo.Entity_Unit + "_Id");
                    string lotText = entryRow.GetPropertyValue<string>(billInfo.Entity_Lot + "_Text") ?? string.Empty;

                    // 找到匹配的 DTO
                    MESToERPBillSetDto matchedDto = mesToERPBillSetDtoList
                        .FirstOrDefault(d => d.MaterialId == materialId
                                          && d.UnitId == unitId
                                          && d.StockId == stockId
                                          && d.StockLocId == stockLocId
                                          && (d.LotText ?? string.Empty) == lotText);

                    if (matchedDto != null)
                    {
                        // 库存状态
                        if (matchedDto.StockStatusId > 0)
                        {
                            string stockStatusFieldId = billInfo.Entity_StockStatusId;
                            if (!string.IsNullOrEmpty(stockStatusFieldId))
                            {
                                billView.Model.SetItemValueByID(stockStatusFieldId, matchedDto.StockStatusId, i);
                                billView.InvokeFieldUpdateService(stockStatusFieldId, i);
                                billView.RuleContainer.RaiseDataChanged(stockStatusFieldId, entryRow, new BOSActionExecuteContext(billView));
                            }
                        }

                        // 货主类型
                        if (!string.IsNullOrEmpty(matchedDto.OwnerTypeId))
                        {
                            string ownerTypeFieldId = billInfo.Entity_OwnerTypeId;
                            if (!string.IsNullOrEmpty(ownerTypeFieldId))
                            {
                                billView.Model.SetValue(ownerTypeFieldId, matchedDto.OwnerTypeId, i);
                                billView.InvokeFieldUpdateService(ownerTypeFieldId, i);
                                billView.RuleContainer.RaiseDataChanged(ownerTypeFieldId, entryRow, new BOSActionExecuteContext(billView));
                            }
                        }

                        // 货主
                        if (matchedDto.OwnerId > 0)
                        {
                            string ownerFieldId = billInfo.Entity_OwnerId;
                            if (!string.IsNullOrEmpty(ownerFieldId))
                            {
                                billView.Model.SetItemValueByID(ownerFieldId, matchedDto.OwnerId, i);
                                billView.InvokeFieldUpdateService(ownerFieldId, i);
                                billView.RuleContainer.RaiseDataChanged(ownerFieldId, entryRow, new BOSActionExecuteContext(billView));
                            }
                        }

                        // 保管者类型
                        if (!string.IsNullOrEmpty(matchedDto.KeeperTypeId))
                        {
                            string keeperTypeFieldId = billInfo.Entity_KeeperTypeId;
                            if (!string.IsNullOrEmpty(keeperTypeFieldId))
                            {
                                billView.Model.SetValue(keeperTypeFieldId, matchedDto.KeeperTypeId, i);
                                billView.InvokeFieldUpdateService(keeperTypeFieldId, i);
                                billView.RuleContainer.RaiseDataChanged(keeperTypeFieldId, entryRow, new BOSActionExecuteContext(billView));
                            }
                        }

                        // 保管者
                        if (matchedDto.KeeperId > 0)
                        {
                            string keeperFieldId = billInfo.Entity_KeeperId;
                            if (!string.IsNullOrEmpty(keeperFieldId))
                            {
                                billView.Model.SetItemValueByID(keeperFieldId, matchedDto.KeeperId, i);
                                billView.InvokeFieldUpdateService(keeperFieldId, i);
                                billView.RuleContainer.RaiseDataChanged(keeperFieldId, entryRow, new BOSActionExecuteContext(billView));
                            }
                        }
                    }
                }
            }

            return billView;
        }

        #endregion
    }
}
