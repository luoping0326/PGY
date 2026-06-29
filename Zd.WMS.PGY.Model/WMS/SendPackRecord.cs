using Kingdee.BOS;
using Kingdee.BOS.Orm.DataEntity;
using System;
using System.Collections.Generic;
using System.Linq;
using Zd.WMS.PGY.Model.Base;
using Zd.WMS.PGY.Model.BOS.BD;

namespace Zd.WMS.PGY.Model.WMS
{
    public class SendPackRecord : Bill
    {
        public SendPackRecord(DynamicObject entity, Context context) : base(entity, context)
        {
        }

        /// <summary>
        /// 明细信息单据体
        /// </summary>
        public ItemList<SendPackRecordEntity> SendPackRecordEntityList
        {
            get { return new ItemList<SendPackRecordEntity>(this.GetPropertyValue<DynamicObjectCollection>("Entity"), this.Context); }
        }

        /// <summary>
        /// 创建明细信息单据体
        /// </summary>
        public SendPackRecordEntity CreateSendPackRecordEntity()
        {
            return new SendPackRecordEntity(new DynamicObject(SendPackRecordEntityList.DynamicCollectionItemPropertyType), this.Context);
        }

        /// <summary>
        /// FBARCODENUMBER
        /// </summary>
        public string BARCODENUMBER
        {
            get { return this.GetPropertyValue<string>("BARCODENUMBER"); }
            set { this.SetPropertyValue("BARCODENUMBER", value); }
        }

        /// <summary>
        /// FBARCODETYPE
        /// </summary>
        public string BARCODETYPE
        {
            get { return this.GetPropertyValue<string>("BARCODETYPE"); }
            set { this.SetPropertyValue("BARCODETYPE", value); }
        }

    }
}
