using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Zd.WMS.PGY.Dto
{
    /// <summary>
    /// MES记录分录信息Dto
    /// </summary>
    public class MESRecordEntryInfoDto
    {
        /// <summary>
        /// 条码号（仅用于抛错提示）
        /// </summary>
        public string BarcodeNumber { get; set; } = string.Empty;

        /// <summary>
        /// 物料内码
        /// </summary>
        public long MaterialId { get; set; } = 0;

        /// <summary>
        /// 计量单位内码
        /// </summary>
        public long UnitId { get; set; } = 0;

        /// <summary>
        /// 辅助属性内码
        /// </summary>
        public long AuxPropId { get; set; } = 0;

        /// <summary>
        /// 批号
        /// </summary>
        public string LotText { get; set; } = string.Empty;

        /// <summary>
        /// 仓库内码(出库/入库时使用该字段，调拨时是调出仓库)
        /// </summary>
        public long StockId { get; set; } = 0;

        /// <summary>
        /// 仓位内码(出库/入库时使用该字段，调拨时是调出仓位)
        /// </summary>
        public long StockLocId { get; set; } = 0;

        /// <summary>
        /// 仓库内码(出库/入库时不使用该字段，调拨时是调入仓库)
        /// </summary>
        public long StockId2 { get; set; } = 0;

        /// <summary>
        /// 仓位内码(出库/入库时不使用该字段，调拨时是调入仓位)
        /// </summary>
        public long StockLocId2 { get; set; } = 0;

        /// <summary>
        /// 退料类型（生产退料、委外退料需要）
        /// </summary>
        public string ReturnType { get; set; } = string.Empty;

        /// <summary>
        /// 退料类型（生产退料、委外退料需要）
        /// </summary>
        public string ReturnReasonId { get; set; } = string.Empty;

        /// <summary>
        /// 入库类型（生产入库需要）
        /// </summary>
        public string InStockType { get; set; } = string.Empty;

        /// <summary>
        /// 退货类型（销售退货需要）
        /// </summary>
        public string SALReturnType { get; set; } = string.Empty;

        /// <summary>
        /// 补料原因（生产补料、委外补料需要）
        /// </summary>
        public string FeedReasonId { get; set; } = string.Empty;

        /// <summary>
        /// 生产日期
        /// </summary>
        public DateTime? ProduceDate { get; set; } = null;

        /// <summary>
        /// 失效日期
        /// </summary>
        public DateTime? ExpiryDate { get; set; } = null;

        /// <summary>
        /// 数量
        /// </summary>
        public decimal Qty { get; set; } = 0;
    }
}
