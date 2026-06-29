using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Newtonsoft.Json;

namespace Zd.WMS.PGY.Dto
{

    /// <summary>
    /// 自定义decimal类型Json转换器
    /// </summary>
    public class DecimalConverter : JsonConverter
    {
        /// <summary>
        /// 判断是否可转换指定类型
        /// </summary>
        /// <param name="objectType">要判断的类型</param>
        /// <returns>如果是decimal类型则返回true</returns>
        public override bool CanConvert(Type objectType) => objectType == typeof(decimal);

        /// <summary>
        /// 读取JSON并转换为decimal类型
        /// </summary>
        /// <param name="reader">Json读取器</param>
        /// <param name="objectType">目标类型</param>
        /// <param name="existingValue">现有值</param>
        /// <param name="serializer">Json序列化器</param>
        /// <returns>转换后的decimal值</returns>
        public override object ReadJson(JsonReader reader, Type objectType, object existingValue, JsonSerializer serializer)
        {
            // 不管是整数(1)还是小数(1.0)，全转decimal
            return Convert.ToDecimal(reader.Value);
        }

        /// <summary>
        /// 将decimal值写入JSON
        /// </summary>
        /// <param name="writer">Json写入器</param>
        /// <param name="value">要写入的值</param>
        /// <param name="serializer">Json序列化器</param>
        public override void WriteJson(JsonWriter writer, object value, JsonSerializer serializer)
        {
            writer.WriteValue(value);
        }
    }
}
