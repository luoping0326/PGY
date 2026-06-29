using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Zd.WMS.PGY.Dto.EPN
{
    /// <summary>
    /// 异常记录明细输入参数
    /// </summary>  
    public class ExceptionRecordEntityInput
    {
        /// <summary>
        /// 异常事件内码
        /// </summary>      
        public long ExceptionEventId { get; set; }

        /// <summary>
        /// 关闭
        /// </summary>      
        public bool IsClosed { get; set; } = false;

        /// <summary>
        /// 关闭时间
        /// </summary>      
        public DateTime? CloseTime { get; set; } = null;

        /// <summary>
        /// 关闭人 id
        /// </summary>      
        public long CloseEmployeeId { get; set; } = 0;

        /// <summary>
        /// 设备状态码
        /// </summary>      
        public string EpStatusCode { get; set; }

        /// <summary>
        /// 设备状态
        /// </summary>      
        public string EpStatus { get; set; }


    }
}
