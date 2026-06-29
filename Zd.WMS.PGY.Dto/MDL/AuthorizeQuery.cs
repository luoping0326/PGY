using System;

namespace Zd.WMS.PGY.Dto.MDL
{
    /// <summary>
    /// 终端角色查询（输入Dto）
    /// </summary>
    public class AuthorizeQuery
    {
        /// <summary>
        /// 操作终端内码
        /// </summary>
        public long TerminalId { get; set; } = 0;

        /// <summary>
        /// 员工内码
        /// </summary>
        public long EmpinfoId { get; set; } = 0;


        /// <summary>
        /// 终端模块内码
        /// </summary>
        public long ModuleId { get; set; } = 0;

        /// <summary>
        /// 父级模块内码
        /// </summary>
        public long ParentModuleId { get; set; } = 0;
    }
}