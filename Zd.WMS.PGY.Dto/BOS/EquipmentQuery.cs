using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Zd.WMS.PGY.Dto.BOS
{
    /// <summary>
    /// 设备查询输入参数
    /// </summary>
    public class EquipmentQuery
    {
        /// <summary>
        /// 组织内码
        /// </summary>
        public long OrgId { get; set; } = 0;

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
        /// 使用部门内码
        /// </summary>
        public long DeptId { get; set; } = 0;

        /// <summary>
        /// 设备类别内码
        /// </summary>
        public long EqumCategoryId { get; set; } = 0;

    }
}
