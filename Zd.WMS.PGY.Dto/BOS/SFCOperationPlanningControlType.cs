namespace Zd.WMS.PGY.Dto.BOS
{
    /// <summary>
    /// 工序检验控制方式
    /// </summary>
    public class SFCOperationPlanningControlType
    {
        /// <summary>
        /// 是否首检
        /// </summary>
        public bool IsFirstInspect { get; set; }

        /// <summary>
        /// 检验控制方式
        /// </summary>
        public string InspectControlType { get; set; }

        /// <summary>
        /// 首检状态
        /// </summary>
        public string InspectStatus { get; set; }
    }
}
