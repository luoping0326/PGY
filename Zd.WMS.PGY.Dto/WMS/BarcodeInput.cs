using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using Zd.WMS.PGY.Core;

namespace Zd.WMS.PGY.Dto.WMS
{
    /// <summary>
    /// 条码（输入Dto）
    /// </summary>
    public class BarcodeInput
    {
        /// <summary>
        /// 业务组织编码
        /// </summary>
        public string OrgNumber { get; set; }

        /// <summary>
        /// 业务组织内码
        /// </summary>
        public long OrgId { get; set; }

        /// <summary>
        /// 条码内码
        /// </summary>
        public long BarcodeId { get; set; }

        /// <summary>
        /// 条码编码
        /// </summary>
        public string BarcodeNumber { get; set; }

        /// <summary>
        /// 条码类型
        /// </summary>
        public string BarcodeType { get; set; } = BarcodeTypeEnum.物料码;

        /// <summary>
        /// 入库仓库内码
        /// </summary>
        public long InStockId { get; set; }

        /// <summary>
        /// 入库仓位内码
        /// </summary>
        public long InStockLocId { get; set; }

        /// <summary>
        /// 出库仓库内码
        /// </summary>
        public long OutStockId { get; set; }

        /// <summary>
        /// 出库仓位内码
        /// </summary>
        public long OutStockLocId { get; set; }

        /// <summary>
        /// 物料内码
        /// </summary>
        public long MaterialId { get; set; }

        /// <summary>
        /// 物料编码
        /// </summary>
        public string MaterialNumber { get; set; }

        /// <summary>
        /// 辅助属性内码
        /// </summary>
        public long AuxPropId { get; set; }

        /// <summary>
        /// 计量单位内码
        /// </summary>
        public long UnitId { get; set; }

        /// <summary>
        /// 批号
        /// </summary>
        public string LotText { get; set; }

        /// <summary>
        /// 数量
        /// </summary>
        [JsonConverter(typeof(DecimalConverter))]
        public decimal Qty { get; set; }

        /// <summary>
        /// 生产日期
        /// </summary>
        public DateTime? ProduceDate { get; set; }

        /// <summary>
        /// 有效期至
        /// </summary>
        public DateTime? ExpiryDate { get; set; }

        /// <summary>
        /// 货主类型
        /// </summary>
        public string OwnerTypeId { get; set; }

        /// <summary>
        /// 货主内码
        /// </summary>
        public long OwnerId { get; set; }

        /// <summary>
        /// 保管者类型
        /// </summary>
        public string KeeperTypeId { get; set; }

        /// <summary>
        /// 保管者内码
        /// </summary>
        public long KeeperId { get; set; }

        /// <summary>
        /// 箱号
        /// </summary>
        public string BoxNumber { get; set; }

        /// <summary>
        /// 托盘号
        /// </summary>
        public string PalletNumber { get; set; }

        /// <summary>
        /// 源单据内码
        /// </summary>
        public long SourceBillId { get; set; }

        /// <summary>
        /// 源单据类型
        /// </summary>
        public string SourceBillType { get; set; }

        /// <summary>
        /// 源单据行内码
        /// </summary>
        public long SourceEntryId { get; set; }

        /// <summary>
        /// 源单据编号
        /// </summary>
        public string SourceBillNo { get; set; }

    }
}
