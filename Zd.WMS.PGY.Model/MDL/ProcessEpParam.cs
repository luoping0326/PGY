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


namespace Zd.WMS.PGY.Model.MDL
{
    /// <summary>
    /// 工序设备参数配置
    /// </summary>
    public partial class ProcessEpParam : BaseData
    {
        public ProcessEpParam(DynamicObject entity, Context context) : base(entity, context)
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
        /// 使用组织编码
        /// </summary>
        public string UseOrgNumber
        {
            get { return (base.UseOrgId > 0 && this.UseOrg != null) ? this.UseOrg.Number : string.Empty; }
        }

        /// <summary>
        /// 使用组织名称
        /// </summary>
        public string UseOrgName
        {
            get { return (base.UseOrgId > 0 && this.UseOrg != null) ? this.UseOrg.Name : string.Empty; }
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
        public string MaterialSpecification
        {
            get { return this.MaterialId > 0 && this.Material != null ? this.Material.Specification : string.Empty; }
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
        /// 工艺路线 
        /// </summary>
        public Route Route
        {
            get { return this.RouteId > 0 ? this.GetPropertyModel<Route>("RouteId") : null; }
            set { base.SetPropertyValue("RouteId", value?.DynamicObject); }
        }

        /// <summary>
        /// 工艺路线 id
        /// </summary>      
        public long RouteId
        {
            get { return this.GetPropertyValue<long>("RouteId_Id"); }
            set { this.SetPropertyValue("RouteId_Id", value); }
        }

        /// <summary>
        /// 工艺路线编码
        /// </summary>      
        public string RouteNumber
        {
            get { return this.RouteId > 0 && this.Route != null ? this.Route.Number : string.Empty; }
        }

        /// <summary>
        /// 工艺路线名称
        /// </summary>      
        public string RouteName
        {
            get { return this.RouteId > 0 && this.Route != null ? this.Route.Name : string.Empty; }
        }

        /// <summary>
        /// BOM 
        /// </summary>
        public BOM Bom
        {
            get { return this.BomId > 0 ? this.GetPropertyModel<BOM>("BomId") : null; }
            set { base.SetPropertyValue("BomId", value?.DynamicObject); }
        }

        /// <summary>
        /// BOM id
        /// </summary>      
        public long BomId
        {
            get { return this.GetPropertyValue<long>("BomId_Id"); }
            set { this.SetPropertyValue("BomId_Id", value); }
        }

        /// <summary>
        /// BOM编码
        /// </summary>      
        public string BomNumber
        {
            get { return this.BomId > 0 && this.Bom != null ? this.Bom.Number : string.Empty; }
        }

        /// <summary>
        /// BOM名称
        /// </summary>      
        public string BomName
        {
            get { return this.BomId > 0 && this.Bom != null ? this.Bom.Name : string.Empty; }
        }

        /// <summary>
        /// 工序列表单据体
        /// </summary>      
        public ItemList<ProcessEpParamEntity> ProcessEpParamEntityList
        {
            get { return new ItemList<ProcessEpParamEntity>(base.GetPropertyValue<DynamicObjectCollection>("Entity"), this.Context); }
        }

        /// <summary>
        /// 创建工序列表单据体
        /// </summary>      
        public ProcessEpParamEntity CreateProcessEpParamEntity()
        {
            return new ProcessEpParamEntity(new DynamicObject(ProcessEpParamEntityList.DynamicCollectionItemPropertyType), this.Context);
        }
    }
}
