using System.Collections.Generic;

namespace Zd.WMS.PGY.Dto.WMS
{
    /// <summary>
    /// 生产领料记录（输入Dto）
    /// </summary>
    public class PRDPickMtrlInput:InOutStockRecordInput
    {
        /// <summary>
        /// 条码信息集合
        /// </summary>
        public List<PRDPickMtrlBarcodeDataDto> BarcodeDataList { get; set; } = new List<PRDPickMtrlBarcodeDataDto>();
    }

    /// <summary>
    /// 生产领料条码数据
    /// </summary>
    public class PRDPickMtrlBarcodeDataDto:BarcodeInput
    {
    }
}
