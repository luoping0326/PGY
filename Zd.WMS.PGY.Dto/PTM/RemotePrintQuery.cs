using System;

namespace Zd.WMS.PGY.Dto.PTM
{
    /// <summary>
    /// 远程打印记录查询（输入Dto）
    /// </summary>
    public class RemotePrintQuery
    {
        /// <summary>
        /// 远程打印记录内码
        /// </summary>
        public long Id { get; set; } = 0;

        /// <summary>
        /// 组织机构内码
        /// </summary>
        public long OrgId { get; set; } = 0;

        /// <summary>
        /// 操作终端内码
        /// </summary>
        public long TerminalId { get; set; } = 0;


        /// <summary>
        /// 条码类型
        /// </summary>
        public string PrintFormId { get; set; } = string.Empty;

        /// <summary>
        /// 父级条码内码
        /// </summary>
        public long ParentDataId { get; set; } = 0;
    }
}