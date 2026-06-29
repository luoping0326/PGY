using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Zd.WMS.PGY.Dto.BOS
{
    /// <summary>
    /// 设备
    /// </summary>
    public class EquipmentOutput
    {
        /// <summary>
        /// 使用组织内码
        /// </summary>
        public long UseOrgId { get; set; } = 0;

        /// <summary>
        /// 使用组织编码
        /// </summary>
        public string UseOrgNumber { get; set; } = string.Empty;

        /// <summary>
        /// 使用组织名称
        /// </summary>
        public string UseOrgName { get; set; } = string.Empty;

        /// <summary>
        /// 设备内码
        /// </summary>
        public long EquipmentId { get; set; } = 0;

        /// <summary>
        /// 编码
        /// </summary>      
        public string EquipmentNumber { get; set; } = string.Empty;

        /// <summary>
        /// 名称
        /// </summary>      
        public string EquipmentName { get; set; } = string.Empty;
        /// <summary>
        /// 当前状态
        /// </summary>
        public string CurrentStatus { get; set; } = string.Empty;

        /// <summary>
        /// 当前状态名称
        /// </summary>
        public string CurrentStatusName { get; set; } = string.Empty;

        /// <summary>
        /// 使用部门内码
        /// </summary>
        public long DeptId { get; set; } = 0;

        /// <summary>
        /// 使用部门编码
        /// </summary>
        public string DeptNumber { get; set; } = string.Empty;

        /// <summary>
        /// 使用部门名称
        /// </summary>
        public string DeptName { get; set; } = string.Empty;


        /// <summary>
        /// 设备类别内码
        /// </summary>
        public long EqumCategoryId { get; set; } = 0;

        /// <summary>
        /// 设备类别编码
        /// </summary>
        public string EqumCategoryNumber { get; set; } = string.Empty;

        /// <summary>
        /// 设备类别名称
        /// </summary>
        public string EqumCategoryName { get; set; } = string.Empty;
    }
}
