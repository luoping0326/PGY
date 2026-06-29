using System;

namespace Zd.WMS.PGY.Dto.PTM
{
    /// <summary>
    /// 标签配置（输出Dto）
    /// </summary>
    public class LabelConfigOutput
    {
        /// <summary>
        /// 标签配置内码
        /// </summary>
        public long LabelConfigId { get; set; } = 0;

        /// <summary>
        /// 标签配置编码
        /// </summary>
        public string LabelConfigNumber { get; set; } = string.Empty;

        /// <summary>
        /// 标签配置名称
        /// </summary>
        public string LabelConfigName { get; set; } = string.Empty;


        /// <summary>
        /// 标签类型
        /// </summary>
        public string LabelType { get; set; } = string.Empty;


        /// <summary>
        /// 标签模板内码
        /// </summary>
        public long LabelTemplateId { get; set; } = 0;

        /// <summary>
        /// 标签模板编码
        /// </summary>
        public string LabelTemplateNumber { get; set; } = string.Empty;

        /// <summary>
        /// 标签模板名称
        /// </summary>
        public string LabelTemplateName { get; set; } = string.Empty;


        /// <summary>
        /// 来源单据
        /// </summary>
        public string LabelSourceBill { get; set; } = string.Empty;


        /// <summary>
        /// 模板类型
        /// </summary>
        public string TemplateType { get; set; } = string.Empty;

        /// <summary>
        /// 物料品级
        /// </summary>
        public string MaterialLevel { get; set; } = string.Empty;

        /// <summary>
        /// 模板内码
        /// </summary>
        public string TemplateId { get; set; } = string.Empty;

        /// <summary>
        /// 模板名称
        /// </summary>
        public string TemplateName { get; set; } = string.Empty;
        

        /// <summary>
        /// 适用客户内码
        /// </summary>
        public long CustomerId { get; set; } = 0;

        /// <summary>
        /// 适用客户编码
        /// </summary>
        public string CustomerNumber { get; set; } = string.Empty;

        /// <summary>
        /// 适用客户名称
        /// </summary>
        public string CustomerName { get; set; } = string.Empty;


        /// <summary>
        /// 打印机类型内码
        /// </summary>
        public long PrinterTypeId { get; set; } = 0;

        /// <summary>
        /// 打印机类型编码
        /// </summary>
        public string PrinterTypeNumber { get; set; } = string.Empty;

        /// <summary>
        /// 打印机类型名称
        /// </summary>
        public string PrinterTypeName { get; set; } = string.Empty;


        /// <summary>
        /// 打印机名称
        /// </summary>
        public string PrinterName { get; set; } = string.Empty;

        /// <summary>
        /// 打印份数
        /// </summary>
        public long PrintCount { get; set; } = 1;
    }
}