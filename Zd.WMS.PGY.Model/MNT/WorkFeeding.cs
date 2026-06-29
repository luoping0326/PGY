using Kingdee.BOS;
using Kingdee.BOS.Orm.DataEntity;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Zd.WMS.PGY.Model.Base;
using Zd.WMS.PGY.Model.BOS.BD;
using Zd.WMS.PGY.Model.BOS.OEM;
using Zd.WMS.PGY.Model.MDL;

namespace Zd.WMS.PGY.Model.MNT
{
    /// <summary>
    /// 投料记录 
    /// </summary>  
    public partial class WorkFeeding : Bill
    {
        public WorkFeeding(DynamicObject entity, Context context) : base(entity, context)
        {
        }


        /// <summary>
        /// 使用组织信息
        /// </summary>
        public Organization Org
        {
            private get { return base.OrgId > 0 ? base.GetPropertyModel<Organization>("OrgId") : null; }
            set { base.SetPropertyValue("OrgId", value?.DynamicObject); }
        }

        /// <summary>
        /// 使用组织编码
        /// </summary>
        public string OrgNumber
        {
            get { return (base.OrgId > 0 && this.Org != null) ? this.Org.Number : string.Empty; }
        }

        /// <summary>
        /// 使用组织名称
        /// </summary>
        public string OrgName
        {
            get { return (base.OrgId > 0 && this.Org != null) ? this.Org.Name : string.Empty; }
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
        /// 设备分类编码
        /// </summary>      
        public string EquipmentCategoryNumber
        {
            get { return this.EquipmentId > 0 && this.Equipment != null ? this.Equipment.EqumCategoryNumber : string.Empty; }
        }

        /// <summary>
        /// 设备名称
        /// </summary>      
        public string EquipmentName
        {
            get { return this.EquipmentId > 0 && this.Equipment != null ? this.Equipment.Name : string.Empty; }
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
        /// 生产订单号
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
        /// 计划数量
        /// </summary>      
        public decimal PlanQty
        {
            get { return this.GetPropertyValue<decimal>("PlanQty"); }
            set { this.SetPropertyValue("PlanQty", value); }
        }

        /// <summary>
        /// 投料人 
        /// </summary>
        public Empinfo FeedingEmployee
        {
            get { return this.FeedingEmployeeId > 0 ? this.GetPropertyModel<Empinfo>("FeedingEmployeeId") : null; }
            set { base.SetPropertyValue("FeedingEmployeeId", value?.DynamicObject); }
        }

        /// <summary>
        /// 投料人 id
        /// </summary>      
        public long FeedingEmployeeId
        {
            get { return this.GetPropertyValue<long>("FeedingEmployeeId_Id"); }
            set { this.SetPropertyValue("FeedingEmployeeId_Id", value); }
        }

        /// <summary>
        /// 投料人编码
        /// </summary>      
        public string FeedingEmployeeNumber
        {
            get { return this.FeedingEmployeeId > 0 && this.FeedingEmployee != null ? this.FeedingEmployee.Number : string.Empty; }
        }

        /// <summary>
        /// 投料人名称
        /// </summary>      
        public string FeedingEmployeeName
        {
            get { return this.FeedingEmployeeId > 0 && this.FeedingEmployee != null ? this.FeedingEmployee.Name : string.Empty; }
        }

        /// <summary>
        /// 投料时间
        /// </summary>      
        public DateTime FeedingTime
        {
            get { return this.GetPropertyValue<DateTime>("FeedingTime"); }
            set { this.SetPropertyValue("FeedingTime", value); }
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
        /// 工序列表内码
        /// </summary>      
        public long ProcessSubId
        {
            get { return this.GetPropertyValue<long>("ProcessSubId"); }
            set { this.SetPropertyValue("ProcessSubId", value); }
        }

        /// <summary>
        /// 工序汇报记录行内码
        /// </summary>      
        public long ProcessReportEntryId
        {
            get { return this.GetPropertyValue<long>("ProcessReportEntryId"); }
            set { this.SetPropertyValue("ProcessReportEntryId", value); }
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
        /// 工序汇报记录内码
        /// </summary>      
        public long ProcessReportId
        {
            get { return this.GetPropertyValue<long>("ProcessReportId"); }
            set { this.SetPropertyValue("ProcessReportId", value); }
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
        /// 工序计划内码
        /// </summary>      
        public long ProcessPlanId
        {
            get { return this.GetPropertyValue<long>("ProcessPlanId"); }
            set { this.SetPropertyValue("ProcessPlanId", value); }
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
        /// 工序序列行号
        /// </summary>      
        public int ProcessPlanSeq
        {
            get { return this.GetPropertyValue<int>("ProcessPlanSeq"); }
            set { this.SetPropertyValue("ProcessPlanSeq", value); }
        }

        /// <summary>
        /// 工序序列行号
        /// </summary>      
        public int ProcessPlanDetialSeq
        {
            get { return this.GetPropertyValue<int>("ProcessPlanDetialSeq"); }
            set { this.SetPropertyValue("ProcessPlanDetialSeq", value); }
        }

        /// <summary>
        /// 工序序列类型
        /// </summary>      
        public string SeqType
        {
            get { return this.GetPropertyValue<string>("SeqType"); }
            set { this.SetPropertyValue("SeqType", value); }
        }

        /// <summary>
        /// 物料编码 
        /// </summary>
		public Material Product
        {
            get { return this.ProductId > 0 ? this.GetPropertyModel<Material>("ProductId") : null; }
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

        public bool NeedCapture
        {
            get { return this.GetPropertyValue<bool>("NeedCapture"); }
            set { this.SetPropertyValue("NeedCapture", value); }
        }

        /// <summary>
        /// 明细信息
        /// </summary>      
        public ItemList<WorkFeedingEntity> EntityList
        {
            get { return new ItemList<WorkFeedingEntity>(this.GetPropertyValue<DynamicObjectCollection>("Entity"), this.Context); }
        }

        /// <summary>
        /// 创建明细信息
        /// </summary>      
        public WorkFeedingEntity CreateEntityList()
        {
            return new WorkFeedingEntity(new DynamicObject(EntityList.DynamicCollectionItemPropertyType), this.Context);
        }
    }
}
