using global::Zd.WMS.PGY.Model.Base;
using global::Zd.WMS.PGY.Model.BOS.BD;
using global::Zd.WMS.PGY.Model.MDL;
using Kingdee.BOS;
using Kingdee.BOS.Orm.DataEntity;
using Zd.WMS.PGY.Model.BOS.OEM;


namespace Zd.WMS.PGY.Domain.Model.MNT
{
    /// <summary>
    /// 周转条码 
    /// </summary>  
    public partial class TurnoverBarcode : BaseData
    {
        public TurnoverBarcode(DynamicObject entity, Context context) : base(entity, context)
        {
        }

        /// <summary>
        /// 制造部门 
        /// </summary>
        public Department Dept
        {
            get { return this.DeptId > 0 ? this.GetPropertyModel<Department>("DeptId") : null; }
            set { base.SetPropertyValue("DeptId", value?.DynamicObject); }
        }

        /// <summary>
        /// 制造部门 id
        /// </summary>      
        public long DeptId
        {
            get { return this.GetPropertyValue<long>("DeptId_Id"); }
            set { this.SetPropertyValue("DeptId_Id", value); }
        }

        /// <summary>
        /// 制造部门编码
        /// </summary>      
        public string DeptNumber
        {
            get { return this.DeptId > 0 && this.Dept != null ? this.Dept.Number : string.Empty; }
        }

        /// <summary>
        /// 制造部门名称
        /// </summary>      
        public string DeptName
        {
            get { return this.DeptId > 0 && this.Dept != null ? this.Dept.Name : string.Empty; }
        }

        /// <summary>
        /// 生产订单号
        /// </summary>      
        public string MoOrderNo
        {
            get { return this.GetPropertyValue<string>("MoOrderNo"); }
            set { this.SetPropertyValue("MoOrderNo", value); }
        }

        /// <summary>
        /// 工序计划编号
        /// </summary>      
        public string ProcessPlanNo
        {
            get { return this.GetPropertyValue<string>("ProcessPlanNo"); }
            set { this.SetPropertyValue("ProcessPlanNo", value); }
        }

        /// <summary>
        /// 生产订单行号
        /// </summary>      
        public long MoOrderSeq
        {
            get { return this.GetPropertyValue<long>("MoOrderSeq"); }
            set { this.SetPropertyValue("MoOrderSeq", value); }
        }

        /// <summary>
        /// 物料编码 
        /// </summary>
        public Material Material
        {
            get { return this.MaterialId > 0 ? this.GetPropertyModel<Material>("MaterialId") : null; }
            set { base.SetPropertyValue("MaterialId", value.DynamicObject); }
        }

        /// <summary>
        /// 物料id
        /// </summary>      
        public long MaterialId
        {
            get { return this.GetPropertyValue<long>("MaterialId_Id"); }
            set { this.SetPropertyValue("MaterialId_Id", value); }
        }

        /// <summary>
        /// 物料编码
        /// </summary>      
        public string MaterialNumber
        {
            get { return this.MaterialId > 0 && this.Material != null ? this.Material.Number : string.Empty; }
        }

        /// <summary>
        /// 物料名称
        /// </summary>      
        public string MaterialName
        {
            get { return this.MaterialId > 0 && this.Material != null ? this.Material.Name : string.Empty; }
        }

        /// <summary>
        /// 规格型号
        /// </summary>      
        public string Specification
        {
            get { return this.MaterialId > 0 && this.Material != null ? this.Material.Specification : string.Empty; }
        }

        /// <summary>
        /// 初始数量
        /// </summary>      
        public decimal InitQty
        {
            get { return this.GetPropertyValue<decimal>("InitQty"); }
            set { this.SetPropertyValue("InitQty", value); }
        }

        /// <summary>
        /// 当前数量
        /// </summary>      
        public decimal Qty
        {
            get { return this.GetPropertyValue<decimal>("Qty"); }
            set { this.SetPropertyValue("Qty", value); }
        }

        /// <summary>
        /// 终端编码 
        /// </summary>
        public Terminal Terminal
        {
            get { return this.TerminalId > 0 ? this.GetPropertyModel<Terminal>("TerminalId") : null; }
            set { base.SetPropertyValue("TerminalId", value.DynamicObject); }
        }

        /// <summary>
        /// 终端编码 id
        /// </summary>      
        public long TerminalId
        {
            get { return this.GetPropertyValue<long>("TerminalId_Id"); }
            set { this.SetPropertyValue("TerminalId_Id", value); }
        }

        /// <summary>
        /// 终端编码编码
        /// </summary>      
        public string TerminalNumber
        {
            get { return this.TerminalId > 0 && this.Terminal != null ? this.Terminal.Number : string.Empty; }
        }

        /// <summary>
        /// 终端编码名称
        /// </summary>      
        public string TerminalName
        {
            get { return this.TerminalId > 0 && this.Terminal != null ? this.Terminal.Name : string.Empty; }
        }

        /// <summary>
        /// 工序汇报记录编号
        /// </summary>      
        public string ProcessReportNo
        {
            get { return this.GetPropertyValue<string>("ProcessReportNo"); }
            set { this.SetPropertyValue("ProcessReportNo", value); }
        }

        /// <summary>
        /// 工序 
        /// </summary>
        public Process Process
        {
            get { return this.ProcessId > 0 ? this.GetPropertyModel<Process>("ProcessId") : null; }
            set { base.SetPropertyValue("ProcessId", value?.DynamicObject); }
        }

        /// <summary>
        /// 工序 id
        /// </summary>      
        public long ProcessId
        {
            get { return this.GetPropertyValue<long>("ProcessId_Id"); }
            set { this.SetPropertyValue("ProcessId_Id", value); }
        }

        /// <summary>
        /// 工序编码
        /// </summary>      
        public string ProcessNumber
        {
            get { return this.ProcessId > 0 && this.Process != null ? this.Process.Number : string.Empty; }
        }

        /// <summary>
        /// 工序名称
        /// </summary>      
        public string ProcessName
        {
            get { return this.ProcessId > 0 && this.Process != null ? this.Process.Name : string.Empty; }
        }

        /// <summary>
        /// 工序计划内码
        /// </summary>      
        public long ProcessPlanId
        {
            get { return this.GetPropertyValue<long>("ProcessPlanId"); }
            set { this.SetPropertyValue("ProcessPlanId", value); }
        }

        /// <summary>
        /// 生产订单内码
        /// </summary>      
        public long MoId
        {
            get { return this.GetPropertyValue<long>("MoId"); }
            set { this.SetPropertyValue("MoId", value); }
        }

        /// <summary>
        /// 生产订单行内码
        /// </summary>      
        public long MoEntryId
        {
            get { return this.GetPropertyValue<long>("MoEntryId"); }
            set { this.SetPropertyValue("MoEntryId", value); }
        }

        /// <summary>
        /// 工序序列内码
        /// </summary>      
        public long ProcessSeqId
        {
            get { return this.GetPropertyValue<long>("ProcessSeqId"); }
            set { this.SetPropertyValue("ProcessSeqId", value); }
        }

        /// <summary>
        /// 工序列表内码
        /// </summary>      
        public long ProcessSubId
        {
            get { return this.GetPropertyValue<long>("ProcessSubId"); }
            set { this.SetPropertyValue("ProcessSubId", value); }
        }

        /// <summary>
        /// 设备内码
        /// </summary>      
        public long EquipmentId
        {
            get { return this.GetPropertyValue<long>("EquipmentId_Id"); }
            set { this.SetPropertyValue("EquipmentId_Id", value); }
        }

        /// <summary>
        /// 工序汇报记录内码
        /// </summary>      
        public long ProcessReportId
        {
            get { return this.GetPropertyValue<long>("ProcessReportId"); }
            set { this.SetPropertyValue("ProcessReportId", value); }
        }

        /// <summary>
        /// 父条码 id
        /// </summary>      
        public long ParentBarcodeId
        {
            get { return this.GetPropertyValue<long>("ParentBarcodeId"); }
            set { this.SetPropertyValue("ParentBarcodeId", value); }
        }
    }
}