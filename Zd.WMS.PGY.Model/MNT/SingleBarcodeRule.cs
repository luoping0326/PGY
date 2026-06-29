using Kingdee.BOS;
using Kingdee.BOS.Orm.DataEntity;
using System;
using Zd.WMS.PGY.Core;
using Zd.WMS.PGY.Model.Base;
using Zd.WMS.PGY.Model.BOS.BD;
using Zd.WMS.PGY.Model.BOS.OEM;
using Zd.WMS.PGY.Model.MNT;

namespace Zd.WMS.PGY.Model.NNT
{
    /// <summary>
    /// 单间码规则 
    /// </summary>  
    public class SingleBarcodeRule : BaseData
    {
        public SingleBarcodeRule(DynamicObject entity, Context context) : base(entity, context)
        {
        }

        /// <summary>
        /// 单件码长度
        /// </summary>
        public int Length
        {
            get { return base.GetPropertyValue<int>("Length"); }
            set { base.SetPropertyValue("Length", value); }
        }

        /// <summary>
        /// 固定字符
        /// </summary>
        public string FixedCode
        {
            get { return base.GetPropertyValue<string>("FixedCode"); }
            set { base.SetPropertyValue("FixedCode", value); }
        }

        /// <summary>
        /// 开始序号
        /// </summary>
        public int StartNumber
        {
            get { return base.GetPropertyValue<int>("StartNumber"); }
            set { base.SetPropertyValue("StartNumber", value); }
        }

        /// <summary>
        /// 结束序号
        /// </summary>
        public int EndNumber
        {
            get { return base.GetPropertyValue<int>("EndNumber"); }
            set { base.SetPropertyValue("EndNumber", value); }
        }

        /// <summary>
        /// 明细信息
        /// </summary>      
        public ItemList<SingleBarcodeRuleEntity> EntityList
        {
            get { return new ItemList<SingleBarcodeRuleEntity>(this.GetPropertyValue<DynamicObjectCollection>("Entity"), this.Context); }
        }

        /// <summary>
        /// 创建明细信息
        /// </summary>      
        public SingleBarcodeRuleEntity CreateEntityList()
        {
            return new SingleBarcodeRuleEntity(new DynamicObject(EntityList.DynamicCollectionItemPropertyType), this.Context);
        }

    }
}