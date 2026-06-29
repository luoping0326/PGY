
namespace Zd.WMS.PGY.Dto.BOS
{
    /// <summary>
    /// 工序汇报业务参数（输出Dto）
    /// </summary>
    public class SFCOptRptParamOutput
    {
        /// <summary>
        /// 操作工选择条件
        /// </summary>
        public string EmployeeFilter { get; set; } = string.Empty;

        /// <summary>
        /// 操作工选择条件名称
        /// </summary>
        public string EmployeeFilterName { get; set; } = string.Empty;


        /// <summary>
        /// 设备选择条件
        /// </summary>
        public string EquipmentFilter { get; set; } = string.Empty;

        /// <summary>
        /// 设备选择条件名称
        /// </summary>
        public string EquipmentFilterName { get; set; } = string.Empty;
    }
}