using System.Collections.Generic;

namespace Zd.WMS.PGY.Dto.BOS
{ 
    /// <summary>
    /// 工序计划查询（输入Dto）
    /// </summary>
    public class SFCOperationPlanningQuery
    {
        /// <summary>
        /// 组织机构内码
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
    }
}