using Kingdee.BOS;
using Kingdee.BOS.Orm.DataEntity;
using System;
using Zd.WMS.PGY.Model.Base;
using Zd.WMS.PGY.Model.BOS.BD;

namespace Zd.WMS.PGY.Model.BOS.SC
{
    /// <summary>
    /// 生成条码记录--源单信息
    /// </summary>
    public class SaleOrderEntity : Entry
    {
        public SaleOrderEntity(DynamicObject entity, Context context) : base(entity, context)
        {
        }
        /// <summary>
        /// 物料 
        /// </summary>
        public Material Material
        {
            get { return this.MaterialId > 0 ? this.GetPropertyModel<Material>("MaterialId") : null; }
            set { base.SetPropertyValue("MaterialId", value?.DynamicObject); }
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
        /// 物料分组编码
        /// </summary>      
        public string MaterialGroupNumber
        {
            get { return this.MaterialId > 0 && this.Material != null ? this.Material.MaterialGroupNumber : string.Empty; }
        }

        /// <summary>
        /// 物料分组名称
        /// </summary>      
        public string MaterialGroupName
        {
            get { return this.MaterialId > 0 && this.Material != null ? this.Material.MaterialGroupName : string.Empty; }
        }

        /// <summary>
        /// 销售数量
        /// </summary>      
        public decimal Qty
        {
            get { return base.GetPropertyValue<decimal>("Qty"); }
            set { base.SetPropertyValue("Qty", value); }
        }

        /// <summary>
        /// 本厂浸胶
        /// </summary>      
        public bool IsSelfDip
        {
            get { return base.GetPropertyValue<bool>("IsSelfDip"); }
            set { base.SetPropertyValue("IsSelfDip", value); }
        }

        /// <summary>
        /// 本厂浸胶计划数量
        /// </summary>      
        public decimal SelfDipPlanQty
        {
            get { return base.GetPropertyValue<decimal>("SelfDipPlanQty"); }
            set { base.SetPropertyValue("SelfDipPlanQty", value); }
        }

        /// <summary>
        /// 已下达浸胶工单数量
        /// </summary>      
        public decimal InstructQty
        {
            get { return base.GetPropertyValue<decimal>("InstructQty"); }
            set { base.SetPropertyValue("InstructQty", value); }
        }

        /// <summary>
        /// 未下达浸胶工单数量
        /// </summary>      
        public decimal UnInstructQty
        {
            get { return base.GetPropertyValue<decimal>("UnInstructQty"); }
            set { base.SetPropertyValue("UnInstructQty", value); }
        }

        /// <summary>
        /// 下推状态
        /// </summary>      
        public string PushStatus
        {
            get { return base.GetPropertyValue<string>("PushStatus"); }
            set { base.SetPropertyValue("PushStatus", value); }
        }

        /// <summary>
        /// 下推计划状态
        /// </summary>      
        public string PushPlanStatus
        {
            get { return base.GetPropertyValue<string>("PushPlanStatus"); }
            set { base.SetPropertyValue("PushPlanStatus", value); }
        }

        /// <summary>
        /// 排单日期
        /// </summary>      
        public DateTime? WorkDate
        {
            get { return base.GetPropertyValue<DateTime?>("WorkDate"); }
            set { base.SetPropertyValue("WorkDate", value); }
        }

        /// <summary>
        /// 本单需求量
        /// </summary>      
        public decimal OrderNeedQty
        {
            get { return base.GetPropertyValue<decimal>("OrderNeedQty"); }
            set { base.SetPropertyValue("OrderNeedQty", value); }
        }

        /// <summary>
        /// 待产需求量
        /// </summary>      
        public decimal ProNeedQty
        {
            get { return base.GetPropertyValue<decimal>("ProNeedQty"); }
            set { base.SetPropertyValue("ProNeedQty", value); }
        }

        /// <summary>
        /// 已使用原纸用量
        /// </summary>      
        public decimal UsedPaperQty
        {
            get { return base.GetPropertyValue<decimal>("UsedPaperQty"); }
            set { base.SetPropertyValue("UsedPaperQty", value); }
        }

        /// <summary>
        /// 估计可用量
        /// </summary>      
        public decimal CanUseQty
        {
            get { return base.GetPropertyValue<decimal>("CanUseQty"); }
            set { base.SetPropertyValue("CanUseQty", value); }
        }

        /// <summary>
        /// 原纸物料 
        /// </summary>
        public Material PaperMaterial
        {
            get { return this.PaperMaterialId > 0 ? this.GetPropertyModel<Material>("PaperMaterialId") : null; }
            set { base.SetPropertyValue("PaperMaterialId", value?.DynamicObject); }
        }

        /// <summary>
        /// 原纸物料id
        /// </summary>      
        public long PaperMaterialId
        {
            get { return this.GetPropertyValue<long>("PaperMaterialId_Id"); }
            set { this.SetPropertyValue("PaperMaterialId_Id", value); }
        }

        /// <summary>
        /// 原纸物料编码
        /// </summary>      
        public string PaperMaterialNumber
        {
            get { return this.PaperMaterialId > 0 && this.PaperMaterial != null ? this.PaperMaterial.Number : string.Empty; }
        }

        /// <summary>
        /// 原纸物料名称
        /// </summary>      
        public string PaperMaterialName
        {
            get { return this.PaperMaterialId > 0 && this.PaperMaterial != null ? this.PaperMaterial.Name : string.Empty; }
        }

        /// <summary>
        /// 原纸库存总量
        /// </summary>      
        public decimal PaperTotalStockQty
        {
            get { return this.GetPropertyValue<decimal>("PaperTotalStockQty"); }
            set { this.SetPropertyValue("PaperTotalStockQty", value); }
        }
    }
}