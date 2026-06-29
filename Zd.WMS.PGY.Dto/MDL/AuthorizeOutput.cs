using System.Collections.Generic;

namespace Zd.WMS.PGY.Dto.MDL
{
    /// <summary>
    /// 终端角色（输出Dto）
    /// </summary>
    public class AuthorizeOutput
    {
        /// <summary>
        /// 终端角色内码
        /// </summary>
        public long AuthorizeId { get; set; } = 0;

        /// <summary>
        /// 终端角色编码
        /// </summary>
        public string AuthorizeNumber { get; set; } = string.Empty;

        /// <summary>
        /// 终端角色名称
        /// </summary>
        public string AuthorizeName { get; set; } = string.Empty;


        /// <summary>
        /// 操作模块信息集合
        /// </summary>
        public List<AuthorizeModuleOutput> ModuleOutputList { get; set; } = new List<AuthorizeModuleOutput>();
    }
}