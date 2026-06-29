using System;

namespace Zd.WMS.PGY.Core
{
    /// <summary>
    /// 交互确认异常
    /// </summary>
    public class InteractionException : Exception
    {
        /// <summary>
        /// 交互确认表单标识
        /// </summary>
        private readonly string _interactionFormId;

        /// <summary>
        /// 获取交互确认表单标识
        /// </summary>
        public virtual string InteractionFormId
        {
            get { return this._interactionFormId; }
        }

        /// <summary>
        /// 初始化交互确认异常
        /// </summary>
        /// <param name="message">异常消息</param>
        /// <param name="interactionFormId">交互确认表单标识</param>
        public InteractionException(string message, string interactionFormId) : base(message)
        {
            this._interactionFormId = interactionFormId;
        }
    }
}