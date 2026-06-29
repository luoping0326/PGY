using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Zd.WMS.PGY.Dto.DataCapture
{
    
    /// <summary>
    /// 设备状态码数据
    /// </summary>
    public class DeviceStatusInput
    {
        /// <summary>
        /// 设备状态码编码（必填，唯一）
        /// </summary>
        public string Code { get; set; }

        /// <summary>
        /// 设备状态码名称（必填）
        /// </summary>
        public string Name { get; set; }

        /// <summary>
        /// 设备类别编码（必填，来源于基础资料【设备类别】）
        /// </summary>
        public string DeviceCategoryCode { get; set; }

        /// <summary>
        /// 状态信息分录列表（必填，至少一条）
        /// </summary>
        public List<DeviceStatusInfo> StatusInfos { get; set; } = new List<DeviceStatusInfo>();

        /// <summary>
        /// 内码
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

    /// <summary>
    /// 设备状态信息分录
    /// </summary>
    public class DeviceStatusInfo
    {
        /// <summary>
        /// 设备状态码（必填）
        /// </summary>
        public string DeviceStatusCode { get; set; }

        /// <summary>
        /// 状态（必填，NORMAL=正常，ABNORMAL=异常）
        /// </summary>
        public string Status { get; set; }

        /// <summary>
        /// 状态描述（非必填）
        /// </summary>
        public string Description { get; set; }

        /// <summary>
        /// 备注（非必填）
        /// </summary>
        public string Remark { get; set; }
    }
}
