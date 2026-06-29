using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Zd.WMS.PGY.Dto.DataCapture
{
    public class ProcessInput
    {
        /// <summary>
        /// 工序编码（必填，唯一）
        /// </summary>
        public string Code { get; set; }

        /// <summary>
        /// 工序名称（必填）
        /// </summary>
        public string Name { get; set; }

        /// <summary>
        /// 工序分类编码（非必填，上级分组）
        /// </summary>
        public string CategoryCode { get; set; }

        /// <summary>
        /// 工序描述（非必填）
        /// </summary>
        public string Description { get; set; }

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
}
