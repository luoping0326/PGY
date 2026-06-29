using System;

namespace Zd.WMS.PGY.Dto.BOS
{
    /// <summary>
    /// 物料（输入Dto）
    /// </summary>
    public class MaterialInput
    {
        /// <summary>
        /// 组织内码
        /// </summary>
        public long OrgId { get; set; } = 0;

        /// <summary>
        /// 物料内码
        /// </summary>
        public long MaterialId { get; set; } = 0;

        /// <summary>
        /// 查询条件（编码、名称、规格型号）
        /// </summary>
        public string SearchInfo { get; set; } = string.Empty;

        /// <summary>
        /// 物料编码
        /// </summary>
        public string MaterialNumber { get; set; } = string.Empty;

        /// <summary>
        /// 物料名称
        /// </summary>
        public string MaterialName { get; set; } = string.Empty;

        /// <summary>
        /// 规格型号
        /// </summary>
        public string Specification { get; set; } = string.Empty;

    }
}