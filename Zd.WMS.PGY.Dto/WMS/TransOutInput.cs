using System.Collections.Generic;
using Zd.WMS.PGY.Core;

namespace Zd.WMS.PGY.Dto.WMS
{
    /// <summary>
    /// 调拨出库（输入Dto）
    /// </summary>
    public class TransOutInput : InOutStockRecordInput
    {
        /// <summary>
        /// 条码数据集合
        /// </summary>
        public List<TransOutBarcodeDataDto> BarcodeDataList { get; set; } = new List<TransOutBarcodeDataDto>();
    }

    /// <summary>
    /// 调拨出库条码数据
    /// </summary>
    public class TransOutBarcodeDataDto : BarcodeInput
    {
    }
}
