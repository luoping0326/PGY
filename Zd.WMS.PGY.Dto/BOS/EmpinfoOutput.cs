using System.Collections.Generic;

namespace Zd.WMS.PGY.Dto.BOS
{
    /// <summary>
    /// 员工（输出Dto）
    /// </summary>
    public class EmpinfoOutput
    {
        /// <summary>
        /// 使用组织内码
        /// </summary>
        public long UseOrgId { get; set; } = 0;

        /// <summary>
        /// 使用组织编码
        /// </summary>
        public string UseOrgNumber { get; set; } = string.Empty;

        /// <summary>
        /// 使用组织名称
        /// </summary>
        public string UseOrgName { get; set; } = string.Empty;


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
        /// 登录密码
        /// </summary>
        public string Password { get; set; } = string.Empty;


        /// <summary>
        /// 绑定用户内码
        /// </summary>
        public long UserId { get; set; } = 0;

        /// <summary>
        /// 绑定用户帐号
        /// </summary>
        public string UserAccount { get; set; } = string.Empty;

        /// <summary>
        /// 绑定用户名称
        /// </summary>
        public string UserName { get; set; } = string.Empty;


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
    }
}