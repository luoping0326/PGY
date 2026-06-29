using Kingdee.BOS;
using Kingdee.BOS.Orm.DataEntity;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Zd.WMS.PGY.Model.Base;
using Zd.WMS.PGY.Model.BOS.BD;
using Zd.WMS.PGY.Model.MDL;

namespace Zd.WMS.PGY.Model.WMS
{
    public class STKInStockRecord : InOutStockRecord
    {
        public STKInStockRecord(DynamicObject entity, Context context) : base(entity, context)
        {
        }


        /// <summary>
        /// 明细信息单据体
        /// </summary>
        public ItemList<STKInStockRecordEntity> STKInStockRecordEntityList
        {
            get { return new ItemList<STKInStockRecordEntity>(this.GetPropertyValue<DynamicObjectCollection>("Entity"), this.Context); }
        }

        /// <summary>
        /// 创建明细信息单据体
        /// </summary>
        public STKInStockRecordEntity CreateSTKInStockRecordEntity()
        {
            return new STKInStockRecordEntity(new DynamicObject(STKInStockRecordEntityList.DynamicCollectionItemPropertyType), this.Context);
        }

    }
}
