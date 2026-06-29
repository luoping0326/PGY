using System.Collections.Generic;
using Zd.WMS.PGY.Core;

namespace Zd.WMS.PGY.Dto.WMS
{
    /// <summary>
    /// 销售出库（输入Dto）
    /// </summary>
    public class SaleOutStockInput : InOutStockRecordInput
    {
        /// <summary>
        /// 条码数据集合
        /// </summary>
        public List<SaleOutStockBarcodeDataDto> BarcodeDataList { get; set; } = new List<SaleOutStockBarcodeDataDto>();
    }

    /// <summary>
    /// 销售出库条码数据
    /// </summary>
    public class SaleOutStockBarcodeDataDto : BarcodeInput
    {
    }
}
