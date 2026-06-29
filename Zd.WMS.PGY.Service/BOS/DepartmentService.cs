using System.Collections.Generic;
using Kingdee.BOS.Orm.DataEntity;
using Kingdee.BOS;
using System.Linq;
using Zd.WMS.PGY.Service.Base;
using Zd.WMS.PGY.Core;
using Zd.WMS.PGY.Model.BOS.BD;
using Zd.WMS.PGY.Util;
using Zd.WMS.PGY.Dto.BOS;

namespace Zd.WMS.PGY.Service.BOS
{
    /// <summary> 
    /// 部门 
    /// </summary>  

    public class DepartmentService : BaseService
    {

        /// <summary>
        /// 构造函数
        /// </summary>
        /// <param name="context">上下文对象</param>
        public DepartmentService(Context context) : base(context, FormConstants.BD_Department)
        {

        }

        /// <summary>
        /// 创建Department
        /// </summary>
        /// <returns></returns>
        public virtual Department CreateDepartment()
        {
            return new Department(new DynamicObject(this.BusinessInfo.GetDynamicObjectType()), this.Context);
        }

        /// <summary>
        /// 加载ById
        /// </summary>
        /// <param name="pkId">主键内码</param>
        /// <returns></returns>
        public virtual Department LoadById(long pkId)
        {
            if (pkId > 0)
            {
                DynamicObject dynamicObject = base.LoadSingle(pkId);

                if (dynamicObject != null)
                {
                    return new Department(dynamicObject, this.Context);
                }
            }

            return null;
        }

        /// <summary>
        /// 根据使用组织内码获取部门信息集合
        /// </summary>
        /// <param name="useOrgId"></param>
        /// <returns></returns>
        public virtual List<Department> LoadByUseOrgId(long useOrgId)
        {
            string strSql = string.Empty;

            if (useOrgId > 0)
            {
                strSql = $"FUSEORGID = {useOrgId}";
            }

            if (!string.IsNullOrWhiteSpace(strSql))
            {
                strSql += " AND ";
            }

            strSql += "((FEFFECTDATE IS NULL) OR (FEFFECTDATE IS NOT NULL AND FEFFECTDATE <= GETDATE())) AND ((FLAPSEDATE IS NULL) OR (FLAPSEDATE IS NOT NULL AND FLAPSEDATE >= GETDATE()))";

            DynamicObject[] dynamicObjectCollection = base.LoadEffectiveBaseData(strSql);

            if (dynamicObjectCollection != null && dynamicObjectCollection.Length > 0)
            {
                return InstanceHelper.BatchInstanceModel<Department>(dynamicObjectCollection, this.Context).OrderBy(p => p.Number).ToList();
            }

            return new List<Department>();
        }

        /// <summary>
        /// 根据使用组织内码获取生产部门信息集合
        /// </summary>
        /// <param name="useOrgId"></param>
        /// <returns></returns>
        public virtual List<Department> LoadProByUseOrgId(long useOrgId)
        {
            string strSql = string.Empty;

            if (useOrgId > 0)
            {
                strSql = $"FUSEORGID = {useOrgId}";
            }

            if (!string.IsNullOrWhiteSpace(strSql))
            {
                strSql += " AND ";
            }

            strSql += " FDEPTPROPERTY = '4866f13a3a3940b9b2fe47895a6e7cbe' AND  ((FEFFECTDATE IS NULL) OR (FEFFECTDATE IS NOT NULL AND FEFFECTDATE <= GETDATE())) AND ((FLAPSEDATE IS NULL) OR (FLAPSEDATE IS NOT NULL AND FLAPSEDATE >= GETDATE()))";

            DynamicObject[] dynamicObjectCollection = base.LoadEffectiveBaseData(strSql);

            if (dynamicObjectCollection != null && dynamicObjectCollection.Length > 0)
            {
                return InstanceHelper.BatchInstanceModel<Department>(dynamicObjectCollection, this.Context).OrderBy(p => p.Number).ToList();
            }

            return new List<Department>();
        }

        /// <summary>
        /// 加载ByIdList
        /// </summary>
        /// <param name="pkIdList">pkIdList</param>
        /// <returns></returns>
        public virtual List<Department> LoadByIdList(List<long> pkIdList)
        {
            if (pkIdList != null && pkIdList.Count > 0)
            {
                DynamicObject[] dynamicObjectCollection = base.LoadByFilterString($"FDEPTID IN ({string.Join(",", pkIdList)})");

                if (dynamicObjectCollection != null && dynamicObjectCollection.Length > 0)
                {
                    return InstanceHelper.BatchInstanceModel<Department>(dynamicObjectCollection, this.Context).OrderBy(p => p.Number).ToList();
                }

                return new List<Department>();
            }

            return new List<Department>();
        }

        /// <summary>
        /// 转换DepartmentToOutputDto
        /// </summary>
        /// <param name="department">department</param>
        /// <returns></returns>
        public virtual DepartmentOutput ConvertDepartmentToOutputDto(Department department)
        {
            if (department != null)
            {
                return new DepartmentOutput
                {
                    DeptId = department.Id,
                    DeptNumber = department.Number,
                    DeptName = department.Name,

                    HelpCode = department.HelpCode,
                    FullName = department.FullName,

                    IsStock = department.IsStock
                };
            }

            return null;
        }

        /// <summary>
        /// 转换DepartmentToOutputDto
        /// </summary>
        /// <param name="departmentList">departmentList</param>
        /// <returns></returns>
        public virtual List<DepartmentOutput> ConvertDepartmentToOutputDto(List<Department> departmentList)
        {
            if (departmentList != null && departmentList.Count > 0)
            {
                return departmentList.Select(p => this.ConvertDepartmentToOutputDto(p)).ToList();
            }

            return new List<DepartmentOutput>();
        }
    }
}