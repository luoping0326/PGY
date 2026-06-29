using System;

namespace Zd.WMS.PGY.Dto.WMS
{
    /// <summary>
    /// 条码（输出Dto）
    /// </summary>
    public class BarcodeOutput
    {
        /// <summary>
        /// 条码内码
        /// </summary>
        public long Id { get; set; }

        /// <summary>
        /// 条码编码
        /// </summary>
        public string Number { get; set; }

        /// <summary>
        /// 条码名称
        /// </summary>
        public string Name { get; set; }

        /// <summary>
        /// 使用组织内码
        /// </summary>
        public long UseOrgId { get; set; }

        /// <summary>
        /// 仓库内码
        /// </summary>
        public long StockId { get; set; }

        /// <summary>
        /// 仓库编码
        /// </summary>
        public string StockNumber { get; set; }

        /// <summary>
        /// 仓库名称
        /// </summary>
        public string StockName { get; set; }

        /// <summary>
        /// 仓位内码
        /// </summary>
        public long StockLocId { get; set; }

        /// <summary>
        /// 组织物料内码
        /// </summary>
        public long OrgMaterialId { get; set; }

        /// <summary>
        /// 组织物料编码
        /// </summary>
        public string OrgMaterialNumber { get; set; }

        /// <summary>
        /// 组织物料名称
        /// </summary>
        public string OrgMaterialName { get; set; }

        /// <summary>
        /// 物料内码
        /// </summary>
        public long MaterialId { get; set; }

        /// <summary>
        /// 物料编码
        /// </summary>
        public string MaterialNumber { get; set; }

        /// <summary>
        /// 物料名称
        /// </summary>
        public string MaterialName { get; set; }

        /// <summary>
        /// 辅助属性内码
        /// </summary>
        public long AuxPropId { get; set; }

        /// <summary>
        /// 计量单位内码
        /// </summary>
        public long UnitId { get; set; }

        /// <summary>
        /// 计量单位编码
        /// </summary>
        public string UnitNumber { get; set; }

        /// <summary>
        /// 计量单位名称
        /// </summary>
        public string UnitName { get; set; }

        /// <summary>
        /// 批号
        /// </summary>
        public string LotText { get; set; }

        /// <summary>
        /// 组织数量
        /// </summary>
        public decimal OrgQty { get; set; }

        /// <summary>
        /// 入库数量
        /// </summary>
        public decimal InStockQty { get; set; }

        /// <summary>
        /// 入库辅数量
        /// </summary>
        public decimal InStockAuxQty { get; set; }

        /// <summary>
        /// 出库数量
        /// </summary>
        public decimal OutStockQty { get; set; }

        /// <summary>
        /// 退货数量
        /// </summary>
        public decimal ReturnQty { get; set; }

        /// <summary>
        /// 数量
        /// </summary>
        public decimal Qty { get; set; }

        /// <summary>
        /// 库存数量
        /// </summary>
        public decimal InventoryQty { get; set; }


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
        /// 创建日期
        /// </summary>
        public DateTime CreateDate { get; set; }

        /// <summary>
        /// 数据状态
        /// </summary>
        public string DocumentStatus { get; set; }
    }
}
