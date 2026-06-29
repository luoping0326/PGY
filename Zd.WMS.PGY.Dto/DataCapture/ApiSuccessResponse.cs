using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Zd.WMS.PGY.Dto.DataCapture
{
    /// <summary>
    /// 接口通用成功响应DTO
    /// </summary>
    /// <typeparam name="TData">响应数据类型</typeparam>
    public class ApiSuccessResponse<TData>
    {
        /// <summary>
        /// 状态码（0表示成功）
        /// </summary>
        public int Code { get; set; }

        /// <summary>
        /// 响应数据
        /// </summary>
        public TData Data { get; set; }
    }

    /// <summary>
    /// 通用响应数据封装
    /// </summary>
    /// <typeparam name="T">响应数据类型</typeparam>
    public class ResponseData<T>
    {
        /// <summary>
        /// 响应数据
        /// </summary>
        public T Data { get; set; }
    }

    /// <summary>
    /// 简化响应数据（仅含ID和编码）- 适配产品/设备类别/设备状态码创建接口
    /// </summary>
    public class SimpleResponseData
    {
        /// <summary>
        /// 内部ID
        /// </summary>
        public long Id { get; set; }

        /// <summary>
        /// 业务编码（产品/设备类别/设备状态码编码）
        /// </summary>
        public string Code { get; set; }

        /// <summary>
        /// 名称
        /// </summary>
        public string Name { get; set; }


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
        /// 创建时间（格式：yyyy-MM-ddTHH:mm:ss.fffZ）
        /// </summary>
        public DateTime CreatedAt { get; set; }

        /// <summary>
        /// 更新时间（格式：yyyy-MM-ddTHH:mm:ss.fffZ）
        /// </summary>
        public DateTime UpdatedAt { get; set; }

        /// <summary>
        /// 创建人ID
        /// </summary>
        public int CreatedById { get; set; }

        /// <summary>
        /// 更新人ID
        /// </summary>
        public int UpdatedById { get; set; }
    }

    /// <summary>
    /// 工序创建响应数据
    /// </summary>
    public class ProcessResponseData : SimpleResponseData
    {
        /// <summary>
        /// 工序分类编码
        /// </summary>
        public string CategoryCode { get; set; }

        /// <summary>
        /// 工序描述
        /// </summary>
        public string Description { get; set; }

    }

    /// <summary>
    /// 设备创建响应数据
    /// </summary>
    public class DeviceResponseData : SimpleResponseData
    {

        /// <summary>
        /// 设备类别编码
        /// </summary>
        public string DeviceCategoryCode { get; set; }

        /// <summary>
        /// 设备状态（ENABLED=启用，DISABLED=停止）
        /// </summary>
        public string Status { get; set; }

        /// <summary>
        /// 车间号
        /// </summary>
        public string Workshop { get; set; }

        /// <summary>
        /// 线号
        /// </summary>
        public string Line { get; set; }

        /// <summary>
        /// MQTT协议主题
        /// </summary>
        public string Topic { get; set; }

        /// <summary>
        /// 备注
        /// </summary>
        public string Remark { get; set; }

    }
}
