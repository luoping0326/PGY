using System;

namespace Zd.WMS.PGY.Dto.PLN
{
    /// <summary>
    /// 工单完整信息（工序计划、工序序列、上道工序、本道工序、下道工序）（输出Dto）
    /// </summary>
    public class WorkOrderFullOutput
    {
        #region 工序计划
        //====================================================================================================

        /// <summary>
        /// 工序计划内码
        /// </summary>
        public long BillId { get; set; } = 0;

        /// <summary>
        /// 工序计划编号
        /// </summary>
        public string BillNo { get; set; } = string.Empty;


        /// <summary>
        /// 工序计划单据类型
        /// </summary>
        public string BillType { get; set; } = string.Empty;


        /// <summary>
        /// 生产订单内码
        /// </summary>
        public long MOId { get; set; } = 0;

        /// <summary>
        /// 生产订单编号
        /// </summary>
        public string MOBillNo { get; set; } = string.Empty;

        /// <summary>
        /// 生产订单行内码
        /// </summary>
        public long MOEntryId { get; set; } = 0;

        /// <summary>
        /// 生产订单行序号
        /// </summary>
        public int MOEntrySeq { get; set; } = 0;

        /// <summary>
        /// 产品内码
        /// </summary>
        public long ProductId { get; set; } = 0;

        /// <summary>
        /// 产品编码
        /// </summary>
        public string ProductNumber { get; set; } = string.Empty;

        /// <summary>
        /// 产品名称
        /// </summary>
        public string ProductName { get; set; } = string.Empty;

        /// <summary>
        /// 规格型号
        /// </summary>
        public string Specification { get; set; } = string.Empty;

        /// <summary>
        /// 辅助属性内码
        /// </summary>
        public long AuxPropId { get; set; } = 0;

        /// <summary>
        /// 辅助属性编码
        /// </summary>
        public string AuxPropNumber { get; set; } = string.Empty;

        /// <summary>
        /// 辅助属性名称
        /// </summary>
        public string AuxPropName { get; set; } = string.Empty;

        /// <summary>
        /// 辅助属性全名称（编码+名称）
        /// </summary>
        public string AuxPropFullName { get; set; } = string.Empty;

        /// <summary>
        /// 生产订单数量
        /// </summary>
        public decimal MOQty { get; set; } = 0;

        /// <summary>
        /// 生产订单计量单位内码
        /// </summary>
        public long MOUnitId { get; set; } = 0;

        /// <summary>
        /// 生产订单计量单位编码
        /// </summary>
        public string MOUnitNumber { get; set; } = string.Empty;

        /// <summary>
        /// 生产订单计量单位名称
        /// </summary>
        public string MOUnitName { get; set; } = string.Empty;


        /// <summary>
        /// 工序计划计划开工时间
        /// </summary>
        public DateTime PlanStartTime { get; set; } = DateTime.Now;

        /// <summary>
        /// 工序计划计划完工时间
        /// </summary>
        public DateTime PlanFinishTime { get; set; } = DateTime.Now;

        /// <summary>
        /// 工序计划日期
        /// </summary>
        public DateTime Date { get; set; } = DateTime.Now;

        //====================================================================================================
        #endregion

        #region 工序序列
        //====================================================================================================

        /// <summary>
        /// 工序序列行内码
        /// </summary>
        public long EntryId { get; set; } = 0;


        /// <summary>
        /// 序列号
        /// </summary>
        public string SeqNumber { get; set; } = string.Empty;

        /// <summary>
        /// 序列名称
        /// </summary>
        public string SeqName { get; set; } = string.Empty;


        /// <summary>
        /// 序列类型
        /// </summary>
        public string SeqType { get; set; } = string.Empty;

        /// <summary>
        /// 序列类型名称
        /// </summary>
        public string SeqTypeName { get; set; } = string.Empty;
       
        //====================================================================================================
        #endregion

        #region 本道工序
        //====================================================================================================

        /// <summary>
        /// 本道工序列表子行内码
        /// </summary>
        public long DetailId { get; set; } = 0;


        /// <summary>
        /// 是否首道工序
        /// </summary>
        public bool IsFirstProcess { get; set; } = false;


        /// <summary>
        /// 本道工序列表子行状态
        /// </summary>
        public string OperStatus { get; set; } = string.Empty;

        /// <summary>
        /// 本道工序列表子行状态名称
        /// </summary>
        public string OperStatusName { get; set; } = string.Empty;


        /// <summary>
        /// 本道工序列表子行作废
        /// </summary>
        public string OperCancel { get; set; } = string.Empty;

        /// <summary>
        /// 本道工序列表子行作废名称
        /// </summary>
        public string OperCancelName { get; set; } = string.Empty;


        /// <summary>
        /// 本道工序工序号
        /// </summary>
        public long OperNumber { get; set; } = 0;


        /// <summary>
        /// 本道工序加工组织内码
        /// </summary>
        public long ProcessOrgId { get; set; } = 0;

        /// <summary>
        /// 本道工序加工组织编码
        /// </summary>
        public string ProcessOrgNumber { get; set; } = string.Empty;

        /// <summary>
        /// 本道工序加工组织名称
        /// </summary>
        public string ProcessOrgName { get; set; } = string.Empty;


        /// <summary>
        /// 本道工序加工车间内码
        /// </summary>
        public long DepartmentId { get; set; } = 0;

        /// <summary>
        /// 本道工序加工车间编码
        /// </summary>
        public string DepartmentNumber { get; set; } = string.Empty;

        /// <summary>
        /// 本道工序加工车间名称
        /// </summary>
        public string DepartmentName { get; set; } = string.Empty;

        /// <summary>
        /// 本道工序加工车间全称
        /// </summary>
        public string DepartmentFullName { get; set; } = string.Empty;


        /// <summary>
        /// 本道工序工作中心内码
        /// </summary>
        public long WorkCenterId { get; set; } = 0;

        /// <summary>
        /// 本道工序工作中心编码
        /// </summary>
        public string WorkCenterNumber { get; set; } = string.Empty;

        /// <summary>
        /// 本道工序工作中心名称
        /// </summary>
        public string WorkCenterName { get; set; } = string.Empty;


        /// <summary>
        /// 本道工序作业内码
        /// </summary>
        public long ProcessId { get; set; } = 0;

        /// <summary>
        /// 本道工序作业编码
        /// </summary>
        public string ProcessNumber { get; set; } = string.Empty;

        /// <summary>
        /// 标准工价
        /// </summary>
        public decimal StandardPrice { get; set; } = 0;

        /// <summary>
        /// 本道工序作业名称
        /// </summary>
        public string ProcessName { get; set; } = string.Empty;


        /// <summary>
        /// 本道工序工序说明
        /// </summary>
        public string OperDescription { get; set; } = string.Empty;


        /// <summary>
        /// 本道工序工序控制码内码
        /// </summary>
        public long OptCtrlCodeId { get; set; } = 0;

        /// <summary>
        /// 本道工序工序控制码编码
        /// </summary>
        public string OptCtrlCodeNumber { get; set; } = string.Empty;

        /// <summary>
        /// 本道工序工序控制码名称
        /// </summary>
        public string OptCtrlCodeName { get; set; } = string.Empty;


        /// <summary>
        /// 本道工序检验方式
        /// </summary>
        public string CheckType { get; set; } = string.Empty;

        /// <summary>
        /// 本道工序检验方式名称
        /// </summary>
        public string CheckTypeName { get; set; } = string.Empty;

        /// <summary>
        /// 是否要首检
        /// </summary>
        public bool IsFirstInspect { get; set; }

        /// <summary>
        /// 首检状态
        /// </summary>
        public string FirstInspectStatus { get; set; }


        /// <summary>
        /// 本道工序返修方式
        /// </summary>
        public string ReworkType { get; set; } = string.Empty;

        /// <summary>
        /// 本道工序返修方式名称
        /// </summary>
        public string ReworkTypeName { get; set; } = string.Empty;


        /// <summary>
        /// 本道工序汇报方式
        /// </summary>
        public string ReportMode { get; set; } = string.Empty;

        /// <summary>
        /// 本道工序汇报方式名称
        /// </summary>
        public string ReportModeName { get; set; } = string.Empty;


        /// <summary>
        /// 本道工序工序汇报/转移顺序控制
        /// </summary>
        public string ReportSequenceControl { get; set; } = string.Empty;

        /// <summary>
        /// 本道工序工序汇报/转移顺序控制名称
        /// </summary>
        public string ReportSequenceControlName { get; set; } = string.Empty;


        /// <summary>
        /// 本道工序报工数量允许大于订单
        /// </summary>
        public string ReportQuantityControl { get; set; } = string.Empty;

        /// <summary>
        /// 本道工序报工数量允许大于订单名称
        /// </summary>
        public string ReportQuantityControlName { get; set; } = string.Empty;


        /// <summary>
        /// 本道工序扫描特征码
        /// </summary>
        public string ScanFeatureCode { get; set; } = string.Empty;

        /// <summary>
        /// 本道工序扫描特征码名称
        /// </summary>
        public string ScanFeatureCodeName { get; set; } = string.Empty;


        /// <summary>
        /// 本道工序委外
        /// </summary>
        public bool IsOutSrc { get; set; } = false;

        /// <summary>
        /// 本道工序委外名称
        /// </summary>
        public string IsOutSrcName { get; set; } = string.Empty;


        /// <summary>
        /// 本道工序工序数量
        /// </summary>
        public decimal OperQty { get; set; } = 0;

        /// <summary>
        /// 本道工序可超额汇报数量
        /// </summary>
        public decimal OperExcessCtrlQty { get; set; } = 0;

        /// <summary>
        /// 本道工序转入数量
        /// </summary>
        public decimal TransInQty { get; set; } = 0;

        /// <summary>
        /// 本道工序汇报选单数量
        /// </summary>
        public decimal ReportQty { get; set; } = 0;

        /// <summary>
        /// 本道工序合格数量
        /// </summary>
        public decimal QualifiedQty { get; set; } = 0;

        /// <summary>
        /// 本道工序废品数量
        /// </summary>
        public decimal UnqualifiedQty { get; set; } = 0;

        /// <summary>
        /// 本道工序工废数量
        /// </summary>
        public decimal IndustrialWasteQty { get; set; } = 0;

        /// <summary>
        /// 本道工序料废数量
        /// </summary>
        public decimal MaterialWasteQty { get; set; } = 0;

        /// <summary>
        /// 本道工序损耗数量
        /// </summary>
        public decimal WastageQty { get; set; } = 0;

        /// <summary>
        /// 本道工序转移选单数量
        /// </summary>
        public decimal TransSelQty { get; set; } = 0;

        /// <summary>
        /// 本道工序转出数量
        /// </summary>
        public decimal TransOutQty { get; set; } = 0;

        /// <summary>
        /// 流转批量
        /// </summary>
        public decimal TurnQty { get; set; } = 0;

        /// <summary>
        /// 是否打印流转条码
        /// </summary>
        public bool IsPrintBarcode { get; set; }

        /// <summary>
        /// 本道工序待返修数量
        /// </summary>
        public decimal ReworkQty { get; set; } = 0;

        /// <summary>
        /// 本道工序返修汇报选单数量
        /// </summary>
        public decimal ReworkSelQty { get; set; } = 0;

        /// <summary>
        /// 本道工序返修汇报完工数量
        /// </summary>
        public decimal ReworkFinishQty { get; set; } = 0;

        /// <summary>
        /// 本道工序返修转出数量
        /// </summary>
        public decimal ReworkTransOutQty { get; set; } = 0;

        /// <summary>
        /// 本道工序可汇报数量
        /// </summary>
        public decimal CanReportQty { get; set; } = 0;

        /// <summary>
        /// 本道工序已汇报还未完工汇报数量
        /// </summary>
        public decimal ReportRecordQty { get; set; } = 0;

        /// <summary>
        /// 本道工序可返修数量
        /// </summary>
        public decimal CanReworkQty { get; set; } = 0;

        /// <summary>
        /// 本道工序工序单位内码
        /// </summary>
        public long OperUnitId { get; set; } = 0;

        /// <summary>
        /// 本道工序工序单位编码
        /// </summary>
        public string OperUnitNumber { get; set; } = string.Empty;

        /// <summary>
        /// 本道工序工序单位名称
        /// </summary>
        public string OperUnitName { get; set; } = string.Empty;


        /// <summary>
        /// 本道工序关键工序
        /// </summary>
        public string KeyOper { get; set; } = string.Empty;

        /// <summary>
        /// 本道工序关键工序名称
        /// </summary>
        public string KeyOperName { get; set; } = string.Empty;


        /// <summary>
        /// 本道工序计划开始时间
        /// </summary>
        public DateTime OperPlanStartTime { get; set; } = DateTime.Now;

        /// <summary>
        /// 本道工序计划结束时间
        /// </summary>
        public DateTime OperPlanFinishTime { get; set; } = DateTime.Now;

        /// <summary>
        /// 汇报方式
        /// </summary>
        public string ReportWay { get; set; } = string.Empty;

        /// <summary>
        /// 汇报方式名称
        /// </summary>
        public string ReportWayName { get; set; } = string.Empty;

        /// <summary>
        /// ERP工序检
        /// </summary>      
        public bool IsProcessCheck { get; set; }

        /// <summary>
        /// 首检
        /// </summary>      
        public bool IsFirstCheck { get; set; }

        /// <summary>
        /// 特殊工序
        /// </summary>      
        public bool IsSpecialProcess { get; set; }

        /// <summary>
        /// 比对工序 id
        /// </summary>      
        public long CompareProcessId { get; set; }

        /// <summary>
        /// 比对工序编码
        /// </summary>      
        public string CompareProcessNumber { get; set; }

        /// <summary>
        /// 比对工序名称
        /// </summary>      
        public long CompareProcessName { get; set; }

        //====================================================================================================
        #endregion

        #region 前道工序
        //====================================================================================================
        /// <summary>
        /// 前道工序列表子行内码
        /// </summary>
        public long PreDetailId { get; set; } = 0;

        /// <summary>
        /// 前道工序工序号
        /// </summary>
        public long PreOperNumber { get; set; } = 0;

        /// <summary>
        /// 前道工序作业内码
        /// </summary>
        public long PreProcessId { get; set; } = 0;

        /// <summary>
        /// 前道工序作业编码
        /// </summary>
        public string PreProcessNumber { get; set; } = string.Empty;

        /// <summary>
        /// 前道工序作业名称
        /// </summary>
        public string PreProcessName { get; set; } = string.Empty;

        /// <summary>
        /// 前道工序工序说明
        /// </summary>
        public string PreOperDescription { get; set; } = string.Empty;

        /// <summary>
        /// 前道工序合格数量
        /// </summary>
        public decimal PreQualifiedQty { get; set; }

        //====================================================================================================
        #endregion

        #region 下道工序
        //====================================================================================================

        /// <summary>
        /// 下道工序列表子行内码
        /// </summary>
        public long NextDetailId { get; set; } = 0;

        /// <summary>
        /// 下道工序工序号
        /// </summary>
        public long NextOperNumber { get; set; } = 0;

        /// <summary>
        /// 下道工序作业内码
        /// </summary>
        public long NextProcessId { get; set; } = 0;

        /// <summary>
        /// 下道工序作业编码
        /// </summary>
        public string NextProcessNumber { get; set; } = string.Empty;

        /// <summary>
        /// 下道工序作业名称
        /// </summary>
        public string NextProcessName { get; set; } = string.Empty;

        /// <summary>
        /// 下道工序工序说明
        /// </summary>
        public string NextOperDescription { get; set; } = string.Empty;

        //====================================================================================================
        #endregion
    }
}