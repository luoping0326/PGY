using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Zd.WMS.PGY.Dto.DataCapture
{
    public class ProductInput
    {
        /// <summary>
        /// 产品编码（必填，业务唯一标识，用于幂等控制）
        /// </summary>
        public string Code { get; set; }

        /// <summary>
        /// 产品名称（必填）
        /// </summary>
        public string Name { get; set; }

        /// <summary>
        /// 产品分类编码（非必填，上级分组）
        /// </summary>
        public string Category { get; set; }    

        /// <summary>
        /// 规格型号（非必填）
        /// </summary>
        public string Model { get; set; }

        /// <summary>
        /// 单位（非必填）
        /// </summary>
        public string Unit { get; set; }

        /// <summary>
        /// 备注（非必填）
        /// </summary>
        public string Remark { get; set; }

        /// <summary>
        /// 外部内码
        /// </summary>
        public long Internal_code { get; set; }

        /// <summary>
        /// 组织编码
        /// </summary>
        public string Org_code { get; set; }

        /// <summary>
        /// 组织名称
        /// </summary>
        public string Org_name { get; set; }
    }

    /// <summary>
    /// 产品工序分录
    /// </summary>
    public class ProductProcess
    {
        /// <summary>
        /// 工序编码（必填，来源于基础资料【工序】）
        /// </summary>
        public string ProcessCode { get; set; }

        /// <summary>
        /// 响应超时时间（必填，秒，必须大于0）
        /// </summary>
        public int ResponseTimeout { get; set; }
    }
}
