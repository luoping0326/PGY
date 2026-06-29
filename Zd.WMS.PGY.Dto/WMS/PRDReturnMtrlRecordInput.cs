using System.Collections.Generic;

namespace Zd.WMS.PGY.Dto.WMS
{
    /// <summary>
    /// 生产退料记录（输入Dto）
    /// </summary>
    public class PRDReturnMtrlRecordInput : InOutStockRecordInput
    {
        /// <summary>
        /// 条码数据集合
        /// </summary>
        public List<PRDReturnMtrlRecordBarcodeDataDto> BarcodeDataList { get; set; } = new List<PRDReturnMtrlRecordBarcodeDataDto>();
    }

    /// <summary>
    /// 生产退料条码数据
    /// </summary>
    public class PRDReturnMtrlRecordBarcodeDataDto : BarcodeInput
    {
    }
}
