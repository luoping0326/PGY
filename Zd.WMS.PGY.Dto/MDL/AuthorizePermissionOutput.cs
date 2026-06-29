using System;

namespace Zd.WMS.PGY.Dto.MDL
{
    /// <summary>
    /// 模块授权->操作模块->操作权限（输出Dto）
    /// </summary>
    public class AuthorizePermissionOutput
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
        /// 终端角色->终端权限子单据体行内码
        /// </summary>
        public long AuthorizeDetailId { get; set; } = 0;


        /// <summary>
        /// 操作权限内码
        /// </summary>
        public long PermissionId { get; set; } = 0;

        /// <summary>
        /// 操作权限编码
        /// </summary>
        public string PermissionNumber { get; set; } = string.Empty;

        /// <summary>
        /// 操作权限名称
        /// </summary>
        public string PermissionName { get; set; } = string.Empty;
    }
}