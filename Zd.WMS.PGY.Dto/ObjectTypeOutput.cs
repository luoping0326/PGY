using System;

namespace Zd.WMS.PGY.Dto
{
    /// <summary>
    /// 对象类型（输出Dto）
    /// </summary>
    public class ObjectTypeOutput
    {
        /// <summary>
        /// 对象类型内码
        /// </summary>
        public virtual string Id { get; set; } = string.Empty;

        /// <summary>
        /// 对象类型名称
        /// </summary>
        public virtual string Name { get; set; } = string.Empty;

        /// <summary>
        /// 内核XML
        /// </summary>
        public virtual string KernelXml { get; set; } = string.Empty;
    }
}