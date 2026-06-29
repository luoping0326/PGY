using System.Collections.Generic;
using Zd.WMS.PGY.Core;

namespace Zd.WMS.PGY.Dto.WMS
{
    /// <summary>
    /// 调拨入库（输入Dto）
    /// </summary>
    public class TransferInInput : InOutStockRecordInput
    {
        /// <summary>
        /// 条码数据集合
        /// </summary>
        public List<TransferInBarcodeDataDto> BarcodeDataList { get; set; } = new List<TransferInBarcodeDataDto>();
    }

    /// <summary>
    /// 调拨入库条码数据
    /// </summary>
    public class TransferInBarcodeDataDto : BarcodeInput
    {
    }
}
