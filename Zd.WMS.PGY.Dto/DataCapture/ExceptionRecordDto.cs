using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Zd.WMS.PGY.Dto.EPN;

namespace Zd.WMS.PGY.Dto.DataCapture
{
    public class DcExceptionRecordInput
    {
        /// <summary>
        /// 业务组织
        /// </summary>
        public long OrgId { get; set; } = 0;

        /// <summary>
        /// 业务组织编码
        /// </summary>
        public string OrgNumber { get; set; }

        /// <summary>
        /// 异常发生时间
        /// </summary>      
        public DateTime ExceptionTime { get; set; }

        /// <summary>
        /// 条码号
        /// </summary>      
        public string BarcodeNumber { get; set; }

        /// <summary>
        /// 明细信息
        /// </summary>      
        public List<DcExceptionRecordEntityInput> EntityList { get; set; } = new List<DcExceptionRecordEntityInput>();
    }

    /// <summary>
    /// 明细信息
    /// </summary>
    public class DcExceptionRecordEntityInput
    {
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
