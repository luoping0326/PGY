using System.Collections.Generic;
using Zd.WMS.PGY.Core;

namespace Zd.WMS.PGY.Dto.WMS
{
    /// <summary>
    /// 拣货记录（输入Dto）
    /// </summary>
    public class PickRecordInput : InOutStockRecordInput
    {
        /// <summary>
        /// 条码数据集合
        /// </summary>
        public List<PickRecordBarcodeDataDto> BarcodeDataList { get; set; } = new List<PickRecordBarcodeDataDto>();
    }

    /// <summary>
    /// 拣货记录条码数据
    /// </summary>
    public class PickRecordBarcodeDataDto : BarcodeInput
    {
    }
}
