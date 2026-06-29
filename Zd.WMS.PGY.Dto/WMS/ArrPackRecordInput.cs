using System.Collections.Generic;
using Zd.WMS.PGY.Core;

namespace Zd.WMS.PGY.Dto.WMS
{
    /// <summary>
    /// 到货包装记录（输入Dto）
    /// </summary>
    public class ArrPackRecordInput : InOutStockRecordInput
    {
        /// <summary>
        /// 条码数据集合
        /// </summary>
        public List<ArrPackRecordBarcodeDataDto> BarcodeDataList { get; set; } = new List<ArrPackRecordBarcodeDataDto>();
    }

    /// <summary>
    /// 到货包装记录条码数据
    /// </summary>
    public class ArrPackRecordBarcodeDataDto : BarcodeInput
    {
    }
}
