using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Zd.WMS.PGY.Dto
{
    /// <summary>
    /// MES到ERP单据设置Dto
    /// </summary>
    public class MESToERPBillSetDto
    {
        /// <summary>
        /// ERP源单标识Key
        /// </summary>
        public string ERPSourceBillFormId { get; set; } = string.Empty;

        /// <summary>
        /// ERP源单内码
        /// </summary>
        public long ERPSourceBillId { get; set; } = 0;

        /// <summary>
        /// ERP源单编号
        /// </summary>
        public string ERPSourceBillNo { get; set; } = string.Empty;

        /// <summary>
        /// ERP源单行内码
        /// </summary>
        public long ERPSourceEntryId { get; set; } = 0;

        /// <summary>
        /// ERP源单行号
        /// </summary>
        public long ERPSourceEntrySeq { get; set; } = 0;

        /// <summary>
        /// ERP目标单标识Key
        /// </summary>
        public string ERPTargetBillFormId { get; set; } = string.Empty;

        /// <summary>
        /// 退料类型（生产退料、委外退料需要）
        /// </summary>
        public string ReturnType { get; set; } = string.Empty;

        /// <summary>
        /// 退料类型（生产退料、委外退料需要）
        /// </summary>
        public string ReturnReasonId { get; set; } = string.Empty;

        /// <summary>
        /// 入库类型（生产入库需要）
        /// </summary>
        public string InStockType { get; set; } = string.Empty;

        /// <summary>
        /// 退货类型（销售退货需要）
        /// </summary>
        public string SALReturnType { get; set; } = string.Empty;

        /// <summary>
        /// 补料原因（生产补料、委外补料需要）
        /// </summary>
        public string FeedReasonId { get; set; } = string.Empty;

        /// <summary>
        /// 物料内码
        /// </summary>
        public long MaterialId { get; set; } = 0;

        /// <summary>
        /// 计量单位内码
        /// </summary>
        public long UnitId { get; set; } = 0;

        /// <summary>
        /// 辅助属性内码
        /// </summary>
        public long AuxPropId { get; set; } = 0;

        /// <summary>
        /// 批号
        /// </summary>
        public string LotText { get; set; } = string.Empty;

        /// <summary>
        /// 仓库内码(出库/入库时使用该字段，调拨时是调出仓库)
        /// </summary>
        public long StockId { get; set; } = 0;

        /// <summary>
        /// 仓位内码(出库/入库时使用该字段，调拨时是调出仓位)
        /// </summary>
        public long StockLocId { get; set; } = 0;

        /// <summary>
        /// 仓库内码(出库/入库时不使用该字段，调拨时是调入仓库)
        /// </summary>
        public long StockId2 { get; set; } = 0;

        /// <summary>
        /// 仓位内码(出库/入库时不使用该字段，调拨时是调入仓位)
        /// </summary>
        public long StockLocId2 { get; set; } = 0;

        /// <summary>
        /// 生产工单编号
        /// </summary>
        public string WorkOrderBillNo { get; set; } = string.Empty;

        /// <summary>
        /// 生产工单内码
        /// </summary>
        public long WorkOrderId { get; set; } = 0;

        /// <summary>
        /// 生产日期
        /// </summary>
        public DateTime? ProduceDate { get; set; } = null;

        /// <summary>
        /// 失效日期
        /// </summary>
        public DateTime? ExpiryDate { get; set; } = null;

        /// <summary>
        /// 备注
        /// </summary>
        public string Remark { get; set; } = string.Empty;

        /// <summary>
        /// 应收数量
        /// </summary>
        public decimal MustQty { get; set; } = 0;

        /// <summary>
        /// 数量
        /// </summary>
        public decimal Qty { get; set; } = 0;

        /// <summary>
        /// 库存状态内码
        /// </summary>
        public long StockStatusId { get; set; }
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
        /// 库存状态内码2
        /// </summary>
        public long StockStatusId2 { get; set; }
        /// <summary>
        /// 货主类型2
        /// </summary>
        public string OwnerTypeId2 { get; set; }
        /// <summary>
        /// 货主内码2
        /// </summary>
        public long OwnerId2 { get; set; }
        /// <summary>
        /// 保管者类型2
        /// </summary>
        public string KeeperTypeId2 { get; set; }
        /// <summary>
        /// 保管者内码2
        /// </summary>
        public long KeeperId2 { get; set; }
        /// <summary>
        /// BOM内码
        /// </summary>
        public long BomId { get; set; }
        /// <summary>
        /// MTO号
        /// </summary>
        public string MtoNo { get; set; }
        /// <summary>
        /// 应发辅数量
        /// </summary>
        public decimal MustAuxQty { get; set; }
        /// <summary>
        /// 辅数量
        /// </summary>
        public decimal AuxQty { get; set; }
        /// <summary>
        /// 其他单据内码
        /// </summary>
        public long OtherBillId { get; set; }
        /// <summary>
        /// 其他单据行内码
        /// </summary>
        public long OtherBillEntryId { get; set; }
        /// <summary>
        /// 辅助单位内码
        /// </summary>
        public long AuxUnitId { get; set; }
        /// <summary>
        /// 其他单据明细内码
        /// </summary>
        public long OtherBillDetailId { get; set; }

    }
}
