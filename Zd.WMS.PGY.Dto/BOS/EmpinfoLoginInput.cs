using System;

namespace Zd.WMS.PGY.Dto.BOS
{
    /// <summary>
    /// 员工登录（输入Dto）
    /// </summary>
    public class EmpinfoLoginInput
    {
        /// <summary>
        /// 组织机构内码
        /// </summary>
        public long OrgId { get; set; } = 0;

        /// <summary>
        /// 部门内码
        /// </summary>
        public long DeptId { get; set; } = 0;

        /// <summary>
        /// 员工编号
        /// </summary>
        public string EmpinfoNumber { get; set; } = string.Empty;

        /// <summary>
        /// 登录密码
        /// </summary>
        public string Password { get; set; } = string.Empty;
    }
}