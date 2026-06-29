using Kingdee.BOS;
using Kingdee.BOS.Orm.DataEntity;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Zd.WMS.PGY.Model.Base;
using Zd.WMS.PGY.Model.BOS.BD;
using Zd.WMS.PGY.Model.MDL;
using Zd.WMS.PGY.Model.PTM;

namespace Zd.WMS.PGY.Model.MNT
{
    /// <summary>
    /// 条码拆装箱 
    /// </summary>  
    public partial class Packaging : Bill
    {
        public Packaging(DynamicObject entity, Context context) : base(entity, context)
        {
        }

        /// <summary>
        /// 明细信息
        /// </summary>      
        public ItemList<PackagingEntity> EntityList
        {
            get { return new ItemList<PackagingEntity>(this.GetPropertyValue<DynamicObjectCollection>("UN_PackagingEntry"), this.Context); }
        }

        /// <summary>
        /// 创建明细信息
        /// </summary>      
        public PackagingEntity CreateEntityList()
        {
            return new PackagingEntity(new DynamicObject(EntityList.DynamicCollectionItemPropertyType), this.Context);
        }

    }
}
