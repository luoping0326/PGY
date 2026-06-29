using System.Collections.Generic;
using Zd.WMS.PGY.Core;

namespace Zd.WMS.PGY.Dto.WMS
{
    /// <summary>
    /// 到货通知（输入Dto）
    /// </summary>
    public class ArrivalNoticeInput : InOutStockRecordInput
    {
        /// <summary>
        /// 条码数据集合
        /// </summary>
        public List<ArrivalNoticeBarcodeDataDto> BarcodeDataList { get; set; } = new List<ArrivalNoticeBarcodeDataDto>();
    }

    /// <summary>
    /// 到货通知条码数据
    /// </summary>
    public class ArrivalNoticeBarcodeDataDto : BarcodeInput
    {
    }
}
