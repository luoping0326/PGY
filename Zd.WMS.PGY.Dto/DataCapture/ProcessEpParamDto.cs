using System;
using System.Collections.Generic;
using Newtonsoft.Json;

namespace Zd.WMS.PGY.Dto.DataCapture
{

    /// <summary>
    /// 工序设备参数配置数据
    /// </summary>
    public class ProcessEpParamInput
    {
        /// <summary>
        /// 编码
        /// </summary>
        [JsonProperty("code")]
        public string Code { get; set; }

        /// <summary>
        /// 名称
        /// </summary>
        [JsonProperty("name")]
        public string Name { get; set; }

        /// <summary>
        /// 产品编码
        /// </summary>
        [JsonProperty("product_code")]
        public string ProductCode { get; set; }

        /// <summary>
        /// 型号
        /// </summary>
        [JsonProperty("model")]
        public string Model { get; set; }

        /// <summary>
        /// 备注
        /// </summary>
        [JsonProperty("remark")]
        public string Remark { get; set; }

        /// <summary>
        /// 内部编码
        /// </summary>
        [JsonProperty("internal_code")]
        public long InternalCode { get; set; }

        /// <summary>
        /// 组织编码
        /// </summary>
        [JsonProperty("org_code")]
        public string OrgCode { get; set; }

        /// <summary>
        /// 组织名称
        /// </summary>
        [JsonProperty("org_name")]
        public string OrgName { get; set; }

        /// <summary>
        /// 工序列表
        /// </summary>
        [JsonProperty("process_entry")]
        public List<ProcessEntry> ProcessEntryList { get; set; } = new List<ProcessEntry>(); // 初始化避免空引用
    }

    /// <summary>
    /// 工序实体
    /// </summary>
    public class ProcessEntry
    {
        /// <summary>
        /// 工序序号
        /// </summary>
        [JsonProperty("sequence")]
        public int Sequence { get; set; }

        /// <summary>
        /// 工序编码
        /// </summary>
        [JsonProperty("process_code")]
        public string ProcessCode { get; set; }

        /// <summary>
        /// 工序超时时间（秒）
        /// </summary>
        [JsonProperty("timeout_seconds")]
        public decimal TimeoutSeconds { get; set; }

        /// <summary>
        /// 工序备注
        /// </summary>
        [JsonProperty("remark")]
        public string Remark { get; set; }

        /// <summary>
        /// 设备列表
        /// </summary>
        [JsonProperty("equipment_entry")]
        public List<EquipmentEntry> EquipmentEntryList { get; set; } = new List<EquipmentEntry>();

        /// <summary>
        /// 设备参数列表
        /// </summary>
        [JsonProperty("equipment_param_entry")]
        public List<EquipmentParamEntry> EquipmentParamEntryList { get; set; } = new List<EquipmentParamEntry>();
    }

    /// <summary>
    /// 设备实体
    /// </summary>
    public class EquipmentEntry
    {
        /// <summary>
        /// 设备序号
        /// </summary>
        [JsonProperty("sequence")]
        public int Sequence { get; set; }

        /// <summary>
        /// 设备编码
        /// </summary>
        [JsonProperty("equipment_code")]
        public string EquipmentCode { get; set; }

        /// <summary>
        /// 设备分类编码
        /// </summary>
        [JsonProperty("equipment_category_code")]
        public string EquipmentCategoryCode { get; set; }

        /// <summary>
        /// 设备备注
        /// </summary>
        [JsonProperty("remark")]
        public string Remark { get; set; }
    }

    /// <summary>
    /// 设备参数实体
    /// </summary>
    public class EquipmentParamEntry
    {
        /// <summary>
        /// 参数序号
        /// </summary>
        [JsonProperty("sequence")]
        public int Sequence { get; set; }

        /// <summary>
        /// 参数编码
        /// </summary>
        [JsonProperty("code")]
        public string Code { get; set; }

        /// <summary>
        /// 参数名称
        /// </summary>
        [JsonProperty("name")]
        public string Name { get; set; }

        /// <summary>
        /// 参数标准值
        /// </summary>
        [JsonProperty("standard_value")]
        public string StandardValue { get; set; }
    }
}
