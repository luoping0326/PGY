using Kingdee.BOS.Orm.DataEntity;
using Zd.WMS.PGY.Model.Base;
using Kingdee.BOS;
using Zd.WMS.PGY.Util;

namespace Zd.WMS.PGY.Model.BOS.BD
{
    /// <summary>
    /// 物料 
    /// </summary>  
    public class Material : BaseData
    {
        public Material(DynamicObject entity, Context context) : base(entity, context)
        {
        }

        /// <summary>
        /// 使用组织信息
        /// </summary>
        public Organization UseOrg
        {
            private get { return base.UseOrgId > 0 ? base.GetPropertyModel<Organization>("UseOrgId") : null; }
            set { base.SetPropertyValue("UseOrgId", value?.DynamicObject); }
        }

        /// <summary>
        /// 组织编码
        /// </summary>      
        public string UseOrgNumber
        {
            get { return this.UseOrgId > 0 && this != null ? this.UseOrg.Number : string.Empty; }
        }

        /// <summary>
        /// 组织名称
        /// </summary>      
        public string UseOrgName
        {
            get { return this.UseOrgId > 0 && this != null ? this.UseOrg.Name : string.Empty; }
        }

        public long MsterID
        {
            get { return base.GetPropertyValue<long>("msterID"); }
            set { base.SetPropertyValue("msterID", value); }
        }

        /// <summary>
        /// 旧物料编码
        /// </summary>
        public string OldNumber
        {
            get { return base.GetPropertyValue<string>("OldNumber"); }
            set { base.SetPropertyValue("OldNumber", value); }
        }

        /// <summary>
        /// 规格型号
        /// </summary>
        public string Specification
        {
            get { return base.GetPropertyValue<LocaleValue>("Specification") == null ? string.Empty : base.GetPropertyValue<LocaleValue>("Specification")[2052]; }
        }

        /// <summary>
        /// 物料基本属性
        /// </summary>
        private DynamicObject MaterialBase
        {
            get { return base.GetPropertyValue<DynamicObjectCollection>("MaterialBase")[0]; }
        }

        /// <summary>
        /// 物料库存属性
        /// </summary>
        private DynamicObject MaterialStock
        {
            get { return base.GetPropertyValue<DynamicObjectCollection>("MaterialStock")[0]; }
        }

        /// <summary>
        /// 助记码（简称）
        /// </summary>
        public string MnemonicCode
        {
            get { return MaterialBase.GetPropertyValue<string>("MnemonicCode"); }
        }

        /// <summary>
        /// 基本单位内码
        /// </summary>
        public long BaseUnitId
        {
            get { return MaterialBase.GetPropertyValue<long>("BaseUnitId_Id"); }
        }

        /// <summary>
        /// 基本单位信息
        /// </summary>
        public Unit BaseUnit
        {
           get { return new Unit( MaterialBase.GetPropertyValue<DynamicObject>("BaseUnitId"),this.Context); }
        }

        /// <summary>
        /// 基本单位编码
        /// </summary>
        public string BaseUnitNumber
        {
            get { return BaseUnit?.Number ?? string.Empty; }
        }

        /// <summary>
        /// 基本单位名称
        /// </summary>
        public string BaseUnitName
        {
            get { return BaseUnit?.Name ?? string.Empty; }
        }

        /// <summary>
        /// 辅助单位内码
        /// </summary>
        public long AuxUnitId
        {
            get { return this.MaterialStock.GetPropertyValue<long>("AuxUnitID_Id"); }
        }

        /// <summary>
        /// 启用保质期管理
        /// </summary>      
        public bool IsKFPeriod
        {
            get { return base.GetPropertyValue<DynamicObjectCollection>("MaterialStock")[0].GetPropertyValue<bool>("IsKFPeriod"); }
        }

        /// <summary>
        /// 保质期单位
        /// </summary>
        public string ExpUnit
        {
            get { return base.GetPropertyValue<DynamicObjectCollection>("MaterialStock")[0].GetPropertyValue<string>("ExpUnit"); }
        }

        /// <summary>
        /// 保质期
        /// </summary>
        public int ExpPeriod
        {
            get { return base.GetPropertyValue<DynamicObjectCollection>("MaterialStock")[0].GetPropertyValue<int>("ExpPeriod"); }
        }

        /// <summary>
        /// 启用批号管理
        /// </summary>
        public bool IsBatchManage
        {
            get { return this.MaterialStock.GetPropertyValue<bool>("IsBatchManage"); }
        }

        /// <summary>
        /// 辅助属性
        /// </summary>      
		public ItemList<MaterialAuxPtyEntity> MaterialAuxPtyEntityList
        {
            get { return new ItemList<MaterialAuxPtyEntity>(this.GetPropertyValue<DynamicObjectCollection>("MaterialAuxPty"), this.Context); }
        }

        /// <summary>
        /// 辅助单位信息
        /// </summary>
        public Unit AuxUnit
        {
            get { return new Unit(MaterialStock.GetPropertyValue<DynamicObject>("AuxUnitID"), this.Context); }
        }

        /// <summary>
        /// 辅助单位编码
        /// </summary>
        public string AuxUnitNumber
        {
            get { return AuxUnit?.Number ?? string.Empty; }
        }

        /// <summary>
        /// 辅助单位名称
        /// </summary>
        public string AuxUnitName
        {
            get { return AuxUnit?.Name ?? string.Empty; }
        }

        /// <summary>
        /// 物料分组内码
        /// </summary>
        public long MaterialGroupId
        {
            get { return base.GetPropertyValue<long>("MaterialGroup_Id"); }
            set { base.SetPropertyValue("MaterialGroup_Id", value); }
        }

        /// <summary>
        /// 物料分组信息
        /// </summary>      
        public MaterialGroup MaterialGroup
        {
            private get { return base.GetPropertyModel<MaterialGroup>("MaterialGroup"); }
            set { base.SetPropertyValue("MaterialGroup", value?.DynamicObject); }
        }

        /// <summary>
        /// 物料分组编码
        /// </summary>
        public string MaterialGroupNumber
        {
            get { return this.MaterialGroupId > 0 && this.MaterialGroup != null ? this.MaterialGroup.Number : string.Empty; }
        }

        /// <summary>
        /// 物料分组名称
        /// </summary>
        public string MaterialGroupName
        {
            get { return this.MaterialGroupId > 0 && this.MaterialGroup != null ? this.MaterialGroup.Name : string.Empty; }
        }

        /// <summary>
        /// 长
        /// </summary>      
        public decimal Length
        {
            get { return MaterialBase.GetPropertyValue<decimal>("Length"); }
        }

        /// <summary>
        /// 宽
        /// </summary>      
        public decimal Width
        {
            get { return MaterialBase.GetPropertyValue<decimal>("Width"); }
        }

        /// <summary>
        /// 高
        /// </summary>      
        public decimal Height
        {
            get { return MaterialBase.GetPropertyValue<decimal>("Height"); }
        }


        /// <summary>
        /// 克重（毛重）
        /// </summary>      
        public decimal GrossWeight
        {
            get { return MaterialBase.GetPropertyValue<decimal>("GROSSWEIGHT"); }
        }

        /// <summary>
        /// 允许生产
        /// </summary>      
        public bool IsProduce
        {
            get { return MaterialBase.GetPropertyValue<bool>("IsProduce"); }
        }

        /// <summary>
        /// 物料属性
        /// </summary>      
        public string ErpClsID
        {
            get { return MaterialBase.GetPropertyValue<string>("ErpClsID"); }
        }

        /// <summary>
        /// 胶水类物料
        /// </summary>      
        public bool IsGlue
        {
            get { return this.GetPropertyValue<bool>("IsGlue"); }
            set { this.SetPropertyValue("IsGlue", value); }
        }

        /// <summary>
        /// 开盖有效期（天）
        /// </summary>      
        public double ExpireDays
        {
            get { return this.GetPropertyValue<double>("ExpireDays"); }
            set { this.SetPropertyValue("ExpireDays", value); }
        }

        /// <summary>
        /// 每箱包数
        /// </summary>      
        public decimal BagQtyPerBox
        {
            get { return this.GetPropertyValue<decimal>("BagQtyPerBox"); }
            set { this.SetPropertyValue("BagQtyPerBox", value); }
        }

        /// <summary>
        /// 每箱总数
        /// </summary>      
        public decimal TotalQtyPerBox
        {
            get { return this.GetPropertyValue<decimal>("TotalQtyPerBox"); }
            set { this.SetPropertyValue("TotalQtyPerBox", value); }
        }

        /// <summary>
        /// 描述
        /// </summary>
        public virtual string Description
        {
            get { return base.DynamicObject.DynamicObjectType.Properties.Contains("Description") && this.GetPropertyValue<LocaleValue>("Description") != null ? this.GetPropertyValue<LocaleValue>("Description")[2052] : null; }
            set { if (base.DynamicObject.DynamicObjectType.Properties.Contains("Description")) { base.SetPropertyValue("Description", value); } }
        }
        

    }
}