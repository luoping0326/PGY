using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Zd.WMS.PGY.Dto.DataCapture
{
    /// <summary>
    /// 设备分类
    /// </summary>
    public class DeviceCategoryInput
    {
        /// <summary>
        /// 设备类别编码（必填，唯一）
        /// </summary>
        public string Code { get; set; }

        /// <summary>
        /// 设备类别名称（必填）
        /// </summary>
        public string Name { get; set; }

        /// <summary>
        /// 分组编码（非必填，上级分组）
        /// </summary>
        public string GroupCode { get; set; }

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

        /// <summary>
        /// 参数分录列表（必填，至少一条）
        /// </summary>
        public List<DeviceCategoryParam> Equipment_category_entry { get; set; } = new List<DeviceCategoryParam>();

    }

    /// <summary>
    /// 设备类别数据（表头）
    /// </summary>
    public class DeviceCategoryValues
    {
        /// <summary>
        /// 设备类别编码（必填，唯一）
        /// </summary>
        public string Code { get; set; }

        /// <summary>
        /// 设备类别名称（必填）
        /// </summary>
        public string Name { get; set; }

        /// <summary>
        /// 分组编码（非必填，上级分组）
        /// </summary>
        public string GroupCode { get; set; }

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

        /// <summary>
        /// 参数分录列表（必填，至少一条）
        /// </summary>
        public List<DeviceCategoryParam> Parameters { get; set; } = new List<DeviceCategoryParam>();
    }

    /// <summary>
    /// 设备类别参数分录
    /// </summary>
    public class DeviceCategoryParam
    {
        /// <summary>
        /// 序号
        /// </summary>
        public string Sequence { get; set; }
        

        /// <summary>
        /// 参数名称（必填，标识具体参数项）
        /// </summary>
        public string Name { get; set; }
    }
}
