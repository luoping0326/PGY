using System.Collections.Generic;

namespace Zd.WMS.PGY.Dto.WMS
{
    /// <summary>
    /// 生产补料记录（输入Dto）
    /// </summary>
    public class PRDFeedMtrlRecordInput : InOutStockRecordInput
    {
        /// <summary>
        /// 条码数据集合
        /// </summary>
        public List<PRDFeedMtrlRecordBarcodeDataDto> BarcodeDataList { get; set; } = new List<PRDFeedMtrlRecordBarcodeDataDto>();
    }

    /// <summary>
    /// 生产补料条码数据
    /// </summary>
    public class PRDFeedMtrlRecordBarcodeDataDto : BarcodeInput
    {
    }
}
