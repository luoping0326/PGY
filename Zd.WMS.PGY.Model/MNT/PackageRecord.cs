using Kingdee.BOS;
using Kingdee.BOS.Orm.DataEntity;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Zd.WMS.PGY.Model.Base;
using Zd.WMS.PGY.Model.BOS.BD;
using Zd.WMS.PGY.Model.MDL;
using Zd.WMS.PGY.Model.PTM;

namespace Zd.WMS.PGY.Model.MNT
{
    /// <summary>
    /// 包装记录 
    /// </summary>  
    public partial class PackageRecord : Bill
    {
        public PackageRecord(DynamicObject entity, Context context) : base(entity, context)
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
        /// 汇报时间
        /// </summary>      
        public DateTime ReportTime
        {
            get { return this.GetPropertyValue<DateTime>("ReportTime"); }
            set { this.SetPropertyValue("ReportTime", value); }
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
        /// 生产订单编号
        /// </summary>      
        public string MoOrderNo
        {
            get { return this.GetPropertyValue<string>("MoOrderNo"); }
            set { this.SetPropertyValue("MoOrderNo", value); }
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

        public string PackageBarcodeNumber
        {
            get { return this.GetPropertyValue<string>("PackageBarcodeNumber"); }
            set { this.SetPropertyValue("PackageBarcodeNumber", value); }
        }

        /// <summary>
        /// 汇报人名称
        /// </summary>      
        public string ReportEmployeeName
        {
            get { return this.ReportEmployeeId > 0 && this.ReportEmployee != null ? this.ReportEmployee.Name : string.Empty; }
        }
        /// <summary>
        /// 物料编码 
        /// </summary>
		public Material Material
        {
            get { return this.MaterialId > 0 ? this.GetPropertyModel<Material>("MaterialId") : null; }
            set { base.SetPropertyValue("MaterialId", value?.DynamicObject); }
        }

        /// <summary>
        /// 物料编码 id
        /// </summary>      
        public long MaterialId
        {
            get { return this.GetPropertyValue<long>("MaterialId_Id"); }
            set { this.SetPropertyValue("MaterialId_Id", value); }
        }

        /// <summary>
        /// 物料编码编码
        /// </summary>      
        public string MaterialNumber
        {
            get { return this.MaterialId > 0 && this.Material != null ? this.Material.Number : string.Empty; }
        }

        /// <summary>
        /// 物料编码名称
        /// </summary>      
        public string MaterialName
        {
            get { return this.MaterialId > 0 && this.Material != null ? this.Material.Name : string.Empty; }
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
        /// 条码数量
        /// </summary>      
        public decimal BarcodeQty
        {
            get { return this.GetPropertyValue<decimal>("BarcodeQty"); }
            set { this.SetPropertyValue("BarcodeQty", value); }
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
        /// 工序列表内码
        /// </summary>      
        public long ProcessSubId
        {
            get { return this.GetPropertyValue<long>("ProcessSubId"); }
            set { this.SetPropertyValue("ProcessSubId", value); }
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
        /// 标签模板内码
        /// </summary>
        public long LabelTemplateId
        {
            get { return this.GetPropertyValue<long>("LabelTemplateId_Id"); }
            set { this.SetPropertyValue("LabelTemplateId_Id", value); }
        }

        /// <summary>
        /// 标签模板信息
        /// </summary>
        public LabelTemplate LabelTemplate
        {
            get { return this.LabelTemplateId > 0 ? this.GetPropertyModel<LabelTemplate>("LabelTemplateId") : null; }
            set { base.SetPropertyValue("LabelTemplateId", value?.DynamicObject); }
        }

        /// <summary>
        /// 标签模板编码
        /// </summary>
        public string LabelTemplateNumber
        {
            get { return this.LabelTemplateId > 0 && this.LabelTemplate != null ? this.LabelTemplate.Number : string.Empty; }
        }

        /// <summary>
        /// 标签模板名称
        /// </summary>
        public string LabelTemplateName
        {
            get { return this.LabelTemplateId > 0 && this.LabelTemplate != null ? this.LabelTemplate.Name : string.Empty; }
        }

        /// <summary>
        /// 明细信息
        /// </summary>      
        public ItemList<PackageRecordEntity> EntityList
        {
            get { return new ItemList<PackageRecordEntity>(this.GetPropertyValue<DynamicObjectCollection>("Entity"), this.Context); }
        }

        /// <summary>
        /// 创建明细信息
        /// </summary>      
        public PackageRecordEntity CreateEntityList()
        {
            return new PackageRecordEntity(new DynamicObject(EntityList.DynamicCollectionItemPropertyType), this.Context);
        }

    }
}
