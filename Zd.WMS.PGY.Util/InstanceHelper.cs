using Kingdee.BOS.Orm.DataEntity;
using System.Collections.Generic;
using Kingdee.BOS;
using System;
using System.Collections.ObjectModel;
using System.Reflection;

namespace Zd.WMS.PGY.Util
{
    /// <summary>
    /// 实例化操作类
    /// </summary>
    public class InstanceHelper
    {
        /// <summary>
        /// 实例化单个模型
        /// </summary>
        /// <typeparam name="T">模型类型</typeparam>
        /// <param name="dynamicObject">动态对象</param>
        /// <param name="context">上下文</param>
        /// <returns>模型实例</returns>
        public static T InstanceModel<T>(DynamicObject dynamicObject, Context context)
        {
            if (dynamicObject != null)
            {
                return (T)Activator.CreateInstance(typeof(T), new object[] { dynamicObject, context });
            }

            return default;
        }

        /// <summary>
        /// 批量实例化模型（数组形式）
        /// </summary>
        /// <typeparam name="T">模型类型</typeparam>
        /// <param name="dynamicObjectCollection">动态对象数组</param>
        /// <param name="context">上下文</param>
        /// <returns>模型实例列表</returns>
        public static List<T> BatchInstanceModel<T>(DynamicObject[] dynamicObjectCollection, Context context)
        {
            List<T> list = new List<T>();

            if (dynamicObjectCollection != null && dynamicObjectCollection.Length > 0)
            {
                foreach (DynamicObject dynamicObject in dynamicObjectCollection)
                {
                    list.Add(InstanceModel<T>(dynamicObject, context));
                }
            }

            return list;
        }

        /// <summary>
        /// 批量实例化模型
        /// </summary>
        /// <typeparam name="T">模型类型</typeparam>
        /// <param name="dynamicObjectCollection">动态对象集合</param>
        /// <param name="context">上下文</param>
        /// <returns>模型实例列表</returns>
        public static List<T> BatchInstanceModel<T>(DynamicObjectCollection dynamicObjectCollection, Context context)
        {
            List<T> list = new List<T>();

            if (dynamicObjectCollection != null && dynamicObjectCollection.Count > 0)
            {
                foreach (DynamicObject dynamicObject in dynamicObjectCollection)
                {
                    list.Add(InstanceModel<T>(dynamicObject, context));
                }
            }

            return list;
        }

        /// <summary>
        /// 将SQL脚本执行的结果批量转换成对象
        /// </summary>
        /// <typeparam name="T"></typeparam>
        /// <param name="dynamicObjectCollection"></param>
        /// <returns></returns>
        public static List<T> BatchInstanceSqlOutput<T>(DynamicObjectCollection dynamicObjectCollection)
        {
            List<T> list = new List<T>();
            Type typeFromHandle = typeof(T);
            if (dynamicObjectCollection != null && dynamicObjectCollection.Count > 0)
            {
                Assembly assembly = Assembly.GetAssembly(typeFromHandle);
                PropertyInfo[] targetObjectProperties = typeFromHandle.GetProperties();

                foreach (DynamicObject item in dynamicObjectCollection)
                {
                    object obj = assembly.CreateInstance(typeFromHandle.FullName);
                    PropertyInfo[] array = targetObjectProperties;
                    foreach (PropertyInfo propertyInfo in array)
                    {
                        string name = propertyInfo.Name;
                        if (item.GetPropertyValue<object>(name) != null)
                        {
                            propertyInfo.SetValue((T)obj, item[name], null);
                        }
                    }

                    list.Add((T)obj);
                }
            }

            return list;
        }
    }
}