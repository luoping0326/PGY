using System.Collections.Generic;
using Zd.WMS.PGY.Core;

namespace Zd.WMS.PGY.Dto.WMS
{
    /// <summary>
    /// 生产补料申请（输入Dto）
    /// </summary>
    public class PRDFeedMtrlAppInput : InOutStockRecordInput
    {
        /// <summary>
        /// 条码数据集合
        /// </summary>
        public List<PRDFeedMtrlAppBarcodeDataDto> BarcodeDataList { get; set; } = new List<PRDFeedMtrlAppBarcodeDataDto>();
    }

    /// <summary>
    /// 生产补料申请条码数据
    /// </summary>
    public class PRDFeedMtrlAppBarcodeDataDto : BarcodeInput
    {
    }
}
