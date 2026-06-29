using System;

namespace Zd.WMS.PGY.Dto
{
    /// <summary>
    /// 单据类型数据（输入Dto）
    /// </summary>
    public class BillTypeData
    {
        /// <summary>
        /// 源单FormId
        /// </summary>
        public virtual string SourceBillFormId { get; set; } = string.Empty;

        /// <summary>
        /// 源单内码
        /// </summary>
        public virtual long SourceBillId { get; set; } = 0;

        /// <summary>
        /// 源单单据类型
        /// </summary>
        public virtual string SourceBillTypeId { get; set; } = string.Empty;

        /// <summary>
        /// 目标单FormId
        /// </summary>
        public virtual string TargetBillFormId { get; set; } = string.Empty;

        /// <summary>
        /// 单据转换规则标识
        /// </summary>
        public virtual string RuleId { get; set; } = string.Empty;

        /// <summary>
        /// 目标单单据类型
        /// </summary>
        public virtual string TargetBillTypeId { get; set; } = string.Empty;
    }
}