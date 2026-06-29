using System.Collections.Generic;

namespace Zd.WMS.PGY.Dto.WMS
{
    /// <summary>
    /// 委外领料记录（输入Dto）
    /// </summary>
    public class SUBPickMtrlRecordInput : InOutStockRecordInput
    {
        /// <summary>
        /// 条码数据集合
        /// </summary>
        public List<SUBPickMtrlRecordBarcodeDataDto> BarcodeDataList { get; set; } = new List<SUBPickMtrlRecordBarcodeDataDto>();
    }

    /// <summary>
    /// 委外领料条码数据
    /// </summary>
    public class SUBPickMtrlRecordBarcodeDataDto : BarcodeInput
    {
    }
}
