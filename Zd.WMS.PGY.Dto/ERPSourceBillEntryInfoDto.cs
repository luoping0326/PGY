using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Zd.WMS.PGY.Dto
{
    public class ERPSourceBillEntryInfoDto
    {
        /// <summary>
        /// 单据内码
        /// </summary>
        public long ERPBillId { get; set; } = 0;

        /// <summary>
        /// 单据行内码
        /// </summary>
        public long ERPBillEntryId { get; set; } = 0;

        /// <summary>
        /// 行号
        /// </summary>
        public int Seq { get; set; } = 0;

        /// <summary>
        /// 物料内码
        /// </summary>
        public long MaterialId { get; set; } = 0;

        /// <summary>
        /// 计量单位内码
        /// </summary>
        public long UnitId { get; set; } = 0;

        /// <summary>
        /// 辅助属性内码
        /// </summary>
        public long AuxPropId { get; set; } = 0;

        /// <summary>
        /// 批号
        /// </summary>
        public string LotText { get; set; } = string.Empty;

        /// <summary>
        /// 仓库内码
        /// </summary>
        public long StockId { get; set; } = 0;

        /// <summary>
        /// 仓位内码
        /// </summary>
        public long StockLocId { get; set; } = 0;

        /// <summary>
        /// 行的剩余数量
        /// </summary>
        public decimal Qty { get; set; } = 0;
    }
}
