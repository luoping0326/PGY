using System;

namespace Zd.WMS.PGY.Dto.BOS
{
    /// <summary>
    /// 仓库和仓位信息（输出Dto）
    /// </summary>
    public class StockAndStockLocValOutput
    {
        /// <summary>
        /// 仓库内码
        /// </summary>
        public long StockId { get; set; } = 0;

        /// <summary>
        /// 仓库编码
        /// </summary>
        public string StockNumber { get; set; } = string.Empty;

        /// <summary>
        /// 仓库名称
        /// </summary>
        public string StockName { get; set; } = string.Empty;


        /// <summary>
        /// 仓位内码
        /// </summary>
        public long StockLocId { get; set; } = 0;

        /// <summary>
        /// 仓位编码
        /// </summary>
        public string StockLocNumber { get; set; } = string.Empty;

        /// <summary>
        /// 仓位名称
        /// </summary>
        public string StockLocName { get; set; } = string.Empty;


        /// <summary>
        /// 库存状态内码
        /// </summary>
        public long StockStatusId { get; set; } = 0;

        /// <summary>
        /// 库存状态编码
        /// </summary>
        public string StockStatusNumber { get; set; } = string.Empty;

        /// <summary>
        /// 库存状态名称
        /// </summary>
        public string StockStatusName { get; set; } = string.Empty;


        /// <summary>
        /// 描述
        /// </summary>
        public string StockDescription { get; set; } = string.Empty;
    }
}