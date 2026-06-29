using System.Collections.Generic;

namespace Zd.WMS.PGY.Dto.MDL
{
    /// <summary>
    /// 模块授权->终端模块（输出Dto）
    /// </summary>
    public class AuthorizeModuleOutput
    {
        /// <summary>
        /// 终端角色内码
        /// </summary>
        public long AuthorizeId { get; set; } = 0;

        /// <summary>
        /// 终端角色->终端模块单据体行内码
        /// </summary>
        public long AuthorizeEntryId { get; set; } = 0;


        /// <summary>
        /// 终端模块内码
        /// </summary>
        public long ModuleId { get; set; } = 0;

        /// <summary>
        /// 终端模块编码
        /// </summary>
        public string ModuleNumber { get; set; } = string.Empty;

        /// <summary>
        /// 终端模块名称
        /// </summary>
        public string ModuleName { get; set; } = string.Empty;


        /// <summary>
        /// 显示序号
        /// </summary>
        public long OrderNumber { get; set; } = 0;

        /// <summary>
        /// 完整显示序号
        /// </summary>
        public string FullOrderNumber { get; set; } = string.Empty;


        /// <summary>
        /// 父级模块内码
        /// </summary>
        public long ParentModuleId { get; set; } = 0;

        /// <summary>
        /// 父级模块编码
        /// </summary>
        public string ParentModuleNumber { get; set; } = string.Empty;

        /// <summary>
        /// 父级模块名称
        /// </summary>
        public string ParentModuleName { get; set; } = string.Empty;


        /// <summary>
        /// 父级显示序号
        /// </summary>
        public long ParentOrderNumber { get; set; } = 0;

        /// <summary>
        /// 父级完整显示序号
        /// </summary>
        public string ParentFullOrderNumber { get; set; } = string.Empty;


        /// <summary>
        /// 模块路由内码
        /// </summary>
        public long ModuleRouteId { get; set; } = 0;

        /// <summary>
        /// 模块路由编码
        /// </summary>
        public string ModuleRouteNumber { get; set; } = string.Empty;

        /// <summary>
        /// 模块路由名称
        /// </summary>
        public string ModuleRouteName { get; set; } = string.Empty;


        /// <summary>
        /// 图标路径
        /// </summary>
        public string IconPath { get; set; } = string.Empty;

        /// <summary>
        /// 页面路径
        /// </summary>
        public string PagePath { get; set; } = string.Empty;


        /// <summary>
        /// 操作权限信息集合
        /// </summary>
        public List<AuthorizePermissionOutput> PermissionOutputList { get; set; } = new List<AuthorizePermissionOutput>();
    }
}