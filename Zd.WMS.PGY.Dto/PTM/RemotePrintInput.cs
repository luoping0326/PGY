using System.Collections.Generic;

namespace Zd.WMS.PGY.Dto.PTM
{
    /// <summary>
    /// 远程打印记录（输入Dto）
    /// </summary>
    public class RemotePrintInput
    {
        /// <summary>
        /// 组织机构内码
        /// </summary>
        public long OrgId { get; set; } = 0;

        /// <summary>
        /// 操作终端内码
        /// </summary>
        public long TerminalId { get; set; } = 0;

        /// <summary>
        /// 操作用户内码
        /// </summary>
        public long OperatorId { get; set; } = 0;

        /// <summary>
        /// 操作员工内码
        /// </summary>
        public long EmployeeId { get; set; } = 0;


        /// <summary>
        /// 远程打印记录内码集合
        /// </summary>
        public List<long> RemotePrintIdList { get; set; } = new List<long>();
    }
}