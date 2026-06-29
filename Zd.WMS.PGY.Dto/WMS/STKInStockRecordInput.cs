using Newtonsoft.Json;
using System.Collections.Generic;
using Zd.WMS.PGY.Core;

namespace Zd.WMS.PGY.Dto.WMS
{
    /// <summary>
    /// 采购入库记录（输入Dto）
    /// </summary>
    public class STKInStockRecordInput: InOutStockRecordInput
    {
        /// <summary>
        /// 条码信息集合
        /// </summary>
        public List<STKInStockBarcodeDataDto> BarcodeDataList { get; set; } = new List<STKInStockBarcodeDataDto>();
    }

    public class STKInStockBarcodeDataDto : BarcodeInput
    {
       
    }
}