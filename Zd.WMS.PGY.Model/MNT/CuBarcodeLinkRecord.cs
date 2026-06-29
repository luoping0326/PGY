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

namespace Zd.WMS.PGY.Model.MNT
{
    /// <summary>
    /// 客户码关联记录 
    /// </summary>  
    public partial class CuBarcodeLinkRecord : Bill
    {
        public CuBarcodeLinkRecord(DynamicObject entity, Context context) : base(entity, context)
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
        /// 销售订单行号
        /// </summary>      
        public long SaleOrderSeq
        {
            get { return this.GetPropertyValue<long>("SaleOrderSeq"); }
            set { this.SetPropertyValue("SaleOrderSeq", value); }
        }

        /// <summary>
        /// 销售订单编号
        /// </summary>      
        public string SaleOrderNo
        {
            get { return this.GetPropertyValue<string>("SaleOrderNo"); }
            set { this.SetPropertyValue("SaleOrderNo", value); }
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
        /// 物料编码 
        /// </summary>
		public Material Material
        {
            get { return this.TerminalId > 0 ? this.GetPropertyModel<Material>("MaterialId") : null; }
            set { base.SetPropertyValue("MaterialId", value?.DynamicObject); }
        }

        /// <summary>
        /// 物料内码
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
        /// 每箱包数
        /// </summary>      
        public decimal BagQtyPerBox
        {
            get { return this.MaterialId > 0 && this.Material != null ? this.Material.BagQtyPerBox : 0; }
        }

        /// <summary>
        /// 每箱总数
        /// </summary>      
        public decimal TotalQtyPerBox
        {
            get { return this.MaterialId > 0 && this.Material != null ? this.Material.TotalQtyPerBox : 0; }
        }

        /// <summary>
        /// 销售出库单内码
        /// </summary>      
        public long SaleOutStockId
        {
            get { return this.GetPropertyValue<long>("SaleOutStockId"); }
            set { this.SetPropertyValue("SaleOutStockId", value); }
        }

        /// <summary>
        /// 销售出库单行内码
        /// </summary>      
        public long SaleOutStockEntryId
        {
            get { return this.GetPropertyValue<long>("SaleOutStockEntryId"); }
            set { this.SetPropertyValue("SaleOutStockEntryId", value); }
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
        /// 销售出库单编号
        /// </summary>      
        public string OutStockNo
        {
            get { return this.GetPropertyValue<string>("OutStockNo"); }
            set { this.SetPropertyValue("OutStockNo", value); }
        }

        /// <summary>
        /// 销售出库单行号
        /// </summary>      
        public long OutStockSeq
        {
            get { return this.GetPropertyValue<long>("OutStockSeq"); }
            set { this.SetPropertyValue("OutStockSeq", value); }
        }

        /// <summary>
        /// 客户 
        /// </summary>
        public Customer Customer
        {
            get { return this.CustomerId > 0 ? this.GetPropertyModel<Customer>("CustomerId") : null; }
            set { base.SetPropertyValue("CustomerId", value?.DynamicObject); }
        }

        /// <summary>
        /// 客户 id
        /// </summary>      
        public long CustomerId
        {
            get { return this.GetPropertyValue<long>("CustomerId_Id"); }
            set { this.SetPropertyValue("CustomerId_Id", value); }
        }

        /// <summary>
        /// 客户编码
        /// </summary>      
        public string CustomerNumber
        {
            get { return this.CustomerId > 0 && this.Customer != null ? this.Customer.Number : string.Empty; }
        }

        /// <summary>
        /// 客户名称
        /// </summary>      
        public string CustomerName
        {
            get { return this.CustomerId > 0 && this.Customer != null ? this.Customer.Name : string.Empty; }
        }

        /// <summary>
        /// 出库数量
        /// </summary>      
        public decimal OutStockQty
        {
            get { return this.GetPropertyValue<decimal>("OutStockQty"); }
            set { this.SetPropertyValue("OutStockQty", value); }
        }

        /// <summary>
        /// 销售订单内码
        /// </summary>      
        public long SaleOrderId
        {
            get { return this.GetPropertyValue<long>("SaleOrderId"); }
            set { this.SetPropertyValue("SaleOrderId", value); }
        }

        /// <summary>
        /// 销售订单行内码
        /// </summary>      
        public long SaleOrderEntryId
        {
            get { return this.GetPropertyValue<long>("SaleOrderEntryId"); }
            set { this.SetPropertyValue("SaleOrderEntryId", value); }
        }

        /// <summary>
        /// 明细信息
        /// </summary>      
        public ItemList<CuBarcodeLinkRecordEntity> EntityList
        {
            get { return new ItemList<CuBarcodeLinkRecordEntity>(this.GetPropertyValue<DynamicObjectCollection>("Entity"), this.Context); }
        }

        /// <summary>
        /// 创建明细信息
        /// </summary>      
        public CuBarcodeLinkRecordEntity CreateEntityList()
        {
            return new CuBarcodeLinkRecordEntity(new DynamicObject(EntityList.DynamicCollectionItemPropertyType), this.Context);
        }

    }
}
