using Kingdee.BOS.Orm.DataEntity;
using Kingdee.BOS;
using System;
using Zd.WMS.PGY.Util;

namespace Zd.WMS.PGY.Model.Base
{
    public class K3CloudObject
    {
        private readonly Context _Context;
        public virtual Context Context
        {
            get { return this._Context; }
        }

        private readonly DynamicObject _DynamicObject;
        public virtual DynamicObject DynamicObject
        {
            get { return this._DynamicObject; }
        }

        public K3CloudObject(DynamicObject dynamicObject, Context context)
        {
            this._Context = context;

            this._DynamicObject = dynamicObject;
        }

        public virtual long Id
        {
            get { return this.DynamicObject.DynamicObjectType.Properties.Contains("Id") ? this.GetPropertyValue<long>("Id") : 0; }
            set { if (this.DynamicObject.DynamicObjectType.Properties.Contains("Id")) { this.SetPropertyValue("Id", value); } }
        }

        public virtual string FormId
        {
            get { return this.DynamicObject.DynamicObjectType.Properties.Contains("FFormId") ? this.GetPropertyValue<string>("FFormId") : string.Empty; }
            set { if (this.DynamicObject.DynamicObjectType.Properties.Contains("FFormId")) { this.SetPropertyValue("FFormId", value); } }
        }

        public virtual T GetPropertyValue<T>(string propertyName)
        {
            if (this._DynamicObject != null && this._DynamicObject.DynamicObjectType.Properties.Contains(propertyName))
            {
                object propertyValue = this._DynamicObject[propertyName];

                if (propertyValue != null)
                {
                    return (typeof(T).Equals(typeof(LocaleValue))) ? (T)propertyValue : (T)propertyValue.ChangeType(typeof(T));
                }
            }

            return default;
        }

        public virtual TModel GetPropertyModel<TModel>(string propertyName)
        {
            if (this._DynamicObject != null && this._DynamicObject.DynamicObjectType.Properties.Contains(propertyName) && this.GetPropertyValue<DynamicObject>(propertyName) != null)
            {
                return (TModel)Activator.CreateInstance(typeof(TModel), new object[] { this.GetPropertyValue<DynamicObject>(propertyName), this._Context });
            }

            return default(TModel);
        }

        public virtual void SetPropertyValue(string propertyName, object propertyValue)
        {
            if (this._DynamicObject != null && this._DynamicObject.DynamicObjectType.Properties.Contains(propertyName))
            {
                this._DynamicObject[propertyName] = propertyValue;
            }
        }

    }
}