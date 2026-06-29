using Kingdee.BOS;
using Kingdee.BOS.Orm.DataEntity;
using System;
using Zd.WMS.PGY.Model.Base;

namespace Zd.WMS.PGY.Model.WMS
{
    /// <summary>
    /// 盘点记录
    /// </summary>
    public class InventoryCheckRecord : Bill
    {
        /// <summary>
        /// 构造函数
        /// </summary>
        /// <param name="entity">动态对象</param>
        /// <param name="context">上下文对象</param>
        public InventoryCheckRecord(DynamicObject entity, Context context) : base(entity, context)
        {
        }

        #region 明细

        /// <summary>
        /// 条码明细
        /// </summary>
        public ItemList<InventoryCheckRecordEntity> InventoryCheckRecordEntityList
        {
            get { return new ItemList<InventoryCheckRecordEntity>(this.GetPropertyValue<DynamicObjectCollection>("Entity"), this.Context); }
        }

        /// <summary>
        /// 创建条码明细
        /// </summary>
        public InventoryCheckRecordEntity CreateInventoryCheckRecordEntity()
        {
            return new InventoryCheckRecordEntity(new DynamicObject(InventoryCheckRecordEntityList.DynamicCollectionItemPropertyType), this.Context);
        }

        /// <summary>
        /// 物料明细
        /// </summary>
        public ItemList<InventoryCheckRecordMaterialEntity> InventoryCheckRecordMaterialEntityList
        {
            get { return new ItemList<InventoryCheckRecordMaterialEntity>(this.GetPropertyValue<DynamicObjectCollection>("MaterialEntity"), this.Context); }
        }

        /// <summary>
        /// 创建物料明细
        /// </summary>
        public InventoryCheckRecordMaterialEntity CreateInventoryCheckRecordMaterialEntity()
        {
            return new InventoryCheckRecordMaterialEntity(new DynamicObject(InventoryCheckRecordMaterialEntityList.DynamicCollectionItemPropertyType), this.Context);
        }

        //====================================================================================================
        #endregion
    }
}
