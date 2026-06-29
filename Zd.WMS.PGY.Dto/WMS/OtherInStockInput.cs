using System.Collections.Generic;
using Zd.WMS.PGY.Core;

namespace Zd.WMS.PGY.Dto.WMS
{
    /// <summary>
    /// 其他入库（输入Dto）
    /// </summary>
    public class OtherInStockInput : InOutStockRecordInput
    {
        /// <summary>
        /// 条码数据集合
        /// </summary>
        public List<OtherInStockBarcodeDataDto> BarcodeDataList { get; set; } = new List<OtherInStockBarcodeDataDto>();
    }

    /// <summary>
    /// 其他入库条码数据
    /// </summary>
    public class OtherInStockBarcodeDataDto : BarcodeInput
    {
    }
}
