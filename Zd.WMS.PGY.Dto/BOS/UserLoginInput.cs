using System;

namespace Zd.WMS.PGY.Dto.BOS
{
    /// <summary>
    /// 用户登录（输入Dto）
    /// </summary>
    public class UserLoginInput
    {
        /// <summary>
        /// 网站地址
        /// </summary>
        public string BaseUrl { get; set; } = string.Empty;

        /// <summary>
        /// 数据中心
        /// </summary>
        public string DataCenterId { get; set; } = string.Empty;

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