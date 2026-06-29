using Kingdee.BOS.Orm.DataEntity;
using Kingdee.BOS;
using System;

namespace Zd.WMS.PGY.Util
{
    /// <summary>
    /// 动态对象操作类
    /// </summary>
    public static class DynamicObjectHelper
    {
        /// <summary>
        /// 获取动态对象的主键Id
        /// </summary>
        /// <typeparam name="T">返回值类型</typeparam>
        /// <param name="dynamicObject">动态对象</param>
        /// <returns>主键Id</returns>
        public static T PkId<T>(this DynamicObject dynamicObject)
        {
            if (dynamicObject != null && dynamicObject.DynamicObjectType.Properties.Contains("Id"))
            {
                return dynamicObject.GetPropertyValue<T>("Id");
            }

            return default;
        }

        /// <summary>
        /// 将动态对象转换为指定模型
        /// </summary>
        /// <typeparam name="TModel">模型类型</typeparam>
        /// <param name="dynamicObject">动态对象</param>
        /// <param name="context">上下文</param>
        /// <returns>模型对象</returns>
        public static TModel ToModel<TModel>(this DynamicObject dynamicObject, Context context)
        {
            return (TModel)Activator.CreateInstance(typeof(TModel), new object[] { dynamicObject, context });
        }


        /// <summary>
        /// 获取动态对象指定属性的值
        /// </summary>
        /// <typeparam name="T">返回值类型</typeparam>
        /// <param name="dynamicObject">动态对象</param>
        /// <param name="propertyName">属性名称</param>
        /// <returns>属性值</returns>
        public static T GetPropertyValue<T>(this DynamicObject dynamicObject, string propertyName)
        {
            if (dynamicObject != null && dynamicObject.DynamicObjectType.Properties.Contains(propertyName))
            {
                object propertyValue = dynamicObject[propertyName];

                if (propertyValue != null)
                {
                    //return (typeof(T).Equals(typeof(LocaleValue))) ? (T)propertyValue : (T)propertyValue.ChangeType(typeof(T));

                    Type type = typeof(T);

                    if (type.Equals(typeof(LocaleValue)))
                    {
                        return (T)propertyValue;
                    }

                    if (!(type == typeof(DateTime?) && propertyValue.ToString().StartsWith("0001-01-01 00:00:00")))
                    {
                        return (T)propertyValue.ChangeType(type);
                    }
                }
            }

            return default;
        }

        /// <summary>
        /// 获取动态对象指定属性的模型对象
        /// </summary>
        /// <typeparam name="TModel">模型类型</typeparam>
        /// <param name="dynamicObject">动态对象</param>
        /// <param name="propertyName">属性名称</param>
        /// <param name="context">上下文</param>
        /// <returns>模型对象</returns>
        public static TModel GetPropertyModel<TModel>(this DynamicObject dynamicObject, string propertyName, Context context)
        {
            if (dynamicObject != null && dynamicObject.DynamicObjectType.Properties.Contains(propertyName) && dynamicObject.GetPropertyValue<DynamicObject>(propertyName) != null)
            {
                return (TModel)Activator.CreateInstance(typeof(TModel), new object[] { dynamicObject.GetPropertyValue<DynamicObject>(propertyName), context });
            }

            return default;
        }

        /// <summary>
        /// 设置动态对象指定属性的值
        /// </summary>
        /// <param name="dynamicObject">动态对象</param>
        /// <param name="propertyName">属性名称</param>
        /// <param name="propertyValue">属性值</param>
        public static void SetPropertyValue(this DynamicObject dynamicObject, string propertyName, object propertyValue)
        {
            if (dynamicObject != null && dynamicObject.DynamicObjectType.Properties.Contains(propertyName))
            {
                dynamicObject[propertyName] = propertyValue;
            }
        }
    }
}