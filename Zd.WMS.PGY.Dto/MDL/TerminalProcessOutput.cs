namespace Zd.WMS.PGY.Dto.MDL
{
    /// <summary>
    /// 终端工序（输出Dto）
    /// </summary>
    public class TerminalProcessOutput
    {
        /// <summary>
        /// 工序内码
        /// </summary>
        public long RowProcessId { get; set; } = 0;

        /// <summary>
        /// 工序编码
        /// </summary>
        public string RowProcessNumber { get; set; } = string.Empty;

        /// <summary>
        /// 工序名称
        /// </summary>
        public string RowProcessName { get; set; } = string.Empty;
    }
}