using Kingdee.BOS;
using Kingdee.BOS.Orm.DataEntity;
using System;
using System.Collections.Generic;
using System.Linq;
using Zd.WMS.PGY.Model.Base;
using Zd.WMS.PGY.Model.BOS.BD;

namespace Zd.WMS.PGY.Model.WMS
{
    public class TransferDirect : InOutStockRecord
    {
        public TransferDirect(DynamicObject entity, Context context) : base(entity, context)
        {
        }

        /// <summary>
        /// 明细信息单据体
        /// </summary>
        public ItemList<TransferDirectEntity> TransferDirectEntityList
        {
            get { return new ItemList<TransferDirectEntity>(this.GetPropertyValue<DynamicObjectCollection>("Entity"), this.Context); }
        }

        /// <summary>
        /// 创建明细信息单据体
        /// </summary>
        public TransferDirectEntity CreateTransferDirectEntity()
        {
            return new TransferDirectEntity(new DynamicObject(TransferDirectEntityList.DynamicCollectionItemPropertyType), this.Context);
        }

    }
}
