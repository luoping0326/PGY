using System.Collections.Generic;
using Zd.WMS.PGY.Core;

namespace Zd.WMS.PGY.Dto.WMS
{
    /// <summary>
    /// 发货包装记录（输入Dto）
    /// </summary>
    public class SendPackRecordInput : InOutStockRecordInput
    {
        /// <summary>
        /// 条码数据集合
        /// </summary>
        public List<SendPackRecordBarcodeDataDto> BarcodeDataList { get; set; } = new List<SendPackRecordBarcodeDataDto>();
    }

    /// <summary>
    /// 发货包装记录条码数据
    /// </summary>
    public class SendPackRecordBarcodeDataDto : BarcodeInput
    {
    }
}
