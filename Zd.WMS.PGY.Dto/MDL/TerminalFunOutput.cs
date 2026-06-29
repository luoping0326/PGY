using System.Collections.Generic;
using System;

namespace Zd.WMS.PGY.Dto.MDL
{
    /// <summary>
    /// 终端功能（输出Dto）
    /// </summary>
    public class TerminalFunOutput
    {
        /// <summary>
        /// 终端功能内码
        /// </summary>
        public long TerminalFunId { get; set; } = 0;

        /// <summary>
        /// 终端功能编码
        /// </summary>
        public string TerminalFunNumber { get; set; } = string.Empty;

        /// <summary>
        /// 终端功能名称
        /// </summary>
        public string TerminalFunName { get; set; } = string.Empty;

        /// <summary>
        /// 终端功能描述
        /// </summary>
        public string FunDescription { get; set; } = string.Empty;

        /// <summary>
        /// 页面图标
        /// </summary>
        public string TerminalFunIcon { get; set; } = string.Empty;

        /// <summary>
        /// 终端路径
        /// </summary>
        public string TerminalFunRoute { get; set; } = string.Empty;

    }
}