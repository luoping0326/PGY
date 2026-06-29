using Kingdee.BOS;
using Kingdee.BOS.Core.BusinessFlow;
using Kingdee.BOS.Orm.DataEntity;
using Kingdee.BOS.ServiceHelper;

using System.Collections.Generic;
using System.Linq;
using Zd.WMS.PGY.Core;
using Zd.WMS.PGY.Dto.BOS;
using Zd.WMS.PGY.Model.BOS.BD;
using Zd.WMS.PGY.Service.Base;
using Zd.WMS.PGY.Util;

namespace Zd.WMS.PGY.Service.BOS
{
    /// <summary> 
    /// 员工 
    /// </summary>  

    public class EmpinfoService : BaseService
    {
        private Context _Context;

        /// <summary>
        /// 构造函数
        /// </summary>
        /// <param name="context">上下文对象</param>
        public EmpinfoService(Context context) : base(context, FormConstants.BD_Empinfo)
        {
            this._Context = context;
        }

        /// <summary>
        /// 创建Empinfo
        /// </summary>
        /// <returns></returns>
        public virtual Empinfo CreateEmpinfo()
        {
            return new Empinfo(new DynamicObject(this.BusinessInfo.GetDynamicObjectType()), this.Context);
        }

        /// <summary>
        /// 加载ById
        /// </summary>
        /// <param name="pkId">主键内码</param>
        /// <returns></returns>
        public virtual Empinfo LoadById(long pkId)
        {
            if (pkId > 0)
            {
                DynamicObject dynamicObject = base.LoadSingle(pkId);

                if (dynamicObject != null)
                {
                    return new Empinfo(dynamicObject, this.Context);
                }
            }

            return null;
        }

        /// <summary>
        /// 根据使用组织内码和员工编号获取员工信息
        /// </summary>
        /// <param name="useOrgId"></param>
        /// <param name="number"></param>
        /// <returns></returns>
        public virtual Empinfo LoadByUseOrgIdAndNumber(long useOrgId, string number)
        {
            if (useOrgId > 0 && !string.IsNullOrWhiteSpace(number))
            {
                DynamicObject[] dynamicObjectCollection = base.LoadEffectiveBaseData($"(FUSEORGID = {useOrgId} OR EXISTS(SELECT 1 FROM T_BD_STAFFTEMP AS t WHERE t0.FID = t.FID AND t.FWORKORGID = {useOrgId})) AND (FSTAFFNUMBER = '{number}' OR FNUMBER = '{number}')");

                if (dynamicObjectCollection != null && dynamicObjectCollection.Length > 0)
                {
                    return new Empinfo(dynamicObjectCollection[0], this.Context);
                }
            }

            return null;
        }

        /// <summary>
        /// 根据工作组织内码和员工编号获取员工信息
        /// </summary>
        /// <param name="useOrgId"></param>
        /// <param name="number"></param>
        /// <returns></returns>
        public virtual Empinfo LoadByWorkOrgIdAndNumber(long useOrgId, string number)
        {
            if (useOrgId > 0 && !string.IsNullOrWhiteSpace(number))
            {
                DynamicObject[] dynamicObjectCollection = base.LoadEffectiveBaseData($"(FSTAFFNUMBER = '{number}' OR FNUMBER = '{number}') AND EXISTS(SELECT 1 FROM T_BD_STAFFTEMP AS t WHERE t0.FID = t.FID AND t.FWORKORGID = {useOrgId})");

                if (dynamicObjectCollection != null && dynamicObjectCollection.Length > 0)
                {
                    return new Empinfo(dynamicObjectCollection[0], this.Context);
                }
            }

            return null;
        }

        /// <summary>
        /// 加载EmpListByPostIdList
        /// </summary>
        /// <param name="postIdList">postIdList</param>
        /// <param name="useOrgId">useOrgId</param>
        /// <returns></returns>
        public virtual List<Empinfo> LoadEmpListByPostIdList(List<long> postIdList , long useOrgId)
        {
            if (postIdList != null && postIdList.Count > 0)
            {
                DynamicObject[] dynamicObjectCollection = base.LoadEffectiveBaseData($" EXISTS (SELECT 1 FROM T_BD_STAFFTEMP AS t WHERE t0.FID = t.FID AND t.FWORKORGID = {useOrgId} AND t.FPOSTID IN ({string.Join(",", postIdList)}))");

                if (dynamicObjectCollection != null && dynamicObjectCollection.Length > 0)
                {
                    return InstanceHelper.BatchInstanceModel<Empinfo>(dynamicObjectCollection, this.Context);
                }
            }

            return new List<Empinfo>();
        }

        /// <summary>
        /// 根据资源内码获取员工信息集合
        /// </summary>
        /// <param name="resourceId"></param>
        /// <returns></returns>
        public virtual List<Empinfo> LoadByENGResourceId(long resourceId)
        {
            if (resourceId > 0)
            {
                string strSql = $@"/*dialect*/
SELECT t1.FRESID
FROM   T_ENG_RESOURCEDETAIL AS t1
WHERE  t1.FRESOURCETYPEID LIKE 'BD_Empinfo'
       AND t1.FISFORBIDDEN <> '1'
       AND t1.FID = {resourceId};";

                DynamicObjectCollection dynamicObjectCollection1 = DBServiceHelper.ExecuteDynamicObject(this.Context, strSql);

                if (dynamicObjectCollection1 != null && dynamicObjectCollection1.Count > 0)
                {
                    DynamicObject[] dynamicObjectCollection2 = base.LoadEffectiveBaseData($"FID IN ({string.Join(",", dynamicObjectCollection1.Select(p => p.GetPropertyValue<long>("FRESID")))})");

                    if (dynamicObjectCollection2 != null && dynamicObjectCollection2.Length > 0)
                    {
                        return InstanceHelper.BatchInstanceModel<Empinfo>(dynamicObjectCollection2, this.Context);
                    }
                }
            }

            return new List<Empinfo>();
        }

        /// <summary>
        /// 根据工作中心内码获取员工信息集合
        /// </summary>
        /// <param name="workCenterId"></param>
        /// <returns></returns>
        public virtual List<Empinfo> LoadByENGWorkCenterId(long workCenterId)
        {
            if (workCenterId > 0)
            {
                string strSql = $@"/*dialect*/
SELECT t1.FRESID
FROM   T_ENG_RESOURCEDETAIL AS t1
       INNER JOIN T_ENG_WORKCENTERDATA AS t2
	     ON t1.FID = t2.FRESOURCEID
WHERE  t1.FRESOURCETYPEID LIKE 'BD_Empinfo'
       AND t1.FISFORBIDDEN <> '1'
       AND t2.FID = {workCenterId};";

                DynamicObjectCollection dynamicObjectCollection1 = DBServiceHelper.ExecuteDynamicObject(this.Context, strSql);

                if (dynamicObjectCollection1 != null && dynamicObjectCollection1.Count > 0)
                {
                    DynamicObject[] dynamicObjectCollection2 = base.LoadEffectiveBaseData($"FID IN ({string.Join(",", dynamicObjectCollection1.Select(p => p.GetPropertyValue<long>("FRESID")))})");

                    if (dynamicObjectCollection2 != null && dynamicObjectCollection2.Length > 0)
                    {
                        return InstanceHelper.BatchInstanceModel<Empinfo>(dynamicObjectCollection2, this.Context);
                    }
                }
            }

            return new List<Empinfo>();
        }

        /// <summary>
        /// 加载RewindEmployeeList
        /// </summary>
        /// <param name="useOrgId">useOrgId</param>
        /// <returns></returns>
        public virtual List<Empinfo> LoadRewindEmployeeList(long useOrgId)
        {
            DynamicObject[] dynamicObjectCollection = base.LoadEffectiveBaseData($" FUSEORGID = {useOrgId} AND FISREWIND = 1");

            if (dynamicObjectCollection != null && dynamicObjectCollection.Length > 0)
            {
                return InstanceHelper.BatchInstanceModel<Empinfo>(dynamicObjectCollection, this.Context);
            }

            return new List<Empinfo>();
        }

        /// <summary>
        /// 根据查询参数信息获取员工信息集合
        /// </summary>
        /// <param name="query"></param>
        /// <returns></returns>
        public virtual List<Empinfo> LoadByQueryDto(EmpinfoQuery query)
        {
            string strSql = string.Empty;

            if (query != null)
            {
                if (query.OrgId > 0)
                {
                    if (!string.IsNullOrWhiteSpace(strSql))
                    {
                        strSql += " AND ";
                    }

                    strSql += $"FUSEORGID = {query.OrgId}";
                }

                if (query.DepartmentId > 0)
                {
                    if (!string.IsNullOrWhiteSpace(strSql))
                    {
                        strSql += " AND ";
                    }

                    strSql += $"FDepartmentId = {query.DepartmentId}";
                }
            }

            DynamicObject[] dynamicObjectCollection = base.LoadEffectiveBaseData(strSql);

            if (dynamicObjectCollection != null && dynamicObjectCollection.Length > 0)
            {
                return InstanceHelper.BatchInstanceModel<Empinfo>(dynamicObjectCollection, this.Context);
            }

            return new List<Empinfo>();
        }

        /// <summary>
        /// 修改员工的登录密码信息
        /// </summary>
        /// <param name="pkId"></param>
        /// <param name="password"></param>
        /// <returns></returns>
        public virtual int UpdatePassword(long pkId, string password)
        {
            if (pkId > 0)
            {
                string strSql = $@"/*dialect*/
UPDATE T_HR_EMPINFO
SET    FPXXUPASSWORD = '{password}'
WHERE  FID = {pkId};";

                return DBServiceHelper.Execute(this.Context, strSql);
            }

            return 0;
        }

        /// <summary>
        /// 转换EmpinfoToOutputDto
        /// </summary>
        /// <param name="empinfoList">empinfoList</param>
        /// <returns></returns>
        public virtual List<EmpinfoOutput> ConvertEmpinfoToOutputDto(List<Empinfo> empinfoList)
        {
            if (empinfoList != null && empinfoList.Count > 0)
            {
                UserService userService = new UserService(this._Context);
                //获取员工信息集合
                List<User> userList = new List<User>();

                List<long> userIdList = empinfoList.Where(p => p.UserId > 0).Select(p => p.UserId).ToList();

                if (userIdList != null && userIdList.Count > 0)
                {
                    userList = userService.LoadByIdList(userIdList);
                }

                return empinfoList.Select(p => this.ConvertEmpinfoToOutputDto(p, userList)).ToList();
            }

            return new List<EmpinfoOutput>();
        }

        /// <summary>
        /// 转换EmpinfoToOutputDto
        /// </summary>
        /// <param name="empinfo">empinfo</param>
        /// <param name="null">null</param>
        /// <returns></returns>
        public virtual EmpinfoOutput ConvertEmpinfoToOutputDto(Empinfo empinfo, List<User> userList = null)
        {
            if (empinfo != null)
            {
                User user = null;
                UserService userService = new UserService(this._Context);

                if (empinfo.UserId > 0)
                {
                    if (userList != null && userList.Count > 0)
                    {
                        user = userList.Find(p => p.Id == empinfo.UserId);
                    }

                    if (!(user != null && user.Id > 0))
                    {
                        user = userService.LoadById(empinfo.UserId);
                    }
                }

                if (!(user != null && user.Id > 0))
                {
                    user = userService.CreateUser();
                }

                return new EmpinfoOutput
                {
                    UseOrgId = empinfo.UseOrgId,
                    UseOrgNumber = empinfo.UseOrgNumber,
                    UseOrgName = empinfo.UseOrgName,

                    EmpinfoId = empinfo.Id,
                    EmpinfoNumber = empinfo.Number,
                    EmpinfoName = empinfo.Name,

                    UserId = empinfo.UserId,
                    UserAccount = user.Number,
                    UserName = user.Name,

                    DeptId = empinfo.DeptId,
                    DeptNumber = empinfo.DeptNumber,
                    DeptName = empinfo.DeptName,

                };
            }

            return null;
        }
    }
}