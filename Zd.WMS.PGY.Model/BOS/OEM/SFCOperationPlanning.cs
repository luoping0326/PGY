using Kingdee.BOS;
using Kingdee.BOS.Orm.DataEntity;
using Zd.WMS.PGY.Model.Base;
using Zd.WMS.PGY.Model.BOS.BD;
using Zd.WMS.PGY.Model.MDL;

namespace Zd.WMS.PGY.Model.BOS.OEM
{
    /// <summary>
    /// 工序计划
    /// </summary>
    public class SFCOperationPlanning : Bill
    {
        public SFCOperationPlanning(DynamicObject entity, Context context) : base(entity, context)
        {
        }

        /// <summary>
        /// 工艺路线 
        /// </summary>
        public Route Route
        {
            get { return this.RouteId > 0 ? this.GetPropertyModel<Route>("RouteId") : null; }
            set { base.SetPropertyValue("RouteId", value?.DynamicObject); }
        }

        /// <summary>
        /// 工艺路线 id
        /// </summary>      
        public long RouteId
        {
            get { return this.GetPropertyValue<long>("RouteId_Id"); }
            set { this.SetPropertyValue("RouteId_Id", value); }
        }

        /// <summary>
        /// 工艺路线编码
        /// </summary>      
        public string RouteNumber
        {
            get { return this.RouteId > 0 && this.Route != null ? this.Route.Number : string.Empty; }
        }

        /// <summary>
        /// 工艺路线名称
        /// </summary>      
        public string RouteName
        {
            get { return this.RouteId > 0 && this.Route != null ? this.Route.Name : string.Empty; }
        }

        /// <summary>
        /// 工序设备参数配置 
        /// </summary>
        public ProcessEpParam ProcessEpParam
        {
            get { return this.ProcessEpParamId > 0 ? this.GetPropertyModel<ProcessEpParam>("ParamConfigId") : null; }
            set { base.SetPropertyValue("ParamConfigId", value?.DynamicObject); }
        }

        /// <summary>
        /// 工序设备参数配置 id
        /// </summary>      
        public long ProcessEpParamId
        {
            get { return this.GetPropertyValue<long>("ParamConfigId_Id"); }
            set { this.SetPropertyValue("ParamConfigId_Id", value); }
        }

        /// <summary>
        /// 工序设备参数配置编码
        /// </summary>      
        public string DeptNumber
        {
            get { return this.ProcessEpParamId > 0 && this.ProcessEpParam != null ? this.ProcessEpParam.Number : string.Empty; }
        }

        /// <summary>
        /// 工序设备参数配置名称
        /// </summary>      
        public string DeptName
        {
            get { return this.ProcessEpParamId > 0 && this.ProcessEpParam != null ? this.ProcessEpParam.Name : string.Empty; }
        }

        /// <summary>
        /// 工序序列单据体
        /// </summary>      
        public ItemList<SFCOperationPlanningEntity> SFCOperationPlanningEntityList
        {
            get { return new ItemList<SFCOperationPlanningEntity>(base.GetPropertyValue<DynamicObjectCollection>("Entity"), this.Context); }
        }

        /// <summary>
        /// 创建工序序列单据体
        /// </summary>      
        public SFCOperationPlanningEntity CreateSFCOperationPlanningEntity()
        {
            return new SFCOperationPlanningEntity(new DynamicObject(SFCOperationPlanningEntityList.DynamicCollectionItemPropertyType), this.Context);
        }
    }
}