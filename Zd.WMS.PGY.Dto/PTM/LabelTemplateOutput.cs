using System;

namespace Zd.WMS.PGY.Dto.PTM
{
    /// <summary>
    /// 标签模板（输出Dto）
    /// </summary>
    public class LabelTemplateOutput
    {
        /// <summary>
        /// 标签模板文件内码
        /// </summary>
        public long LabelTemplateId { get; set; } = 0;

        /// <summary>
        /// 标签模板文件编码
        /// </summary>
        public string LabelTemplateNumber { get; set; } = string.Empty;

        /// <summary>
        /// 标签模板文件名称
        /// </summary>
        public string LabelTemplateName { get; set; } = string.Empty;


        /// <summary>
        /// 模板类型
        /// </summary>
        public string TemplateType { get; set; } = string.Empty;


        /// <summary>
        /// 模板内码
        /// </summary>
        public string TemplateId { get; set; } = string.Empty;

        /// <summary>
        /// 模板名称
        /// </summary>
        public string TemplateName { get; set; } = string.Empty;

        
        /// <summary>
        /// 模板数据（套打模板：Xml）
        /// </summary>
        public string TemplateXml { get; set; } = string.Empty;

        /// <summary>
        /// 模板数据（其他模板：文件路径）
        /// </summary>
        public string TemplateUrl { get; set; } = string.Empty;


        /// <summary>
        /// 标签模板文件审核时间
        /// </summary>
        public string TimeStampValue { get; set; } = string.Empty;
    }
}