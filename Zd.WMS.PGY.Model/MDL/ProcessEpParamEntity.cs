using Kingdee.BOS.Orm.DataEntity;
using Zd.WMS.PGY.Model.Base;
using Kingdee.BOS;
using Zd.WMS.PGY.Model.BOS.OEM;

namespace Zd.WMS.PGY.Model.MDL
{
    /// <summary>
    /// 工序设备参数配置->工序列表
    /// </summary>  
    public class ProcessEpParamEntity : Entry
    {
        public ProcessEpParamEntity(DynamicObject entity, Context context) : base(entity, context)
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
        /// 响应超时时间
        /// </summary>      
        public decimal TimeOutSecond
        {
            get { return this.GetPropertyValue<decimal>("TimeOutSecond"); }
            set { this.SetPropertyValue("TimeOutSecond", value); }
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
        /// 设备类别 
        /// </summary>
        public EqumCategory EpType
        {
            get { return this.EpTypeId > 0 ? this.GetPropertyModel<EqumCategory>("EpTypeId") : null; }
            set { base.SetPropertyValue("EpTypeId", value?.DynamicObject); }
        }

        /// <summary>
        /// 设备类别 id
        /// </summary>      
        public long EpTypeId
        {
            get { return this.GetPropertyValue<long>("EpTypeId_Id"); }
            set { this.SetPropertyValue("EpTypeId_Id", value); }
        }

        /// <summary>
        /// 设备类别编码
        /// </summary>      
        public string EpTypeNumber
        {
            get { return this.EpTypeId > 0 && this.EpType != null ? this.EpType.Number : string.Empty; }
        }

        /// <summary>
        /// 设备类别名称
        /// </summary>      
        public string EpTypeName
        {
            get { return this.EpTypeId > 0 && this.EpType != null ? this.EpType.Name : string.Empty; }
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
        /// 设备子单据体
        /// </summary>      
        public ItemList<ProcessEpParamSubE> ProcessEpParamSubEList
        {
            get { return new ItemList<ProcessEpParamSubE>(base.GetPropertyValue<DynamicObjectCollection>("EpSubEntity"), this.Context); }
        }

        /// <summary>
        /// 创建设备子单据体
        /// </summary>      
        public ProcessEpParamSubE CreateProcessEpParamSubE()
        {
            return new ProcessEpParamSubE(new DynamicObject(ProcessEpParamSubEList.DynamicCollectionItemPropertyType), this.Context);
        }

        /// <summary>
        /// 参数子单据体
        /// </summary>      
        public ItemList<ProcessEpParamSubP> ProcessEpParamSubPList
        {
            get { return new ItemList<ProcessEpParamSubP>(base.GetPropertyValue<DynamicObjectCollection>("ParamSubEntity"), this.Context); }
        }

        /// <summary>
        /// 创建参数子单据体
        /// </summary>      
        public ProcessEpParamSubP CreateProcessEpParamEntitySubPEntity()
        {
            return new ProcessEpParamSubP(new DynamicObject(ProcessEpParamSubPList.DynamicCollectionItemPropertyType), this.Context);
        }

        /// <summary>
        /// 关键物料子单据体
        /// </summary>      
        public ItemList<ProcessEpParamSubM> ProcessEpParamSubMList
        {
            get { return new ItemList<ProcessEpParamSubM>(base.GetPropertyValue<DynamicObjectCollection>("MateiralSubEntity"), this.Context); }
        }

        /// <summary>
        /// 创建关键物料子单据体
        /// </summary>      
        public ProcessEpParamSubM CreateProcessEpParamSubM()
        {
            return new ProcessEpParamSubM(new DynamicObject(ProcessEpParamSubMList.DynamicCollectionItemPropertyType), this.Context);
        }
    }
}