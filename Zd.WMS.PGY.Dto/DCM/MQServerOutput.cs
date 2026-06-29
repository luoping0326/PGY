using System;

namespace Zd.WMS.PGY.Dto.DCM
{
    /// <summary>
    /// MQ服务（输出Dto）
    /// </summary>
    public class MQServerOutput
    {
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
    }
}