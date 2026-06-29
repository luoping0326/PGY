using System.Collections.Generic;

namespace Zd.WMS.PGY.Dto.WMS
{
    /// <summary>
    /// 出入库记录（输入Dto）
    /// </summary>
    public class InOutStockRecordInput
    {
        /// <summary>
        /// 业务组织内码
        /// </summary>
        public long OrgId { get; set; } = 0;

        /// <summary>
        /// 操作用户内码
        /// </summary>
        public long OperatorId { get; set; } = 0;

    }
}