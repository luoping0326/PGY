using Kingdee.BOS;
using Kingdee.BOS.Orm.DataEntity;
using Zd.WMS.PGY.Model.Base;
using Zd.WMS.PGY.Model.BOS.BD;
using Zd.WMS.PGY.Model.MDL;

namespace Zd.WMS.PGY.Model.BOS.OEM
{
    /// <summary>
    /// 工序计划->工序序列->工序列表->关键物料列表
    /// </summary>
    public class SFCOperationPlanningMaterialEntity : Entry
    {
        public SFCOperationPlanningMaterialEntity(DynamicObject entity, Context context) : base(entity, context)
        {
        }
        /// <summary>
        /// 物料编码 
        /// </summary>
        public Material ProcessMaterial
        {
            get { return this.ProcessMaterialId > 0 ? this.GetPropertyModel<Material>("ProcessMaterialId") : null; }
            set { base.SetPropertyValue("ProcessMaterialId", value.DynamicObject); }
        }

        /// <summary>
        /// 物料id
        /// </summary>      
        public long ProcessMaterialId
        {
            get { return this.GetPropertyValue<long>("ProcessMaterialId_Id"); }
            set { this.SetPropertyValue("ProcessMaterialId_Id", value); }
        }

        /// <summary>
        /// 物料编码
        /// </summary>      
        public string MaterialNumber
        {
            get { return this.ProcessMaterialId > 0 && this.ProcessMaterial != null ? this.ProcessMaterial.Number : string.Empty; }
        }

        /// <summary>
        /// 物料名称
        /// </summary>      
        public string ProcessMaterialName
        {
            get { return this.ProcessMaterialId > 0 && this.ProcessMaterial != null ? this.ProcessMaterial.Name : string.Empty; }
        }

        /// <summary>
        /// 本工序用量
        /// </summary>      
		public decimal ProcessAmount
        {
            get { return this.GetPropertyValue<decimal>("ProcessAmount"); }
            set { this.SetPropertyValue("ProcessAmount", value); }
        }

        /// <summary>
        /// 主物料编码 
        /// </summary>
        public Material MainMaterial
        {
            get { return this.MainMaterialId > 0 ? this.GetPropertyModel<Material>("MainMaterialId") : null; }
            set { base.SetPropertyValue("MainMaterialId", value.DynamicObject); }
        }

        /// <summary>
        /// 主物料id
        /// </summary>      
        public long MainMaterialId
        {
            get { return this.GetPropertyValue<long>("MainMaterialId_Id"); }
            set { this.SetPropertyValue("MainMaterialId_Id", value); }
        }

        /// <summary>
        /// 主物料编码
        /// </summary>      
        public string MainMaterialNumber
        {
            get { return this.MainMaterialId > 0 && this.MainMaterial != null ? this.MainMaterial.Number : string.Empty; }
        }

        /// <summary>
        /// 主物料名称
        /// </summary>      
        public string MainMaterialName
        {
            get { return this.MainMaterialId > 0 && this.MainMaterial != null ? this.MainMaterial.Name : string.Empty; }
        }

        /// <summary>
        /// 是否替代料
        /// </summary>      
        public bool IsReplace
        {
            get { return this.GetPropertyValue<bool>("IsReplace"); }
            set { this.SetPropertyValue("IsReplace", value); }
        }
    }
}