using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Zd.WMS.PGY.Util
{
    /// <summary>
    /// Cloud标准用户接口返回结构
    /// </summary>
    /// <summary>
    /// Cloud标准用户接口返回结构
    /// </summary>
    public class LoginContextDto
    {
        /// <summary>
        /// 消息
        /// </summary>
        public string Message { get; set; }
        /// <summary>
        /// 消息编码
        /// </summary>
        public string MessageCode { get; set; }
        /// <summary>
        /// 登录结果类型
        /// </summary>
        public int LoginResultType { get; set; }
        /// <summary>
        /// 是否通过API验证成功
        /// </summary>
        public bool IsSuccessByAPI {get;set; }
        /// <summary>
        /// 登录上下文
        /// </summary>
        public LoginContext Context { get; set; }
    }

    /// <summary>
    /// 登录上下文
    /// </summary>
    public class LoginContext
    {
        /// <summary>
        /// 数据库标识
        /// </summary>
        public string DBid { get; set; }
        /// <summary>
        /// 用户内码
        /// </summary>
        public long UserId { get; set; }
        /// <summary>
        /// 用户名称
        /// </summary>
        public string UserName { get; set; }
    }
}
