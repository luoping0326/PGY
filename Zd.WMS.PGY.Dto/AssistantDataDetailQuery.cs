using System;

namespace Zd.WMS.PGY.Dto
{
    /// <summary>
    /// 辅助资料查询（输入Dto）
    /// </summary>
    public class AssistantDataDetailQuery
    {
        /// <summary>
        /// 组织机构内码
        /// </summary>
        public virtual long OrgId { get; set; } = 0;

        /// <summary>
        /// 辅助资料类别编码
        /// </summary>
        public virtual string AssistantDataNumber { get; set; } = string.Empty;
    }
}