using System;

namespace Zd.WMS.PGY.Dto.BOS
{
    /// <summary>
    /// 物料（输出Dto）
    /// </summary>
    public class MaterialOutput
    {
        /// <summary>
        /// 物料内码
        /// </summary>
        public long MaterialId { get; set; } = 0;

        /// <summary>
        /// 物料编码
        /// </summary>
        public string MaterialNumber { get; set; } = string.Empty;

        /// <summary>
        /// 物料名称
        /// </summary>
        public string MaterialName { get; set; } = string.Empty;


        /// <summary>
        /// 旧物料编码
        /// </summary>
        public string OldNumber { get; set; } = string.Empty;

        /// <summary>
        /// 规格型号
        /// </summary>
        public string Specification { get; set; } = string.Empty;

        /// <summary>
        /// 助记码（简称）
        /// </summary>
        public string MnemonicCode { get; set; } = string.Empty;

        /// <summary>
        /// 基本单位内码
        /// </summary>
        public long BaseUnitId { get; set; } = 0;

        /// <summary>
        /// 基本单位编码
        /// </summary>
        public string BaseUnitNumber { get; set; } = string.Empty;

        /// <summary>
        /// 基本单位名称
        /// </summary>
        public string BaseUnitName { get; set; } = string.Empty;


        /// <summary>
        /// 物料分组内码
        /// </summary>
        public long MaterialGroupId { get; set; } = 0;

        /// <summary>
        /// 物料分组编码
        /// </summary>
        public string MaterialGroupNumber { get; set; } = string.Empty;

        /// <summary>
        /// 物料分组名称
        /// </summary>
        public string MaterialGroupName { get; set; } = string.Empty;

        /// <summary>
        /// 启用批号管理
        /// </summary>      
        public bool IsBatchManage { get; set; } = false;
    }
}