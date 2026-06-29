using System;

namespace Zd.WMS.PGY.Dto.BOS
{
    /// <summary>
    /// 供应商（输出Dto）
    /// </summary>
    public class SupplierOutput
    {
        /// <summary>
        /// 供应商内码
        /// </summary>
        public long SupplierId { get; set; } = 0;

        /// <summary>
        /// 供应商编码
        /// </summary>
        public string SupplierNumber { get; set; } = string.Empty;

        /// <summary>
        /// 供应商名称
        /// </summary>
        public string SupplierName { get; set; } = string.Empty;

        /// <summary>
        /// 注册编码
        /// </summary>
        public string RegNumber { get; set; } = string.Empty;

        /// <summary>
        /// 供应商简称
        /// </summary>
        public string ShortName { get; set; } = string.Empty;
    }
}