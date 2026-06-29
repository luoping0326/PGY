using System.Collections.Generic;
using Zd.WMS.PGY.Core;

namespace Zd.WMS.PGY.Dto.WMS
{
    /// <summary>
    /// 组装入库（输入Dto）
    /// </summary>
    public class AssembledInInput : InOutStockRecordInput
    {
        /// <summary>
        /// 条码数据集合
        /// </summary>
        public List<AssembledInBarcodeDataDto> BarcodeDataList { get; set; } = new List<AssembledInBarcodeDataDto>();
    }

    /// <summary>
    /// 组装入库条码数据
    /// </summary>
    public class AssembledInBarcodeDataDto : BarcodeInput
    {
    }
}
