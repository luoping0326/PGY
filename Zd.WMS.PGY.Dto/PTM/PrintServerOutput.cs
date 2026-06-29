using System.Collections.Generic;
using System;

namespace Zd.WMS.PGY.Dto.PTM
{
    /// <summary>
    /// 打印服务（输出Dto）
    /// </summary>
    public class PrintServerOutput
    {
        /// <summary>
        /// 打印服务id
        /// </summary>
        public long PrintServerId { get; set; } = 0;

        /// <summary>
        /// 打印服务编码
        /// </summary>
        public string PrintServerNumber { get; set; } = string.Empty;

        /// <summary>
        /// 打印服务名称
        /// </summary>
        public string PrintServerName { get; set; } = string.Empty;

        /// <summary>
        /// 标识
        /// </summary>
        public string UniqueCode { get; set; } = string.Empty;

        /// <summary>
        /// MQ服务内码
        /// </summary>
        public long MQServerId { get; set; } = 0;

        /// <summary>
        /// MQ服务编码
        /// </summary>
        public string MQServerNumber { get; set; } = string.Empty;

        /// <summary>
        /// MQ服务名称
        /// </summary>
        public string MQServerName { get; set; } = string.Empty;

        /// <summary>
        /// 主机名
        /// </summary>
        public string HostName { get; set; } = string.Empty;

        /// <summary>
        /// 端口号
        /// </summary>
        public int Port { get; set; } = 0;

        /// <summary>
        /// 用户名
        /// </summary>
        public string UserName { get; set; } = string.Empty;

        /// <summary>
        /// 密码
        /// </summary>
        public string Password { get; set; } = string.Empty;

        /// <summary>
        /// 打印机信息集合
        /// </summary>
        public List<PrintServerItemOutput> PrintServerItemOutputList { get; set; } = new List<PrintServerItemOutput>();
    }
}