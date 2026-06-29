
namespace Zd.WMS.PGY.Dto.BOS
{
    /// <summary>
    /// 工序汇报->汇总信息（输出Dto）
    /// </summary>
    public class SFCOperationReportEntityOutput 
    {
        /// <summary>
        /// 工序汇报内码
        /// </summary>
        public long Id { get; set; } = 0;

        /// <summary>
        /// 工序汇报编号
        /// </summary>
        public string BillNo { get; set; } = string.Empty;


        /// <summary>
        /// 工序汇报行内码
        /// </summary>
        public long EntryId { get; set; } = 0;

        /// <summary>
        /// 工序汇报行号
        /// </summary>
        public int EntrySeq { get; set; } = 0;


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
        /// 工序计划内码
        /// </summary>
        public long OptPlanId { get; set; } = 0;

        /// <summary>
        /// 工序计划编号
        /// </summary>
        public string OptPlanBillNo { get; set; } = string.Empty;

        /// <summary>
        /// 工序序列内码
        /// </summary>
        public long OptPlanEntryId { get; set; } = 0;

        /// <summary>
        /// 序列号
        /// </summary>
        public string SeqNumber { get; set; } = string.Empty;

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
        /// 物料内码
        /// </summary>
        public long MaterialId { get; set; } = 0;

        /// <summary>
        /// 计量单位内码
        /// </summary>
        public long UnitId { get; set; } = 0;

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
        /// 合格数量
        /// </summary>
        public decimal QualityQty { get; set; } = 0;

        /// <summary>
        /// 合格品入库选单数量
        /// </summary>
        public decimal StockInQuaSelAuxQty { get; set; } = 0;

        /// <summary>
        /// 合格品入库可选数量
        /// </summary>
        public decimal StockInQuaSelCanQty { get; set; } = 0;
    }
}