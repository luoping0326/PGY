using System;

namespace Zd.WMS.PGY.Core
{
    /// <summary>
    /// 表单常量
    /// </summary>
    public class FormConstants
    {
        #region BOS
        //====================================================================================================

        #region 基础管理

        /// <summary>
        /// BOS->系统架构->用户
        /// </summary>
        public readonly static string BOS_User = "BOS_User";

        /// <summary>
        /// BOS->安全管理->用户
        /// </summary>
        public readonly static string SEC_User = "SEC_User";

        /// <summary>
        /// 组织机构
        /// </summary>
        public readonly static string ORG_Organizations = "ORG_Organizations";

        /// <summary>
        /// 组织管理->基础资料->组织机构（BOS）
        /// </summary>
        public readonly static string ORG_Organizations_ERP = "ORG_Organizations_ERP";

        /// <summary>
        /// 基础管理->基础资料->部门（BOS）
        /// </summary>
        public readonly static string BD_Department = "BD_Department";

        /// <summary>
        /// 基础管理->基础资料->计量单位组
        /// </summary>
        public readonly static string BD_UnitGroup = "BD_UNITGROUP";

        /// <summary>
        /// 基础管理->基础资料->计量单位（BOS）
        /// </summary>
        public readonly static string BD_UNIT = "BD_UNIT";

        /// <summary>
        /// 基础管理->基础资料->物料（BOS）
        /// </summary>
        public readonly static string BD_Material = "BD_Material";


        /// <summary>
        /// 基础管理->基础资料->销售组（BOS）
        /// </summary>
        public readonly static string BD_SaleGroup = "BD_SaleGroup";

        /// <summary>
        /// 基础管理->基础资料->岗位信息（BOS）
        /// </summary>
        public readonly static string HR_ORG_HRPOST = "HR_ORG_HRPOST";

        /// <summary>
        /// 基础管理->基础资料->员工（BOS）
        /// </summary>
        public readonly static string BD_Empinfo = "BD_Empinfo";

        /// <summary>
        /// 基础管理->基础资料->员工任岗信息（BOS）
        /// </summary>
        public readonly static string BD_NewStaff = "BD_NEWSTAFF";

        /// <summary>
        /// 基础管理->基础资料->业务员（BOS）
        /// </summary>
        public readonly static string BD_Operator = "BD_OPERATOR";


        /// <summary>
        /// 基础管理->基础资料->供应商（BOS）
        /// </summary>
        public readonly static string BD_Supplier = "BD_Supplier";

        /// <summary>
        /// 基础管理->基础资料->客户（BOS）
        /// </summary>
        public readonly static string BD_Customer = "BD_Customer";


        /// <summary>
        /// 基础管理->基础资料->仓库（BOS）
        /// </summary>
        public readonly static string BD_Stock = "BD_STOCK";

        /// <summary>
        /// 基础管理->基础资料->仓位值（BOS）
        /// </summary>
        public readonly static string BD_StockLocVal = "BD_STOCKLOCVAL";

        /// <summary>
        /// 基础管理->基础资料->库存属性（BOS）
        /// </summary>
        public readonly static string BD_InvPty = "BD_InvPty";

        /// <summary>
        /// 基础管理->基础资料->存货类别（BOS）
        /// </summary>
        public readonly static string BD_MaterialCategory = "BD_MATERIALCATEGORY";

        //====================================================================================================
        #endregion

        #region 应用框架

        /// <summary>
        /// 应用框架->基础资料->辅助资料类别（BOS）
        /// </summary>
        public readonly static string BOS_ASSISTANTDATA = "BOS_ASSISTANTDATA";

        /// <summary>
        /// 应用框架->基础资料->辅助资料（BOS）
        /// </summary>
        public readonly static string BOS_ASSISTANTDATA_DETAIL = "BOS_ASSISTANTDATA_DETAIL";

        /// <summary>
        /// 应用框架->基础资料->辅助资料选择（BOS）
        /// </summary>
        public readonly static string BOS_ASSISTANTDATA_SELECT = "BOS_ASSISTANTDATA_SELECT";

        /// <summary>
        /// 应用框架->弹性域->辅助属性（BOS）
        /// </summary>
        public readonly static string BD_FLEXAUXPROPERTY = "BD_FLEXAUXPROPERTY";

        /// <summary>
        /// 应用框架->弹性域->辅助属性维度数据（BOS）
        /// </summary>
        public readonly static string BD_FLEXSITEMDETAILV = "BD_FLEXSITEMDETAILV";

        /// <summary>
        /// BOS->应用框架->文件下载
        /// </summary>
        public readonly static string BOS_FileDownLoad = "BOS_FileDownLoad";

        /// <summary>
        /// BOS->应用框架->值集资料选择
        /// </summary>
        public readonly static string BOS_FLEXVALUE_SELECT = "BOS_FLEXVALUE_SELECT";

        //====================================================================================================
        #endregion

        #region 生产制造

        /// <summary>
        /// 生产制造->工程数据->班次（BOS）
        /// </summary>
        public readonly static string ENG_ShiftSlice = "ENG_SHIFTSLICE";

        /// <summary>
        /// 生产制造->工程数据->工作中心（BOS）
        /// </summary>
        public readonly static string ENG_WorkCenter = "ENG_WorkCenter";

        /// <summary>
        /// 生产制造->工程数据->设备（BOS）
        /// </summary>
        public readonly static string ENG_Equipment = "ENG_Equipment";

        /// <summary>
        /// 生产制造->工程数据->设备类别（BOS）
        /// </summary>
        public readonly static string ENG_EqumCategory = "ENG_EqumCategory";

        /// <summary>
        /// 生产制造->工程数据->资源（BOS）
        /// </summary>
        public readonly static string ENG_Resource = "ENG_Resource";

        /// <summary>
        /// 生产制造->工程数据->工艺路线（BOS）
        /// </summary>
        public readonly static string ENG_Route = "ENG_Route";

        /// <summary>
        /// 生产制造->工程数据->作业（BOS）
        /// </summary>
        public readonly static string ENG_Process = "ENG_Process";

        /// <summary>
        /// 生产制造->工程数据->物料清单（BOS）
        /// </summary>
        public readonly static string ENG_BOM = "ENG_BOM";


        /// <summary>
        /// 生产制造->生产管理->班组（BOS）
        /// </summary>
        public readonly static string PRD_ShiftGroup = "PRD_ShiftGroup";

        /// <summary>
        /// 生产制造->生产管理->生产订单（BOS）
        /// </summary>
        public readonly static string PRD_MO = "PRD_MO";

        /// <summary>
        /// 生产制造->生产管理->生产用料清单（BOS）
        /// </summary>
        public readonly static string PRD_PPBOM = "PRD_PPBOM";

        /// <summary>
        /// 生产制造->车间管理->工序计划（BOS）
        /// </summary>
        public readonly static string SFC_OperationPlanning = "SFC_OperationPlanning";

        /// <summary>
        /// 生产制造->车间管理->工序汇报（BOS）
        /// </summary>
        public readonly static string SFC_OperationReport = "SFC_OperationReport";

        /// <summary>
        /// 生产制造->车间管理->工序转移单（BOS）
        /// </summary>
        public readonly static string SFC_OperationTransfer = "SFC_OperationTransfer";

        /// <summary>
        /// 生产制造->车间管理->工序汇报用户参数（BOS）
        /// </summary>
        public readonly static string SFC_OptRpt_Param = "SFC_OptRpt_Param";

        /// <summary>
        /// 生产制造->生产管理->生产汇报单（BOS）
        /// </summary>
        public readonly static string PRD_MORPT = "PRD_MORPT";

        /// <summary>
        /// 生产制造->生产管理->生产入库单
        /// </summary>
        public readonly static string PRD_InStock = "PRD_INSTOCK";

        /// <summary>
        /// 生产制造->生产管理->生产领料单
        /// </summary>
        public readonly static string PRD_PickMtrl = "PRD_PickMtrl";

        /// <summary>
        /// 生产制造->生产管理->生产补料单
        /// </summary>
        public readonly static string PRD_FeedMtrl = "PRD_FeedMtrl";

        /// <summary>
        /// 生产制造->生产管理->生产退料单
        /// </summary>
        public readonly static string PRD_ReturnMtrl = "PRD_ReturnMtrl";


        /// <summary>
        /// 生产制造->委外管理->委外订单
        /// </summary>
        public readonly static string SUB_SUBREQORDER = "SUB_SUBREQORDER";

        /// <summary>
        /// 生产制造->委外管理->委外用料清单
        /// </summary>
        public readonly static string SUB_PPBOM = "SUB_PPBOM";

        /// <summary>
        /// 生产制造->生产管理->委外领料单
        /// </summary>
        public readonly static string SUB_PickMtrl = "SUB_PickMtrl";

        /// <summary>
        /// 生产制造->委外管理->委外补料单
        /// </summary>
        public readonly static string SUB_FeedMtrl = "SUB_FEEDMTRL";

        /// <summary>
        /// 生产制造->委外管理->委外退料单
        /// </summary>
        public readonly static string SUB_ReturnMtrl = "SUB_RETURNMTRL";

        //====================================================================================================
        #endregion

        #region 供应链

        /// <summary>
        /// 供应链->销售管理->预计可发量检查明细
        /// </summary>
        public readonly static string SAL_ExpectQtyCheckDetail = "Sal_ExpectQtyCheckDetail";
        /// <summary>
        /// 供应链->条码管理->条码主档（BOS）
        /// </summary>
        public readonly static string BD_BarCodeMainFile = "BD_BarCodeMainFile";
        /// <summary>
        /// 拆装箱记录
        /// </summary>
        public readonly static string UN_Packaging = "UN_Packaging";
        /// <summary>
        /// 供应链->采购管理->采购申请单
        /// </summary>
        public readonly static string PUR_Requisition = "PUR_Requisition";

        /// <summary>
        /// 供应链->采购管理->采购订单
        /// </summary>
        public readonly static string PUR_PurchaseOrder = "PUR_PurchaseOrder";

        /// <summary>
        /// 供应链->采购管理->收料通知单
        /// </summary>
        public readonly static string PUR_ReceiveBill = "PUR_ReceiveBill";

        /// <summary>
        /// 供应链->采购管理->采购入库单
        /// </summary>
        public readonly static string STK_InStock = "STK_InStock";

        /// <summary>
        /// 供应链->采购管理->退料申请单
        /// </summary>
        public readonly static string PUR_MRAPP = "PUR_MRAPP";

        /// <summary>
        /// 供应链->采购管理->采购退料单
        /// </summary>
        public readonly static string PUR_MRB = "PUR_MRB";


        /// <summary>
        /// 供应链--销售管理--销售订单
        /// </summary>
        public readonly static string SAL_SaleOrder = "SAL_SaleOrder";

        /// <summary>
        /// 供应链->销售管理->发货通知单
        /// </summary>
        public readonly static string SAL_DelveryNotice = "SAL_DELIVERYNOTICE";

        /// <summary>
        /// 供应链->销售管理->销售出库单
        /// </summary>
        public readonly static string SAL_OutStock = "SAL_OUTSTOCK";

        /// <summary>
        /// 供应链--销售管理--退货通知单
        /// </summary>
        public readonly static string SAL_ReturnNotice = "SAL_RETURNNOTICE";

        /// <summary>
        /// 供应链--销售管理--销售退货单
        /// </summary>
        public readonly static string SAL_ReturnStock = "SAL_RETURNSTOCK";


        /// <summary>
        /// 供应链->库存管理->受托加工材料收料单
        /// </summary>
        public readonly static string STK_OEMReceive = "STK_OEMReceive";

        /// <summary>
        /// 供应链->库存管理->受托加工材料入库单
        /// </summary>
        public readonly static string STK_OEMInStock = "STK_OEMInStock";


        /// <summary>
        /// 供应链->库存管理->出库申请单
        /// </summary>
        public readonly static string STK_OutStockApply = "STK_OutStockApply";

        /// <summary>
        /// 供应链->库存管理->简单生产入库单
        /// </summary>
        public readonly static string SP_InStock = "SP_InStock";

        /// <summary>
        /// 供应链->库存管理->简单生产领料单
        /// </summary>
        public readonly static string SP_PickMtrl = "SP_PickMtrl";

        /// <summary>
        /// 供应链->库存管理->调拨生清单
        /// </summary>
        public readonly static string STK_TransferApply = "STK_TRANSFERAPPLY";

        /// <summary>
        /// 供应链->库存管理->直接调拨单
        /// </summary>
        public readonly static string STK_TransferDirect = "STK_TransferDirect";

        /// <summary>
        /// 供应链--库存管理--分布式调出单
        /// </summary>
        public readonly static string STK_TransferOut = "STK_TRANSFEROUT";

        /// <summary>
        /// 供应链--库存管理--分布式调入单
        /// </summary>
        public readonly static string STK_TransferIn = "STK_TRANSFERIN";

        /// <summary>
        /// 供应链->库存管理->其他入库单
        /// </summary>
        public readonly static string STK_MisCellaneous = "STK_MISCELLANEOUS";

        /// <summary>
        /// 供应链->库存管理->其他出库单
        /// </summary>
        public readonly static string STK_MisDelivery = "STK_MisDelivery";


        /// <summary>
        /// 供应链->库存管理->批号主档
        /// </summary>
        public readonly static string BD_BatchMainFile = "BD_BatchMainFile";

        /// <summary>
        /// 供应链->库存管理->批号属性来源
        /// </summary>
        public readonly static string BD_LotItemSource = "BD_LotItemSource";

        /// <summary>
        /// 供应链->库存管理->批号属性格式
        /// </summary>
        public readonly static string BD_LotItemFormat = "BD_LotItemFormat";

        /// <summary>
        /// 供应链->库存管理->批号/序列号属性
        /// </summary>
        public readonly static string BD_LotCodeItem = "BD_LotCodeItem";

        /// <summary>
        /// 供应链->库存管理->批号/序列号编码规则
        /// </summary>
        public readonly static string BD_LotCodeRule = "BD_LotCodeRule";

        /// <summary>
        /// 供应链->库存管理->即时库存（BOS）
        /// </summary>
        public readonly static string STK_Inventory = "STK_Inventory";

        /// <summary>
        /// 供应链->库存管理->库存检查结果
        /// </summary>
        public readonly static string STK_InvCheckResult = "STK_InvCheckResult";

        /// <summary>
        /// 供应链->库存管理->物料收发明细表
        /// </summary>
        public readonly static string STK_StockDetailRpt = "STK_StockDetailRpt";

        /// <summary>
        /// 供应链->库存管理->物料收发明细表过滤
        /// </summary>
        public readonly static string STK_StockDetailFilter = "STK_StockDetailFilter";


        /// <summary>
        /// 供应链--库存管理--物料盘点作业
        /// </summary>
        public readonly static string STK_StockCountInput = "STK_StockCountInput";

        /// <summary>
        /// 供应链->库存管理->盘盈单
        /// </summary>
        public readonly static string STK_StockCountGain = "STK_StockCountGain";

        /// <summary>
        /// 供应链->库存管理->盘亏单
        /// </summary>
        public readonly static string STK_StockCountLoss = "STK_StockCountLoss";

        //====================================================================================================
        #endregion

        #region 质量管理

        /// <summary>
        /// 检验单
        /// </summary>
        public readonly static string QM_InspectBill = "QM_InspectBill";

        #endregion

        //====================================================================================================
        #endregion

        #region WMS
        /// <summary>
        /// 条码
        /// </summary>
        public readonly static string WMS_Barcode = "QPAF_WMS_Barcode";

        /// <summary>
        /// 采购入库记录
        /// </summary>
        public readonly static string WMS_STKInStock = "QPAF_WMS_STKInStock";

        /// <summary>
        /// 单据状态配置
        /// </summary>
        public readonly static string WMS_BillStatusConfig = "QPAF_WMS_BillStatusConfig";

        /// <summary>
        /// 拣货通知
        /// </summary>
        public readonly static string WMS_PickNotice = "QPAF_WMS_PickNotice";

        /// <summary>
        /// 收料通知单创建条码
        /// </summary>
        public readonly static string WMS_ReceiveCreateBarcode = "QPAF_WMS_ReceiveCreateBarcode";

        /// <summary>
        /// 生产领料记录
        /// </summary>
        public readonly static string WMS_PRDPickMtrl = "QPAF_WMS_PRDPickMtrl";

        /// <summary>
        /// 生产补料记录
        /// </summary>
        public readonly static string WMS_PRDFeedMtrlRecord = "QPAF_WMS_PRDFeedMtrlRecord";

        /// <summary>
        /// 生产退料记录
        /// </summary>
        public readonly static string WMS_PRDReturnMtrlRecord = "QPAF_WMS_PRDReturnMtrlRecord";

        /// <summary>
        /// 委外领料记录
        /// </summary>
        public readonly static string WMS_SUBPickMtrlRecord = "QPAF_WMS_SUBPickMtrlRecord";

        /// <summary>
        /// 委外补料记录
        /// </summary>
        public readonly static string WMS_SUBFeedMtrlRecord = "QPAF_WMS_SUBFeedMtrlRecord";

        /// <summary>
        /// 委外退料记录
        /// </summary>
        public readonly static string WMS_SUBReturnMtrlRecord = "QPAF_WMS_SUBReturnMtrlRecord";

        /// <summary>
        /// 物料盘点记录
        /// </summary>
        public readonly static string WMS_InventoryCheck = "QPAF_WMS_InventoryCheck";

        /// <summary>
        /// 采购退料记录
        /// </summary>
        public readonly static string WMS_PURMRBRecord = "QPAF_WMS_PURMRB";

        /// <summary>
        /// 生产退料申请
        /// </summary>
        public readonly static string WMS_PRDReturnApp = "QPAF_WMS_PRDReturnApp";

        /// <summary>
        /// 退料申请按行生成条码
        /// </summary>
        public readonly static string WMS_ReturnAppByRow = "QPAF_WMS_ReturnAppByRow";

        /// <summary>
        /// 退料申请合并生成条码
        /// </summary>
        public readonly static string WMS_ReturnAppByMerge = "QPAF_WMS_ReturnAppByMerge";

        /// <summary>
        /// 组装入库
        /// </summary>
        public readonly static string WMS_AssembledIn = "QPAF_WMS_AssembledIn";

        /// <summary>
        /// 生产入库
        /// </summary>
        public readonly static string WMS_PRDInStock = "QPAF_WMS_PRDInStock";

        /// <summary>
        /// 其他入库
        /// </summary>
        public readonly static string WMS_OtherInStock = "QPAF_WMS_OtherInStock";

        /// <summary>
        /// 销售退货
        /// </summary>
        public readonly static string WMS_SaleReturn = "QPAF_WMS_SaleReturn";

        /// <summary>
        /// 销售出库
        /// </summary>
        public readonly static string WMS_SaleOutStock = "QPAF_WMS_SaleOutStock";

        /// <summary>
        /// 拆卸出库
        /// </summary>
        public readonly static string WMS_AssembledOut = "QPAF_WMS_AssembledOut";

        /// <summary>
        /// 拣货记录
        /// </summary>
        public readonly static string WMS_PickRecord = "QPAF_WMS_PickRecord";

        /// <summary>
        /// 其他出库
        /// </summary>
        public readonly static string WMS_OtherOutStock = "QPAF_WMS_OtherOutStock";

        /// <summary>
        /// 直接调拨
        /// </summary>
        public readonly static string WMS_TransferDirect = "QPAF_WMS_TransferDirect";

        /// <summary>
        /// 调拨入库
        /// </summary>
        public readonly static string WMS_TransferIn = "QPAF_WMS_TransferIn";

        /// <summary>
        /// 调拨出库
        /// </summary>
        public readonly static string WMS_TransOut = "QPAF_WMS_TransOut";

        /// <summary>
        /// 拣货任务
        /// </summary>
        public readonly static string WMS_PickTask = "QPAF_WMS_PickTask";

        /// <summary>
        /// 拣货计划
        /// </summary>
        public readonly static string WMS_PickPlan = "QPAF_WMS_PickPlan";

        /// <summary>
        /// 到货通知
        /// </summary>
        public readonly static string WMS_ArrivalNotice = "QPAF_WMS_ArrivalNotice";

        /// <summary>
        /// 到货包装记录
        /// </summary>
        public readonly static string WMS_ArrPackRecord = "QPAF_WMS_ArrPackRecord";

        /// <summary>
        /// 发货包装记录
        /// </summary>
        public readonly static string WMS_SendPackRecord = "QPAF_WMS_SendPackRecord";

        /// <summary>
        /// 生成条码
        /// </summary>
        public readonly static string WMS_CreateBarcode = "QPAF_WMS_CreateBarcode";

        /// <summary>
        /// 生产补料申请
        /// </summary>
        public readonly static string WMS_PRDFeedMtrlApp = "QPAF_WMS_PRDFeedMtrlApply";

        #endregion

        #region MES-设备管理
        //====================================================================================================

        /// <summary>
        /// MES->设备管理->设备状态
        /// </summary>
        public readonly static string MES_EpStatus = "BAH_MES_EpStatus";

        /// <summary>
        /// MES->设备管理->设备
        /// </summary>
        public readonly static string MES_Equipment = "BAH_MES_Equipment";

        //====================================================================================================
        #endregion

        #region WMS-打印管理
        //====================================================================================================

        /// <summary>
        /// MES->消息中心->MQ服务器
        /// </summary>
        public readonly static string MQServer = "BAH_MES_MQServer";

        /// <summary>
        /// MES->消息中心->MQ数据项
        /// </summary>
        public readonly static string MQDataItem = "BAH_MES_MQDataItem";

        /// <summary>
        /// 打印机类型
        /// </summary>
        public readonly static string MES_PrinterType = "BAH_MES_PrinterType";

        /// <summary>
        /// 打印服务
        /// </summary>
        public readonly static string MES_PrintServer = "BAH_MES_PrintServer";

        /// <summary>
        /// 远程打印记录
        /// </summary>
        public readonly static string MES_RemotePrint = "BAH_MES_RemotePrint";

        /// <summary>
        /// 标签配置
        /// </summary>
        public readonly static string MES_LabelConfig = "QPAF_WMS_LabelConfig";

        /// <summary>
        /// 标签模板
        /// </summary>
        public readonly static string MES_LabelTemplate = "QPAF_WMS_LabelTemplate";

        //====================================================================================================
        #endregion

    }
}