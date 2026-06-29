using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Zd.WMS.PGY.Dto.EPN
{
    /// <summary>
    /// 异常记录查询参数
    /// </summary>  
    public class ExceptionRecordSearchInput
    {
        /// <summary>
        /// 业务组织
        /// </summary>
        public long OrgId { get; set; }

        /// <summary>
        /// 设备 id
        /// </summary>      
        public long EquipmentId { get; set; }

        /// <summary>
        /// 生产订单编号
        /// </summary>      
        public string MoOrderNo { get; set; }

        /// <summary>
        /// 生产订单行号
        /// </summary>      
        public long MoOrderSeq { get; set; }

        /// <summary>
        /// 工序计划编号
        /// </summary>      
        public string ProcessPlanNo { get; set; }

        /// <summary>
        /// 工序id
        /// </summary>      
        public long ProcessId { get; set; }

        /// <summary>
        /// 物料id
        /// </summary>      
        public long MateiralId { get; set; }

        /// <summary>
        /// 在制条码号
        /// </summary>      
        public string BarcodeNumber { get; set; }

        /// <summary>
        /// 生产订单内码
        /// </summary>      
        public long MoId { get; set; }

        /// <summary>
        /// 生产订单行内码
        /// </summary>      
        public long MoEntryId { get; set; }

        /// <summary>
        /// 工序计划内码
        /// </summary>      
        public long ProcessPlanId { get; set; }
    }
}
