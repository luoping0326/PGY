using System;

namespace Zd.WMS.PGY.Dto
{
    /// <summary>
    /// 辅助资料（输出Dto）
    /// </summary>
    public class AssistantDataDetailOutput
    {
        /// <summary>
        /// 使用组织内码
        /// </summary>
        public virtual long UseOrgId { get; set; } = 0;


        /// <summary>
        /// 辅助资料类别内码
        /// </summary>
        public virtual string AssistantDataId { get; set; } = string.Empty;

        /// <summary>
        /// 辅助资料类别编码
        /// </summary>
        public virtual string AssistantDataNumber { get; set; } = string.Empty;

        /// <summary>
        /// 辅助资料类别名称
        /// </summary>
        public virtual string AssistantDataName { get; set; } = string.Empty;

        /// <summary>
        /// 辅助资料类别描述
        /// </summary>
        public virtual string AssistantDataDescription { get; set; } = string.Empty;


        /// <summary>
        /// 辅助资料序号
        /// </summary>
        public virtual int AssistantDataDetailSeq { get; set; } = 0;

        /// <summary>
        /// 辅助资料内码
        /// </summary>
        public virtual string AssistantDataDetailId { get; set; } = string.Empty;

        /// <summary>
        /// 辅助资料编码
        /// </summary>
        public virtual string AssistantDataDetailNumber { get; set; } = string.Empty;

        /// <summary>
        /// 辅助资料名称
        /// </summary>
        public virtual string AssistantDataDetailName { get; set; } = string.Empty;

        /// <summary>
        /// 辅助资料描述
        /// </summary>
        public virtual string AssistantDataDetailDescription { get; set; } = string.Empty;
    }
}