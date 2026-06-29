using System.Collections.Generic;
using Zd.WMS.PGY.Core;

namespace Zd.WMS.PGY.Dto.WMS
{
    /// <summary>
    /// 生产入库（输入Dto）
    /// </summary>
    public class PRDInStockInput : InOutStockRecordInput
    {
        /// <summary>
        /// 条码数据集合
        /// </summary>
        public List<PRDInStockBarcodeDataDto> BarcodeDataList { get; set; } = new List<PRDInStockBarcodeDataDto>();
    }

    /// <summary>
    /// 生产入库条码数据
    /// </summary>
    public class PRDInStockBarcodeDataDto : BarcodeInput
    {
    }
}
