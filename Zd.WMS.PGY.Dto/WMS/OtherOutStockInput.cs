using System.Collections.Generic;
using Zd.WMS.PGY.Core;

namespace Zd.WMS.PGY.Dto.WMS
{
    /// <summary>
    /// 其他出库（输入Dto）
    /// </summary>
    public class OtherOutStockInput : InOutStockRecordInput
    {
        /// <summary>
        /// 条码数据集合
        /// </summary>
        public List<OtherOutStockBarcodeDataDto> BarcodeDataList { get; set; } = new List<OtherOutStockBarcodeDataDto>();
    }

    /// <summary>
    /// 其他出库条码数据
    /// </summary>
    public class OtherOutStockBarcodeDataDto : BarcodeInput
    {
    }
}
