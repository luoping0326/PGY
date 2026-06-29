using System.Collections.Generic;
using Zd.WMS.PGY.Core;

namespace Zd.WMS.PGY.Dto.WMS
{
    /// <summary>
    /// 销售退货（输入Dto）
    /// </summary>
    public class SaleReturnInput : InOutStockRecordInput
    {
        /// <summary>
        /// 条码数据集合
        /// </summary>
        public List<SaleReturnBarcodeDataDto> BarcodeDataList { get; set; } = new List<SaleReturnBarcodeDataDto>();
    }

    /// <summary>
    /// 销售退货条码数据
    /// </summary>
    public class SaleReturnBarcodeDataDto : BarcodeInput
    {
    }
}
