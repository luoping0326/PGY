using System;
using Zd.WMS.PGY.Core;

namespace Zd.WMS.PGY.Dto.DCM
{
    /// <summary>
    /// 打印MQ队列消息
    /// </summary>
    public class PrintMQ
    {
        /// <summary>
        /// 打印服务内码
        /// </summary>
        public long PrintServerId { get; set; } = 0;

        /// <summary>
        /// 打印机名称
        /// </summary>
        public string PrinterName { get; set; } = string.Empty;


        /// <summary>
        /// 标签配置内码
        /// </summary>
        public long LabelConfigId { get; set; } = 0;


        /// <summary>
        /// 打印数据标识
        /// </summary>
        public string PrintFormId { get; set; } = string.Empty;

        /// <summary>
        /// 父级数据内码
        /// </summary>
        public long ParentDataId { get; set; } = 0;


        /// <summary>
        /// 打印数据内码
        /// </summary>
        public long PrintDataId { get; set; } = 0;

        /// <summary>
        /// 打印份数
        /// </summary>
        public long PrintCount { get; set; } = 0;


        /// <summary>
        /// 发送时间
        /// </summary>
        public DateTime SendDateTime { get; set; } = DateTime.Now;

        /// <summary>
        /// 发送结果
        /// </summary>
        public int SendResult { get; set; } = (int)OperateResultEnum.成功;

        /// <summary>
        /// 发送错误
        /// </summary>
        public string SendMessage { get; set; } = string.Empty;
    }
}