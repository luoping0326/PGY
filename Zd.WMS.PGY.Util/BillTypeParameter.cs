using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Zd.WMS.PGY.Util
{
    /// <summary>
    /// 单据类型参数
    /// </summary>
    public class BillTypeParameter
    {
        /// <summary>
        /// 单据类型内码
        /// </summary>
        public string BillTypeId { get; set; }
        /// <summary>
        /// 单据FormId
        /// </summary>
        public string BillFormId { get; set; }
        /// <summary>
        /// 单据状态
        /// </summary>
        public string DocumentStatus { get; set; }
        /// <summary>
        /// 参数设置XML
        /// </summary>
        public string ParameterSettingXml { get; set; }
        /// <summary>
        /// 键值对列表
        /// </summary>
        public List<KeyValuePair<string, object>> KeyValuePairList { get; set; }
    }
}
