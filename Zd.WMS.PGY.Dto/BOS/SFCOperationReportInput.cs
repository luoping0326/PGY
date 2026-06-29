using System.Collections.Generic;
using System;

namespace Zd.WMS.PGY.Dto.BOS
{
    /// <summary>
    /// 工序汇报（输入Dto）
    /// </summary>
    public class SFCOperationReportInput
    {
        /// <summary>
        /// 工序计划内码
        /// </summary>
        public long SFCOperationPlanningId { get; set; } = 0;

        /// <summary>
        /// 工序计划->工序序列单据体行内码
        /// </summary>
        public long SFCOperationPlanningEntryId { get; set; } = 0;

        /// <summary>
        /// 工序计划->工序信息子单据体行内码
        /// </summary>
        public long SFCOperationPlanningDetailId { get; set; } = 0;


        /// <summary>
        /// 自动审核
        /// </summary>
        public bool IsAutoAudit { get; set; } = false;

        /// <summary>
        /// 返修汇报标志
        /// </summary>
        public bool IsReworkRpt { get; set; } = false;


        /// <summary>
        /// 合格数量
        /// </summary>
        public decimal QuaQty { get; set; } = 0;

        /// <summary>
        /// 损耗数量
        /// </summary>
        public decimal WastageQty { get; set; } = 0;

        /// <summary>
        /// 工废数量
        /// </summary>
        public decimal ProcessFailQty { get; set; } = 0;

        /// <summary>
        /// 料废数量
        /// </summary>
        public decimal MaterialFailQty { get; set; } = 0;

        /// <summary>
        /// 待返修数量
        /// </summary>
        public decimal ReworkQty { get; set; } = 0;

        /// <summary>
        /// 完工数量
        /// </summary>
        public decimal FinishQty { get; set; } = 0;


        /// <summary>
        /// 班组内码
        /// </summary>
        public long ShiftGroupId { get; set; } = 0;

        /// <summary>
        /// 班次内码
        /// </summary>
        public long ShiftSliceId { get; set; } = 0;
        

        /// <summary>
        /// 资源内码
        /// </summary>
        public long ResourceId { get; set; } = 0;

        /// <summary>
        /// 设备内码
        /// </summary>
        public long EquipmentId { get; set; } = 0;


        /// <summary>
        /// 开始时间
        /// </summary>
        public DateTime? ProcessStartTime { get; set; } = null;

        /// <summary>
        /// 结束时间
        /// </summary>
        public DateTime? ProcessEndTime { get; set; } = null;

        /// <summary>
        /// 实际工价
        /// </summary>
        public decimal ActualWage { get; set; } = 0;

        /// <summary>
        /// 备注
        /// </summary>
        public string Remark { get; set; } = string.Empty;

        /// <summary>
        /// 操作工内码集合
        /// </summary>
        public List<long> EmpIdList { get; set; } = new List<long>();

        public List<EmpinfoDto> EmpinfoList { get; set; }

        /// <summary>
        /// 员工信息Dto
        /// </summary>
        public class EmpinfoDto
        {
            /// <summary>
            /// 员工内码
            /// </summary>
            public long EmpinfoId { get; set; } = 0;

            /// <summary>
            /// 设备内码
            /// </summary>
            public long EquipmentIdD { get; set;} = 0;

            /// <summary>
            /// 工时
            /// </summary>
            public decimal WorkTime { get; set; } = 0;

            /// <summary>
            /// 资源内码
            /// </summary>
            public long ResourceIdD { get; set; } = 0;  

            /// <summary>
            /// 报工合格数量
            /// </summary>
            public decimal QualifiedQty { get; set; } = 0;


            /// <summary>
            /// 报工不合格数量
            /// </summary>
            public decimal UnQualifiedQty { get; set; } = 0;
        }
    }
}