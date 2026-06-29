using System.Collections.Generic;
using Zd.WMS.PGY.Core;

namespace Zd.WMS.PGY.Dto.WMS
{
    /// <summary>
    /// 拣货计划（输入Dto）
    /// </summary>
    public class PickPlanInput : InOutStockRecordInput
    {
        /// <summary>
        /// 条码数据集合
        /// </summary>
        public List<PickPlanBarcodeDataDto> BarcodeDataList { get; set; } = new List<PickPlanBarcodeDataDto>();
    }

    /// <summary>
    /// 拣货计划条码数据
    /// </summary>
    public class PickPlanBarcodeDataDto : BarcodeInput
    {
    }
}
