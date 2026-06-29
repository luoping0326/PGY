using System;

namespace Zd.WMS.PGY.Dto.BOS
{
    /// <summary>
    /// 员工查询（输入Dto）
    /// </summary>
    public class EmpinfoQuery
    {
        /// <summary>
        /// 组织机构内码
        /// </summary>
        public long OrgId { get; set; } = 0;

        /// <summary>
        /// 部门内码
        /// </summary>
        public long DepartmentId { get; set; } = 0;
    }
}