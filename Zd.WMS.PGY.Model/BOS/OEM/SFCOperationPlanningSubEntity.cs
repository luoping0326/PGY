using Kingdee.BOS.Orm.DataEntity;
using Kingdee.BOS;
using Zd.WMS.PGY.Model.Base;

namespace Zd.WMS.PGY.Model.BOS.OEM
{
    /// <summary>
    /// 工序计划->工序序列->工序列表
    /// </summary>
    public class SFCOperationPlanningSubEntity : Entry
    {
        public SFCOperationPlanningSubEntity(DynamicObject entity, Context context) : base(entity, context)
        {
        }


        /// <summary>
        /// 作业（工序） 
        /// </summary>
        public Process Process
        {
            get { return this.ProcessId > 0 ? this.GetPropertyModel<Process>("ProcessId") : null; }
            set { base.SetPropertyValue("ProcessId", value?.DynamicObject); }
        }

        /// <summary>
        /// 作业（工序） id
        /// </summary>      
        public long ProcessId
        {
            get { return this.GetPropertyValue<long>("ProcessId_Id"); }
            set { this.SetPropertyValue("ProcessId_Id", value); }
        }

        /// <summary>
        /// 作业（工序）编码
        /// </summary>      
        public string ProcessNumber
        {
            get { return this.ProcessId > 0 && this.Process != null ? this.Process.Number : string.Empty; }
        }

        /// <summary>
        /// 作业（工序）名称
        /// </summary>      
        public string ProcessName
        {
            get { return this.ProcessId > 0 && this.Process != null ? this.Process.Name : string.Empty; }
        }

        /// <summary>
        /// 汇报方式
        /// </summary>      
        public string ReportWay
        {
            get { return this.GetPropertyValue<string>("ReportWay"); }
            set { this.SetPropertyValue("ReportWay", value); }
        }

        /// <summary>
        /// ERP工序检
        /// </summary>      
        public bool IsProcessCheck
        {
            get { return this.GetPropertyValue<bool>("IsProcessCheck"); }
            set { this.SetPropertyValue("IsProcessCheck", value); }
        }

        /// <summary>
        /// 首检
        /// </summary>      
        public bool IsFirstCheck
        {
            get { return this.GetPropertyValue<bool>("IsFirstCheck"); }
            set { this.SetPropertyValue("IsFirstCheck", value); }
        }

        /// <summary>
        /// 特殊工序
        /// </summary>      
        public bool IsSpecialProcess
        {
            get { return this.GetPropertyValue<bool>("IsSpecialProcess"); }
            set { this.SetPropertyValue("IsSpecialProcess", value); }
        }

        /// <summary>
        /// 比对工序 
        /// </summary>
        public Process CompareProcess
        {
            get { return this.CompareProcessId > 0 ? this.GetPropertyModel<Process>("CompareProcessId") : null; }
            set { base.SetPropertyValue("CompareProcessId", value?.DynamicObject); }
        }

        /// <summary>
        /// 比对工序 id
        /// </summary>      
        public long CompareProcessId
        {
            get { return this.GetPropertyValue<long>("CompareProcessId_Id"); }
            set { this.SetPropertyValue("CompareProcessId_Id", value); }
        }

        /// <summary>
        /// 比对工序编码
        /// </summary>      
        public string CompareProcessNumber
        {
            get { return this.CompareProcessId > 0 && this.CompareProcess != null ? this.CompareProcess.Number : string.Empty; }
        }

        /// <summary>
        /// 比对工序名称
        /// </summary>      
        public string CompareProcessName
        {
            get { return this.CompareProcessId > 0 && this.CompareProcess != null ? this.CompareProcess.Name : string.Empty; }
        }

        /// <summary>
        /// 是否打印周转条码
        /// </summary>
        public bool IsPrintBarcode
        {
            get { return this.GetPropertyValue<bool>("IsPrintBarcode"); }
            set { this.SetPropertyValue("IsPrintBarcode", value); }
        }

        /// <summary>
        /// 流转批量
        /// </summary>
        public decimal TurnQty
        {
            get { return this.GetPropertyValue<decimal>("TurnQty"); }
            set { this.SetPropertyValue("TurnQty", value); }
        }

        /// <summary>
        /// 参数列表子单据体
        /// </summary>      
        public ItemList<SFCOperationPlanningParamEntity> SFCOperationPlanningParamEntityList
        {
            get { return new ItemList<SFCOperationPlanningParamEntity>(base.GetPropertyValue<DynamicObjectCollection>("ProcessParamSub"), this.Context); }
        }

        /// <summary>
        /// 创建参数列表子单据体
        /// </summary>      
        public SFCOperationPlanningParamEntity CreateSFCOperationPlanningParamEntity()
        {
            return new SFCOperationPlanningParamEntity(new DynamicObject(SFCOperationPlanningParamEntityList.DynamicCollectionItemPropertyType), this.Context);
        }

        /// <summary>
        /// 关键物料子单据体
        /// </summary>      
        public ItemList<SFCOperationPlanningMaterialEntity> SFCOperationPlanningMaterialEntityList
        {
            get { return new ItemList<SFCOperationPlanningMaterialEntity>(base.GetPropertyValue<DynamicObjectCollection>("ProcessMaterialSub"), this.Context); }
        }

        /// <summary>
        /// 创建关键物料子单据体
        /// </summary>      
        public SFCOperationPlanningMaterialEntity CreateSFCOperationPlanningMaterialEntity()
        {
            return new SFCOperationPlanningMaterialEntity(new DynamicObject(SFCOperationPlanningMaterialEntityList.DynamicCollectionItemPropertyType), this.Context);
        }

        /// <summary>
        /// 设备子单据体
        /// </summary>      
        public ItemList<SFCOperationPlanningEpEntity> SFCOperationPlanningEpEntityList
        {
            get { return new ItemList<SFCOperationPlanningEpEntity>(base.GetPropertyValue<DynamicObjectCollection>("ProcessEpSub"), this.Context); }
        }

        /// <summary>
        /// 创建设备子单据体
        /// </summary>      
        public SFCOperationPlanningEpEntity CreateSFCOperationPlanningEpEntity()
        {
            return new SFCOperationPlanningEpEntity(new DynamicObject(SFCOperationPlanningEpEntityList.DynamicCollectionItemPropertyType), this.Context);
        }
    }
}