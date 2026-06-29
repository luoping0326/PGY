using System.Reflection;
using System.Threading;
using System;

namespace Zd.WMS.PGY.Util
{
    /// <summary>
    /// 对象操作类
    /// </summary>
    public static class ObjectHelper
    {
        /// <summary>
        /// 检查指定名称属性是否存在
        /// </summary>
        /// <typeparam name="T"></typeparam>
        /// <param name="source"></param>
        /// <param name="propertyName"></param>
        /// <returns></returns>
        public static bool IsExistPropertyName<T>(this T source, string propertyName)
        {
            if (source != null && !string.IsNullOrWhiteSpace(propertyName))
            {
                return source.GetType().GetProperty(propertyName) != null;
            }

            return false;
        }


        /// <summary>
        /// 根据属性名获取属性值
        /// </summary>
        /// <typeparam name="T">对象类型</typeparam>
        /// <param name="source">对象</param>
        /// <param name="propertyName">属性名</param>
        /// <returns>属性的值</returns>
        public static object GetPropertyValue<T>(this T source, string propertyName)
        {
            if (source != null && !string.IsNullOrWhiteSpace(propertyName))
            {
                return source.GetType().GetProperty(propertyName)?.GetValue(source);
            }

            return null;
        }

        /// <summary>
        /// 根据属性名称设置属性的值
        /// </summary>
        /// <typeparam name="T">对象类型</typeparam>
        /// <param name="source">对象</param>
        /// <param name="propertyName">属性名</param>
        /// <param name="propertyValue">属性的值</param>
        public static void SetPropertyValue<T>(this T source, string propertyName, object propertyValue)
        {
            if (source != null && !string.IsNullOrWhiteSpace(propertyName))
            {
                PropertyInfo propertyInfo = source.GetType().GetProperty(propertyName);

                if (propertyInfo != null)
                {
                    propertyInfo.SetValue(source, propertyValue);
                }
            }
        }


        /// <summary>
        /// 类型转换
        /// </summary>
        /// <param name="source"></param>
        /// <param name="type"></param>
        /// <param name="formatProvider"></param>
        /// <returns></returns>
        public static object ChangeType(this object source, Type type, IFormatProvider formatProvider = null)
        {
            if (source == null)
            {
                return null;
            }

            if (formatProvider == null)
            {
                formatProvider = Thread.CurrentThread.CurrentCulture;
            }

            Type nullableType = Nullable.GetUnderlyingType(type);

            if (nullableType != null)
            {
                return Convert.ChangeType(source, nullableType, formatProvider);
            }

            if (typeof(Enum).IsAssignableFrom(type))
            {
                return Enum.Parse(type, source.ToString());
            }

            return Convert.ChangeType(source, type, formatProvider);
        }
    }
}