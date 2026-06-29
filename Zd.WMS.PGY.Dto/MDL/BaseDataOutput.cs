using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Zd.WMS.PGY.Dto.MDL
{
    /// <summary>
    /// 基础资料通用输入结构
    /// </summary>
    public class BaseDataOutput
    {
        /// <summary>
        /// 基础资料内码
        /// </summary>
        public long Id { get; set; }

        /// <summary>
        /// 基础资料编码
        /// </summary>
        public string Number { get; set; }

        /// <summary>
        /// 基础资料名称
        /// </summary>
        public string Name { get; set; }
    }
}
