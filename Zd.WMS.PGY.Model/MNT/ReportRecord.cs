using Kingdee.BOS;
using Kingdee.BOS.Orm.DataEntity;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Zd.WMS.PGY.Domain.Model.MNT;
using Zd.WMS.PGY.Model.Base;
using Zd.WMS.PGY.Model.BOS.BD;
using Zd.WMS.PGY.Model.BOS.OEM;
using Zd.WMS.PGY.Model.MDL;

namespace Zd.WMS.PGY.Model.MNT
{
    /// <summary>
    /// 工序汇报记录 
    /// </summary>  
    public partial class ReportRecord : Bill
    {
        public ReportRecord(DynamicObject entity, Context context) : base(entity, context)
        {
        }

        /// <summary>
        /// 汇报类型
        /// </summary>      
        public string ReportType
        {
            get { return this.GetPropertyValue<string>("ReportType"); }
            set { this.SetPropertyValue("ReportType", value); }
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
        /// 设备
        /// </summary>
		public Equipment Equipment
        {
            get { return this.EquipmentId > 0 ? this.GetPropertyModel<Equipment>("EquipmentId") : null; }
            set { base.SetPropertyValue("EquipmentId", value?.DynamicObject); }
        }

        /// <summary>
        /// 设备id
        /// </summary>      
        public long EquipmentId
        {
            get { return this.GetPropertyValue<long>("EquipmentId_Id"); }
            set { this.SetPropertyValue("EquipmentId_Id", value); }
        }

        /// <summary>
        /// 设备编码
        /// </summary>      
        public string EquipmentNumber
        {
            get { return this.EquipmentId > 0 && this.Equipment != null ? this.Equipment.Number : string.Empty; }
        }

        /// <summary>
        /// 设备名称
        /// </summary>      
        public string EquipmentName
        {
            get { return this.EquipmentId > 0 && this.Equipment != null ? this.Equipment.Name : string.Empty; }
        }

        /// <summary>
        /// 周转条码 
        /// </summary>
        public TurnoverBarcode TurnoverBarcode
        {
            get { return this.TurnoverBarcodeId > 0 ? this.GetPropertyModel<TurnoverBarcode>("BarcodeId") : null; }
            set { base.SetPropertyValue("BarcodeId", value?.DynamicObject); }
        }

        /// <summary>
        /// 周转条码 id
        /// </summary>      
        public long TurnoverBarcodeId
        {
            get { return this.GetPropertyValue<long>("TurnoverBarcodeId_Id"); }
            set { this.SetPropertyValue("TurnoverBarcodeId_Id", value); }
        }


        /// <summary>
        /// 周转条码编码
        /// </summary>      
        public string TurnoverBarcodeNumber
        {
            get { return this.TurnoverBarcodeId > 0 && this.TurnoverBarcode != null ? this.TurnoverBarcode.Number : string.Empty; }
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
        /// 工序计划编号
        /// </summary>      
        public string ProcessPlanNo
        {
            get { return this.GetPropertyValue<string>("ProcessPlanNo"); }
            set { this.SetPropertyValue("ProcessPlanNo", value); }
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
        /// 生产订单编号
        /// </summary>      
        public string MoOrderNo
        {
            get { return this.GetPropertyValue<string>("MoOrderNo"); }
            set { this.SetPropertyValue("MoOrderNo", value); }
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
		public Material Product
        {
            get { return this.GetPropertyValue<Material>("ProductId_Id"); }
            set { base.SetPropertyValue("ProductId", value?.DynamicObject); }
        }

        /// <summary>
        /// 物料编码 id
        /// </summary>      
        public long ProductId
        {
            get { return this.GetPropertyValue<long>("ProductId_Id"); }
            set { this.SetPropertyValue("ProductId_Id", value); }
        }

        /// <summary>
        /// 物料编码编码
        /// </summary>      
        public string ProductNumber
        {
            get { return this.ProductId > 0 && this.Product != null ? this.Product.Number : string.Empty; }
        }

        /// <summary>
        /// 物料编码名称
        /// </summary>      
        public string ProductName
        {
            get { return this.ProductId > 0 && this.Product != null ? this.Product.Name : string.Empty; }
        }

        /// <summary>
        /// 计划数量
        /// </summary>      
        public decimal PlanQty
        {
            get { return this.GetPropertyValue<decimal>("PlanQty"); }
            set { this.SetPropertyValue("PlanQty", value); }
        }

        /// <summary>
        /// 终端编码 
        /// </summary>
        public Terminal Terminal
        {
            get { return this.TerminalId > 0 ? this.GetPropertyModel<Terminal>("TerminalId") : null; }
            set { base.SetPropertyValue("TerminalId", value?.DynamicObject); }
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
        /// 工序汇报编号
        /// </summary>      
        public string ProcessReportNo
        {
            get { return this.GetPropertyValue<string>("ProcessReportNo"); }
            set { this.SetPropertyValue("ProcessReportNo", value); }
        }

        /// <summary>
        /// 汇报时间
        /// </summary>      
        public DateTime ReportTime
        {
            get { return this.GetPropertyValue<DateTime>("ReportTime"); }
            set { this.SetPropertyValue("ReportTime", value); }
        }

        /// <summary>
        /// 汇报人 
        /// </summary>
        public Empinfo ReportEmployee
        {
            get { return this.ReportEmployeeId > 0 ? this.GetPropertyModel<Empinfo>("ReportEmployeeId") : null; }
            set { base.SetPropertyValue("ReportEmployeeId", value?.DynamicObject); }
        }

        /// <summary>
        /// 汇报人 id
        /// </summary>      
        public long ReportEmployeeId
        {
            get { return this.GetPropertyValue<long>("ReportEmployeeId_Id"); }
            set { this.SetPropertyValue("ReportEmployeeId_Id", value); }
        }

        /// <summary>
        /// 汇报人编码
        /// </summary>      
        public string ReportEmployeeNumber
        {
            get { return this.ReportEmployeeId > 0 && this.ReportEmployee != null ? this.ReportEmployee.Number : string.Empty; }
        }

        /// <summary>
        /// 汇报人名称
        /// </summary>      
        public string ReportEmployeeName
        {
            get { return this.ReportEmployeeId > 0 && this.ReportEmployee != null ? this.ReportEmployee.Name : string.Empty; }
        }

        /// <summary>
        /// 当前工序累计合格数量
        /// </summary>      
        public decimal TotalProcessQualifiedQty
        {
            get { return this.GetPropertyValue<decimal>("TotalProcessQualifiedQty"); }
            set { this.SetPropertyValue("TotalProcessQualifiedQty", value); }
        }

        /// <summary>
        /// 来料状态
        /// </summary>      
        public string IncomingType
        {
            get { return this.GetPropertyValue<string>("IncomingType"); }
            set { this.SetPropertyValue("IncomingType", value); }
        }

        /// <summary>
        /// 程序版本
        /// </summary>      
        public string SoftVersionNo
        {
            get { return this.GetPropertyValue<string>("SoftVersionNo"); }
            set { this.SetPropertyValue("SoftVersionNo", value); }
        }

        /// <summary>
        /// 完工自检状态
        /// </summary>      
        public string SelfCheckType
        {
            get { return this.GetPropertyValue<string>("SelfCheckType"); }
            set { this.SetPropertyValue("SelfCheckType", value); }
        }

        /// <summary>
        /// 完工数量
        /// </summary>      
        public decimal TotalFinishQty
        {
            get { return this.GetPropertyValue<decimal>("TotalFinishQty"); }
            set { this.SetPropertyValue("TotalFinishQty", value); }
        }

        /// <summary>
        /// 待返工数量
        /// </summary>      
        public decimal TotalReworkQty
        {
            get { return this.GetPropertyValue<decimal>("TotalReworkQty"); }
            set { this.SetPropertyValue("TotalReworkQty", value); }
        }

        /// <summary>
        /// 合格数量
        /// </summary>      
        public decimal TotalQualifiedQty
        {
            get { return this.GetPropertyValue<decimal>("TotalQualifiedQty"); }
            set { this.SetPropertyValue("TotalQualifiedQty", value); }
        }

        /// <summary>
        /// 不良数量
        /// </summary>      
        public decimal TotalUnQualifiedQty
        {
            get { return this.GetPropertyValue<decimal>("TotalUnQualifiedQty"); }
            set { this.SetPropertyValue("TotalUnQualifiedQty", value); }
        }

        /// <summary>
        /// 工废数量
        /// </summary>      
        public decimal TotalIndustrialWasteQty
        {
            get { return this.GetPropertyValue<decimal>("TotalIndustrialWasteQty"); }
            set { this.SetPropertyValue("TotalIndustrialWasteQty", value); }
        }

        /// <summary>
        /// 料废数量
        /// </summary>      
        public decimal TotalMaterialWasteQty
        {
            get { return this.GetPropertyValue<decimal>("TotalMaterialWasteQty"); }
            set { this.SetPropertyValue("TotalMaterialWasteQty", value); }
        }

        /// <summary>
        /// 实作工时
        /// </summary>      
        public decimal TotalWorkHours
        {
            get { return this.GetPropertyValue<decimal>("TotalWorkHours"); }
            set { this.SetPropertyValue("TotalWorkHours", value); }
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
        /// 生产订单行内码
        /// </summary>      
        public long MoEntryId
        {
            get { return this.GetPropertyValue<long>("MoEntryId"); }
            set { this.SetPropertyValue("MoEntryId", value); }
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
        /// 工序列表内码
        /// </summary>      
        public long ProcessSubId
        {
            get { return this.GetPropertyValue<long>("ProcessSubId"); }
            set { this.SetPropertyValue("ProcessSubId", value); }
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
        /// 工序序列内码
        /// </summary>      
        public long ProcessSeqId
        {
            get { return this.GetPropertyValue<long>("ProcessSeqId"); }
            set { this.SetPropertyValue("ProcessSeqId", value); }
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
        /// 明细信息
        /// </summary>      
        public ItemList<ReportRecordEntity> ReportRecordEntityList
        {
            get { return new ItemList<ReportRecordEntity>(this.GetPropertyValue<DynamicObjectCollection>("Entity"), this.Context); }
        }

        /// <summary>
        /// 创建明细信息
        /// </summary>      
        public ReportRecordEntity CreateReportRecordEntityList()
        {
            return new ReportRecordEntity(new DynamicObject(ReportRecordEntityList.DynamicCollectionItemPropertyType), this.Context);
        }

        /// <summary>
        /// 不良记录
        /// </summary>      
        public ItemList<ReportRecordReason> ReportRecordReasonList
        {
            get { return new ItemList<ReportRecordReason>(this.GetPropertyValue<DynamicObjectCollection>("ReasonEntity"), this.Context); }
        }

        /// <summary>
        /// 创建不良记录
        /// </summary>      
        public ReportRecordReason CreateReportRecordReason()
        {
            return new ReportRecordReason(new DynamicObject(ReportRecordReasonList.DynamicCollectionItemPropertyType), this.Context);
        }

        /// <summary>
        /// 操作工记录
        /// </summary>      
        public ItemList<ReportRecordEmployee> ReportRecordEmployeeList
        {
            get { return new ItemList<ReportRecordEmployee>(this.GetPropertyValue<DynamicObjectCollection>("EmployeeEntity"), this.Context); }
        }

        /// <summary>
        /// 创建操作工记录
        /// </summary>      
        public ReportRecordEmployee CreateReportRecordEmployee()
        {
            return new ReportRecordEmployee(new DynamicObject(ReportRecordEmployeeList.DynamicCollectionItemPropertyType), this.Context);
        }

        /// <summary>
        /// 周转条码
        /// </summary>      
        public ItemList<ReportRecordBarcode> ReportRecordBarcodeList
        {
            get { return new ItemList<ReportRecordBarcode>(this.GetPropertyValue<DynamicObjectCollection>("BarcodeEntity"), this.Context); }
        }

        /// <summary>
        /// 创建周转条码记录
        /// </summary>      
        public ReportRecordBarcode CreateReportRecordBarcode()
        {
            return new ReportRecordBarcode(new DynamicObject(ReportRecordBarcodeList.DynamicCollectionItemPropertyType), this.Context);
        }
    }
}
