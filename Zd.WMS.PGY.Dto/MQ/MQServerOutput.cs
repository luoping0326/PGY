using System;

namespace Zd.WMS.PGY.Dto.MQ
{
    /// <summary>
    /// MQ服务器（输出Dto）
    /// </summary>
    public class MQServerOutput
    {
        /// <summary>
        /// 端口号
        /// </summary>
        public int Port { get; set; } = 0;

        /// <summary>
        /// 主机名
        /// </summary>
        public string HostName { get; set; } = string.Empty;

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