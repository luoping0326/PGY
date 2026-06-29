using Newtonsoft.Json;
using System;

namespace Zd.WMS.PGY.Util
{
    /// <summary>
    /// Json操作类
    /// </summary>
    public class JsonHelper
    {
        /// <summary>
        /// 验证字符串是否为JSON字符串
        /// </summary>
        /// <param name="jsonString"></param>
        /// <returns></returns>
        public static bool IsJsonString(string jsonString)
        {
            try
            {
                JsonConvert.DeserializeObject(jsonString);
            }
            catch (Exception)
            {
                return false;
            }

            return true;
        }
    }
}