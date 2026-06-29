using Newtonsoft.Json;
using System;
using System.Collections.Generic;

namespace Zd.WMS.PGY.Dto.WMS
{
    /// <summary>
    /// 拣货通知（输入Dto）
    /// </summary>
    public class PickNoticeInput 
    {
        /// <summary>
        /// 业务组织编码
        /// </summary>
        public string OrgNumber { get; set; }

        /// <summary>
        /// 业务组织内码
        /// </summary>
        public long OrgId { get; set; }

        /// <summary>
        /// 单据编号
        /// </summary>
        public string BillNo { get; set; }

        /// <summary>
        /// 订单类型
        /// </summary>
        public string OrderType { get; set; }

        /// <summary>
        /// 发送类型
        /// </summary>
        public string SendType { get; set; }

        /// <summary>
        /// 货主类型
        /// </summary>
        public long OwnerType { get; set; }

        /// <summary>
        /// 货主编码
        /// </summary>
        public long OwnerNumber { get; set; }

        /// <summary>
        /// 保管者类型
        /// </summary>
        public long KeeperType { get; set; }

        /// <summary>
        /// 保管者编码
        /// </summary>
        public long KeeperNumber { get; set; }

        /// <summary>
        /// 明细信息
        /// </summary>
        public List<PickNoticeEntityInput> EntityList { get; set; } = new List<PickNoticeEntityInput>();
    }

    /// <summary>
    /// 拣货通知-明细（输入Dto）
    /// </summary>
    public class PickNoticeEntityInput
    {
        /// <summary>
        /// 物料编码
        /// </summary>
        public string MaterialNumber { get; set; }

        /// <summary>
        /// 批号
        /// </summary>
        public string LotText { get; set; }

        /// <summary>
        /// 数量
        /// </summary>
        [JsonConverter(typeof(DecimalConverter))]
        public decimal Qty { get; set; } = 0;

    }
}
