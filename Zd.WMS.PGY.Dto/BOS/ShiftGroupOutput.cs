using System;

namespace Zd.WMS.PGY.Dto.BOS
{
    /// <summary>
    /// 班组（输出Dto）
    /// </summary>
    public class ShiftGroupOutput
    {
        /// <summary>
        /// 内码
        /// </summary>
        public long ShiftGroupId { get; set; } = 0;

        /// <summary>
        /// 班组编码
        /// </summary>
        public string ShiftGroupNumber { get; set; } = string.Empty;

        /// <summary>
        /// 班组名称
        /// </summary>
        public string ShiftGroupName { get; set; } = string.Empty;

    }
}