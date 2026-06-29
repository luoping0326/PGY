using System.Collections.Generic;

namespace Zd.WMS.PGY.Dto.WMS
{
    /// <summary>
    /// 委外补料记录（输入Dto）
    /// </summary>
    public class SUBFeedMtrlRecordInput : InOutStockRecordInput
    {
        /// <summary>
        /// 条码数据集合
        /// </summary>
        public List<SUBFeedMtrlRecordBarcodeDataDto> BarcodeDataList { get; set; } = new List<SUBFeedMtrlRecordBarcodeDataDto>();
    }

    /// <summary>
    /// 委外补料条码数据
    /// </summary>
    public class SUBFeedMtrlRecordBarcodeDataDto : BarcodeInput
    {
    }
}
