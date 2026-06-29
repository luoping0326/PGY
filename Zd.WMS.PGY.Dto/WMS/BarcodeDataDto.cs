using Newtonsoft.Json;
using System;
using System.Collections.Generic;

namespace Zd.WMS.PGY.Dto.WMS
{
    /// <summary>
    /// 条码信息 DTO（输入/输出通用）
    /// <para>用于在扫码作业中传递条码及其关联的物料、单位、仓库、批号、数量等信息</para>
    /// </summary>
    public class BarcodeDataDto
    {
        #region 基础信息
        /// <summary>
        /// 序号
        /// </summary>
        public int Seq { get; set; } = 0;

        /// <summary>
        /// 组织机构内码
        /// </summary>
        public long OrgId { get; set; } = 0;

        /// <summary>
        /// 条码内码
        /// </summary>
        public long BarcodeId { get; set; } = 0;

        /// <summary>
        /// 条码编码
        /// </summary>
        public string BarcodeNumber { get; set; } = string.Empty;

        /// <summary>
        /// 物料内码
        /// </summary>
        public long MaterialId { get; set; } = 0;

        /// <summary>
        /// 物料编码
        /// </summary>
        public string MaterialNumber { get; set; } = string.Empty;

        /// <summary>
        /// 旧物料编码
        /// </summary>
        public string MaterialOldNumber { get; set; } = string.Empty;

        /// <summary>
        /// 物料名称
        /// </summary>
        public string MaterialName { get; set; } = string.Empty;

        /// <summary>
        /// 规格型号
        /// </summary>
        public string Specification { get; set; } = string.Empty;

        /// <summary>
        /// 启用批号管理
        /// </summary>
        public bool IsBatchManage { get; set; } = false;

        /// <summary>
        /// 启用保质期管理
        /// </summary>
        public bool IsKFPeriod { get; set; } = false;

        /// <summary>
        /// 辅助属性
        /// </summary>
        public long AuxPropId { get; set; } = 0;

        /// <summary>
        /// 辅助属性编码
        /// </summary>
        public string AuxPropNumber { get; set; } = string.Empty;

        /// <summary>
        /// 辅助属性名称
        /// </summary>
        public string AuxPropName { get; set; } = string.Empty;

        /// <summary>
        /// 辅助属性全名称（编码+名称）
        /// </summary>
        public string AuxPropFullName { get; set; } = string.Empty;

        /// <summary>
        /// 计量单位内码
        /// </summary>
        public long UnitId { get; set; } = 0;

        /// <summary>
        /// 计量单位编码
        /// </summary>
        public string UnitNumber { get; set; } = string.Empty;

        /// <summary>
        /// 计量单位名称
        /// </summary>
        public string UnitName { get; set; } = string.Empty;

        /// <summary>
        /// 辅助单位内码
        /// </summary>
        public long AuxUnitId { get; set; } = 0;

        /// <summary>
        /// 辅助单位编码
        /// </summary>
        public string AuxUnitNumber { get; set; } = string.Empty;

        /// <summary>
        /// 辅助单位名称
        /// </summary>
        public string AuxUnitName { get; set; } = string.Empty;

        /// <summary>
        /// 批号
        /// </summary>
        public string LotText { get; set; } = string.Empty;

        /// <summary>
        /// 入库日期
        /// </summary>
        public DateTime? InStockDate { get; set; } = null;

        /// <summary>
        /// 仓库内码
        /// </summary>
        public long StockId { get; set; } = 0;

        /// <summary>
        /// 仓位内码
        /// </summary>
        public long StockLocId { get; set; } = 0;

        /// <summary>
        /// 仓库描述（名称+编码等）
        /// </summary>
        public string StockDescription { get; set; } = string.Empty;

        /// <summary>
        /// 数量（实盘/扫码数量）
        /// </summary>
        [JsonConverter(typeof(DecimalConverter))]
        public decimal Qty { get; set; }

        /// <summary>
        /// ERP盘点作业分录内码（对应 T_STK_STKCOUNTINPUTENTRY.FENTRYID）
        /// </summary>
        public long StockCountInputEntryId { get; set; } = 0;

        #endregion
    }
}