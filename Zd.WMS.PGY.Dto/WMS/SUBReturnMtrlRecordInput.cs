using System.Collections.Generic;

namespace Zd.WMS.PGY.Dto.WMS
{
    /// <summary>
    /// 委外退料记录（输入Dto）
    /// </summary>
    public class SUBReturnMtrlRecordInput : InOutStockRecordInput
    {
        /// <summary>
        /// 条码数据集合
        /// </summary>
        public List<SUBReturnMtrlRecordBarcodeDataDto> BarcodeDataList { get; set; } = new List<SUBReturnMtrlRecordBarcodeDataDto>();
    }

    /// <summary>
    /// 委外退料条码数据
    /// </summary>
    public class SUBReturnMtrlRecordBarcodeDataDto : BarcodeInput
    {
    }
}
