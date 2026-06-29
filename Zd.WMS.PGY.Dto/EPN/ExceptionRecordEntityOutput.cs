using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Zd.WMS.PGY.Dto.EPN
{
    /// <summary>
    /// 异常记录明细输出参数
    /// </summary>  
    public class ExceptionRecordEntityOutput
    {
        /// <summary>
        /// 异常记录内码
        /// </summary>      
        public long BillId { get; set; }

        /// <summary>
        /// 异常记录编码
        /// </summary>      
        public string BillNo { get; set; } = string.Empty;

        /// <summary>
        /// 异常记录行内码
        /// </summary>      
        public long BillEntryId { get; set; }

        /// <summary>
        /// 异常记录行号
        /// </summary>      
        public int BillEntrySeq { get; set; }

        /// <summary>
        /// 异常事件id
        /// </summary>      
        public long ExceptionEventId { get; set; }

        /// <summary>
        /// 异常事件编码
        /// </summary>      
        public string ExceptionEventNumber { get; set; } = string.Empty;

        /// <summary>
        /// 异常事件名称
        /// </summary>      
        public string ExceptionEventName { get; set; } = string.Empty;

        /// <summary>
        /// 异常事件描述
        /// </summary>      
        public string ExceptionEventRemark { get; set; } = string.Empty;

        /// <summary>
        /// 关闭
        /// </summary>      
        public bool IsClosed { get; set; } = false;

        /// <summary>
        /// 关闭时间
        /// </summary>      
        public DateTime? CloseTime { get; set; } = null;

        /// <summary>
        /// 发生时间
        /// </summary>      
        public DateTime CreateTime { get; set; } 

        /// <summary>
        /// 关闭人 id
        /// </summary>      
        public long CloseEmployeeId { get; set; } = 0;

        /// <summary>
        /// 关闭人编码
        /// </summary>      
        public string CloseEmployeeNumber { get; set; } = string.Empty;

        /// <summary>
        /// 关闭人名称
        /// </summary>      
        public string CloseEmployeeName { get; set; } = string.Empty;

        /// <summary>
        /// 设备状态码
        /// </summary>      
        public string EpStatusCode { get; set; } = string.Empty;

        /// <summary>
        /// 设备状态
        /// </summary>      
        public string EpStatus { get; set; } = string.Empty;

    }
}
