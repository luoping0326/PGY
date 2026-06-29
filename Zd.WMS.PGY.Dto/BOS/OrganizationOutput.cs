using System;

namespace Zd.WMS.PGY.Dto.BOS
{
    /// <summary>
    /// 组织机构（输出Dto）
    /// </summary>
    public class OrganizationOutput
    {
        /// <summary>
        /// 组织机构内码
        /// </summary>
        public long OrgId { get; set; } = 0;

        /// <summary>
        /// 组织机构编码
        /// </summary>
        public string OrgNumber { get; set; } = string.Empty;

        /// <summary>
        /// 组织机构名称
        /// </summary>
        public string OrgName { get; set; } = string.Empty;
    }
}