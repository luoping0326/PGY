using Newtonsoft.Json;
using System;

namespace Zd.WMS.PGY.Dto.WMS
{
    /// <summary>
    /// 条码实体（输入Dto）
    /// </summary>
    public class BarcodeEntityInput
    {
        /// <summary>
        /// 出入库单据标识
        /// </summary>
        public string InOutStockBill { get; set; }

        /// <summary>
        /// 操作时间
        /// </summary>
        public DateTime OperateTime { get; set; }

        /// <summary>
        /// 单据编号
        /// </summary>
        public string BillNo { get; set; }

        /// <summary>
        /// 入库组织内码
        /// </summary>
        public long InOrgId { get; set; }

        /// <summary>
        /// 出库组织内码
        /// </summary>
        public long OutOrgId { get; set; }

        /// <summary>
        /// 数量
        /// </summary>
        [JsonConverter(typeof(DecimalConverter))]
        public decimal Qty { get; set; }
    }
}
