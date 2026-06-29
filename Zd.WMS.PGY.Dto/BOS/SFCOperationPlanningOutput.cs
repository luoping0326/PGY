using System;
using Zd.WMS.PGY.Core;

namespace Zd.WMS.PGY.Dto.BOS
{
    /// <summary>
    /// 工序计划（输出Dto）
    /// </summary>
    public class SFCOperationPlanningOutput
    {
        /// <summary>
        /// 唯一标识
        /// </summary>
        public string FormId { get; set; } = FormConstants.SFC_OperationPlanning;


        /// <summary>
        /// 工序计划内码
        /// </summary>
        public long OptPlanId { get; set; } = 0;

        /// <summary>
        /// 工序计划编号
        /// </summary>
        public string OptPlanBillNo { get; set; } = string.Empty;


        /// <summary>
        /// 生产组织内码
        /// </summary>
        public long OrgId { get; set; } = 0;

        /// <summary>
        /// 生产组织编码
        /// </summary>
        public string OrgNumber { get; set; } = string.Empty;

        /// <summary>
        /// 生产组织名称
        /// </summary>
        public string OrgName { get; set; } = string.Empty;


        /// <summary>
        /// 生产车间内码
        /// </summary>
        public long DepartmentId { get; set; } = 0;

        /// <summary>
        /// 生产车间编码
        /// </summary>
        public string DepartmentNumber { get; set; } = string.Empty;

        /// <summary>
        /// 生产车间名称
        /// </summary>
        public string DepartmentName { get; set; } = string.Empty;


        /// <summary>
        /// 生产类型枚举
        /// </summary>
        public string ProduceType { get; set; } = string.Empty;

        /// <summary>
        /// 生产类型名称
        /// </summary>
        public string ProduceTypeName { get; set; } = string.Empty;


        /// <summary>
        /// 生产产线内码
        /// </summary>
        public long ProductLineId { get; set; } = 0;

        /// <summary>
        /// 生产产线编码
        /// </summary>
        public string ProductLineNumber { get; set; } = string.Empty;

        /// <summary>
        /// 生产产线名称
        /// </summary>
        public string ProductLineName { get; set; } = string.Empty;


        /// <summary>
        /// 工序计划计划开工时间
        /// </summary>
        public DateTime PlanStartTime { get; set; } = DateTime.Now;

        /// <summary>
        /// 工序计划计划完工时间
        /// </summary>
        public DateTime PlanFinishTime { get; set; } = DateTime.Now;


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
        /// 生产订单行号
        /// </summary>
        public int MOEntrySeq { get; set; } = 0;

        /// <summary>
        /// 生产订单数量
        /// </summary>
        public decimal MOQty { get; set; } = 0;


        /// <summary>
        /// 物料内码
        /// </summary>
        public long MaterialId { get; set; } = 0;

        /// <summary>
        /// 物料编码
        /// </summary>
        public string MaterialNumber { get; set; } = string.Empty;

        /// <summary>
        /// 旧物料编码
        /// </summary>
        public string MaterialOldNumber { get; set; } = string.Empty;

        /// <summary>
        /// 物料名称
        /// </summary>
        public string MaterialName { get; set; } = string.Empty;

        /// <summary>
        /// 规格型号
        /// </summary>
        public string Specification { get; set; } = string.Empty;

        /// <summary>
        /// 客户物料编码
        /// </summary>
        public string MaterialCusNumber { get; set; } = string.Empty;

        /// <summary>
        /// 客户图号
        /// </summary>
        public string CustomerDrawingNo { get; set; } = string.Empty;


        /// <summary>
        /// 计量单位内码
        /// </summary>
        public long UnitId { get; set; } = 0;

        /// <summary>
        /// 计量单位编码
        /// </summary>
        public string UnitNumber { get; set; } = string.Empty;

        /// <summary>
        /// 计量单位名称
        /// </summary>
        public string UnitName { get; set; } = string.Empty;


        /// <summary>
        /// 批号内码
        /// </summary>
        public long LotId { get; set; } = 0;

        /// <summary>
        /// 批号文本
        /// </summary>
        public string LotText { get; set; } = string.Empty;


        /// <summary>
        /// 辅助属性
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
        /// 工序序列内码
        /// </summary>
        public long OptPlanEntryId { get; set; } = 0;

        /// <summary>
        /// 序列号
        /// </summary>
        public string SeqNumber { get; set; } = string.Empty;

        /// <summary>
        /// 序列名称
        /// </summary>
        public string SeqName { get; set; } = string.Empty;


        /// <summary>
        /// 序列类型枚举
        /// </summary>
        public string SeqType { get; set; } = string.Empty;

        /// <summary>
        /// 序列类型名称
        /// </summary>
        public string SeqTypeName { get; set; } = string.Empty;


        /// <summary>
        /// 序列数量
        /// </summary>
        public decimal SeqQty { get; set; } = 0;


        /// <summary>
        /// 序列计划开始时间
        /// </summary>
        public DateTime SeqPlanStartTime { get; set; } = DateTime.Now;

        /// <summary>
        /// 序列计划完成时间
        /// </summary>
        public DateTime SeqPlanFinishTime { get; set; } = DateTime.Now;


        /// <summary>
        /// 工序列表内码
        /// </summary>
        public long OptPlanDetailId { get; set; } = 0;

        /// <summary>
        /// 工序号
        /// </summary>
        public long OperNumber { get; set; } = 0;


        /// <summary>
        /// 作业内码
        /// </summary>
        public long ENGProcessId { get; set; } = 0;

        /// <summary>
        /// 作业编码
        /// </summary>
        public string ENGProcessNumber { get; set; } = string.Empty;

        /// <summary>
        /// 作业名称
        /// </summary>
        public string ENGProcessName { get; set; } = string.Empty;


        /// <summary>
        /// 工序汇报数量
        /// </summary>
        public decimal OperationReportQty { get; set; } = 0;

        /// <summary>
        /// 零星领料数量
        /// </summary>
        public decimal LooseOutStockQty { get; set; } = 0;

        /// <summary>
        /// 库前上托数量
        /// </summary>
        public decimal PalletQty { get; set; } = 0;

        /// <summary>
        /// 生产入库数量
        /// </summary>
        public decimal PRDInStockQty { get; set; } = 0;

        /// <summary>
        /// 零星入库数量
        /// </summary>
        public decimal LooseInStockQty { get; set; } = 0;
    }
}