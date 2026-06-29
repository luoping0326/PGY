using System;

namespace Zd.WMS.PGY.Core
{
    /// <summary>
    /// 数据库表常量
    /// </summary>
    public class TableConstants
    {
        #region BOS->基础资料

        /// <summary>
        /// 通用--基础资料种子表
        /// </summary>
        public static readonly string BaseData_SeedTable = "T_BAS_ITEM";


        #endregion

        #region WMS->出入库单据

        /// <summary>
        /// 采购入库记录单据头表
        /// </summary>
        public static readonly string WMS_STKInStock = "WMS_ZD_STKInStock";

        /// <summary>
        /// 采购入库记录--明细信息单据体表
        /// </summary>
        public static readonly string WMS_STKInStockEntry = "WMS_ZD_STKInStockEntry";

        /// <summary>
        /// 采购退料记录单据头表
        /// </summary>
        public static readonly string WMS_PURMRBRecord = "WMS_ZD_PURMRBRecord";

        /// <summary>
        /// 采购退料记录--明细信息单据体表
        /// </summary>
        public static readonly string WMS_PURMRBRecordEntry = "WMS_ZD_PURMRBRecordEntry";

        /// <summary>
        /// 组装入库单据头表
        /// </summary>
        public static readonly string WMS_AssembledIn = "WMS_ZD_AssembledIn";

        /// <summary>
        /// 组装入库--明细信息单据体表
        /// </summary>
        public static readonly string WMS_AssembledInEntry = "WMS_ZD_AssembledInEntry";

        /// <summary>
        /// 生产入库单据头表
        /// </summary>
        public static readonly string WMS_PRDInStock = "WMS_ZD_PRDInStock";

        /// <summary>
        /// 生产入库--明细信息单据体表
        /// </summary>
        public static readonly string WMS_PRDInStockEntry = "WMS_ZD_PRDInStockEntry";

        /// <summary>
        /// 其他入库单据头表
        /// </summary>
        public static readonly string WMS_OtherInStock = "WMS_ZD_OtherInStock";

        /// <summary>
        /// 其他入库--明细信息单据体表
        /// </summary>
        public static readonly string WMS_OtherInStockEntry = "WMS_ZD_OtherInStockEntry";

        /// <summary>
        /// 销售退货单据头表
        /// </summary>
        public static readonly string WMS_SaleReturn = "WMS_ZD_SaleReturn";

        /// <summary>
        /// 销售退货--明细信息单据体表
        /// </summary>
        public static readonly string WMS_SaleReturnEntry = "WMS_ZD_SaleReturnEntry";

        /// <summary>
        /// 销售出库单据头表
        /// </summary>
        public static readonly string WMS_SaleOutStock = "WMS_ZD_SaleOutStock";

        /// <summary>
        /// 销售出库--明细信息单据体表
        /// </summary>
        public static readonly string WMS_SaleOutStockEntry = "WMS_ZD_SaleOutStockEntry";

        /// <summary>
        /// 拆卸出库单据头表
        /// </summary>
        public static readonly string WMS_AssembledOut = "WMS_ZD_AssembledOut";

        /// <summary>
        /// 拆卸出库--明细信息单据体表
        /// </summary>
        public static readonly string WMS_AssembledOutEntry = "WMS_ZD_AssembledOutEntry";

        /// <summary>
        /// 拣货记录单据头表
        /// </summary>
        public static readonly string WMS_PickRecord = "WMS_ZD_PickRecord";

        /// <summary>
        /// 拣货记录--明细信息单据体表
        /// </summary>
        public static readonly string WMS_PickRecordEntry = "WMS_ZD_PickRecordEntry";

        /// <summary>
        /// 其他出库单据头表
        /// </summary>
        public static readonly string WMS_OtherOutStock = "WMS_ZD_OtherOutStock";

        /// <summary>
        /// 其他出库--明细信息单据体表
        /// </summary>
        public static readonly string WMS_OtherOutStockEntry = "WMS_ZD_OtherOutStockEntry";

        /// <summary>
        /// 直接调拨单据头表
        /// </summary>
        public static readonly string WMS_TransferDirect = "WMS_ZD_TransferDirect";

        /// <summary>
        /// 直接调拨--明细信息单据体表
        /// </summary>
        public static readonly string WMS_TransferDirectEntry = "WMS_ZD_TransferDirectEntry";

        /// <summary>
        /// 调拨入库单据头表
        /// </summary>
        public static readonly string WMS_TransferIn = "WMS_ZD_TransferIn";

        /// <summary>
        /// 调拨入库--明细信息单据体表
        /// </summary>
        public static readonly string WMS_TransferInEntry = "WMS_ZD_TransferInEntry";

        /// <summary>
        /// 调拨出库单据头表
        /// </summary>
        public static readonly string WMS_TRANSOUT = "WMS_ZD_TRANSOUT";

        /// <summary>
        /// 调拨出库--明细信息单据体表
        /// </summary>
        public static readonly string WMS_TRANSOUTENTRY = "WMS_ZD_TRANSOUTENTRY";

        /// <summary>
        /// 拣货任务单据头表
        /// </summary>
        public static readonly string WMS_PickTask = "WMS_ZD_PickTask";

        /// <summary>
        /// 拣货任务--明细信息单据体表
        /// </summary>
        public static readonly string WMS_PickTaskEntry = "WMS_ZD_PickTaskEntry";

        /// <summary>
        /// 拣货计划单据头表
        /// </summary>
        public static readonly string WMS_PickPlan = "WMS_ZD_PickPlan";

        /// <summary>
        /// 拣货计划--明细信息单据体表
        /// </summary>
        public static readonly string WMS_PickPlanEntry = "WMS_ZD_PickPlanEntry";

        /// <summary>
        /// 到货通知单据头表
        /// </summary>
        public static readonly string WMS_ArrivalNotice = "WMS_ZD_ArrivalNotice";

        /// <summary>
        /// 到货通知--明细信息单据体表
        /// </summary>
        public static readonly string WMS_ArrivalNoticeEntry = "WMS_ZD_ArrivalNoticeEntry";

        /// <summary>
        /// 到货包装记录单据头表
        /// </summary>
        public static readonly string WMS_ArrPackRecord = "WMS_ZD_ArrPackRecord";

        /// <summary>
        /// 到货包装记录--明细信息单据体表
        /// </summary>
        public static readonly string WMS_ArrPackRecordEntry = "WMS_ZD_ArrPackRecordEntry";

        /// <summary>
        /// 发货包装记录单据头表
        /// </summary>
        public static readonly string WMS_SendPackRecord = "WMS_ZD_SendPackRecord";

        /// <summary>
        /// 发货包装记录--明细信息单据体表
        /// </summary>
        public static readonly string WMS_SendPackRecordEntry = "WMS_ZD_SendPackRecordEntry";

        /// <summary>
        /// 生成条码单据头表
        /// </summary>
        public static readonly string WMS_CREATEBARCODE = "WMS_ZD_CREATEBARCODE";

        /// <summary>
        /// 生成条码--明细信息单据体表
        /// </summary>
        public static readonly string WMS_CREATEBARCODEEntry = "WMS_ZD_CREATEBARCODEEntry";

        #endregion

        #region WMS->打印管理
        //====================================================================================================

        /// <summary>
        /// 标签模板
        /// </summary>
        public readonly static string MES_LabelTemplate = "MES_T_LABELTEMPLATE";

        /// <summary>
        /// 标签模板（多语言表）
        /// </summary>
        public readonly static string MES_LabelTemplate_L = "MES_T_LABELTEMPLATE_L";


        /// <summary>
        /// 标签配置
        /// </summary>
        public readonly static string MES_LabelConfig = "MES_T_LABELCONFIG";

        /// <summary>
        /// 标签配置（多语言表）
        /// </summary>
        public readonly static string MES_LabelConfig_L = "MES_T_LABELCONFIG_L";

        //====================================================================================================
        #endregion

        #region WMS->生产领料
        //====================================================================================================

        /// <summary>
        /// 生产领料记录（主表）
        /// </summary>
        public readonly static string WMS_PRDPickMtrl = "WMS_ZD_PRDPickMtrl";

        /// <summary>
        /// 生产领料记录（明细表）
        /// </summary>
        public readonly static string WMS_PRDPickMtrlEntry = "WMS_ZD_PRDPickMtrlEntry";

        //====================================================================================================
        #endregion

        #region WMS->生产补料
        //====================================================================================================

        /// <summary>
        /// 生产补料记录（主表）
        /// </summary>
        public readonly static string WMS_PRDFeedMtrlRecord = "WMS_ZD_PRDFeedMtrlRecord";

        /// <summary>
        /// 生产补料记录（明细表）
        /// </summary>
        public readonly static string WMS_PRDFeedMtrlRecordEntry = "WMS_ZD_PRDFeedMtrlRecordEntry";

        //====================================================================================================
        #endregion

        #region WMS->生产退料
        //====================================================================================================

        /// <summary>
        /// 生产退料记录（主表）
        /// </summary>
        public readonly static string WMS_PRDReturnMtrlRecord = "WMS_ZD_PRDReturnMtrlRecord";

        /// <summary>
        /// 生产退料记录（明细表）
        /// </summary>
        public readonly static string WMS_PRDReturnMtrlRecordEntry = "WMS_ZD_PRDReturnMtrlRecordEntry";

        //====================================================================================================
        #endregion

        #region WMS->委外领料
        //====================================================================================================

        /// <summary>
        /// 委外领料记录（主表）
        /// </summary>
        public readonly static string WMS_SUBPickMtrlRecord = "WMS_ZD_SUBPickMtrlRecord";

        /// <summary>
        /// 委外领料记录（明细表）
        /// </summary>
        public readonly static string WMS_SUBPickMtrlRecordEntry = "WMS_ZD_SUBPickMtrlRecordEntry";

        //====================================================================================================
        #endregion

        #region WMS->委外补料
        //====================================================================================================

        /// <summary>
        /// 委外补料记录（主表）
        /// </summary>
        public readonly static string WMS_SUBFeedMtrlRecord = "WMS_ZD_SUBFeedMtrlRecord";

        /// <summary>
        /// 委外补料记录（明细表）
        /// </summary>
        public readonly static string WMS_SUBFeedMtrlRecordEntry = "WMS_ZD_SUBFeedMtrlRecordEntry";

        //====================================================================================================
        #endregion

        #region WMS->委外退料
        //====================================================================================================

        /// <summary>
        /// 委外退料记录（主表）
        /// </summary>
        public readonly static string WMS_SUBReturnMtrlRecord = "WMS_ZD_SUBReturnMtrlRecord";

        /// <summary>
        /// 委外退料记录（明细表）
        /// </summary>
        public readonly static string WMS_SUBReturnMtrlRecordEntry = "WMS_ZD_SUBReturnMtrlRecordEntry";

        //====================================================================================================
        #endregion

        #region WMS->生产退料申请
        //====================================================================================================

        /// <summary>
        /// 生产退料申请（主表）
        /// </summary>
        public static readonly string WMS_PRDReturnApp = "WMS_ZD_PRDReturnApp";

        /// <summary>
        /// 生产退料申请-源单信息单据体
        /// </summary>
        public static readonly string WMS_PRDReturnAppEntry = "WMS_ZD_PRDReturnAppEntry";

        /// <summary>
        /// 生产退料申请-退料明细（主表）
        /// </summary>
        public static readonly string WMS_PRDReturnMtrl = "WMS_ZD_PRDReturnMtrl";

        /// <summary>
        /// 生产退料申请-退料明细单据体
        /// </summary>
        public static readonly string WMS_PRDReturnMtrlEntry = "WMS_ZD_PRDReturnMtrlEntry";

        //====================================================================================================
        #endregion

        #region WMS->生产补料申请
        //====================================================================================================

        /// <summary>
        /// 生产补料申请（主表）
        /// </summary>
        public static readonly string WMS_PRDFeedMtrlApp = "WMS_ZD_PRDFeedMtrlApp";

        /// <summary>
        /// 生产补料申请-明细信息单据体
        /// </summary>
        public static readonly string WMS_PRDFeedMtrlAppEntry = "WMS_ZD_PRDFeedMtrlAppEntry";

        //====================================================================================================
        #endregion

        #region WMS->盘点管理
        //====================================================================================================

        /// <summary>
        /// 物料盘点记录（主表）
        /// </summary>
        public static readonly string WMS_InventoryCheck = "WMS_ZD_INVCHECK";

        /// <summary>
        /// 物料盘点记录-条码信息单据体
        /// </summary>
        public static readonly string WMS_InventoryCheckBarcode = "WMS_ZD_INVCHECKBARCODE";

        /// <summary>
        /// 物料盘点记录-物料明细单据体
        /// </summary>
        public static readonly string WMS_InventoryCheckMaterial = "WMS_ZD_INVCHECKMATERIAL";

        //====================================================================================================
        #endregion
    }
}