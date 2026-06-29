using System.Collections.Generic;
using Zd.WMS.PGY.Core;

namespace Zd.WMS.PGY.Dto.WMS
{
    /// <summary>
    /// 拆卸出库（输入Dto）
    /// </summary>
    public class AssembledOutInput : InOutStockRecordInput
    {
        /// <summary>
        /// 条码数据集合
        /// </summary>
        public List<AssembledOutBarcodeDataDto> BarcodeDataList { get; set; } = new List<AssembledOutBarcodeDataDto>();
    }

    /// <summary>
    /// 拆卸出库条码数据
    /// </summary>
    public class AssembledOutBarcodeDataDto : BarcodeInput
    {
    }
}
