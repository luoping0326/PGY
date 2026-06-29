

using Zd.WMS.PGY.Core;

namespace Zd.WMS.PGY.Dto
{
    public class ERPBillInfoDto
    {
        #region 定义统一名称

        /// <summary>
        /// 类型（入库/出库/调拨）
        /// </summary>
        public virtual int FType { get; set; } = (int)StockOperateTypeEnum.入库;

        /// <summary>
        /// 单据头 -- 表名
        /// </summary>
        public virtual string FTable { get; set; } = string.Empty;

        /// <summary>
        /// 单据体 -- 表名
        /// </summary>
        public virtual string Table_Entry { get; set; } = string.Empty;

        /// <summary>
        /// 单据编号 -- 标识
        /// </summary>
        public virtual string ID_BillNo { get; set; } = string.Empty;

        /// <summary>
        /// 单据编号 -- 绑定实体属性
        /// </summary>
        public virtual string Entity_BillNo { get; set; } = string.Empty;

        /// <summary>
        /// 单据类型 -- 标识
        /// </summary>
        public virtual string ID_BillTypeId { get; set; } = string.Empty;

        /// <summary>
        /// 单据类型 -- 绑定实体属性
        /// </summary>
        public virtual string Entity_BillTypeId { get; set; } = string.Empty;

        /// <summary>
        /// 单据类型 -- 字段名
        /// </summary>
        public virtual string TableName_BillTypeId { get; set; } = string.Empty;

        /// <summary>
        /// 单据日期 -- 标识
        /// </summary>
        public virtual string ID_Date { get; set; } = string.Empty;

        /// <summary>
        /// 单据日期 -- 绑定实体属性
        /// </summary>
        public virtual string Entity_Date { get; set; } = string.Empty;

        /// <summary>
        /// 组织 -- 标识
        /// </summary>
        public virtual string ID_Org { get; set; } = string.Empty;

        /// <summary>
        /// 组织 -- 绑定实体属性
        /// </summary>
        public virtual string Entity_Org { get; set; } = string.Empty;

        /// <summary>
        /// 库存组织 -- 标识
        /// </summary>
        public virtual string ID_StockOrg { get; set; } = string.Empty;

        /// <summary>
        /// 库存组织 -- 绑定实体属性
        /// </summary>
        public virtual string Entity_StockOrg { get; set; } = string.Empty;



        /// <summary>
        /// 单据体 -- 标识
        /// </summary>
        public virtual string ID_Entry { get; set; } = string.Empty;

        /// <summary>
        /// 单据体 -- 绑定实体属性
        /// </summary>
        public virtual string Entity_Entry { get; set; } = string.Empty;

        /// <summary>
        /// 物料 -- 标识
        /// </summary>
        public virtual string ID_Material { get; set; } = string.Empty;

        /// <summary>
        /// 物料 -- 绑定实体属性
        /// </summary>
        public virtual string Entity_Material { get; set; } = string.Empty;

        /// <summary>
        /// 单位 -- 标识
        /// </summary>
        public virtual string ID_Unit { get; set; } = string.Empty;

        /// <summary>
        /// 单位 -- 绑定实体属性
        /// </summary>
        public virtual string Entity_Unit { get; set; } = string.Empty;

        /// <summary>
        /// 辅助单位 -- 标识
        /// </summary>
        public virtual string ID_ExtAuxUnit { get; set; } = string.Empty;

        /// <summary>
        /// 辅助单位 -- 绑定实体属性
        /// </summary>
        public virtual string Entity_ExtAuxUnit { get; set; } = string.Empty;

        /// <summary>
        /// 辅助属性 -- 标识
        /// </summary>
        public virtual string ID_AuxProp { get; set; } = string.Empty;

        /// <summary>
        /// 辅助属性 -- 绑定实体属性
        /// </summary>
        public virtual string Entity_AuxProp { get; set; } = string.Empty;

        /// <summary>
        /// 批号 -- 标识
        /// </summary>
        public virtual string ID_Lot { get; set; } = string.Empty;

        /// <summary>
        /// 批号 -- 绑定实体属性
        /// </summary>
        public virtual string Entity_Lot { get; set; } = string.Empty;


        /// <summary>
        /// 仓库(出库/入库时使用该字段，调拨时是调出仓库) -- 标识
        /// </summary>
        public virtual string ID_Stock { get; set; } = string.Empty;

        /// <summary>
        /// 仓库(出库/入库时使用该字段，调拨时是调出仓库) -- 绑定实体属性
        /// </summary>
        public virtual string Entity_Stock { get; set; } = string.Empty;

        /// <summary>
        /// 仓位(出库/入库时使用该字段，调拨时是调出仓位) -- 标识
        /// </summary>
        public virtual string ID_StockLoc { get; set; } = string.Empty;

        /// <summary>
        /// 仓位(出库/入库时使用该字段，调拨时是调出仓位) -- 绑定实体属性
        /// </summary>
        public virtual string Entity_StockLoc { get; set; } = string.Empty;

        /// <summary>
        /// 仓库(出库/入库时不使用该字段，调拨时是调入仓库) -- 标识
        /// </summary>
        public virtual string ID_Stock2 { get; set; } = string.Empty;

        /// <summary>
        /// 仓库(出库/入库时不使用该字段，调拨时是调入仓库) -- 绑定实体属性
        /// </summary>
        public virtual string Entity_Stock2 { get; set; } = string.Empty;

        /// <summary>
        /// 仓位(出库/入库时不使用该字段，调拨时是调入仓位) -- 标识
        /// </summary>
        public virtual string ID_StockLoc2 { get; set; } = string.Empty;

        /// <summary>
        /// 仓位(出库/入库时不使用该字段，调拨时是调入仓位) -- 绑定实体属性
        /// </summary>
        public virtual string Entity_StockLoc2 { get; set; } = string.Empty;

        /// <summary>
        /// 应收/应发数量 -- 标识
        /// </summary>
        public virtual string ID_MustQty { get; set; } = string.Empty;

        /// <summary>
        /// 应收/应发数量 -- 绑定实体属性
        /// </summary>
        public virtual string Entity_MustQty { get; set; } = string.Empty;

        /// <summary>
        /// 实际数量 -- 标识
        /// </summary>
        public virtual string ID_Qty { get; set; } = string.Empty;

        /// <summary>
        /// 实际数量 -- 绑定实体属性
        /// </summary>
        public virtual string Entity_Qty { get; set; } = string.Empty;

        /// <summary>
        /// 实际数量（辅单位） -- 标识
        /// </summary>
        public virtual string ID_ExtAuxUnitQty { get; set; } = string.Empty;

        /// <summary>
        /// 实际数量（辅单位） -- 绑定实体属性
        /// </summary>
        public virtual string Entity_ExtAuxUnitQty { get; set; } = string.Empty;

        /// <summary>
        /// 退料类型（生产退料单/委外退料单） -- 标识
        /// </summary>
        public virtual string ID_ReturnType { get; set; } = string.Empty;

        /// <summary>
        /// 退料类型（生产退料单/委外退料单） -- 绑定实体属性
        /// </summary>
        public virtual string Entity_ReturnType { get; set; } = string.Empty;

        /// <summary>
        /// 退料原因（生产退料单/委外退料单） -- 标识
        /// </summary>
        public virtual string ID_ReturnReason { get; set; } = string.Empty;

        /// <summary>
        /// 退料原因（生产退料单/委外退料单） -- 绑定实体属性
        /// </summary>
        public virtual string Entity_ReturnReason { get; set; } = string.Empty;

        /// <summary>
        /// 补料原因（生产补料单/委外补料单） -- 标识
        /// </summary>
        public virtual string ID_FeedReason { get; set; } = string.Empty;

        /// <summary>
        /// 补料原因（生产补料单/委外补料单） -- 绑定实体属性
        /// </summary>
        public virtual string Entity_FeedReason { get; set; } = string.Empty;

        /// <summary>
        /// 退货类型（销售退货单） -- 标识
        /// </summary>
        public virtual string ID_SALReturnType { get; set; } = string.Empty;

        /// <summary>
        /// 退货类型（销售退货单） -- 绑定实体属性
        /// </summary>
        public virtual string Entity_SALReturnType { get; set; } = string.Empty;


        /// <summary>
        /// 入库类型（生产入库单） -- 标识
        /// </summary>
        public virtual string ID_InStockType { get; set; } = string.Empty;

        /// <summary>
        /// 入库类型（生产入库单） -- 绑定实体属性
        /// </summary>
        public virtual string Entity_InStockType { get; set; } = string.Empty;

        /// <summary>
        /// 工序计划内码（其他入库单/其他出库单） -- 标识
        /// </summary>
        public virtual string ID_OptPlanId { get; set; } = string.Empty;

        /// <summary>
        /// 工序计划内码（其他入库单/其他出库单） -- 绑定实体属性
        /// </summary>
        public virtual string Entity_OptPlanId { get; set; } = string.Empty;

        /// <summary>
        /// 工序计划编号（其他入库单/其他出库单） -- 标识
        /// </summary>
        public virtual string ID_OptPlanBillNo { get; set; } = string.Empty;

        /// <summary>
        /// 工序计划编号（其他入库单/其他出库单） -- 绑定实体属性
        /// </summary>
        public virtual string Entity_OptPlanBillNo { get; set; } = string.Empty;

        /// <summary>
        /// 生产工单内码（生产领料单/生产补料单/生产退料单） -- 标识
        /// </summary>
        public virtual string ID_WorkOrderId { get; set; } = string.Empty;

        /// <summary>
        /// 生产工单内码（生产领料单/生产补料单/生产退料单） -- 绑定实体属性
        /// </summary>
        public virtual string Entity_WorkOrderId { get; set; } = string.Empty;

        /// <summary>
        /// 生产工单编号（生产领料单/生产补料单/生产退料单） -- 标识
        /// </summary>
        public virtual string ID_WorkOrderBillNo { get; set; } = string.Empty;

        /// <summary>
        /// 生产工单编号（生产领料单/生产补料单/生产退料单） -- 绑定实体属性
        /// </summary>
        public virtual string Entity_WorkOrderBillNo { get; set; } = string.Empty;

        /// <summary>
        /// 生产日期 -- 标识
        /// </summary>
        public virtual string ID_ProduceDate { get; set; } = string.Empty;

        /// <summary>
        /// 生产日期 -- 绑定实体属性
        /// </summary>
        public virtual string Entity_ProduceDate { get; set; } = string.Empty;

        /// <summary>
        /// 有效期至 -- 标识
        /// </summary>
        public virtual string ID_ExpiryDate { get; set; } = string.Empty;

        /// <summary>
        /// 有效期至 -- 绑定实体属性
        /// </summary>
        public virtual string Entity_ExpiryDate { get; set; } = string.Empty;

        /// <summary>
        /// 货主 -- 标识
        /// </summary>
        public virtual string ID_OwnerId { get; set; }
        /// <summary>
        /// 货主类型2 -- 绑定实体属性
        /// </summary>
        public virtual string Entity_OwnerTypeId2 { get; set; }
        /// <summary>
        /// 货主类型2 -- 标识
        /// </summary>
        public virtual string ID_OwnerTypeId2 { get; set; }
        /// <summary>
        /// 货主类型 -- 绑定实体属性
        /// </summary>
        public virtual string Entity_OwnerTypeId { get; set; }
        /// <summary>
        /// 货主类型 -- 标识
        /// </summary>
        public virtual string ID_OwnerTypeId { get; set; }
        /// <summary>
        /// 库存状态2 -- 绑定实体属性
        /// </summary>
        public virtual string Entity_StockStatusId2 { get; set; }
        /// <summary>
        /// 库存状态2 -- 标识
        /// </summary>
        public virtual string ID_StockStatusId2 { get; set; }
        /// <summary>
        /// 库存状态 -- 绑定实体属性
        /// </summary>
        public virtual string Entity_StockStatusId { get; set; }
        /// <summary>
        /// 库存状态 -- 标识
        /// </summary>
        public virtual string ID_StockStatusId { get; set; }
        /// <summary>
        /// 货主 -- 绑定实体属性
        /// </summary>
        public virtual string Entity_OwnerId { get; set; }
        /// <summary>
        /// 货主2 -- 标识
        /// </summary>
        public virtual string ID_OwnerId2 { get; set; }
        /// <summary>
        /// 货主2 -- 绑定实体属性
        /// </summary>
        public virtual string Entity_OwnerId2 { get; set; }
        /// <summary>
        /// 保管者类型 -- 标识
        /// </summary>
        public virtual string ID_KeeperTypeId { get; set; }
        /// <summary>
        /// 应发辅数量 -- 绑定实体属性
        /// </summary>
        public virtual string Entity_MustAuxQty { get; set; }
        /// <summary>
        /// 应发辅数量 -- 标识
        /// </summary>
        public virtual string ID_MustAuxQty { get; set; }
        /// <summary>
        /// 行备注 -- 绑定实体属性
        /// </summary>
        public virtual string Entity_RowRemark { get; set; }
        /// <summary>
        /// 行备注 -- 标识
        /// </summary>
        public virtual string ID_RowRemark { get; set; }
        /// <summary>
        /// MTO号 -- 绑定实体属性
        /// </summary>
        public virtual string Entity_MtoNo { get; set; }
        /// <summary>
        /// MTO号 -- 标识
        /// </summary>
        public virtual string ID_MtoNo { get; set; }
        /// <summary>
        /// BOM内码 -- 绑定实体属性
        /// </summary>
        public virtual string Entity_BomId { get; set; }
        /// <summary>
        /// BOM内码 -- 标识
        /// </summary>
        public virtual string ID_BomId { get; set; }
        /// <summary>
        /// 保管者2 -- 绑定实体属性
        /// </summary>
        public virtual string Entity_KeeperId2 { get; set; }
        /// <summary>
        /// 保管者2 -- 标识
        /// </summary>
        public virtual string ID_KeeperId2 { get; set; }
        /// <summary>
        /// 保管者 -- 绑定实体属性
        /// </summary>
        public virtual string Entity_KeeperId { get; set; }
        /// <summary>
        /// 保管者 -- 标识
        /// </summary>
        public virtual string ID_KeeperId { get; set; }
        /// <summary>
        /// 保管者类型2 -- 绑定实体属性
        /// </summary>
        public virtual string Entity_KeeperTypeId2 { get; set; }
        /// <summary>
        /// 保管者类型2 -- 标识
        /// </summary>
        public virtual string ID_KeeperTypeId2 { get; set; }
        /// <summary>
        /// 保管者类型 -- 绑定实体属性
        /// </summary>
        public virtual string Entity_KeeperTypeId { get; set; }

        #endregion

        /// <summary>
        /// 根据单据标识获取ERP单据字段映射信息
        /// </summary>
        /// <param name="formId">单据FormId标识</param>
        public virtual void GetInfo(string formId)
        {
            //采购订单
            if (formId.Equals(FormConstants.PUR_PurchaseOrder))
            {
                FType = (int)StockOperateTypeEnum.入库;

                FTable = "t_PUR_POOrder";

                Table_Entry = "t_PUR_POOrderEntry";

                ID_BillNo = "FBillNo";

                Entity_BillNo = "BillNo";

                ID_BillTypeId = "FBillTypeID";

                Entity_BillTypeId = "BillTypeId";

                TableName_BillTypeId = "FBILLTYPEID";

                ID_Date = "";

                Entity_Date = "";

                ID_Org = "";

                Entity_Org = "";

                ID_StockOrg = "";

                Entity_StockOrg = "";

                ID_Entry = "";

                Entity_Entry = "";

                ID_Material = "";

                Entity_Material = "";

                ID_Unit = "";

                Entity_Unit = "";

                ID_ExtAuxUnit = "";

                Entity_ExtAuxUnit = "";

                ID_AuxProp = "";

                Entity_AuxProp = "";

                ID_Lot = "";

                Entity_Lot = "";

                ID_Stock = "";

                Entity_Stock = "";

                ID_StockLoc = "";

                Entity_StockLoc = "";

                ID_Stock2 = "";

                Entity_Stock2 = "";

                ID_StockLoc2 = "";

                Entity_StockLoc2 = "";

                ID_MustQty = "";

                Entity_MustQty = "";

                ID_Qty = "";

                Entity_Qty = "";

                ID_ExtAuxUnitQty = "";

                Entity_ExtAuxUnitQty = "";

                ID_ReturnType = "";

                Entity_ReturnType = "";

                ID_ReturnReason = "";

                Entity_ReturnReason = "";

                ID_FeedReason = "";

                Entity_FeedReason = "";

                ID_SALReturnType = "";

                Entity_SALReturnType = "";

                ID_InStockType = "";

                Entity_InStockType = "";

                ID_OptPlanId = "";

                Entity_OptPlanId = "";

                ID_OptPlanBillNo = "";

                Entity_OptPlanBillNo = "";

                ID_WorkOrderId = "";

                Entity_WorkOrderId = "";

                ID_WorkOrderBillNo = "";

                Entity_WorkOrderBillNo = "";

                ID_ProduceDate = "";

                Entity_ProduceDate = "";

                ID_ExpiryDate = "";

                Entity_ExpiryDate = "";
            }

            //收料通知单
            if (formId.Equals(FormConstants.PUR_ReceiveBill))
            {
                FType = (int)StockOperateTypeEnum.入库;

                FTable = "T_PUR_Receive";

                Table_Entry = "T_PUR_ReceiveEntry";

                ID_BillNo = "FBillNo";

                Entity_BillNo = "BillNo";

                ID_BillTypeId = "FBillTypeID";

                Entity_BillTypeId = "BillTypeId";

                TableName_BillTypeId = "FBILLTYPEID";

                ID_Date = "";

                Entity_Date = "";

                ID_Org = "";

                Entity_Org = "";

                ID_StockOrg = "";

                Entity_StockOrg = "";

                ID_Entry = "";

                Entity_Entry = "";

                ID_Material = "";

                Entity_Material = "";

                ID_Unit = "";

                Entity_Unit = "";

                ID_ExtAuxUnit = "";

                Entity_ExtAuxUnit = "";

                ID_AuxProp = "";

                Entity_AuxProp = "";

                ID_Lot = "";

                Entity_Lot = "";

                ID_Stock = "";

                Entity_Stock = "";

                ID_StockLoc = "";

                Entity_StockLoc = "";

                ID_Stock2 = "";

                Entity_Stock2 = "";

                ID_StockLoc2 = "";

                Entity_StockLoc2 = "";

                ID_MustQty = "";

                Entity_MustQty = "";

                ID_Qty = "";

                Entity_Qty = "";

                ID_ExtAuxUnitQty = "";

                Entity_ExtAuxUnitQty = "";

                ID_ReturnType = "";

                Entity_ReturnType = "";

                ID_ReturnReason = "";

                Entity_ReturnReason = "";

                ID_FeedReason = "";

                Entity_FeedReason = "";

                ID_SALReturnType = "";

                Entity_SALReturnType = "";

                ID_InStockType = "";

                Entity_InStockType = "";

                ID_OptPlanId = "";

                Entity_OptPlanId = "";

                ID_OptPlanBillNo = "";

                Entity_OptPlanBillNo = "";

                ID_WorkOrderId = "";

                Entity_WorkOrderId = "";

                ID_WorkOrderBillNo = "";

                Entity_WorkOrderBillNo = "";

                ID_ProduceDate = "FProduceDate";

                Entity_ProduceDate = "ProduceDate";

                ID_ExpiryDate = "FExpiryDate";

                Entity_ExpiryDate = "ExpiryDate";
            }

            //采购入库
            if (formId.Equals(FormConstants.STK_InStock))
            {
                FType = (int)StockOperateTypeEnum.入库;

                FTable = "t_STK_InStock";

                Table_Entry = "T_STK_INSTOCKENTRY";

                ID_BillNo = "FBillNo";

                Entity_BillNo = "BillNo";

                ID_BillTypeId = "FBillTypeID";

                Entity_BillTypeId = "FBillTypeID";

                TableName_BillTypeId = "FBILLTYPEID";

                ID_Date = "FDate";

                Entity_Date = "Date";

                ID_Org = "FStockOrgId";

                Entity_Org = "StockOrgId";

                ID_StockOrg = "FStockOrgId";

                Entity_StockOrg = "StockOrgId";

                ID_Entry = "FInStockEntry";

                Entity_Entry = "InStockEntry";

                ID_Material = "FMaterialId";

                Entity_Material = "MaterialId";

                ID_Unit = "FUnitID";

                Entity_Unit = "UnitID";

                ID_ExtAuxUnit = "FExtAuxUnitId";

                Entity_ExtAuxUnit = "ExtAuxUnitId";

                ID_AuxProp = "FAuxPropId";

                Entity_AuxProp = "AuxPropId";

                ID_Lot = "FLot";

                Entity_Lot = "Lot";

                ID_Stock = "FStockId";

                Entity_Stock = "StockId";

                ID_StockLoc = "FStockLocId";

                Entity_StockLoc = "StockLocId";

                ID_Stock2 = "FStockId";

                Entity_Stock2 = "StockId";

                ID_StockLoc2 = "FStockLocId";

                Entity_StockLoc2 = "StockLocId";

                ID_MustQty = "FRealQty";

                Entity_MustQty = "RealQty";

                ID_Qty = "FRealQty";

                Entity_Qty = "RealQty";

                ID_ExtAuxUnitQty = "FExtAuxUnitQty";

                Entity_ExtAuxUnitQty = "ExtAuxUnitQty";

                ID_ReturnType = "";

                Entity_ReturnType = "";

                ID_ReturnReason = "";

                Entity_ReturnReason = "";

                ID_FeedReason = "";

                Entity_FeedReason = "";

                ID_SALReturnType = "";

                Entity_SALReturnType = "";

                ID_InStockType = "";

                Entity_InStockType = "";

                ID_OptPlanId = "";

                Entity_OptPlanId = "";

                ID_OptPlanBillNo = "";

                Entity_OptPlanBillNo = "";

                ID_WorkOrderId = "";

                Entity_WorkOrderId = "";

                ID_WorkOrderBillNo = "";

                Entity_WorkOrderBillNo = "";

                ID_ProduceDate = "FProduceDate";

                Entity_ProduceDate = "ProduceDate";

                ID_ExpiryDate = "FExpiryDate";

                Entity_ExpiryDate = "EXPIRYDATE";
            }

            //退料申请单
            if (formId.Equals(FormConstants.PUR_MRAPP))
            {
                FType = (int)StockOperateTypeEnum.入库;

                FTable = "T_PUR_MRAPP";

                Table_Entry = "T_PUR_MRAPPENTRY";

                ID_BillNo = "FBillNo";

                Entity_BillNo = "BillNo";

                ID_BillTypeId = "FBillTypeID";

                Entity_BillTypeId = "FBillTypeID";

                TableName_BillTypeId = "FBILLTYPEID";

                ID_Date = "";

                Entity_Date = "";

                ID_Org = "";

                Entity_Org = "";

                ID_StockOrg = "";

                Entity_StockOrg = "";

                ID_Entry = "";

                Entity_Entry = "";

                ID_Material = "";

                Entity_Material = "";

                ID_Unit = "";

                Entity_Unit = "";

                ID_ExtAuxUnit = "";

                Entity_ExtAuxUnit = "";

                ID_AuxProp = "";

                Entity_AuxProp = "";

                ID_Lot = "";

                Entity_Lot = "";

                ID_Stock = "";

                Entity_Stock = "";

                ID_StockLoc = "";

                Entity_StockLoc = "";

                ID_Stock2 = "";

                Entity_Stock2 = "";

                ID_StockLoc2 = "";

                Entity_StockLoc2 = "";

                ID_MustQty = "";

                Entity_MustQty = "";

                ID_Qty = "";

                Entity_Qty = "";

                ID_ExtAuxUnitQty = "";

                Entity_ExtAuxUnitQty = "";

                ID_ReturnType = "";

                Entity_ReturnType = "";

                ID_ReturnReason = "";

                Entity_ReturnReason = "";

                ID_FeedReason = "";

                Entity_FeedReason = "";

                ID_SALReturnType = "";

                Entity_SALReturnType = "";

                ID_InStockType = "";

                Entity_InStockType = "";

                ID_OptPlanId = "";

                Entity_OptPlanId = "";

                ID_OptPlanBillNo = "";

                Entity_OptPlanBillNo = "";

                ID_WorkOrderId = "";

                Entity_WorkOrderId = "";

                ID_WorkOrderBillNo = "";

                Entity_WorkOrderBillNo = "";

                ID_ProduceDate = "";

                Entity_ProduceDate = "";

                ID_ExpiryDate = "";

                Entity_ExpiryDate = "";
            }

            //采购退料
            if (formId.Equals(FormConstants.PUR_MRB))
            {
                FType = (int)StockOperateTypeEnum.入库;

                FTable = "t_PUR_MRB";

                Table_Entry = "T_STK_INSTOCKENTRY";

                ID_BillNo = "FBillNo";

                Entity_BillNo = "BillNo";

                ID_BillTypeId = "FBillTypeID";

                Entity_BillTypeId = "BillTypeID";

                TableName_BillTypeId = "FBILLTYPEID";

                ID_Date = "FDate";

                Entity_Date = "Date";

                ID_Org = "FStockOrgId";

                Entity_Org = "StockOrgId";

                ID_StockOrg = "FStockOrgId";

                Entity_StockOrg = "StockOrgId";

                ID_Entry = "FPURMRBENTRY";

                Entity_Entry = "PUR_MRBENTRY";

                ID_Material = "FMATERIALID";

                Entity_Material = "MATERIALID";

                ID_Unit = "FUnitID";

                Entity_Unit = "FUnitID";

                ID_ExtAuxUnit = "FExtAuxUnitId";

                Entity_ExtAuxUnit = "ExtAuxUnitId";

                ID_AuxProp = "FAuxPropID";

                Entity_AuxProp = "AuxPropID";

                ID_Lot = "FLot";

                Entity_Lot = "Lot";

                ID_Stock = "FSTOCKID";

                Entity_Stock = "STOCKID";

                ID_StockLoc = "FSTOCKLOCID";

                Entity_StockLoc = "FSTOCKLOCID";

                ID_Stock2 = "FSTOCKID";

                Entity_Stock2 = "STOCKID";

                ID_StockLoc2 = "FSTOCKLOCID";

                Entity_StockLoc2 = "FSTOCKLOCID";

                ID_MustQty = "FRMREALQTY";

                Entity_MustQty = "RMREALQTY";

                ID_Qty = "FRMREALQTY";

                Entity_Qty = "RMREALQTY";

                ID_ExtAuxUnitQty = "FExtAuxUnitQty";

                Entity_ExtAuxUnitQty = "ExtAuxUnitQty";

                ID_ReturnType = "";

                Entity_ReturnType = "";

                ID_ReturnReason = "";

                Entity_ReturnReason = "";

                ID_FeedReason = "";

                Entity_FeedReason = "";

                ID_SALReturnType = "";

                Entity_SALReturnType = "";

                ID_InStockType = "";

                Entity_InStockType = "";

                ID_OptPlanId = "";

                Entity_OptPlanId = "";

                ID_OptPlanBillNo = "";

                Entity_OptPlanBillNo = "";

                ID_WorkOrderId = "";

                Entity_WorkOrderId = "";

                ID_WorkOrderBillNo = "";

                Entity_WorkOrderBillNo = "";

                ID_ProduceDate = "FProduceDate";

                Entity_ProduceDate = "ProduceDate";

                ID_ExpiryDate = "FEXPIRYDATE";

                Entity_ExpiryDate = "EXPIRYDATE";
            }

            //其他入库单
            if (formId.Equals(FormConstants.STK_MisCellaneous))
            {
                FType = (int)StockOperateTypeEnum.入库;

                FTable = "T_STK_MISCELLANEOUS";

                Table_Entry = "T_STK_MISCELLANEOUSENTRY";

                ID_BillNo = "FBillNo";

                Entity_BillNo = "BillNo";

                ID_BillTypeId = "FBillTypeID";

                Entity_BillTypeId = "BillTypeID";

                TableName_BillTypeId = "FBILLTYPEID";

                ID_Date = "FDate";

                Entity_Date = "FDate";

                ID_Org = "FStockOrgId";

                Entity_Org = "FStockOrgId";

                ID_StockOrg = "FStockOrgId";

                Entity_StockOrg = "FStockOrgId";

                ID_Entry = "FEntity";

                Entity_Entry = "STK_MISCELLANEOUSENTRY";

                ID_Material = "FMaterialId";

                Entity_Material = "MaterialId";

                ID_Unit = "FUnitId";

                Entity_Unit = "FUnitId";

                ID_ExtAuxUnit = "FExtAuxUnitId";

                Entity_ExtAuxUnit = "ExtAuxUnitId";

                ID_AuxProp = "FAuxPropId";

                Entity_AuxProp = "AuxPropId";

                ID_Lot = "FLot";

                Entity_Lot = "Lot";

                ID_Stock = "FStockId";

                Entity_Stock = "FStockId";

                ID_StockLoc = "FStockLocId";

                Entity_StockLoc = "StockPlaceId";

                ID_Stock2 = "FStockId";

                Entity_Stock2 = "FStockId";

                ID_StockLoc2 = "FStockLocId";

                Entity_StockLoc2 = "StockPlaceId";

                ID_MustQty = "FQty";

                Entity_MustQty = "FQty";

                ID_Qty = "FQty";

                Entity_Qty = "FQty";

                ID_ExtAuxUnitQty = "FExtAuxUnitQty";

                Entity_ExtAuxUnitQty = "ExtAuxUnitQty";

                ID_ReturnType = "";

                Entity_ReturnType = "";

                ID_ReturnReason = "";

                Entity_ReturnReason = "";

                ID_FeedReason = "";

                Entity_FeedReason = "";

                ID_SALReturnType = "";

                Entity_SALReturnType = "";

                ID_InStockType = "";

                Entity_InStockType = "";

                ID_OptPlanId = "";

                Entity_OptPlanId = "";

                ID_OptPlanBillNo = "";

                Entity_OptPlanBillNo = "";

                ID_WorkOrderId = "";

                Entity_WorkOrderId = "";

                ID_WorkOrderBillNo = "";

                Entity_WorkOrderBillNo = "";

                ID_ProduceDate = "FPRODUCEDATE";

                Entity_ProduceDate = "PRODUCEDATE";

                ID_ExpiryDate = "FEXPIRYDATE";

                Entity_ExpiryDate = "EXPIRYDATE";
            }

            //出库申请单
            if (formId.Equals(FormConstants.STK_OutStockApply))
            {
                FType = (int)StockOperateTypeEnum.出库;

                FTable = "T_STK_OUTSTOCKAPPLY";

                Table_Entry = "T_STK_OUTSTOCKAPPLYENTRY";

                ID_BillNo = "FBillNo";

                Entity_BillNo = "BillNo";

                ID_BillTypeId = "FBillTypeID";

                Entity_BillTypeId = "BillTypeID";

                TableName_BillTypeId = "FBILLTYPEID";

                ID_Date = "";

                Entity_Date = "";

                ID_Org = "";

                Entity_Org = "";

                ID_StockOrg = "";

                Entity_StockOrg = "";

                ID_Entry = "";

                Entity_Entry = "";

                ID_Material = "";

                Entity_Material = "";

                ID_Unit = "";

                Entity_Unit = "";

                ID_ExtAuxUnit = "";

                Entity_ExtAuxUnit = "";

                ID_AuxProp = "";

                Entity_AuxProp = "";

                ID_Lot = "";

                Entity_Lot = "";

                ID_Stock = "";

                Entity_Stock = "";

                ID_StockLoc = "";

                Entity_StockLoc = "";

                ID_Stock2 = "";

                Entity_Stock2 = "";

                ID_StockLoc2 = "";

                Entity_StockLoc2 = "";

                ID_MustQty = "";

                Entity_MustQty = "";

                ID_Qty = "";

                Entity_Qty = "";

                ID_ExtAuxUnitQty = "";

                Entity_ExtAuxUnitQty = "";

                ID_ReturnType = "";

                Entity_ReturnType = "";

                ID_ReturnReason = "";

                Entity_ReturnReason = "";

                ID_FeedReason = "";

                Entity_FeedReason = "";

                ID_SALReturnType = "";

                Entity_SALReturnType = "";

                ID_InStockType = "";

                Entity_InStockType = "";

                ID_OptPlanId = "";

                Entity_OptPlanId = "";

                ID_OptPlanBillNo = "";

                Entity_OptPlanBillNo = "";

                ID_WorkOrderId = "";

                Entity_WorkOrderId = "";

                ID_WorkOrderBillNo = "";

                Entity_WorkOrderBillNo = "";

                ID_ProduceDate = "FProduceDate";

                Entity_ProduceDate = "ProduceDate";

                ID_ExpiryDate = "FExpiryDate";

                Entity_ExpiryDate = "ExpiryDate";
            }

            //其他出库单
            if (formId.Equals(FormConstants.STK_MisDelivery))
            {
                FType = (int)StockOperateTypeEnum.出库;

                FTable = "T_STK_MISDELIVERY";

                Table_Entry = "T_STK_MISDELIVERYENTRY";

                ID_BillNo = "FBillNo";

                Entity_BillNo = "BillNo";

                ID_BillTypeId = "FBillTypeID";

                Entity_BillTypeId = "BillTypeID";

                TableName_BillTypeId = "FBILLTYPEID";

                ID_Date = "FDate";

                Entity_Date = "Date";

                ID_Org = "FStockOrgId";

                Entity_Org = "StockOrgId";

                ID_StockOrg = "FStockOrgId";

                Entity_StockOrg = "StockOrgId";

                ID_Entry = "FEntity";

                Entity_Entry = "BillEntry";

                ID_Material = "FMaterialId";

                Entity_Material = "MaterialId";

                ID_Unit = "FUnitId";

                Entity_Unit = "UnitId";

                ID_ExtAuxUnit = "FExtAuxUnitId";

                Entity_ExtAuxUnit = "ExtAuxUnitId";

                ID_Lot = "FLot";

                Entity_Lot = "Lot";

                ID_AuxProp = "FAuxPropId";

                Entity_AuxProp = "AuxPropId";

                ID_Stock = "FStockId";

                Entity_Stock = "StockId";

                ID_StockLoc = "FStockLocId";

                Entity_StockLoc = "StockLocId";

                ID_Stock2 = "FStockId";

                Entity_Stock2 = "StockId";

                ID_StockLoc2 = "FStockLocId";

                Entity_StockLoc2 = "StockLocId";

                ID_MustQty = "FQty";

                Entity_MustQty = "Qty";

                ID_Qty = "FQty";

                Entity_Qty = "Qty";

                ID_ExtAuxUnitQty = "FExtAuxUnitQty";

                Entity_ExtAuxUnitQty = "ExtAuxUnitQty";

                ID_ReturnType = "";

                Entity_ReturnType = "";

                ID_ReturnReason = "";

                Entity_ReturnReason = "";

                ID_FeedReason = "";

                Entity_FeedReason = "";

                ID_SALReturnType = "";

                Entity_SALReturnType = "";

                ID_InStockType = "";

                Entity_InStockType = "";

                ID_OptPlanId = "";

                Entity_OptPlanId = "";

                ID_OptPlanBillNo = "";

                Entity_OptPlanBillNo = "";

                ID_WorkOrderId = "FWorkOrderId";

                Entity_WorkOrderId = "WorkOrderId";

                ID_WorkOrderBillNo = "FWorkOrderBillNo";

                Entity_WorkOrderBillNo = "WorkOrderBillNo";

                ID_ProduceDate = "FProduceDate";

                Entity_ProduceDate = "ProduceDate";

                ID_ExpiryDate = "FExpiryDate";

                Entity_ExpiryDate = "ExpiryDate";
            }


            //生产订单
            if (formId.Equals(FormConstants.PRD_MO))
            {
                FType = (int)StockOperateTypeEnum.入库;

                FTable = "T_PRD_MO";

                Table_Entry = "T_PRD_MOENTRY";

                ID_BillNo = "FBillNo";

                Entity_BillNo = "BillNo";

                ID_BillTypeId = "FBillType";

                Entity_BillTypeId = "BillType";

                TableName_BillTypeId = "FBILLTYPE";

                ID_Date = "";

                Entity_Date = "";

                ID_Org = "";

                Entity_Org = "";

                ID_StockOrg = "";

                Entity_StockOrg = "";

                ID_Entry = "";

                Entity_Entry = "";

                ID_Material = "";

                Entity_Material = "";

                ID_Unit = "";

                Entity_Unit = "";

                ID_ExtAuxUnit = "";

                Entity_ExtAuxUnit = "";

                ID_AuxProp = "";

                Entity_AuxProp = "";

                ID_Lot = "";

                Entity_Lot = "";

                ID_Stock = "";

                Entity_Stock = "";

                ID_StockLoc = "";

                Entity_StockLoc = "";

                ID_Stock2 = "";

                Entity_Stock2 = "";

                ID_StockLoc2 = "";

                Entity_StockLoc2 = "";

                ID_MustQty = "";

                Entity_MustQty = "";

                ID_Qty = "";

                Entity_Qty = "";

                ID_ExtAuxUnitQty = "";

                Entity_ExtAuxUnitQty = "";

                ID_ReturnType = "";

                Entity_ReturnType = "";

                ID_ReturnReason = "";

                Entity_ReturnReason = "";

                ID_FeedReason = "";

                Entity_FeedReason = "";

                ID_SALReturnType = "";

                Entity_SALReturnType = "";

                ID_InStockType = "";

                Entity_InStockType = "";

                ID_OptPlanId = "";

                Entity_OptPlanId = "";

                ID_OptPlanBillNo = "";

                Entity_OptPlanBillNo = "";

                ID_WorkOrderId = "";

                Entity_WorkOrderId = "";

                ID_WorkOrderBillNo = "";

                Entity_WorkOrderBillNo = "";

                ID_ProduceDate = "";

                Entity_ProduceDate = "";

                ID_ExpiryDate = "";

                Entity_ExpiryDate = "";
            }

            //生产用料清单
            if (formId.Equals(FormConstants.PRD_PPBOM))
            {
                FType = (int)StockOperateTypeEnum.出库;

                FTable = "T_PRD_PPBOM";

                Table_Entry = "T_PRD_PPBOMENTRY";

                ID_BillNo = "FBillNo";

                Entity_BillNo = "BillNo";

                ID_BillTypeId = "null";

                Entity_BillTypeId = "null";

                TableName_BillTypeId = "null";

                ID_Date = "";

                Entity_Date = "";

                ID_Org = "FPrdOrgId";

                Entity_Org = "PrdOrgId";

                ID_StockOrg = "FSupplyOrg";

                Entity_StockOrg = "SupplyOrg";

                ID_Entry = "FEntity";

                Entity_Entry = "PPBomEntry";

                ID_Material = "FMaterialID2";

                Entity_Material = "MaterialID";

                ID_Unit = "FUnitID2";

                Entity_Unit = "UnitID";

                ID_ExtAuxUnit = "";

                Entity_ExtAuxUnit = "";

                ID_Lot = "FLot";

                Entity_Lot = "Lot";

                ID_AuxProp = "FAuxPropID";

                Entity_AuxProp = "AuxPropID";

                ID_Stock = "FStockID";

                Entity_Stock = "StockID";

                ID_StockLoc = "FStockLOCID";

                Entity_StockLoc = "StockLocID";

                ID_Stock2 = "FStockID";

                Entity_Stock2 = "StockID";

                ID_StockLoc2 = "FStockLOCID";

                Entity_StockLoc2 = "StockLocID";

                ID_MustQty = "FNeedQty2";

                Entity_MustQty = "NeedQty";

                ID_Qty = "FMustQty";

                Entity_Qty = "MustQty";

                ID_ExtAuxUnitQty = "";

                Entity_ExtAuxUnitQty = "";

                ID_ReturnType = "";

                Entity_ReturnType = "";

                ID_ReturnReason = "";

                Entity_ReturnReason = "";

                ID_FeedReason = "";

                Entity_FeedReason = "";

                ID_SALReturnType = "";

                Entity_SALReturnType = "";

                ID_InStockType = "";

                Entity_InStockType = "";

                ID_OptPlanId = "";

                Entity_OptPlanId = "";

                ID_OptPlanBillNo = "";

                Entity_OptPlanBillNo = "";

                ID_WorkOrderId = "";

                Entity_WorkOrderId = "";

                ID_WorkOrderBillNo = "";

                Entity_WorkOrderBillNo = "";

                ID_ProduceDate = "";

                Entity_ProduceDate = "";

                ID_ExpiryDate = "";

                Entity_ExpiryDate = "";
            }

            //生产汇报单
            if (formId.Equals(FormConstants.PRD_MORPT))
            {
                FType = (int)StockOperateTypeEnum.入库;

                FTable = "T_PRD_MORPT";

                Table_Entry = "T_PRD_MORPTENTRY";

                ID_BillNo = "FBillNo";

                Entity_BillNo = "BillNo";

                ID_BillTypeId = "FBillType";

                Entity_BillTypeId = "BillType";

                TableName_BillTypeId = "FBILLTYPE";

                ID_Date = "";

                Entity_Date = "";

                ID_Org = "";

                Entity_Org = "";

                ID_StockOrg = "";

                Entity_StockOrg = "";

                ID_Entry = "";

                Entity_Entry = "";

                ID_Material = "";

                Entity_Material = "";

                ID_Unit = "";

                Entity_Unit = "";

                ID_ExtAuxUnit = "";

                Entity_ExtAuxUnit = "";

                ID_AuxProp = "";

                Entity_AuxProp = "";

                ID_Lot = "";

                Entity_Lot = "";

                ID_Stock = "";

                Entity_Stock = "";

                ID_StockLoc = "";

                Entity_StockLoc = "";

                ID_Stock2 = "";

                Entity_Stock2 = "";

                ID_StockLoc2 = "";

                Entity_StockLoc2 = "";

                ID_MustQty = "";

                Entity_MustQty = "";

                ID_Qty = "";

                Entity_Qty = "";

                ID_ExtAuxUnitQty = "";

                Entity_ExtAuxUnitQty = "";

                ID_ReturnType = "";

                Entity_ReturnType = "";

                ID_ReturnReason = "";

                Entity_ReturnReason = "";

                ID_FeedReason = "";

                Entity_FeedReason = "";

                ID_SALReturnType = "";

                Entity_SALReturnType = "";

                ID_InStockType = "";

                Entity_InStockType = "";

                ID_OptPlanId = "";

                Entity_OptPlanId = "";

                ID_OptPlanBillNo = "";

                Entity_OptPlanBillNo = "";

                ID_WorkOrderId = "";

                Entity_WorkOrderId = "";

                ID_WorkOrderBillNo = "";

                Entity_WorkOrderBillNo = "";

                ID_ProduceDate = "FProduceDate";

                Entity_ProduceDate = "ProduceDate";

                ID_ExpiryDate = "FExpiryDate";

                Entity_ExpiryDate = "ExpiryDate";
            }

            //工序计划
            if (formId.Equals(FormConstants.SFC_OperationPlanning))
            {
                FType = (int)StockOperateTypeEnum.入库;

                FTable = "T_SFC_OPERPLANNING";

                Table_Entry = "T_SFC_OPERPLANNINGSEQ";

                ID_BillNo = "FBillNo";

                Entity_BillNo = "BillNo";

                ID_BillTypeId = "null";

                Entity_BillTypeId = "null";

                TableName_BillTypeId = "null";

                ID_Date = "";

                Entity_Date = "";

                ID_Org = "";

                Entity_Org = "";

                ID_StockOrg = "";

                Entity_StockOrg = "";

                ID_Entry = "";

                Entity_Entry = "";

                ID_Material = "";

                Entity_Material = "";

                ID_Unit = "";

                Entity_Unit = "";

                ID_ExtAuxUnit = "";

                Entity_ExtAuxUnit = "";

                ID_AuxProp = "";

                Entity_AuxProp = "";

                ID_Lot = "";

                Entity_Lot = "";

                ID_Stock = "";

                Entity_Stock = "";

                ID_StockLoc = "";

                Entity_StockLoc = "";

                ID_Stock2 = "";

                Entity_Stock2 = "";

                ID_StockLoc2 = "";

                Entity_StockLoc2 = "";

                ID_MustQty = "";

                Entity_MustQty = "";

                ID_Qty = "";

                Entity_Qty = "";

                ID_ExtAuxUnitQty = "";

                Entity_ExtAuxUnitQty = "";

                ID_ReturnType = "";

                Entity_ReturnType = "";

                ID_ReturnReason = "";

                Entity_ReturnReason = "";

                ID_FeedReason = "";

                Entity_FeedReason = "";

                ID_SALReturnType = "";

                Entity_SALReturnType = "";

                ID_InStockType = "";

                Entity_InStockType = "";

                ID_OptPlanId = "";

                Entity_OptPlanId = "";

                ID_OptPlanBillNo = "";

                Entity_OptPlanBillNo = "";

                ID_WorkOrderId = "";

                Entity_WorkOrderId = "";

                ID_WorkOrderBillNo = "";

                Entity_WorkOrderBillNo = "";

                ID_ProduceDate = "";

                Entity_ProduceDate = "";

                ID_ExpiryDate = "";

                Entity_ExpiryDate = "";
            }

            //工序汇报
            if (formId.Equals(FormConstants.SFC_OperationReport))
            {
                FType = (int)StockOperateTypeEnum.入库;

                FTable = "T_SFC_OPTRPT";

                Table_Entry = "T_SFC_OPTRPTENTRY";

                ID_BillNo = "FBillNo";

                Entity_BillNo = "BillNo";

                ID_BillTypeId = "FBillTypeID";

                Entity_BillTypeId = "FBillTypeID";

                TableName_BillTypeId = "FBILLTYPEID";

                ID_Date = "";

                Entity_Date = "";

                ID_Org = "";

                Entity_Org = "";

                ID_StockOrg = "";

                Entity_StockOrg = "";

                ID_Entry = "";

                Entity_Entry = "";

                ID_Material = "";

                Entity_Material = "";

                ID_Unit = "";

                Entity_Unit = "";

                ID_ExtAuxUnit = "";

                Entity_ExtAuxUnit = "";

                ID_AuxProp = "";

                Entity_AuxProp = "";

                ID_Lot = "";

                Entity_Lot = "";

                ID_Stock = "";

                Entity_Stock = "";

                ID_StockLoc = "";

                Entity_StockLoc = "";

                ID_Stock2 = "";

                Entity_Stock2 = "";

                ID_StockLoc2 = "";

                Entity_StockLoc2 = "";

                ID_MustQty = "";

                Entity_MustQty = "";

                ID_Qty = "";

                Entity_Qty = "";

                ID_ExtAuxUnitQty = "";

                Entity_ExtAuxUnitQty = "";

                ID_ReturnType = "";

                Entity_ReturnType = "";

                ID_ReturnReason = "";

                Entity_ReturnReason = "";

                ID_FeedReason = "";

                Entity_FeedReason = "";

                ID_SALReturnType = "";

                Entity_SALReturnType = "";

                ID_InStockType = "";

                Entity_InStockType = "";

                ID_OptPlanId = "";

                Entity_OptPlanId = "";

                ID_OptPlanBillNo = "";

                Entity_OptPlanBillNo = "";

                ID_WorkOrderId = "";

                Entity_WorkOrderId = "";

                ID_WorkOrderBillNo = "";

                Entity_WorkOrderBillNo = "";

                ID_ProduceDate = "";

                Entity_ProduceDate = "";

                ID_ExpiryDate = "";

                Entity_ExpiryDate = "";
            }

            //工序转移单
            if (formId.Equals(FormConstants.SFC_OperationTransfer))
            {
                FType = (int)StockOperateTypeEnum.入库;

                FTable = "T_SFC_OPERATIONTRANSFER";

                Table_Entry = "";

                ID_BillNo = "FBillNo";

                Entity_BillNo = "BillNo";

                ID_BillTypeId = "FBillTypeID";

                Entity_BillTypeId = "BillTypeId";

                TableName_BillTypeId = "FBILLTYPEID";

                ID_Date = "";

                Entity_Date = "";

                ID_Org = "";

                Entity_Org = "";

                ID_StockOrg = "";

                Entity_StockOrg = "";

                ID_Entry = "";

                Entity_Entry = "";

                ID_Material = "";

                Entity_Material = "";

                ID_Unit = "";

                Entity_Unit = "";

                ID_ExtAuxUnit = "";

                Entity_ExtAuxUnit = "";

                ID_AuxProp = "";

                Entity_AuxProp = "";

                ID_Lot = "";

                Entity_Lot = "";

                ID_Stock = "";

                Entity_Stock = "";

                ID_StockLoc = "";

                Entity_StockLoc = "";

                ID_Stock2 = "";

                Entity_Stock2 = "";

                ID_StockLoc2 = "";

                Entity_StockLoc2 = "";

                ID_MustQty = "";

                Entity_MustQty = "";

                ID_Qty = "";

                Entity_Qty = "";

                ID_ExtAuxUnitQty = "";

                Entity_ExtAuxUnitQty = "";

                ID_ReturnType = "";

                Entity_ReturnType = "";

                ID_ReturnReason = "";

                Entity_ReturnReason = "";

                ID_FeedReason = "";

                Entity_FeedReason = "";

                ID_SALReturnType = "";

                Entity_SALReturnType = "";

                ID_InStockType = "";

                Entity_InStockType = "";

                ID_OptPlanId = "";

                Entity_OptPlanId = "";

                ID_OptPlanBillNo = "";

                Entity_OptPlanBillNo = "";

                ID_WorkOrderId = "";

                Entity_WorkOrderId = "";

                ID_WorkOrderBillNo = "";

                Entity_WorkOrderBillNo = "";

                ID_ProduceDate = "";

                Entity_ProduceDate = "";

                ID_ExpiryDate = "";

                Entity_ExpiryDate = "";
            }

            //生产入库单
            if (formId.Equals(FormConstants.PRD_InStock))
            {
                FType = (int)StockOperateTypeEnum.入库;

                FTable = "T_PRD_INSTOCK";

                Table_Entry = "T_PRD_INSTOCKENTRY";

                ID_BillNo = "FBillNo";

                Entity_BillNo = "BillNo";

                ID_BillTypeId = "FBillType";

                Entity_BillTypeId = "BillType";

                TableName_BillTypeId = "FBILLTYPE";

                ID_Date = "FDate";

                Entity_Date = "Date";

                ID_Org = "FPrdOrgId";

                Entity_Org = "PrdOrgId";

                ID_StockOrg = "FStockOrgId";

                Entity_StockOrg = "StockOrgId";

                ID_Entry = "FEntity";

                Entity_Entry = "Entity";

                ID_Material = "FMaterialId";

                Entity_Material = "MaterialId";

                ID_Unit = "FUnitId";

                Entity_Unit = "FUnitId";

                ID_ExtAuxUnit = "FSecUnitId";

                Entity_ExtAuxUnit = "SecUnitId";

                ID_AuxProp = "FAuxPropId";

                Entity_AuxProp = "AuxPropId";

                ID_Lot = "FLot";

                Entity_Lot = "Lot";

                ID_Stock = "FStockId";

                Entity_Stock = "StockId";

                ID_StockLoc = "FStockLocId";

                Entity_StockLoc = "StockLocId";

                ID_Stock2 = "FStockId";

                Entity_Stock2 = "StockId";

                ID_StockLoc2 = "FStockLocId";

                Entity_StockLoc2 = "StockLocId";

                ID_MustQty = "FMustQty";

                Entity_MustQty = "MustQty";

                ID_Qty = "FRealQty";

                Entity_Qty = "RealQty";

                ID_ExtAuxUnitQty = "FSecRealQty";

                Entity_ExtAuxUnitQty = "SecRealQty";

                ID_ReturnType = "";

                Entity_ReturnType = "";

                ID_ReturnReason = "";

                Entity_ReturnReason = "";

                ID_FeedReason = "";

                Entity_FeedReason = "";

                ID_SALReturnType = "";

                Entity_SALReturnType = "";

                ID_InStockType = "FInStockType";

                Entity_InStockType = "InStockType";

                ID_OptPlanId = "";

                Entity_OptPlanId = "";

                ID_OptPlanBillNo = "";

                Entity_OptPlanBillNo = "";

                ID_WorkOrderId = "";

                Entity_WorkOrderId = "";

                ID_WorkOrderBillNo = "";

                Entity_WorkOrderBillNo = "";

                ID_ProduceDate = "FProduceDate";

                Entity_ProduceDate = "ProduceDate";

                ID_ExpiryDate = "FExpiryDate";

                Entity_ExpiryDate = "ExpiryDate";
            }

            //生产领料单
            if (formId.Equals(FormConstants.PRD_PickMtrl))
            {
                FType = (int)StockOperateTypeEnum.出库;

                FTable = "T_PRD_PICKMTRL";

                Table_Entry = "T_PRD_PICKMTRLDATA";

                ID_BillNo = "FBillNo";

                Entity_BillNo = "BillNo";

                ID_BillTypeId = "FBillType";

                Entity_BillTypeId = "BillType";

                TableName_BillTypeId = "FBILLTYPE";

                ID_Date = "FDate";

                Entity_Date = "Date";

                ID_Org = "FPrdOrgId";

                Entity_Org = "PrdOrgId";

                ID_StockOrg = "FStockOrgId";

                Entity_StockOrg = "StockOrgId";

                ID_Entry = "FEntity";

                Entity_Entry = "Entity";

                ID_Material = "FMaterialId";

                Entity_Material = "MaterialId";

                ID_Unit = "FUnitId";

                Entity_Unit = "UnitId";

                ID_ExtAuxUnit = "FSecUnitId";

                Entity_ExtAuxUnit = "SecUnitId";

                ID_Lot = "FLot";

                Entity_Lot = "Lot";

                ID_AuxProp = "FAuxPropId";

                Entity_AuxProp = "AuxPropId";

                ID_Stock = "FStockId";

                Entity_Stock = "StockId";

                ID_StockLoc = "FStockLocId";

                Entity_StockLoc = "StockLocId";

                ID_Stock2 = "FStockId";

                Entity_Stock2 = "StockId";

                ID_StockLoc2 = "FStockLocId";

                Entity_StockLoc2 = "StockLocId";

                ID_MustQty = "FAppQty";

                Entity_MustQty = "AppQty";

                ID_Qty = "FActualQty";

                Entity_Qty = "ActualQty";

                ID_ExtAuxUnitQty = "FSecActualQty";

                Entity_ExtAuxUnitQty = "SecActualQty";

                ID_ReturnType = "";

                Entity_ReturnType = "";

                ID_ReturnReason = "";

                Entity_ReturnReason = "";

                ID_FeedReason = "";

                Entity_FeedReason = "";

                ID_SALReturnType = "";

                Entity_SALReturnType = "";

                ID_InStockType = "";

                Entity_InStockType = "";

                ID_OptPlanId = "";

                Entity_OptPlanId = "";

                ID_OptPlanBillNo = "";

                Entity_OptPlanBillNo = "";

                ID_WorkOrderId = "FWorkOrderId";

                Entity_WorkOrderId = "WorkOrderId";

                ID_WorkOrderBillNo = "FWorkOrderBillNo";

                Entity_WorkOrderBillNo = "WorkOrderBillNo";

                ID_ProduceDate = "FProduceDate";

                Entity_ProduceDate = "ProduceDate";

                ID_ExpiryDate = "FExpiryDate";

                Entity_ExpiryDate = "ExpiryDate";
            }

            //生产补料单
            if (formId.Equals(FormConstants.PRD_FeedMtrl))
            {
                FType = (int)StockOperateTypeEnum.出库;

                FTable = "T_PRD_FEEDMTRL";

                Table_Entry = "T_PRD_FEEDMTRLDATA";

                ID_BillNo = "FBillNo";

                Entity_BillNo = "BillNo";

                ID_BillTypeId = "FBillType";

                Entity_BillTypeId = "BillType";

                TableName_BillTypeId = "FBILLTYPE";

                ID_Date = "FDate";

                Entity_Date = "Date";

                ID_Org = "FPrdOrgId";

                Entity_Org = "PrdOrgId";

                ID_StockOrg = "FStockOrgId";

                Entity_StockOrg = "StockOrgId";

                ID_Entry = "FEntity";

                Entity_Entry = "Entity";

                ID_Material = "FMaterialId";

                Entity_Material = "MaterialId";

                ID_Unit = "FUnitID";

                Entity_Unit = "UnitId";

                ID_ExtAuxUnit = "FSecUnitId";

                Entity_ExtAuxUnit = "SecUnitId";

                ID_Lot = "FLot";

                Entity_Lot = "Lot";

                ID_AuxProp = "FAuxPropId";

                Entity_AuxProp = "AuxPropId";

                ID_Stock = "FStockId";

                Entity_Stock = "StockId";

                ID_StockLoc = "FStockLocId";

                Entity_StockLoc = "StockLocId";

                ID_Stock2 = "FStockId";

                Entity_Stock2 = "StockId";

                ID_StockLoc2 = "FStockLocId";

                Entity_StockLoc2 = "StockLocId";

                ID_MustQty = "FAppQty";

                Entity_MustQty = "AppQty";

                ID_Qty = "FActualQty";

                Entity_Qty = "ActualQty";

                ID_ExtAuxUnitQty = "FSecActualQty";

                Entity_ExtAuxUnitQty = "SecActualQty";

                ID_ReturnType = "";

                Entity_ReturnType = "";

                ID_ReturnReason = "";

                Entity_ReturnReason = "";

                ID_FeedReason = "FFeedReasonId";

                Entity_FeedReason = "FeedReasonId";

                ID_SALReturnType = "";

                Entity_SALReturnType = "";

                ID_InStockType = "";

                Entity_InStockType = "";

                ID_OptPlanId = "";

                Entity_OptPlanId = "";

                ID_OptPlanBillNo = "";

                Entity_OptPlanBillNo = "";

                ID_WorkOrderId = "FWorkOrderId";

                Entity_WorkOrderId = "WorkOrderId";

                ID_WorkOrderBillNo = "FWorkOrderBillNo";

                Entity_WorkOrderBillNo = "WorkOrderBillNo";

                ID_ProduceDate = "FProduceDate";

                Entity_ProduceDate = "ProduceDate";

                ID_ExpiryDate = "FExpiryDate";

                Entity_ExpiryDate = "ExpiryDate";
            }

            //生产退料单
            if (formId.Equals(FormConstants.PRD_ReturnMtrl))
            {
                FType = (int)StockOperateTypeEnum.入库;

                FTable = "T_PRD_RETURNMTRL";

                Table_Entry = "T_PRD_RETURNMTRLENTRY";

                ID_BillNo = "FBillNo";

                Entity_BillNo = "BillNo";

                ID_BillTypeId = "FBillType";

                Entity_BillTypeId = "BillType";

                TableName_BillTypeId = "FBILLTYPE";

                ID_Date = "FDate";

                Entity_Date = "Date";

                ID_Org = "FStockOrgId";

                Entity_Org = "StockOrgId";

                ID_StockOrg = "FStockOrgId";

                Entity_StockOrg = "StockOrgId";

                ID_Entry = "FEntity";

                Entity_Entry = "Entity";

                ID_Material = "FMaterialId";

                Entity_Material = "MaterialId";

                ID_Unit = "FUnitID";

                Entity_Unit = "UnitID";

                ID_ExtAuxUnit = "FSecUnitId";

                Entity_ExtAuxUnit = "SecUnitId";

                ID_Lot = "FLot";

                Entity_Lot = "Lot";

                ID_AuxProp = "FAuxPropId";

                Entity_AuxProp = "AuxPropId";

                ID_Stock = "FStockId";

                Entity_Stock = "StockId";

                ID_StockLoc = "FStockLocId";

                Entity_StockLoc = "StockLocId";

                ID_Stock2 = "FStockId";

                Entity_Stock2 = "StockId";

                ID_StockLoc2 = "FStockLocId";

                Entity_StockLoc2 = "StockLocId";

                ID_MustQty = "FAPPQty";

                Entity_MustQty = "APPQty";

                ID_Qty = "FQty";

                Entity_Qty = "Qty";

                ID_ExtAuxUnitQty = "FSecStockQty";

                Entity_ExtAuxUnitQty = "SecStockQty";

                ID_ReturnType = "FReturnType";

                Entity_ReturnType = "ReturnType";

                ID_ReturnReason = "FReturnReason";

                Entity_ReturnReason = "ReturnReason";

                ID_FeedReason = "";

                Entity_FeedReason = "";

                ID_SALReturnType = "";

                Entity_SALReturnType = "";

                ID_InStockType = "";

                Entity_InStockType = "";

                ID_OptPlanId = "";

                Entity_OptPlanId = "";

                ID_OptPlanBillNo = "";

                Entity_OptPlanBillNo = "";

                ID_WorkOrderId = "FWorkOrderId";

                Entity_WorkOrderId = "WorkOrderId";

                ID_WorkOrderBillNo = "FWorkOrderBillNo";

                Entity_WorkOrderBillNo = "WorkOrderBillNo";

                ID_ProduceDate = "FProduceDate";

                Entity_ProduceDate = "ProduceDate";

                ID_ExpiryDate = "FExpiryDate";

                Entity_ExpiryDate = "ExpiryDate";
            }


            //简单生产领料单
            if (formId.Equals(FormConstants.SP_PickMtrl))
            {
                FType = (int)StockOperateTypeEnum.出库;

                FTable = "T_SP_PICKMTRL";

                Table_Entry = "T_SP_PICKMTRLDATA";

                ID_BillNo = "FBillNo";

                Entity_BillNo = "BillNo";

                ID_BillTypeId = "FBillType";

                Entity_BillTypeId = "BillType";

                TableName_BillTypeId = "FBILLTYPE";

                ID_Date = "FDate";

                Entity_Date = "Date";

                ID_Org = "FPrdOrgId";

                Entity_Org = "PrdOrgId";

                ID_StockOrg = "FStockOrgId";

                Entity_StockOrg = "StockOrgId";

                ID_Entry = "FEntity";

                Entity_Entry = "Entity";

                ID_Material = "FMaterialId";

                Entity_Material = "MaterialId";

                ID_Unit = "FUnitID";

                Entity_Unit = "UnitId";

                ID_ExtAuxUnit = "FExtAuxUnitId";

                Entity_ExtAuxUnit = "ExtAuxUnitId";

                ID_Lot = "FLot";

                Entity_Lot = "Lot";

                ID_AuxProp = "FAuxPropId";

                Entity_AuxProp = "AuxPropId";

                ID_Stock = "FStockId";

                Entity_Stock = "StockId";

                ID_StockLoc = "FStockLocId";

                Entity_StockLoc = "StockLocId";

                ID_Stock2 = "FStockId";

                Entity_Stock2 = "StockId";

                ID_StockLoc2 = "FStockLocId";

                Entity_StockLoc2 = "StockLocId";

                ID_MustQty = "FAppQty";

                Entity_MustQty = "AppQty";

                ID_Qty = "FActualQty";

                Entity_Qty = "ActualQty";

                ID_ExtAuxUnitQty = "FSecActualQty";

                Entity_ExtAuxUnitQty = "SecActualQty";

                ID_ReturnType = "";

                Entity_ReturnType = "";

                ID_ReturnReason = "";

                Entity_ReturnReason = "";

                ID_FeedReason = "";

                Entity_FeedReason = "";

                ID_SALReturnType = "";

                Entity_SALReturnType = "";

                ID_InStockType = "";

                Entity_InStockType = "";

                ID_OptPlanId = "";

                Entity_OptPlanId = "";

                ID_OptPlanBillNo = "";

                Entity_OptPlanBillNo = "";

                ID_WorkOrderId = "";

                Entity_WorkOrderId = "";

                ID_WorkOrderBillNo = "";

                Entity_WorkOrderBillNo = "";

                ID_ProduceDate = "FProduceDate";

                Entity_ProduceDate = "ProduceDate";

                ID_ExpiryDate = "FExpiryDate";

                Entity_ExpiryDate = "ExpiryDate";
            }


            //销售订单
            if (formId.Equals(FormConstants.SAL_SaleOrder))
            {
                FType = (int)StockOperateTypeEnum.出库;

                FTable = "T_SAL_ORDER";

                Table_Entry = "T_SAL_ORDERENTRY";

                ID_BillNo = "FBillNo";

                Entity_BillNo = "BillNo";

                ID_BillTypeId = "FBillTypeID";

                Entity_BillTypeId = "BillTypeId";

                TableName_BillTypeId = "FBILLTYPEID";

                ID_Date = "FDate";

                Entity_Date = "Date";

                ID_Org = "FSaleOrgId";

                Entity_Org = "SaleOrgId";

                ID_StockOrg = "FStockOrgId";

                Entity_StockOrg = "StockOrgId";

                ID_Entry = "FSaleOrderEntry";

                Entity_Entry = "SaleOrderEntry";

                ID_Material = "FMaterialId";

                Entity_Material = "MaterialId";

                ID_Unit = "FUnitID";

                Entity_Unit = "UnitId";

                ID_ExtAuxUnit = "";

                Entity_ExtAuxUnit = "";

                ID_Lot = "FLot";

                Entity_Lot = "Lot";

                ID_AuxProp = "FAuxPropId";

                Entity_AuxProp = "AuxPropId";

                ID_Stock = "FSOStockId";

                Entity_Stock = "SOStockId";

                ID_StockLoc = "FSOStockLocalId";

                Entity_StockLoc = "SOStockLocalId";

                ID_Stock2 = "FSOStockId";

                Entity_Stock2 = "SOStockId";

                ID_StockLoc2 = "FSOStockLocalId";

                Entity_StockLoc2 = "SOStockLocalId";

                ID_MustQty = "FQty";

                Entity_MustQty = "Qty";

                ID_Qty = "FQty";

                Entity_Qty = "Qty";

                ID_ExtAuxUnitQty = "";

                Entity_ExtAuxUnitQty = "";

                ID_ReturnType = "";

                Entity_ReturnType = "";

                ID_ReturnReason = "";

                Entity_ReturnReason = "";

                ID_FeedReason = "";

                Entity_FeedReason = "";

                ID_SALReturnType = "";

                Entity_SALReturnType = "";

                ID_InStockType = "";

                Entity_InStockType = "";

                ID_OptPlanId = "";

                Entity_OptPlanId = "";

                ID_OptPlanBillNo = "";

                Entity_OptPlanBillNo = "";

                ID_WorkOrderId = "";

                Entity_WorkOrderId = "";

                ID_WorkOrderBillNo = "";

                Entity_WorkOrderBillNo = "";

                ID_ProduceDate = "FProduceDate";

                Entity_ProduceDate = "ProduceDate";

                ID_ExpiryDate = "FExpiryDate";

                Entity_ExpiryDate = "ExpiryDate";
            }

            //发货通知单
            if (formId.Equals(FormConstants.SAL_DelveryNotice))
            {
                FType = (int)StockOperateTypeEnum.出库;

                FTable = "T_SAL_DELIVERYNOTICE";

                Table_Entry = "T_SAL_DELIVERYNOTICEENTRY";

                ID_BillNo = "FBillNo";

                Entity_BillNo = "BillNo";

                ID_BillTypeId = "FBillTypeID";

                Entity_BillTypeId = "BillTypeID";

                TableName_BillTypeId = "FBILLTYPEID";

                ID_Date = "FDate";

                Entity_Date = "Date";

                ID_Org = "FSaleOrgId";

                Entity_Org = "SaleOrgId";

                ID_StockOrg = "FDeliveryOrgID";

                Entity_StockOrg = "DeliveryOrgID";

                ID_Entry = "FEntity";

                Entity_Entry = "SAL_DELIVERYNOTICEENTRY";

                ID_Material = "FMaterialID";

                Entity_Material = "MaterialID";

                ID_Unit = "FUnitID";

                Entity_Unit = "UnitID";

                ID_ExtAuxUnit = "";

                Entity_ExtAuxUnit = "";

                ID_Lot = "FLot";

                Entity_Lot = "Lot";

                ID_AuxProp = "FAuxpropID";

                Entity_AuxProp = "AuxpropID";

                ID_Stock = "FStockID";

                Entity_Stock = "StockID";

                ID_StockLoc = "FStockLocID";

                Entity_StockLoc = "StockLocID";

                ID_Stock2 = "";

                Entity_Stock2 = "";

                ID_StockLoc2 = "";

                Entity_StockLoc2 = "";

                ID_MustQty = "FQty";

                Entity_MustQty = "Qty";

                ID_Qty = "FQty";

                Entity_Qty = "Qty";

                ID_ExtAuxUnitQty = "";

                Entity_ExtAuxUnitQty = "";

                ID_ReturnType = "";

                Entity_ReturnType = "";

                ID_ReturnReason = "";

                Entity_ReturnReason = "";

                ID_FeedReason = "";

                Entity_FeedReason = "";

                ID_SALReturnType = "";

                Entity_SALReturnType = "";

                ID_InStockType = "";

                Entity_InStockType = "";

                ID_OptPlanId = "";

                Entity_OptPlanId = "";

                ID_OptPlanBillNo = "";

                Entity_OptPlanBillNo = "";

                ID_WorkOrderId = "";

                Entity_WorkOrderId = "";

                ID_WorkOrderBillNo = "";

                Entity_WorkOrderBillNo = "";

                ID_ProduceDate = "FPRODUCEDATE";

                Entity_ProduceDate = "PRODUCEDATE";

                ID_ExpiryDate = "FEXPIRYDATE";

                Entity_ExpiryDate = "FEXPIRYDATE";
            }

            //销售出库
            if (formId.Equals(FormConstants.SAL_OutStock))
            {
                FType = (int)StockOperateTypeEnum.出库;

                FTable = "T_SAL_OUTSTOCK";

                Table_Entry = "T_SAL_OUTSTOCKENTRY";

                ID_BillNo = "FBillNo";

                Entity_BillNo = "BillNo";

                ID_BillTypeId = "FBillTypeID";

                Entity_BillTypeId = "BillTypeID";

                TableName_BillTypeId = "FBILLTYPEID";

                ID_Date = "FDate";

                Entity_Date = "Date";

                ID_Org = "FStockOrgId";

                Entity_Org = "StockOrgId";

                ID_StockOrg = "FStockOrgId";

                Entity_StockOrg = "StockOrgId";

                ID_Entry = "FEntity";

                Entity_Entry = "SAL_OUTSTOCKENTRY";

                ID_Material = "FMaterialId";

                Entity_Material = "MaterialId";

                ID_Unit = "FUnitId";

                Entity_Unit = "UnitId";

                ID_ExtAuxUnit = "FExtAuxUnitId";

                Entity_ExtAuxUnit = "ExtAuxUnitId";

                ID_Lot = "FLot";

                Entity_Lot = "Lot";

                ID_AuxProp = "FAuxPropId";

                Entity_AuxProp = "AuxPropId";

                ID_Stock = "FStockId";

                Entity_Stock = "StockId";

                ID_StockLoc = "FStockLocId";

                Entity_StockLoc = "StockLocId";

                ID_Stock2 = "FStockId";

                Entity_Stock2 = "StockId";

                ID_StockLoc2 = "FStockLocId";

                Entity_StockLoc2 = "StockLocId";

                ID_MustQty = "FMustQty";

                Entity_MustQty = "MustQty";

                ID_Qty = "FRealQty";

                Entity_Qty = "RealQty";

                ID_ExtAuxUnitQty = "FExtAuxUnitQty";

                Entity_ExtAuxUnitQty = "ExtAuxUnitQty";

                ID_ReturnType = "";

                Entity_ReturnType = "";

                ID_ReturnReason = "";

                Entity_ReturnReason = "";

                ID_FeedReason = "";

                Entity_FeedReason = "";

                ID_SALReturnType = "";

                Entity_SALReturnType = "";

                ID_InStockType = "";

                Entity_InStockType = "";

                ID_OptPlanId = "";

                Entity_OptPlanId = "";

                ID_OptPlanBillNo = "";

                Entity_OptPlanBillNo = "";

                ID_WorkOrderId = "";

                Entity_WorkOrderId = "";

                ID_WorkOrderBillNo = "";

                Entity_WorkOrderBillNo = "";

                ID_ProduceDate = "FProduceDate";

                Entity_ProduceDate = "ProduceDate";

                ID_ExpiryDate = "FExpiryDate";

                Entity_ExpiryDate = "ExpiryDate";
            }

            //退货通知单
            if (formId.Equals(FormConstants.SAL_ReturnNotice))
            {
                FType = (int)StockOperateTypeEnum.出库;

                FTable = "T_SAL_RETURNNOTICE";

                Table_Entry = "T_SAL_RETURNNOTICEENTRY";

                ID_BillNo = "FBillNo";

                Entity_BillNo = "BillNo";

                ID_BillTypeId = "FBillTypeID";

                Entity_BillTypeId = "BillTypeID";

                TableName_BillTypeId = "FBILLTYPEID";

                ID_Date = "";

                Entity_Date = "";

                ID_Org = "";

                Entity_Org = "";

                ID_StockOrg = "";

                Entity_StockOrg = "";

                ID_Entry = "";

                Entity_Entry = "";

                ID_Material = "";

                Entity_Material = "";

                ID_Unit = "";

                Entity_Unit = "";

                ID_ExtAuxUnit = "";

                Entity_ExtAuxUnit = "";

                ID_AuxProp = "";

                Entity_AuxProp = "";

                ID_Lot = "";

                Entity_Lot = "";

                ID_Stock = "";

                Entity_Stock = "";

                ID_StockLoc = "";

                Entity_StockLoc = "";

                ID_Stock2 = "";

                Entity_Stock2 = "";

                ID_StockLoc2 = "";

                Entity_StockLoc2 = "";

                ID_MustQty = "";

                Entity_MustQty = "";

                ID_Qty = "";

                Entity_Qty = "";

                ID_ExtAuxUnitQty = "";

                Entity_ExtAuxUnitQty = "";

                ID_ReturnType = "";

                Entity_ReturnType = "";

                ID_ReturnReason = "";

                Entity_ReturnReason = "";

                ID_FeedReason = "";

                Entity_FeedReason = "";

                ID_SALReturnType = "";

                Entity_SALReturnType = "";

                ID_InStockType = "";

                Entity_InStockType = "";

                ID_OptPlanId = "";

                Entity_OptPlanId = "";

                ID_OptPlanBillNo = "";

                Entity_OptPlanBillNo = "";

                ID_WorkOrderId = "";

                Entity_WorkOrderId = "";

                ID_WorkOrderBillNo = "";

                Entity_WorkOrderBillNo = "";

                ID_ProduceDate = "FPRODUCEDATE";

                Entity_ProduceDate = "ProduceDate";

                ID_ExpiryDate = "FExpiryDate";

                Entity_ExpiryDate = "ExpiryDate";
            }

            //销售退货单
            if (formId.Equals(FormConstants.SAL_ReturnStock))
            {
                FType = (int)StockOperateTypeEnum.入库;

                FTable = "T_SAL_RETURNSTOCK";

                Table_Entry = "T_SAL_RETURNSTOCKENTRY";

                ID_BillNo = "FBillNo";

                Entity_BillNo = "BillNo";

                ID_BillTypeId = "FBillTypeID";

                Entity_BillTypeId = "BillTypeID";

                TableName_BillTypeId = "FBILLTYPEID";

                ID_Date = "FDate";

                Entity_Date = "Date";

                ID_Org = "FStockOrgId";

                Entity_Org = "StockOrgId";

                ID_StockOrg = "FStockOrgId";

                Entity_StockOrg = "StockOrgId";

                ID_Entry = "FEntity";

                Entity_Entry = "SAL_RETURNSTOCKENTRY";

                ID_Material = "FMaterialId";

                Entity_Material = "MaterialId";

                ID_Unit = "FUnitID";

                Entity_Unit = "UnitId";

                ID_ExtAuxUnit = "FExtAuxUnitId";

                Entity_ExtAuxUnit = "ExtAuxUnitId";

                ID_Lot = "FLot";

                Entity_Lot = "Lot";

                ID_AuxProp = "FAuxpropId";

                Entity_AuxProp = "AuxpropId";

                ID_Stock = "FStockId";

                Entity_Stock = "StockId";

                ID_StockLoc = "FStocklocId";

                Entity_StockLoc = "StocklocId";

                ID_Stock2 = "FStockId";

                Entity_Stock2 = "StockId";

                ID_StockLoc2 = "FStocklocId";

                Entity_StockLoc2 = "StocklocId";

                ID_MustQty = "FMustqty";

                Entity_MustQty = "Mustqty";

                ID_Qty = "FRealQty";

                Entity_Qty = "RealQty";

                ID_ExtAuxUnitQty = "FExtAuxUnitQty";

                Entity_ExtAuxUnitQty = "ExtAuxUnitQty";

                ID_ReturnType = "";

                Entity_ReturnType = "";

                ID_ReturnReason = "";

                Entity_ReturnReason = "";

                ID_FeedReason = "";

                Entity_FeedReason = "";

                ID_SALReturnType = "FReturnType";

                Entity_SALReturnType = "ReturnType";

                ID_InStockType = "";

                Entity_InStockType = "";

                ID_OptPlanId = "";

                Entity_OptPlanId = "";

                ID_OptPlanBillNo = "";

                Entity_OptPlanBillNo = "";

                ID_WorkOrderId = "";

                Entity_WorkOrderId = "";

                ID_WorkOrderBillNo = "";

                Entity_WorkOrderBillNo = "";

                ID_ProduceDate = "FProduceDate";

                Entity_ProduceDate = "ProduceDate";

                ID_ExpiryDate = "FExpiryDate";

                Entity_ExpiryDate = "ExpiryDate";
            }


            //盘盈单
            if (formId.Equals(FormConstants.STK_StockCountGain))
            {
                FType = (int)StockOperateTypeEnum.入库;

                FTable = "T_STK_STKCOUNTGAIN";

                Table_Entry = "T_STK_STKCOUNTGAINENTRY";

                ID_BillNo = "FBillNo";

                Entity_BillNo = "BillNo";

                ID_BillTypeId = "FBillTypeID";

                Entity_BillTypeId = "BillTypeID";

                TableName_BillTypeId = "FBILLTYPEID";

                ID_Date = "FDate";

                Entity_Date = "Date";

                ID_Org = "FStockOrgId";

                Entity_Org = "StockOrgId";

                ID_StockOrg = "FStockOrgId";

                Entity_StockOrg = "StockOrgId";

                ID_Entry = "FBillEntry";

                Entity_Entry = "BillEntry";

                ID_Material = "FMaterialId";

                Entity_Material = "MaterialId";

                ID_Unit = "FUnitId";

                Entity_Unit = "UnitId";

                ID_ExtAuxUnit = "FExtAuxUnitId";

                Entity_ExtAuxUnit = "ExtAuxUnitId";

                ID_AuxProp = "FAuxPropId";

                Entity_AuxProp = "AuxPropId";

                ID_Lot = "FLot";

                Entity_Lot = "Lot";

                ID_Stock = "FStockId";

                Entity_Stock = "StockId";

                ID_StockLoc = "FStockLocId";

                Entity_StockLoc = "StockLocId";

                ID_Stock2 = "FStockId";

                Entity_Stock2 = "StockId";

                ID_StockLoc2 = "FStockLocId";

                Entity_StockLoc2 = "StockLocId";

                ID_MustQty = "FAcctQty";

                Entity_MustQty = "AcctQty";

                ID_Qty = "FCountQty";

                Entity_Qty = "CountQty";

                ID_ExtAuxUnitQty = "FExtAuxUnitQty";

                Entity_ExtAuxUnitQty = "ExtAuxUnitQty";

                ID_ReturnType = "";

                Entity_ReturnType = "";

                ID_ReturnReason = "";

                Entity_ReturnReason = "";

                ID_FeedReason = "";

                Entity_FeedReason = "";

                ID_SALReturnType = "";

                Entity_SALReturnType = "";

                ID_InStockType = "";

                Entity_InStockType = "";

                ID_OptPlanId = "";

                Entity_OptPlanId = "";

                ID_OptPlanBillNo = "";

                Entity_OptPlanBillNo = "";

                ID_WorkOrderId = "";

                Entity_WorkOrderId = "";

                ID_WorkOrderBillNo = "";

                Entity_WorkOrderBillNo = "";

                ID_ProduceDate = "FProduceDate";

                Entity_ProduceDate = "ProduceDate";

                ID_ExpiryDate = "FExpiryDate";

                Entity_ExpiryDate = "ExpiryDate";
            }

            //盘亏单
            if (formId.Equals(FormConstants.STK_StockCountLoss))
            {
                FType = (int)StockOperateTypeEnum.出库;

                FTable = "T_STK_STKCOUNTLOSS";

                Table_Entry = "T_STK_STKCOUNTLOSSENTRY";

                ID_BillNo = "FBillNo";

                Entity_BillNo = "BillNo";

                ID_BillTypeId = "FBillTypeID";

                Entity_BillTypeId = "BillTypeID";

                TableName_BillTypeId = "FBILLTYPEID";

                ID_Date = "FDate";

                Entity_Date = "Date";

                ID_Org = "FStockOrgId";

                Entity_Org = "StockOrgId";

                ID_StockOrg = "FStockOrgId";

                Entity_StockOrg = "StockOrgId";

                ID_Entry = "FBillEntry";

                Entity_Entry = "BillEntry";

                ID_Material = "FMaterialId";

                Entity_Material = "MaterialId";

                ID_Unit = "FUnitId";

                Entity_Unit = "UnitId";

                ID_ExtAuxUnit = "";

                Entity_ExtAuxUnit = "";

                ID_Lot = "FLot";

                Entity_Lot = "Lot";

                ID_AuxProp = "FAuxPropId";

                Entity_AuxProp = "AuxPropId";

                ID_Stock = "FStockId";

                Entity_Stock = "StockId";

                ID_StockLoc = "FStockLocId";

                Entity_StockLoc = "StockLocId";

                ID_Stock2 = "FStockId";

                Entity_Stock2 = "StockId";

                ID_StockLoc2 = "FStockLocId";

                Entity_StockLoc2 = "StockLocId";

                ID_MustQty = "FAcctQty";

                Entity_MustQty = "AcctQty";

                ID_Qty = "FCountQty";

                Entity_Qty = "CountQty";

                ID_ExtAuxUnitQty = "FExtAuxUnitQty";

                Entity_ExtAuxUnitQty = "ExtAuxUnitQty";

                ID_ReturnType = "";

                Entity_ReturnType = "";

                ID_ReturnReason = "";

                Entity_ReturnReason = "";

                ID_FeedReason = "";

                Entity_FeedReason = "";

                ID_SALReturnType = "";

                Entity_SALReturnType = "";

                ID_InStockType = "";

                Entity_InStockType = "";

                ID_OptPlanId = "";

                Entity_OptPlanId = "";

                ID_OptPlanBillNo = "";

                Entity_OptPlanBillNo = "";

                ID_WorkOrderId = "";

                Entity_WorkOrderId = "";

                ID_WorkOrderBillNo = "";

                Entity_WorkOrderBillNo = "";

                ID_ProduceDate = "FProduceDate";

                Entity_ProduceDate = "ProduceDate";

                ID_ExpiryDate = "FExpiryDate";

                Entity_ExpiryDate = "ExpiryDate";
            }


            //调拨申请单
            if (formId.Equals(FormConstants.STK_TransferApply))
            {
                FType = (int)StockOperateTypeEnum.调拨;

                FTable = "T_STK_STKTRANSFERAPP";

                Table_Entry = "T_STK_STKTRANSFERAPPENTRY";

                ID_BillNo = "FBillNo";

                Entity_BillNo = "BillNo";

                ID_BillTypeId = "FBillTypeID";

                Entity_BillTypeId = "FBillTypeID";

                TableName_BillTypeId = "FBILLTYPEID";

                ID_Date = "FDate";

                Entity_Date = "FDate";

                ID_Org = "FAPPORGID";

                Entity_Org = "APPORGID";

                ID_StockOrg = "FStockOrgInId";

                Entity_StockOrg = "STOCKORGINID";

                ID_Entry = "FEntity";

                Entity_Entry = "STK_STKTRANSFERAPPENTRY";

                ID_Material = "FMATERIALID";

                Entity_Material = "MATERIALID";

                ID_Unit = "FUNITID";

                Entity_Unit = "UNITID";

                ID_ExtAuxUnit = "FExtAuxUnitId";

                Entity_ExtAuxUnit = "ExtAuxUnitId";

                ID_Lot = "FLot";

                Entity_Lot = "FLot";

                ID_AuxProp = "FAuxPropId";

                Entity_AuxProp = "AuxPropId";

                ID_Stock = "FStockId";

                Entity_Stock = "StockId";

                ID_StockLoc = "FStockLocId";

                Entity_StockLoc = "StockLocId";

                ID_Stock2 = "FStockInId";

                Entity_Stock2 = "StockInId";

                ID_StockLoc2 = "FStockLocInId";

                Entity_StockLoc2 = "StockLocInId";

                ID_MustQty = "FQty";

                Entity_MustQty = "Qty";

                ID_Qty = "FQty";

                Entity_Qty = "Qty";

                ID_ExtAuxUnitQty = "FExtAuxUnitQty";

                Entity_ExtAuxUnitQty = "ExtAuxUnitQty";

                ID_ReturnType = "";

                Entity_ReturnType = "";

                ID_ReturnReason = "";

                Entity_ReturnReason = "";

                ID_FeedReason = "";

                Entity_FeedReason = "";

                ID_SALReturnType = "";

                Entity_SALReturnType = "";

                ID_InStockType = "";

                Entity_InStockType = "";

                ID_OptPlanId = "";

                Entity_OptPlanId = "";

                ID_OptPlanBillNo = "";

                Entity_OptPlanBillNo = "";

                ID_WorkOrderId = "";

                Entity_WorkOrderId = "";

                ID_WorkOrderBillNo = "";

                Entity_WorkOrderBillNo = "";

                ID_ProduceDate = "FProduceDate";

                Entity_ProduceDate = "ProduceDate";

                ID_ExpiryDate = "FExpiryDate";

                Entity_ExpiryDate = "ExpiryDate";
            }

            //直接调拨单
            if (formId.Equals(FormConstants.STK_TransferDirect))
            {
                FType = (int)StockOperateTypeEnum.调拨;

                FTable = "T_STK_STKTRANSFERIN";

                Table_Entry = "T_STK_STKTRANSFERINENTRY";

                ID_BillNo = "FBillNo";

                Entity_BillNo = "BillNo";

                ID_BillTypeId = "FBillTypeID";

                Entity_BillTypeId = "BillTypeID";

                TableName_BillTypeId = "FBILLTYPEID";

                ID_Date = "FDate";

                Entity_Date = "Date";

                ID_Org = "FStockoutOrgId";

                Entity_Org = "StockoutOrgId";

                ID_StockOrg = "FStockOutOrgId";

                Entity_StockOrg = "StockOutOrgId";

                ID_Entry = "FBillEntry";

                Entity_Entry = "TransferDirectEntry";

                ID_Material = "FMaterialId";

                Entity_Material = "MaterialId";

                ID_Unit = "FUnitId";

                Entity_Unit = "UnitId";

                ID_ExtAuxUnit = "FExtAuxUnitId";

                Entity_ExtAuxUnit = "ExtAuxUnitId";

                ID_Lot = "FLot";

                Entity_Lot = "Lot";

                ID_AuxProp = "FAuxPropId";

                Entity_AuxProp = "AuxPropId";

                ID_Stock = "FSrcStockId";

                Entity_Stock = "SrcStockId";

                ID_StockLoc = "FSrcStockLocId";

                Entity_StockLoc = "SrcStockLocId";

                ID_Stock2 = "FDestStockId";

                Entity_Stock2 = "DestStockId";

                ID_StockLoc2 = "FDestStockLocId";

                Entity_StockLoc2 = "DestStockLocId";

                ID_MustQty = "FQty";

                Entity_MustQty = "Qty";

                ID_Qty = "FQty";

                Entity_Qty = "Qty";

                ID_ExtAuxUnitQty = "FExtAuxUnitQty";

                Entity_ExtAuxUnitQty = "ExtAuxUnitQty";

                ID_ReturnType = "";

                Entity_ReturnType = "";

                ID_ReturnReason = "";

                Entity_ReturnReason = "";

                ID_FeedReason = "";

                Entity_FeedReason = "";

                ID_SALReturnType = "";

                Entity_SALReturnType = "";

                ID_InStockType = "";

                Entity_InStockType = "";

                ID_OptPlanId = "";

                Entity_OptPlanId = "";

                ID_OptPlanBillNo = "";

                Entity_OptPlanBillNo = "";

                ID_WorkOrderId = "";

                Entity_WorkOrderId = "";

                ID_WorkOrderBillNo = "";

                Entity_WorkOrderBillNo = "";

                ID_ProduceDate = "FProduceDate";

                Entity_ProduceDate = "ProduceDate";

                ID_ExpiryDate = "FExpiryDate";

                Entity_ExpiryDate = "ExpiryDate";
            }

            //分步式调出单
            if (formId.Equals(FormConstants.STK_TransferOut))
            {
                FType = (int)StockOperateTypeEnum.出库;

                FTable = "T_STK_STKTRANSFEROUT";

                Table_Entry = "T_STK_STKTRANSFEROUTENTRY";

                ID_BillNo = "FBillNo";

                Entity_BillNo = "BillNo";

                ID_BillTypeId = "FBillTypeID";

                Entity_BillTypeId = "BillTypeID";

                TableName_BillTypeId = "FBILLTYPEID";

                ID_Date = "FDate";

                Entity_Date = "Date";

                ID_Org = "FStockOrgID";

                Entity_Org = "StockOrgID";

                ID_StockOrg = "FStockOrgID";

                Entity_StockOrg = "StockOrgID";

                ID_Entry = "FSTKTRSOUTENTRY";

                Entity_Entry = "STK_STKTRANSFEROUTENTRY";

                ID_Material = "FMaterialID";

                Entity_Material = "MaterialID";

                ID_Unit = "FUnitID";

                Entity_Unit = "UnitID";

                ID_ExtAuxUnit = "FExtAuxUnitId";

                Entity_ExtAuxUnit = "ExtAuxUnitId";

                ID_Lot = "FLOT";

                Entity_Lot = "LOT";

                ID_AuxProp = "FAuxPropId";

                Entity_AuxProp = "AuxPropId";

                ID_Stock = "FSrcStockID";

                Entity_Stock = "SrcStockID";

                ID_StockLoc = "FSrcStockLocId";

                Entity_StockLoc = "SrcStockLocId";

                ID_Stock2 = "FDestStockID";

                Entity_Stock2 = "DestStockID";

                ID_StockLoc2 = "FDestStockLocId";

                Entity_StockLoc2 = "DestStockLocId";

                ID_MustQty = "FQty";

                Entity_MustQty = "FQty";

                ID_Qty = "FQty";

                Entity_Qty = "FQty";

                ID_ExtAuxUnitQty = "FExtAuxUnitQty";

                Entity_ExtAuxUnitQty = "ExtAuxUnitQty";

                ID_ReturnType = "";

                Entity_ReturnType = "";

                ID_ReturnReason = "";

                Entity_ReturnReason = "";

                ID_FeedReason = "";

                Entity_FeedReason = "";

                ID_SALReturnType = "";

                Entity_SALReturnType = "";

                ID_InStockType = "";

                Entity_InStockType = "";

                ID_OptPlanId = "";

                Entity_OptPlanId = "";

                ID_OptPlanBillNo = "";

                Entity_OptPlanBillNo = "";

                ID_WorkOrderId = "";

                Entity_WorkOrderId = "";

                ID_WorkOrderBillNo = "";

                Entity_WorkOrderBillNo = "";

                ID_ProduceDate = "FProduceDate";

                Entity_ProduceDate = "ProduceDate";

                ID_ExpiryDate = "FEXPIRYDATE";

                Entity_ExpiryDate = "EXPIRYDATE";
            }

            //分步式调入单
            if (formId.Equals(FormConstants.STK_TransferIn))
            {
                FType = (int)StockOperateTypeEnum.入库;

                FTable = "T_STK_STKTRANSFERIN";

                Table_Entry = "T_STK_STKTRANSFERINENTRY";

                ID_BillNo = "FBillNo";

                Entity_BillNo = "BillNo";

                ID_BillTypeId = "FBillTypeID";

                Entity_BillTypeId = "BillTypeID";

                TableName_BillTypeId = "FBILLTYPEID";

                ID_Date = "FDate";

                Entity_Date = "Date";

                ID_Org = "FStockOrgID";

                Entity_Org = "StockOrgID";

                ID_StockOrg = "FStockOrgID";

                Entity_StockOrg = "StockOrgID";

                ID_Entry = "FSTKTRSINENTRY";

                Entity_Entry = "STK_STKTRANSFERINENTRY";

                ID_Material = "FMaterialID";

                Entity_Material = "MaterialID";

                ID_Unit = "FUnitID";

                Entity_Unit = "UnitID";

                ID_ExtAuxUnit = "FExtAuxUnitId";

                Entity_ExtAuxUnit = "ExtAuxUnitId";

                ID_Lot = "FDestLot";

                Entity_Lot = "DestLot";

                ID_AuxProp = "FAuxPropId";

                Entity_AuxProp = "AuxPropId";

                ID_Stock = "FSrcStockID";

                Entity_Stock = "SrcStockID";

                ID_StockLoc = "FSRCStockLocId";

                Entity_StockLoc = "SRCStockLocId";

                ID_Stock2 = "FDestStockID";

                Entity_Stock2 = "DestStockID";

                ID_StockLoc2 = "FDestStockLocId";

                Entity_StockLoc2 = "DestStockLocId";

                ID_MustQty = "FPlanTransferQty";

                Entity_MustQty = "PlanTransferQty";

                ID_Qty = "FQty";

                Entity_Qty = "FQty";

                ID_ExtAuxUnitQty = "FExtAuxUnitQty";

                Entity_ExtAuxUnitQty = "ExtAuxUnitQty";

                ID_ReturnType = "";

                Entity_ReturnType = "";

                ID_ReturnReason = "";

                Entity_ReturnReason = "";

                ID_FeedReason = "";

                Entity_FeedReason = "";

                ID_SALReturnType = "";

                Entity_SALReturnType = "";

                ID_InStockType = "";

                Entity_InStockType = "";

                ID_OptPlanId = "";

                Entity_OptPlanId = "";

                ID_OptPlanBillNo = "";

                Entity_OptPlanBillNo = "";

                ID_WorkOrderId = "";

                Entity_WorkOrderId = "";

                ID_WorkOrderBillNo = "";

                Entity_WorkOrderBillNo = "";

                ID_ProduceDate = "FProduceDate";

                Entity_ProduceDate = "ProduceDate";

                ID_ExpiryDate = "FEXPIRYDATE";

                Entity_ExpiryDate = "EXPIRYDATE";
            }


            //受托加工材料收料单
            if (formId.Equals(FormConstants.STK_OEMReceive))
            {
                FType = (int)StockOperateTypeEnum.入库;

                FTable = "T_STK_OEMRECEIVE";

                Table_Entry = "T_STK_OEMRECEIVEENTRY";

                ID_BillNo = "FBillNo";

                Entity_BillNo = "BillNo";

                ID_BillTypeId = "FBillTypeID";

                Entity_BillTypeId = "BillTypeID";

                TableName_BillTypeId = "FBILLTYPEID";

                ID_Date = "";

                Entity_Date = "";

                ID_Org = "";

                Entity_Org = "";

                ID_StockOrg = "";

                Entity_StockOrg = "";

                ID_Entry = "";

                Entity_Entry = "";

                ID_Material = "";

                Entity_Material = "";

                ID_Unit = "";

                Entity_Unit = "";

                ID_ExtAuxUnit = "";

                Entity_ExtAuxUnit = "";

                ID_AuxProp = "";

                Entity_AuxProp = "";

                ID_Lot = "";

                Entity_Lot = "";

                ID_Stock = "";

                Entity_Stock = "";

                ID_StockLoc = "";

                Entity_StockLoc = "";

                ID_Stock2 = "";

                Entity_Stock2 = "";

                ID_StockLoc2 = "";

                Entity_StockLoc2 = "";

                ID_MustQty = "";

                Entity_MustQty = "";

                ID_Qty = "";

                Entity_Qty = "";

                ID_ExtAuxUnitQty = "";

                Entity_ExtAuxUnitQty = "";

                ID_ReturnType = "";

                Entity_ReturnType = "";

                ID_ReturnReason = "";

                Entity_ReturnReason = "";

                ID_FeedReason = "";

                Entity_FeedReason = "";

                ID_SALReturnType = "";

                Entity_SALReturnType = "";

                ID_InStockType = "";

                Entity_InStockType = "";

                ID_OptPlanId = "";

                Entity_OptPlanId = "";

                ID_OptPlanBillNo = "";

                Entity_OptPlanBillNo = "";

                ID_WorkOrderId = "";

                Entity_WorkOrderId = "";

                ID_WorkOrderBillNo = "";

                Entity_WorkOrderBillNo = "";

                ID_ProduceDate = "FProduceDate";

                Entity_ProduceDate = "ProduceDate";

                ID_ExpiryDate = "FExpiryDate";

                Entity_ExpiryDate = "ExpiryDate";
            }

            //受托加工材料入库单
            if (formId.Equals(FormConstants.STK_OEMInStock))
            {
                FType = (int)StockOperateTypeEnum.入库;

                FTable = "T_STK_OEMINSTOCK";

                Table_Entry = "T_STK_OEMINSTOCKENTRY";

                ID_BillNo = "FBillNo";

                Entity_BillNo = "BillNo";

                ID_BillTypeId = "FBillTypeID";

                Entity_BillTypeId = "BillTypeID";

                TableName_BillTypeId = "FBILLTYPEID";

                ID_Date = "FDate";

                Entity_Date = "Date";

                ID_Org = "FStockOrgId";

                Entity_Org = "StockOrgId";

                ID_StockOrg = "FStockOrgId";

                Entity_StockOrg = "StockOrgId";

                ID_Entry = "FBillEntry";

                Entity_Entry = "OEMInStockEntry";

                ID_Material = "FMaterialId";

                Entity_Material = "MaterialId";

                ID_Unit = "FBaseUnitId";

                Entity_Unit = "BaseUnitId";

                ID_ExtAuxUnit = "FExtAuxUnitId";

                Entity_ExtAuxUnit = "ExtAuxUnitId";

                ID_Lot = "FLot";

                Entity_Lot = "Lot";

                ID_AuxProp = "FAuxPropId";

                Entity_AuxProp = "AuxPropId";

                ID_Stock = "FStockId";

                Entity_Stock = "StockId";

                ID_StockLoc = "FStockLocId";

                Entity_StockLoc = "StockLocId";

                ID_Stock2 = "FStockId";

                Entity_Stock2 = "StockId";

                ID_StockLoc2 = "FStockLocId";

                Entity_StockLoc2 = "StockLocId";

                ID_MustQty = "";

                Entity_MustQty = "";

                ID_Qty = "FQty";

                Entity_Qty = "Qty";

                ID_ExtAuxUnitQty = "FExtAuxUnitQty";

                Entity_ExtAuxUnitQty = "ExtAuxUnitQty";

                ID_ReturnType = "";

                Entity_ReturnType = "";

                ID_ReturnReason = "";

                Entity_ReturnReason = "";

                ID_FeedReason = "";

                Entity_FeedReason = "";

                ID_SALReturnType = "";

                Entity_SALReturnType = "";

                ID_InStockType = "";

                Entity_InStockType = "";

                ID_OptPlanId = "";

                Entity_OptPlanId = "";

                ID_OptPlanBillNo = "";

                Entity_OptPlanBillNo = "";

                ID_WorkOrderId = "";

                Entity_WorkOrderId = "";

                ID_WorkOrderBillNo = "";

                Entity_WorkOrderBillNo = "";

                ID_ProduceDate = "FProduceDate";

                Entity_ProduceDate = "ProduceDate";

                ID_ExpiryDate = "FExpiryDate";

                Entity_ExpiryDate = "ExpiryDate";
            }


            //委外用料清单
            if (formId.Equals(FormConstants.SUB_PPBOM))
            {
                FType = (int)StockOperateTypeEnum.出库;

                FTable = "T_SUB_PPBOM";

                Table_Entry = "T_SUB_PPBOMENTRY";

                ID_BillNo = "FBillNo";

                Entity_BillNo = "BillNo";

                ID_BillTypeId = "null";

                Entity_BillTypeId = "null";

                TableName_BillTypeId = "null";

                ID_Date = "";

                Entity_Date = "";

                ID_Org = "FSubOrgId";

                Entity_Org = "SubOrgId";

                ID_StockOrg = "FSupplyOrg";

                Entity_StockOrg = "SupplyOrg";

                ID_Entry = "FEntity";

                Entity_Entry = "PPBomEntry";

                ID_Material = "FMaterialID2";

                Entity_Material = "MaterialID";

                ID_Unit = "FUnitID2";

                Entity_Unit = "UnitID";

                ID_ExtAuxUnit = "";

                Entity_ExtAuxUnit = "";

                ID_Lot = "FLot";

                Entity_Lot = "Lot";

                ID_AuxProp = "FAuxPropID";

                Entity_AuxProp = "AuxPropID";

                ID_Stock = "FStockID";

                Entity_Stock = "StockID";

                ID_StockLoc = "FStockLOCID";

                Entity_StockLoc = "StockLocID";

                ID_Stock2 = "";

                Entity_Stock2 = "";

                ID_StockLoc2 = "";

                Entity_StockLoc2 = "";

                ID_MustQty = "FNeedQty2";

                Entity_MustQty = "NeedQty";

                ID_Qty = "FMustQty";

                Entity_Qty = "MustQty";

                ID_ExtAuxUnitQty = "";

                Entity_ExtAuxUnitQty = "";

                ID_ReturnType = "";

                Entity_ReturnType = "";

                ID_ReturnReason = "";

                Entity_ReturnReason = "";

                ID_FeedReason = "";

                Entity_FeedReason = "";

                ID_SALReturnType = "";

                Entity_SALReturnType = "";

                ID_InStockType = "";

                Entity_InStockType = "";

                ID_OptPlanId = "";

                Entity_OptPlanId = "";

                ID_OptPlanBillNo = "";

                Entity_OptPlanBillNo = "";

                ID_WorkOrderId = "";

                Entity_WorkOrderId = "";

                ID_WorkOrderBillNo = "";

                Entity_WorkOrderBillNo = "";

                ID_ProduceDate = "";

                Entity_ProduceDate = "";

                ID_ExpiryDate = "";

                Entity_ExpiryDate = "";
            }

            //委外领料单
            if (formId.Equals(FormConstants.SUB_PickMtrl))
            {
                FType = (int)StockOperateTypeEnum.出库;

                FTable = "T_SUB_PICKMTRL";

                Table_Entry = "T_SUB_PICKMTRLDATA";

                ID_BillNo = "FBillNo";

                Entity_BillNo = "BillNo";

                ID_BillTypeId = "FBillType";

                Entity_BillTypeId = "BillType";

                TableName_BillTypeId = "FBILLTYPE";

                ID_Date = "FDate";

                Entity_Date = "Date";

                ID_Org = "FSubOrgId";

                Entity_Org = "SubOrgId";

                ID_StockOrg = "FStockOrgId";

                Entity_StockOrg = "StockOrgId";

                ID_Entry = "FEntity";

                Entity_Entry = "Entity";

                ID_Material = "FMaterialId";

                Entity_Material = "MaterialId";

                ID_Unit = "FUnitID";

                Entity_Unit = "UnitID";

                ID_ExtAuxUnit = "FSecUnitId";

                Entity_ExtAuxUnit = "SecUnitId";

                ID_Lot = "FLot";

                Entity_Lot = "Lot";

                ID_AuxProp = "FAuxPropId";

                Entity_AuxProp = "AuxPropId";

                ID_Stock = "FStockId";

                Entity_Stock = "StockID";

                ID_StockLoc = "FStockLocId";

                Entity_StockLoc = "StockLocID";

                ID_Stock2 = "FStockId";

                Entity_Stock2 = "StockID";

                ID_StockLoc2 = "FStockLocId";

                Entity_StockLoc2 = "StockLocID";

                ID_MustQty = "FAppQty";

                Entity_MustQty = "AppQty";

                ID_Qty = "FActualQty";

                Entity_Qty = "ActualQty";

                ID_ExtAuxUnitQty = "FSecActualQty";

                Entity_ExtAuxUnitQty = "SecActualQty";

                ID_ReturnType = "";

                Entity_ReturnType = "";

                ID_ReturnReason = "";

                Entity_ReturnReason = "";

                ID_FeedReason = "";

                Entity_FeedReason = "";

                ID_SALReturnType = "";

                Entity_SALReturnType = "";

                ID_InStockType = "";

                Entity_InStockType = "";

                ID_OptPlanId = "";

                Entity_OptPlanId = "";

                ID_OptPlanBillNo = "";

                Entity_OptPlanBillNo = "";

                ID_WorkOrderId = "";

                Entity_WorkOrderId = "";

                ID_WorkOrderBillNo = "";

                Entity_WorkOrderBillNo = "";

                ID_ProduceDate = "FProduceDate";

                Entity_ProduceDate = "ProduceDate";

                ID_ExpiryDate = "FExpiryDate";

                Entity_ExpiryDate = "ExpiryDate";
            }

            //委外补料单
            if (formId.Equals(FormConstants.SUB_FeedMtrl))
            {
                FType = (int)StockOperateTypeEnum.出库;

                FTable = "T_SUB_FEEDMTRL";

                Table_Entry = "T_SUB_FEEDMTRLENTRY";

                ID_BillNo = "FBillNo";

                Entity_BillNo = "BillNo";

                ID_BillTypeId = "FBillType";

                Entity_BillTypeId = "BillType";

                TableName_BillTypeId = "FBILLTYPE";

                ID_Date = "FDate";

                Entity_Date = "Date";

                ID_Org = "FSubOrgId";

                Entity_Org = "SubOrgId";

                ID_StockOrg = "FStockOrgId";

                Entity_StockOrg = "StockOrgId";

                ID_Entry = "FEntity";

                Entity_Entry = "Entity";

                ID_Material = "FMaterialId";

                Entity_Material = "MaterialId";

                ID_Unit = "FUnitID";

                Entity_Unit = "UnitID";

                ID_ExtAuxUnit = "FSecUnitId";

                Entity_ExtAuxUnit = "SecUnitId";

                ID_Lot = "FLot";

                Entity_Lot = "Lot";

                ID_AuxProp = "FAuxPropId";

                Entity_AuxProp = "AuxPropId";

                ID_Stock = "FStockId";

                Entity_Stock = "StockId";

                ID_StockLoc = "FStockLocId";

                Entity_StockLoc = "StockLocId";

                ID_Stock2 = "FStockId";

                Entity_Stock2 = "StockId";

                ID_StockLoc2 = "FStockLocId";

                Entity_StockLoc2 = "StockLocId";

                ID_MustQty = "FAPPQty";

                Entity_MustQty = "APPQty";

                ID_Qty = "FActualQty";

                Entity_Qty = "ActualQty";

                ID_ExtAuxUnitQty = "FSecActualQty";

                Entity_ExtAuxUnitQty = "SecActualQty";

                ID_ReturnType = "";

                Entity_ReturnType = "";

                ID_ReturnReason = "";

                Entity_ReturnReason = "";

                ID_FeedReason = "FFeedReasonId";

                Entity_FeedReason = "FeedReasonId";

                ID_SALReturnType = "";

                Entity_SALReturnType = "";

                ID_InStockType = "";

                Entity_InStockType = "";

                ID_OptPlanId = "";

                Entity_OptPlanId = "";

                ID_OptPlanBillNo = "";

                Entity_OptPlanBillNo = "";

                ID_WorkOrderId = "";

                Entity_WorkOrderId = "";

                ID_WorkOrderBillNo = "";

                Entity_WorkOrderBillNo = "";

                ID_ProduceDate = "FProduceDate";

                Entity_ProduceDate = "ProduceDate";

                ID_ExpiryDate = "FExpiryDate";

                Entity_ExpiryDate = "ExpiryDate";
            }

            //委外退料单
            if (formId.Equals(FormConstants.SUB_ReturnMtrl))
            {
                FType = (int)StockOperateTypeEnum.入库;

                FTable = "T_SUB_RETURNMTRL";

                Table_Entry = "T_SUB_RETURNMTRLENTRY";

                ID_BillNo = "FBillNo";

                Entity_BillNo = "BillNo";

                ID_BillTypeId = "FBillType";

                Entity_BillTypeId = "BillType";

                TableName_BillTypeId = "FBILLTYPE";

                ID_Date = "FDate";

                Entity_Date = "Date";

                ID_Org = "FStockOrgId";

                Entity_Org = "StockOrgId";

                ID_StockOrg = "FStockOrgId";

                Entity_StockOrg = "StockOrgId";

                ID_Entry = "FEntity";

                Entity_Entry = "Entity";

                ID_Material = "FMaterialId";

                Entity_Material = "MaterialId";

                ID_Unit = "FUnitID";

                Entity_Unit = "UnitID";

                ID_ExtAuxUnit = "FSecUnitId";

                Entity_ExtAuxUnit = "SecUnitId";

                ID_Lot = "FLot";

                Entity_Lot = "Lot";

                ID_AuxProp = "FAuxPropId";

                Entity_AuxProp = "AuxPropId";

                ID_Stock = "FStockId";

                Entity_Stock = "StockId2";

                ID_StockLoc = "FStockLocId";

                Entity_StockLoc = "StockLocId";

                ID_Stock2 = "FStockId";

                Entity_Stock2 = "StockId2";

                ID_StockLoc2 = "FStocklocId";

                Entity_StockLoc2 = "StocklocId";

                ID_MustQty = "FAPPQty";

                Entity_MustQty = "APPQty";

                ID_Qty = "FQty";

                Entity_Qty = "Qty";

                ID_ExtAuxUnitQty = "FSecStockQty";

                Entity_ExtAuxUnitQty = "SecStockQty";

                ID_ReturnType = "FReturnType";

                Entity_ReturnType = "ReturnType";

                ID_ReturnReason = "FReturnReason";

                Entity_ReturnReason = "ReturnReason";

                ID_FeedReason = "";

                Entity_FeedReason = "";

                ID_SALReturnType = "";

                Entity_SALReturnType = "";

                ID_InStockType = "";

                Entity_InStockType = "";

                ID_OptPlanId = "";

                Entity_OptPlanId = "";

                ID_OptPlanBillNo = "";

                Entity_OptPlanBillNo = "";

                ID_WorkOrderId = "";

                Entity_WorkOrderId = "";

                ID_WorkOrderBillNo = "";

                Entity_WorkOrderBillNo = "";

                ID_ProduceDate = "FProduceDate";

                Entity_ProduceDate = "ProduceDate";

                ID_ExpiryDate = "FExpiryDate";

                Entity_ExpiryDate = "ExpiryDate";
            }
        }
    }
}