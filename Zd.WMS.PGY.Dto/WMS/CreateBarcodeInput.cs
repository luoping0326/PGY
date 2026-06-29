using System.Collections.Generic;
using Zd.WMS.PGY.Core;

namespace Zd.WMS.PGY.Dto.WMS
{
    /// <summary>
    /// 生成条码（输入Dto）
    /// </summary>
    public class CreateBarcodeInput : InOutStockRecordInput
    {
        /// <summary>
        /// 条码数据集合
        /// </summary>
        public List<CreateBarcodeBarcodeDataDto> BarcodeDataList { get; set; } = new List<CreateBarcodeBarcodeDataDto>();
    }

    /// <summary>
    /// 生成条码条码数据
    /// </summary>
    public class CreateBarcodeBarcodeDataDto : BarcodeInput
    {
    }
}
