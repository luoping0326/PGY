using System;

namespace Zd.WMS.PGY.Dto.PTM
{
    /// <summary>
    /// 打印服务表体行（输出Dto）
    /// </summary>
    public class PrintServerItemOutput
    {
        /// <summary>
        /// 行内码
        /// </summary>
        public long EntryId { get; set; }

        /// <summary>
        /// 打印机名称
        /// </summary>
        public string PrinterName { get; set; }

        /// <summary>
        /// 打印机类型id
        /// </summary>
        public long PrinterTypeId { get; set; }

        /// <summary>
        /// 打印机类型编码
        /// </summary>
        public string PrinterTypeNumber { get; set; }

        /// <summary>
        /// 打印机类型名称
        /// </summary>
        public string PrinterTypeName { get; set; }
    }
}