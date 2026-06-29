using System;

namespace Zd.WMS.PGY.Dto.BOS
{
    /// <summary>
    /// 客户（输出Dto）
    /// </summary>
    public class CustomerOutput
    {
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
        /// 客户简称
        /// </summary>
        public string ShortName { get; set; } = string.Empty;
    }
}