using Kingdee.BOS;
using Kingdee.BOS.Orm.DataEntity;
using System;
using System.Collections.Generic;
using System.Linq;
using Zd.WMS.PGY.Model.Base;
using Zd.WMS.PGY.Model.BOS.BD;

namespace Zd.WMS.PGY.Model.WMS
{
    public class TransferIn : InOutStockRecord
    {
        public TransferIn(DynamicObject entity, Context context) : base(entity, context)
        {
        }

        /// <summary>
        /// 明细信息单据体
        /// </summary>
        public ItemList<TransferInEntity> TransferInEntityList
        {
            get { return new ItemList<TransferInEntity>(this.GetPropertyValue<DynamicObjectCollection>("Entity"), this.Context); }
        }

        /// <summary>
        /// 创建明细信息单据体
        /// </summary>
        public TransferInEntity CreateTransferInEntity()
        {
            return new TransferInEntity(new DynamicObject(TransferInEntityList.DynamicCollectionItemPropertyType), this.Context);
        }

    }
}
