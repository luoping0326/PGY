using System.Collections.Generic;
using Zd.WMS.PGY.Core;
namespace Zd.WMS.PGY.Dto.PLN
{
    /// <summary>
    /// 工单输入
    /// </summary>
    public class WorkOrderInput
    {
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
        /// 设备 id
        /// </summary>      
        public long EquipmentId { get; set; }

        /// <summary>
        /// 工序id
        /// </summary>      
        public long ProcessId { get; set; }

    }
}