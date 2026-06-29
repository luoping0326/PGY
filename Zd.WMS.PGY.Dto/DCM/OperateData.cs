using System;

namespace Zd.WMS.PGY.Dto.DCM
{
    /// <summary>
    /// 操作信息
    /// </summary>
    public class OperateData
    {
        /// <summary>
        /// 组织机构内码
        /// </summary>
        public long OrgId { get; set; } = 0;

        /// <summary>
        /// 操作终端内码
        /// </summary>
        public long TerminalId { get; set; } = 0;

        /// <summary>
        /// 操作用户内码
        /// </summary>
        public long OperatorId { get; set; } = 0;

        /// <summary>
        /// 操作员工内码
        /// </summary>
        public long EmployeeId { get; set; } = 0;
    }
}