using System;

namespace Zd.WMS.PGY.Dto.BOS
{
    /// <summary>
    /// 销售出库（输出Dto）
    /// </summary>
    public class SaleOutStockOutput
    {
        /// <summary>
        /// 组织内码
        /// </summary>
        public long OrgId { get; set; } = 0;

        /// <summary>
        /// 内码
        /// </summary>
        public long BillId { get; set; } = 0;

        /// <summary>
        /// 编码
        /// </summary>
        public string BillNo { get; set; } = string.Empty;

        /// <summary>
        /// 行内码
        /// </summary>
        public long BillEntryId { get; set; } = 0;

        /// <summary>
        /// 行号
        /// </summary>
        public long BillSeq { get; set; } = 0;

        /// <summary>
        /// 销售订单编号
        /// </summary>
        public string SaleOrderNo { get; set; } = string.Empty;

        /// <summary>
        /// 销售订单行内码
        /// </summary>
        public long SaleOrderEntryId { get; set; } = 0;

        /// <summary>
        /// 销售订单行号
        /// </summary>
        public long SaleOrderSeq { get; set; } = 0;

        /// <summary>
        /// 客户内码
        /// </summary>
        public long CustomerId { get; set; } = 0;

        /// <summary>
        /// 客户编码
        /// </summary>
        public string CustomerNumber { get; set; } = string.Empty;

        /// <summary>
        /// 客户名称
        /// </summary>
        public string CustomerName { get; set; } = string.Empty;

        /// <summary>
        /// 物料内码
        /// </summary>
        public long MaterialId { get; set; } = 0;

        /// <summary>
        /// 物料编码
        /// </summary>
        public string MaterialNumber { get; set; } = string.Empty;

        /// <summary>
        /// 每箱包数
        /// </summary>      
        public decimal BagQtyPerBox { get; set; }

        /// <summary>
        /// 每箱总数
        /// </summary>      
        public decimal TotalQtyPerBox { get; set; }

        /// <summary>
        /// 物料名称
        /// </summary>
        public string MaterialName { get; set; } = string.Empty;

        /// <summary>
        /// 规格型号
        /// </summary>
        public string Specification { get; set; } = string.Empty;

        /// <summary>
        /// 出库数量
        /// </summary>
        public decimal OutStockQty { get; set; } = 0;

        /// <summary>
        /// 已关联数量
        /// </summary>
        public decimal LinkQty { get; set; } = 0;

        /// <summary>
        /// 已关联内码
        /// </summary>
        public long LinkId { get; set; } = 0;

    }
}