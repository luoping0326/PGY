using System.Collections.Generic;
using Zd.WMS.PGY.Core;

namespace Zd.WMS.PGY.Dto.WMS
{
    /// <summary>
    /// 直接调拨（输入Dto）
    /// </summary>
    public class TransferDirectInput : InOutStockRecordInput
    {
        /// <summary>
        /// 条码数据集合
        /// </summary>
        public List<TransferDirectBarcodeDataDto> BarcodeDataList { get; set; } = new List<TransferDirectBarcodeDataDto>();
    }

    /// <summary>
    /// 直接调拨条码数据
    /// </summary>
    public class TransferDirectBarcodeDataDto : BarcodeInput
    {
    }
}
