using Kingdee.BOS.Orm.DataEntity;
using Kingdee.BOS;
using Zd.WMS.PGY.Model.Base;

namespace Zd.WMS.PGY.Model.BOS.SC
{
    /// <summary>
    /// 采购退料单
    /// </summary>
    public class PURMRB : Bill
    {
        public PURMRB(DynamicObject entity, Context context) : base(entity, context)
        {
        }


        /// <summary>
        /// 明细信息
        /// </summary>      
        public ItemList<PURMRBEntry> PURMRBEntryItemList
        {
            get
            {

                return new ItemList<PURMRBEntry>(this.GetPropertyValue<DynamicObjectCollection>("PUR_MRBENTRY"), this.Context);

            }
        }

        /// <summary>
        /// 创建明细信息
        /// </summary>      
        public PURMRBEntry CreatePURMRBEntry()
        {
            DynamicObject entity = new DynamicObject(PURMRBEntryItemList.DynamicCollectionItemPropertyType);
            return new PURMRBEntry(entity, this.Context);
        }
    }
}