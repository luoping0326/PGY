 
namespace Zd.WMS.PGY.Dto.PTM
{
    /// <summary>
    /// 打印机类型（输出Dto）
    /// </summary>
    public class PrinterTypeOutput
    {
        /// <summary>
        /// 打印机类型id
        /// </summary>
        public long PrinterTypeId { get; set; } = 0;

        /// <summary>
        /// 打印机类型编码
        /// </summary>
        public string PrinterTypeNumber { get; set; } = string.Empty;

        /// <summary>
        /// 打印机类型名称
        /// </summary>
        public string PrinterTypeName { get; set; } = string.Empty;
    }
}
