using System;

namespace Zd.WMS.PGY.Dto.BOS
{
    /// <summary>
    /// 销售出库（输入Dto）
    /// </summary>
    public class SaleOutStockInput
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

    }
}