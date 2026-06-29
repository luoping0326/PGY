using System;

namespace Zd.WMS.PGY.Dto.BOS
{
    /// <summary>
    /// 部门（输出Dto）
    /// </summary>
    public class DepartmentOutput
    {
        /// <summary>
        /// 部门内码
        /// </summary>
        public long DeptId { get; set; } = 0;

        /// <summary>
        /// 部门编码
        /// </summary>
        public string DeptNumber { get; set; } = string.Empty;

        /// <summary>
        /// 部门名称
        /// </summary>
        public string DeptName { get; set; } = string.Empty;

        /// <summary>
        /// 助记码
        /// </summary>
        public string HelpCode { get; set; } = string.Empty;

        /// <summary>
        /// 部门全称
        /// </summary>
        public string FullName { get; set; } = string.Empty;


        /// <summary>
        /// 车间
        /// </summary>
        public bool IsStock { get; set; } = false;
    }
}