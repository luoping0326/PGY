using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Zd.WMS.PGY.Dto.DataCapture
{
    public class DeviceInput
    {
        /// <summary>
        /// 设备编码（必填，唯一）
        /// </summary>
        public string Code { get; set; }

        /// <summary>
        /// 设备名称（必填）
        /// </summary>
        public string Name { get; set; }

        /// <summary>
        /// 设备类别编码（必填，来源于基础资料【设备类别】）
        /// </summary>
        public long F_equipment_category_id { get; set; }

        /// <summary>
        /// 设备状态（必填，ENABLED=启用，DISABLED=停止）
        /// </summary>
        public string Status { get; set; }

        /// <summary>
        /// 车间号（必填）
        /// </summary>
        public string Workshop { get; set; }

        /// <summary>
        /// 线号（必填）
        /// </summary>
        public string Line { get; set; }

        /// <summary>
        /// MQTT协议主题（必填）
        /// </summary>
        public string Topic { get; set; }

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
    }
}
