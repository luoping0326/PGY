using System;

namespace Zd.WMS.PGY.Dto.PTM
{ 
    /// <summary>
    /// 打印服务表体行（输入Dto）
    /// </summary>
    public class PrintServerItemInput
    {
        /// <summary>
        /// 打印服务表体行内码
        /// </summary>
        public long EntryId { get; set; }

        /// <summary>
        /// 打印机名称
        /// </summary>
        public string PrinterName { get; set; }

        /// <summary>
        /// 打印机类型
        /// </summary>
        public long PrinterTypeId { get; set; }
    }
}