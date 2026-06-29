using System;

namespace Zd.WMS.PGY.Dto
{
    /// <summary>
    /// WebApi 接口返回统一结构
    /// <para>所有接口统一使用此 DTO 返回，便于前端统一处理成功/失败逻辑</para>
    /// </summary>
    public class HttpResult
    {
        /// <summary>
        /// 执行是否成功
        /// </summary>
        public virtual bool success { get; set; } = false;

        /// <summary>
        /// 按约定接口要返回的数据（成功时填充业务数据，失败时为 null）
        /// </summary>
        public virtual object data { get; set; } = null;

        /// <summary>
        /// 成功提示或错误消息（成功时为"保存成功"等，失败时为异常信息）
        /// </summary>
        public virtual string message { get; set; } = string.Empty;
    }
}