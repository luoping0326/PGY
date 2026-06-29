using Kingdee.BOS.Orm.Metadata.DataEntity;
using Kingdee.BOS.Orm.DataEntity;
using System.Collections.Generic;
using System.Collections;
using Kingdee.BOS;
using System;
using Zd.WMS.PGY.Util;

namespace Zd.WMS.PGY.Model.Base
{
    public class ItemList<T> : IEnumerable<T>
    {
        private readonly Context _Context = null;
        public virtual Context Context
        {
            get { return this._Context; }
        }

        private readonly DynamicObjectCollection _DynamicObjectCollection = null;
        public virtual DynamicObjectCollection DynamicObjectCollection
        {
            get { return this._DynamicObjectCollection; }
        }

        public virtual List<T> DynamicObjectList
        {
            get
            {
                if (this._DynamicObjectCollection != null && this._DynamicObjectCollection.Count > 0)
                {
                    return InstanceHelper.BatchInstanceModel<T>(this._DynamicObjectCollection, this._Context);
                }

                return new List<T>();
            }
        }

        public virtual DynamicObjectType DynamicCollectionItemPropertyType
        {
            get { return this._DynamicObjectCollection?.DynamicCollectionItemPropertyType; }
        }

        public ItemList(DynamicObjectCollection dynamicObjectCollection, Context context)
        {
            this._Context = context;

            this._DynamicObjectCollection = dynamicObjectCollection;
        }

        public virtual T this[int index]
        {
            get
            {
                if (index >= 0 && this._DynamicObjectCollection != null && index < this._DynamicObjectCollection.Count)
                {
                    return (T)Activator.CreateInstance(typeof(T), new object[] { this._DynamicObjectCollection[index], this._Context });
                }

                return default;
            }
            set
            {
                if (index >= 0 && this._DynamicObjectCollection != null && index < this._DynamicObjectCollection.Count)
                {
                    this._DynamicObjectCollection[index] = this.GetDynamicObject<T>(value);
                }
            }
        }

        public virtual int Count
        {
            get { return this._DynamicObjectCollection == null ? 0 : this._DynamicObjectCollection.Count; }
        }

        public virtual void Clear()
        {
            if (this._DynamicObjectCollection != null)
            {
                this._DynamicObjectCollection.Clear();
            }
        }

        public virtual void Add(T item)
        {
            if (this._DynamicObjectCollection != null)
            {
                this._DynamicObjectCollection.Add(this.GetDynamicObject<T>(item));
            }
        }

        public virtual void Insert(int index, T item)
        {
            if (this._DynamicObjectCollection != null)
            {
                if (index >= 0 && index < this._DynamicObjectCollection.Count)
                {
                    this._DynamicObjectCollection.Insert(index, this.GetDynamicObject<T>(item));
                }
                else
                {
                    this._DynamicObjectCollection.Add(this.GetDynamicObject<T>(item));
                }
            }
        }

        public virtual void Remove(T item)
        {
            if (this._DynamicObjectCollection != null && this._DynamicObjectCollection.Count > 0)
            {
                this._DynamicObjectCollection.Remove(this.GetDynamicObject<T>(item));
            }
        }

        public virtual void Remove(Predicate<T> match)
        {
            if (this._DynamicObjectCollection != null && this._DynamicObjectCollection.Count > 0)
            {
                for (int index = this._DynamicObjectCollection.Count - 1; index >= 0; index--)
                {
                    T item = InstanceHelper.InstanceModel<T>(this._DynamicObjectCollection[index], this._Context);

                    if (match(item))
                    {
                        this._DynamicObjectCollection.RemoveAt(index);
                    }
                }
            }
        }

        public virtual void RemoveAt(int index)
        {
            if (index >= 0 && this._DynamicObjectCollection != null && index < this._DynamicObjectCollection.Count)
            {
                this._DynamicObjectCollection.RemoveAt(index);
            }
        }

        public virtual T Find(Predicate<T> match)
        {
            List<T> dynamicObjectList = this.DynamicObjectList;

            for (int index = 0; index < dynamicObjectList.Count; index++)
            {
                if (match(dynamicObjectList[index]))
                {
                    return dynamicObjectList[index];
                }
            }

            return default;
        }

        public virtual List<T> FindAll(Predicate<T> match)
        {
            List<T> list = new List<T>();

            List<T> dynamicObjectList = this.DynamicObjectList;

            for (int index = 0; index < dynamicObjectList.Count; index++)
            {
                if (match(dynamicObjectList[index]))
                {
                    list.Add(dynamicObjectList[index]);
                }
            }

            return list;
        }

        public virtual IEnumerator<T> GetEnumerator()
        {
            foreach (var item in this.DynamicObjectList)
            {
                yield return item;
            }
        }

        IEnumerator IEnumerable.GetEnumerator()
        {
            foreach (var item in this.DynamicObjectList)
            {
                yield return item;
            }
        }

        private DynamicObject GetDynamicObject<TSource>(TSource source)
        {
            object propertyValue = source.GetPropertyValue<TSource>("DynamicObject");

            return propertyValue == null ? null : propertyValue as DynamicObject;
        }
    }
}