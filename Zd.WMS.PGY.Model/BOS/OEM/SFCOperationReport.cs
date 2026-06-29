using Kingdee.BOS.Orm.DataEntity;
using Kingdee.BOS;
using Zd.WMS.PGY.Model.Base;

namespace Zd.WMS.PGY.Model.BOS.OEM
{
    /// <summary>
    /// 工序汇报
    /// </summary>
    public class SFCOperationReport : Bill
    {
        public SFCOperationReport(DynamicObject entity, Context context) : base(entity, context)
        {
        }


        /// <summary>
        /// 汇总信息单据体
        /// </summary>      
        public ItemList<SFCOperationReportEntity> SFCOperationReportEntityList
        {
            get { return new ItemList<SFCOperationReportEntity>(base.GetPropertyValue<DynamicObjectCollection>("OptRptEntry"), this.Context); }
        }

        /// <summary>
        /// 创建汇总信息单据体
        /// </summary>      
        public SFCOperationReportEntity CreateSFCOperationReportEntity()
        {
            return new SFCOperationReportEntity(new DynamicObject(SFCOperationReportEntityList.DynamicCollectionItemPropertyType), this.Context);
        }
    }
}