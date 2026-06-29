using Kingdee.BOS;
using Kingdee.BOS.Orm.DataEntity;
using System;
using Zd.WMS.PGY.Model.Base;
using Zd.WMS.PGY.Model.BOS.BD;
using Zd.WMS.PGY.Model.BOS.SC;
using Zd.WMS.PGY.Model.PTM;

namespace Zd.WMS.PGY.Model.WMS
{
    /// <summary>
    /// 拣货通知
    /// </summary>
    public class PickNotice : Bill
    {
        public PickNotice(DynamicObject entity, Context context) : base(entity, context)
        {
        }

        #region 基本信息

        /// <summary>
        /// 发货类型
        /// </summary>      
        public string SendType
        {
            get { return base.GetPropertyValue<string>("SendType"); }
            set { base.SetPropertyValue("SendType", value); }
        }

        /// <summary>
        /// 出库类型
        /// </summary>      
        public string OutStockType
        {
            get { return base.GetPropertyValue<string>("OutStockType"); }
            set { base.SetPropertyValue("OutStockType", value); }
        }

        /// <summary>
        /// 操作时间
        /// </summary>      
        public DateTime OperateTime
        {
            get { return base.GetPropertyValue<DateTime>("OperateTime"); }
            set { base.SetPropertyValue("OperateTime", value); }
        }
        

        //====================================================================================================
        #endregion


        /// <summary>
        /// 明细
        /// </summary>      
        public ItemList<PickNoticeEntity> PickNoticeEntityList
        {
            get { return new ItemList<PickNoticeEntity>(this.GetPropertyValue<DynamicObjectCollection>("Entity"), this.Context); }
        }

        /// <summary>
        /// 创建明细
        /// </summary>      
        public PickNoticeEntity CreatePickNoticeEntity()
        {
            return new PickNoticeEntity(new DynamicObject(PickNoticeEntityList.DynamicCollectionItemPropertyType), this.Context);
        }

    }
}