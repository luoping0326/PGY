using System.Collections.Generic;
using Zd.WMS.PGY.Core;
namespace Zd.WMS.PGY.Dto.BOS
{
    /// <summary>
    /// 工序计划（完整：工序计划、工序序列、本道工序、下道工序）（查询Dto）
    /// </summary>
    public class SFCOperationPlanningFullQuery
    {
        /// <summary>
        /// 操作类型
        /// </summary>
        public string OperateType { get; set; } = SFC_OperationPlanning_OperateTypeEnum.工序汇报;


        /// <summary>
        /// 加工组织内码
        /// </summary>
        public long OrgId { get; set; } = 0;


        /// <summary>
        /// 工序计划内码
        /// </summary>
        public long Id { get; set; } = 0;

        /// <summary>
        /// 工序计划内码集合
        /// </summary>
        public List<long> IdList { get; set; } = new List<long>();


        /// <summary>
        /// 工序计划编号
        /// </summary>
        public string BillNo { get; set; } = string.Empty;

        /// <summary>
        /// 工序计划编号集合
        /// </summary>
        public List<string> BillNoList { get; set; } = new List<string>();


        /// <summary>
        /// 加工车间内码
        /// </summary>
        public long DepartmentId { get; set; } = 0;

        /// <summary>
        /// 加工中心内码
        /// </summary>
        public long WorkCenterId { get; set; } = 0;

        /// <summary>
        /// 作业内码
        /// </summary>
        public long ProcessId { get; set; } = 0;
    }
}