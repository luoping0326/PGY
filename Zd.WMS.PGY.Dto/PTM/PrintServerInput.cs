using System.Collections.Generic;

namespace Zd.WMS.PGY.Dto.PTM
{
    /// <summary>
    /// 打印服务（输入Dto）
    /// </summary>
    public class PrintServerInput
    {
        /// <summary>
        /// 组织机构内码
        /// </summary>
        public long OrgId { get; set; } = 0;

        /// <summary>
        /// 打印服务id
        /// </summary>
        public long PrintServerId { get; set; } = 0;

        /// <summary>
        /// 标识
        /// </summary>
        public string UniqueCode { get; set; } = string.Empty;

        /// <summary>
        /// 打印服务名称
        /// </summary>
        public string PrintServerName { get; set; } = string.Empty;

        /// <summary>
        /// MQ服务内码
        /// </summary>
        public long MQServerId { get; set; } = 0;


        /// <summary>
        /// 需注册的打印机信息列表
        /// </summary>
        public List<PrintServerItemInput> PrintServerItemInputList { get; set; } = new List<PrintServerItemInput>();

        /// <summary>
        /// 需删除的打印机信息列表
        /// </summary>
        public List<PrintServerItemInput> PrintServerItemDeleteInputList { get; set; } = new List<PrintServerItemInput>();
    }
}