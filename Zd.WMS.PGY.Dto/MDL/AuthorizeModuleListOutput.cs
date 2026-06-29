using System.Collections.Generic;

namespace Zd.WMS.PGY.Dto.MDL
{
    /// <summary>
    /// 模块授权->终端模块（同级和子级终端模块信息集合）（输出Dto）
    /// </summary>
    public class AuthorizeModuleListOutput
    {
        /// <summary>
        /// 终端模块内码
        /// </summary>
        public long ModuleId { get; set; } = 0;

        /// <summary>
        /// 父级模块内码
        /// </summary>
        public long ParentModuleId { get; set; } = 0;


        /// <summary>
        /// 同级终端模块信息集合（注：父级模块内码 > 0 时有数据）
        /// </summary>
        public List<AuthorizeModuleOutput> ThisLevelAuthorizeModuleOutputList { get; set; } = new List<AuthorizeModuleOutput>();

        /// <summary>
        /// 子级终端模块信息集合
        /// </summary>
        public List<AuthorizeModuleOutput> ChildLevelAuthorizeModuleOutputList { get; set; } = new List<AuthorizeModuleOutput>();
    }
}