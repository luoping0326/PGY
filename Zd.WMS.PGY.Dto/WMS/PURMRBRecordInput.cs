using Newtonsoft.Json;
using System.Collections.Generic;
using Zd.WMS.PGY.Core;

namespace Zd.WMS.PGY.Dto.WMS
{
    /// <summary>
    /// 采购退料记录（输入Dto）
    /// </summary>
    public class PURMRBRecordInput : InOutStockRecordInput
    {
        /// <summary>
        /// 条码信息集合
        /// </summary>
        public List<PURMRBBarcodeDataDto> BarcodeDataList { get; set; } = new List<PURMRBBarcodeDataDto>();
    }

    public class PURMRBBarcodeDataDto : BarcodeInput
    {

    }
}
