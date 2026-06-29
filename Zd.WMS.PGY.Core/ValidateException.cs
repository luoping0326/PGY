using System;

namespace Zd.WMS.PGY.Core
{
    /// <summary>
    /// 验证异常
    /// </summary>
    public class ValidateException : Exception
    {
        /// <summary>
        /// 初始化验证异常
        /// </summary>
        /// <param name="message">异常消息</param>
        public ValidateException(string message) : base(message)
        {

        }
    }
}