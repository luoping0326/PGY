using System.Collections.Generic;
using Zd.WMS.PGY.Core;
namespace Zd.WMS.PGY.Dto.PLN
{
    /// <summary>
    /// 工单（工序计划）（查询Dto）
    /// </summary>
    public class WorkOrderQuery
    {
        /// <summary>
        /// 状态
        /// </summary>
        public List<string> StatusList { get; set; }

        /// <summary>
        /// 组织内码
        /// </summary>
        public long OrgId { get; set; } = 0;

        /// <summary>
        /// 工序计划内码
        /// </summary>
        public long Id { get; set; } = 0;

        /// <summary>
        /// 工序计划工序序列行内码
        /// </summary>
        public long EntryId { get; set; } = 0;

        /// <summary>
        /// 工序计划工序列表行内码
        /// </summary>
        public long DetailId { get; set; } = 0;

        /// <summary>
        /// 工序计划内码集合
        /// </summary>
        public List<long> IdList { get; set; } = new List<long>();

        /// <summary>
        /// 工序计划编号
        /// </summary>
        public string BillNo { get; set; } = string.Empty;

        /// <summary>
        /// 加工车间内码
        /// </summary>
        public long DeptId { get; set; } = 0;

        /// <summary>
        /// 工序内码
        /// </summary>
        public long ProcessId { get; set; } = 0;
    }
}