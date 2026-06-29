using System.Collections.Generic;
using System;

namespace Zd.WMS.PGY.Dto.MDL
{
    /// <summary>
    /// 操作终端（输出Dto）
    /// </summary>
    public class TerminalOutput
    {
        /// <summary>
        /// 操作终端内码
        /// </summary>
        public long TerminalId { get; set; } = 0;

        /// <summary>
        /// 操作终端编码
        /// </summary>
        public string TerminalNumber { get; set; } = string.Empty;

        /// <summary>
        /// 操作终端名称
        /// </summary>
        public string TerminalName { get; set; } = string.Empty;

        /// <summary>
        /// 绑定部门内码
        /// </summary>
        public long DeptId { get; set; } = 0;

        /// <summary>
        /// 绑定部门编码
        /// </summary>
        public string DeptNumber { get; set; } = string.Empty;

        /// <summary>
        /// 绑定部门名称
        /// </summary>
        public string DeptName { get; set; } = string.Empty;

        /// <summary>
        /// 绑定工序内码
        /// </summary>
        public long ProcessId { get; set; } = 0;

        /// <summary>
        /// 绑定工序编码
        /// </summary>
        public string ProcessNumber { get; set; } = string.Empty;

        /// <summary>
        /// 绑定工序名称
        /// </summary>
        public string ProcessName { get; set; } = string.Empty;

        /// <summary>
        /// 终端功能
        /// </summary>
        public List<TerminalFunOutput> TerminalFunList = new List<TerminalFunOutput>();

        /// <summary>
        /// 终端工序
        /// </summary>
        public List<TerminalProcessOutput> TerminalProcessList = new List<TerminalProcessOutput>();

    }
}