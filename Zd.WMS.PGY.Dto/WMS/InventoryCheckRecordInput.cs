using System;
using System.Collections.Generic;

namespace Zd.WMS.PGY.Dto.WMS
{
    /// <summary>
    /// 盘点记录输入参数 DTO
    /// </summary>
    public class InventoryCheckRecordInput
    {
        /// <summary>
        /// 库存组织ID
        /// </summary>
        public long OrgId { get; set; }

        /// <summary>
        /// 操作人ID
        /// </summary>
        public long OperatorId { get; set; }

        /// <summary>
        /// 终端标识（如 PDA、PC 等）
        /// </summary>
        public string Terminal { get; set; }

        /// <summary>
        /// ERP物料盘点作业单内码（可为空）
        /// </summary>
        public long? StockCountInputId { get; set; }

        /// <summary>
        /// 条码数据列表
        /// </summary>
        public List<BarcodeDataDto> BarcodeDataList { get; set; }
    }
}
