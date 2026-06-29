using System;

namespace Zd.WMS.PGY.Dto.PTM
{
    /// <summary>
    /// 远程打印记录（输出Dto）
    /// </summary>
    public class RemotePrintOutput
    {
        /// <summary>
        /// 远程打印记录内码
        /// </summary>
        public long Id { get; set; } = 0;

        /// <summary>
        /// 远程打印记录编号
        /// </summary>
        public string BillNo { get; set; } = string.Empty;

        /// <summary>
        /// 单据日期
        /// </summary>
        public DateTime Date { get; set; } = DateTime.Now;


        /// <summary>
        /// 业务组织内码
        /// </summary>
        public long OrgId { get; set; } = 0;

        /// <summary>
        /// 业务组织编码
        /// </summary>
        public string OrgNumber { get; set; } = string.Empty;

        /// <summary>
        /// 业务组织名称
        /// </summary>
        public string OrgName { get; set; } = string.Empty;


        /// <summary>
        /// 操作时间
        /// </summary>
        public DateTime OperateTime { get; set; } = DateTime.Now;


        /// <summary>
        /// 操作终端内码
        /// </summary>
        public long TerminalId { get; set; } = 0;

        /// <summary>
        /// 操作终端编号
        /// </summary>
        public string TerminalNumber { get; set; } = string.Empty;

        /// <summary>
        /// 操作终端姓名
        /// </summary>
        public string TerminalName { get; set; } = string.Empty;


        /// <summary>
        /// 操作用户内码
        /// </summary>
        public long OperatorId { get; set; } = 0;

        /// <summary>
        /// 操作用户编码
        /// </summary>
        public string OperatorNumber { get; set; } = string.Empty;

        /// <summary>
        /// 操作用户名称
        /// </summary>
        public string OperatorName { get; set; } = string.Empty;


        /// <summary>
        /// 操作员工内码
        /// </summary>
        public long EmployeeId { get; set; } = 0;

        /// <summary>
        /// 操作员工编号
        /// </summary>
        public string EmployeeNumber { get; set; } = string.Empty;

        /// <summary>
        /// 操作员工姓名
        /// </summary>
        public string EmployeeName { get; set; } = string.Empty;


        /// <summary>
        /// 打印服务内码
        /// </summary>
        public long PrintServerId { get; set; } = 0;

        /// <summary>
        /// 打印服务编号
        /// </summary>
        public string PrintServerNumber { get; set; } = string.Empty;

        /// <summary>
        /// 打印服务姓名
        /// </summary>
        public string PrintServerName { get; set; } = string.Empty;


        /// <summary>
        /// 打印机名称
        /// </summary>
        public string PrinterName { get; set; } = string.Empty;


        /// <summary>
        /// 条码类型内码
        /// </summary>
        public string PrintFormId { get; set; } = string.Empty;

        /// <summary>
        /// 条码类型姓名
        /// </summary>
        public string PrintFormName { get; set; } = string.Empty;


        /// <summary>
        /// 打印条码内码
        /// </summary>
        public long PrintDataId { get; set; } = 0;

        /// <summary>
        /// 打印条码编码
        /// </summary>
        public string PrintDataNumber { get; set; } = string.Empty;


        /// <summary>
        /// 父级条码内码
        /// </summary>
        public long ParentDataId { get; set; } = 0;

        /// <summary>
        /// 父级条码编码
        /// </summary>
        public string ParentDataNumber { get; set; } = string.Empty;


        /// <summary>
        /// 标签配置内码
        /// </summary>
        public long LabelConfigId { get; set; } = 0;

        /// <summary>
        /// 标签配置编号
        /// </summary>
        public string LabelConfigNumber { get; set; } = string.Empty;

        /// <summary>
        /// 标签配置姓名
        /// </summary>
        public string LabelConfigName { get; set; } = string.Empty;


        /// <summary>
        /// 打印份数
        /// </summary>
        public long PrintCount { get; set; } = 0;


        /// <summary>
        /// 发送结果
        /// </summary>
        public string OperateResult { get; set; } = string.Empty;

        /// <summary>
        /// 发送结果名称
        /// </summary>
        public string OperateResultName { get; set; } = string.Empty;


        /// <summary>
        /// 发送结果
        /// </summary>
        public string OperateMessage { get; set; } = string.Empty;
    }
}