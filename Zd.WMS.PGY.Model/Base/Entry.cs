using Kingdee.BOS.Orm.DataEntity;
using Kingdee.BOS;

namespace Zd.WMS.PGY.Model.Base
{
    /// <summary>
    /// 单据体
    /// </summary>
    public class Entry : K3CloudObject
    {
        public Entry(DynamicObject entity, Context context) : base(entity, context)
        {

        }


        public virtual int Seq
        {
            get { return base.DynamicObject.DynamicObjectType.Properties.Contains("Seq") ? this.GetPropertyValue<int>("Seq") : 0; }
            set { if (base.DynamicObject.DynamicObjectType.Properties.Contains("Seq")) { base.SetPropertyValue("Seq", value); } }
        }
    }
}