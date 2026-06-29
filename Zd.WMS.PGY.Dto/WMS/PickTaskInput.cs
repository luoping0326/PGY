using System.Collections.Generic;
using Zd.WMS.PGY.Core;

namespace Zd.WMS.PGY.Dto.WMS
{
    /// <summary>
    /// 拣货任务（输入Dto）
    /// </summary>
    public class PickTaskInput : InOutStockRecordInput
    {
        /// <summary>
        /// 条码数据集合
        /// </summary>
        public List<PickTaskBarcodeDataDto> BarcodeDataList { get; set; } = new List<PickTaskBarcodeDataDto>();
    }

    /// <summary>
    /// 拣货任务条码数据
    /// </summary>
    public class PickTaskBarcodeDataDto : BarcodeInput
    {
    }
}
