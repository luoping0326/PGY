using Kingdee.BOS;
using Kingdee.BOS.Orm.DataEntity;

using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

using Zd.WMS.PGY.Model.Base;

namespace Zd.WMS.PGY.Model.BOS.BD
{
    public class BarcodeMainFile : BaseData
    {
        public BarcodeMainFile(DynamicObject entity, Context context) : base(entity, context)
        {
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
        /// 物料 id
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
        /// 供应商 
        /// </summary>
        public Supplier Supply
        {
            get { return this.SupplyID > 0 ? this.GetPropertyModel<Supplier>("SupplyID") : null; }
            set { base.SetPropertyValue("SupplyID", value?.DynamicObject); }
        }

        /// <summary>
        /// 供应商 id
        /// </summary>      
        public long SupplyID
        {
            get { return this.GetPropertyValue<long>("SupplyID_Id"); }
            set { this.SetPropertyValue("SupplyID_Id", value); }
        }

        /// <summary>
        /// 供应商编码
        /// </summary>      
        public string SupplyNumber
        {
            get { return this.SupplyID > 0 && this.Supply != null ? this.Supply.Number : string.Empty; }
        }

        /// <summary>
        /// 供应商名称
        /// </summary>      
        public string SupplyName
        {
            get { return this.SupplyID > 0 && this.Supply != null ? this.Supply.Name : string.Empty; }
        }

        /// <summary>
        /// 生产部门 
        /// </summary>
        public Department ProduceDept
        {
            get { return this.ProduceDeptID > 0 ? this.GetPropertyModel<Department>("ProduceDeptID") : null; }
            set { base.SetPropertyValue("ProduceDeptID", value?.DynamicObject); }
        }

        /// <summary>
        /// 生产部门 id
        /// </summary>      
        public long ProduceDeptID
        {
            get { return this.GetPropertyValue<long>("ProduceDeptID_Id"); }
            set { this.SetPropertyValue("ProduceDeptID_Id", value); }
        }

        /// <summary>
        /// 生产部门编码
        /// </summary>      
        public string ProduceDeptNumber
        {
            get { return this.ProduceDeptID > 0 && this.ProduceDept != null ? this.ProduceDept.Number : string.Empty; }
        }

        /// <summary>
        /// 生产部门名称
        /// </summary>      
        public string ProduceDeptName
        {
            get { return this.ProduceDeptID > 0 && this.ProduceDept != null ? this.ProduceDept.Name : string.Empty; }
        }

        /// <summary>
        /// 批号状态
        /// </summary>      
        public string LotStatus
        {
            get { return this.GetPropertyValue<string>("LotStatus"); }
            set { this.SetPropertyValue("LotStatus", value); }
        }

        /// <summary>
        /// 供应商批号
        /// </summary>      
        public string SupplyLot
        {
            get { return this.GetPropertyValue<string>("SupplyLot"); }
            set { this.SetPropertyValue("SupplyLot", value); }
        }

        /// <summary>
        /// 业务类型
        /// </summary>      
        public string BizType
        {
            get { return this.GetPropertyValue<string>("BizType"); }
            set { this.SetPropertyValue("BizType", value); }
        }

        /// <summary>
        /// 编码模型
        /// </summary>      
        public string CodeModel
        {
            get { return this.GetPropertyValue<string>("CodeModel"); }
            set { this.SetPropertyValue("CodeModel", value); }
        }

        /// <summary>
        /// 客户 
        /// </summary>
        public Customer Cust
        {
            get { return this.CustId > 0 ? this.GetPropertyModel<Customer>("CustId") : null; }
            set { base.SetPropertyValue("CustId", value?.DynamicObject); }
        }

        /// <summary>
        /// 客户 id
        /// </summary>      
        public long CustId
        {
            get { return this.GetPropertyValue<long>("CustId_Id"); }
            set { this.SetPropertyValue("CustId_Id", value); }
        }

        public decimal Qty
        {
            get { return this.GetPropertyValue<decimal>("Qty"); }
            set { this.SetPropertyValue("Qty", value); }
        }

        /// <summary>
        /// 客户编码
        /// </summary>      
        public string CustNumber
        {
            get { return this.CustId > 0 && this.Cust != null ? this.Cust.Number : string.Empty; }
        }

        /// <summary>
        /// 客户名称
        /// </summary>      
        public string CustName
        {
            get { return this.CustId > 0 && this.Cust != null ? this.Cust.Name : string.Empty; }
        }

        /// <summary>
        /// 入库日期
        /// </summary>      
        public DateTime InStockDate
        {
            get { return this.GetPropertyValue<DateTime>("InStockDate"); }
            set { this.SetPropertyValue("InStockDate", value); }
        }

        /// <summary>
        /// 生产订单编码
        /// </summary>
        public string MONumber
        {
            get { return this.GetPropertyValue<string>("MONumber"); }
            set { this.SetPropertyValue("MONumber", value); }
        }

        /// <summary>
        /// 生产订单行号
        /// </summary>
        public string MOEntrySeq
        {
            get { return this.GetPropertyValue<string>("MOEntrySeq"); }
            set { this.SetPropertyValue("MOEntrySeq", value); }
        }
    }
}
