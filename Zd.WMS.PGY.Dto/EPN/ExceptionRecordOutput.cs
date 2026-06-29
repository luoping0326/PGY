using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Zd.WMS.PGY.Dto.EPN
{
    /// <summary>
    /// 异常记录输出参数
    /// </summary>  
    public class ExceptionRecordOutput
    {
        /// <summary>
        /// 内码
        /// </summary>
        public long Id { get; set; }

        /// <summary>
        /// 记录编码
        /// </summary>
        public string BillNo { get; set; }

        /// <summary>
        /// 设备id
        /// </summary>      
        public long EquipmentId { get; set; }

        /// <summary>
        /// 设备编码
        /// </summary>      
        public string EquipmentNumber { get; set; }

        /// <summary>
        /// 设备名称
        /// </summary>      
        public string EquipmentName { get; set; }

        /// <summary>
        /// 终端编码 id
        /// </summary>      
        public long TerminalId { get; set; }

        /// <summary>
        /// 终端编码
        /// </summary>      
        public string TerminalNumber { get; set; }

        /// <summary>
        /// 终端名称
        /// </summary>      
        public string TerminalName { get; set; }

        /// <summary>
        /// 制造部门 id
        /// </summary>      
        public long DeptId { get; set; }

        /// <summary>
        /// 制造部门编码
        /// </summary>      
        public string DeptNumber { get; set; }

        /// <summary>
        /// 制造部门名称
        /// </summary>      
        public string DeptName { get; set; }

        /// <summary>
        /// 工序 id
        /// </summary>      
        public long ProcessId { get; set; }

        /// <summary>
        /// 工序编码
        /// </summary>      
        public string ProcessNumber { get; set; }

        /// <summary>
        /// 工序名称
        /// </summary>      
        public string ProcessName { get; set; }

        /// <summary>
        /// 工序计划单
        /// </summary>      
        public string ProcessOrderNo { get; set; }

        /// <summary>
        /// 生产订单号
        /// </summary>      
        public string MoOrderNo { get; set; }

        /// <summary>
        /// 生产订单行号
        /// </summary>      
        public long MoOrderSeq { get; set; }

        /// <summary>
        /// 物料内码
        /// </summary>      
        public long ProductId { get; set; }

        /// <summary>
        /// 物料编码
        /// </summary>      
        public long ProductNumber { get; set; }

        /// <summary>
        /// 物料名称
        /// </summary>      
        public long ProductName { get; set; }

        /// <summary>
        /// 生产订单行内码
        /// </summary>      
        public long MoEntryId { get; set; }

        /// <summary>
        /// 工序列表内码
        /// </summary>      
        public long ProcessSubId { get; set; }

        /// <summary>
        /// 工序汇报记录行内码
        /// </summary>      
        public long ProcessReportEntryId { get; set; }

        /// <summary>
        /// 生产订单内码
        /// </summary>      
        public long MoId { get; set; }

        /// <summary>
        /// 工序汇报记录内码
        /// </summary>      
        public long ProcessReportId { get; set; }

        /// <summary>
        /// 工序计划内码
        /// </summary>      
        public long ProcessPlanId { get; set; }

        /// <summary>
        /// 工序序列内码
        /// </summary>      
        public long ProcessSeqId { get; set; }

        /// <summary>
        /// 单据日期
        /// </summary>      
        public DateTime Date { get; set; }

        /// <summary>
        /// 创建日期
        /// </summary>      
        public DateTime CreateDate { get; set; }

        /// <summary>
        /// 修改日期
        /// </summary>      
        public DateTime ModifyDate { get; set; }

        /// <summary>
        /// 审核日期
        /// </summary>      
        public DateTime ApproveDate { get; set; }

        /// <summary>
        /// 数据状态
        /// </summary>      
        public string DocumentStatus { get; set; }

        /// <summary>
        /// 明细信息
        /// </summary>      
        public List<ExceptionRecordEntityOutput> ExceptionRecordEntityList { get; set; } = new List<ExceptionRecordEntityOutput>();

    }
}
