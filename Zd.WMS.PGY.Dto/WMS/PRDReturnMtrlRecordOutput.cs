using System;

namespace Zd.WMS.PGY.Dto.WMS
{
    /// <summary>
    /// 生产退料记录（输出Dto）
    /// </summary>
    public class PRDReturnMtrlRecordOutput
    {
        /// <summary>
        /// 单据内码
        /// </summary>
        public long Id { get; set; } = 0;
        /// <summary>
        /// 单据编号
        /// </summary>
        public string BillNo { get; set; } = string.Empty;
        /// <summary>
        /// 日期
        /// </summary>
        public DateTime Date { get; set; }
        /// <summary>
        /// 业务组织内码
        /// </summary>
        public long OrgId { get; set; } = 0;
        /// <summary>
        /// 数据状态
        /// </summary>
        public string DocumentStatus { get; set; } = string.Empty;
        /// <summary>
        /// 操作时间
        /// </summary>
        public DateTime OperateTime { get; set; }
        /// <summary>
        /// 操作用户内码
        /// </summary>
        public long OperatorId { get; set; } = 0;
        /// <summary>
        /// 操作用户编码
        /// </summary>
        public string OperatorNumber { get; set; } = string.Empty;
        /// <summary>
        /// 操作用户名称
        /// </summary>
        public string OperatorName { get; set; } = string.Empty;
    }
}
