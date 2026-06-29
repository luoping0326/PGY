using Kingdee.BOS;
using Kingdee.BOS.Orm.DataEntity;
using System;
using System.Collections.Generic;
using System.Linq;
using Zd.WMS.PGY.Model.Base;
using Zd.WMS.PGY.Model.BOS.BD;

namespace Zd.WMS.PGY.Model.WMS
{
    public class CreateBarcode : InOutStockRecord
    {
        public CreateBarcode(DynamicObject entity, Context context) : base(entity, context)
        {
        }

        /// <summary>
        /// 明细信息单据体
        /// </summary>
        public ItemList<CreateBarcodeEntity> CreateBarcodeEntityList
        {
            get { return new ItemList<CreateBarcodeEntity>(this.GetPropertyValue<DynamicObjectCollection>("Entity"), this.Context); }
        }

        /// <summary>
        /// 创建明细信息单据体
        /// </summary>
        public CreateBarcodeEntity CreateCreateBarcodeEntity()
        {
            return new CreateBarcodeEntity(new DynamicObject(CreateBarcodeEntityList.DynamicCollectionItemPropertyType), this.Context);
        }

    }
}
