using System;

namespace Zd.WMS.PGY.Dto.BOS
{
    /// <summary>
    /// 修改员工的登录密码信息（输入Dto）
    /// </summary>
    public class EmpinfoPassword
    {
        /// <summary>
        /// 员工内码
        /// </summary>
        public long EmpinfoId { get; set; } = 0;

        /// <summary>
        /// 员工编号
        /// </summary>
        public string EmpinfoNumber { get; set; } = string.Empty;

        /// <summary>
        /// 员工姓名
        /// </summary>
        public string EmpinfoName { get; set; } = string.Empty;


        /// <summary>
        /// 旧登录密码
        /// </summary>
        public string OldPassword { get; set; } = string.Empty;

        /// <summary>
        /// 新登录密码
        /// </summary>
        public string NewPassword { get; set; } = string.Empty;
    }
}