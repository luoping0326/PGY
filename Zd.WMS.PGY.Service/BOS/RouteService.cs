using Kingdee.BOS;
using Kingdee.BOS.Orm.DataEntity;
using Kingdee.BOS.ServiceHelper;
using System.Collections.Generic;
using System.Linq;
using Zd.WMS.PGY.Core;
using Zd.WMS.PGY.Model.BOS.OEM;
using Zd.WMS.PGY.Service.Base;
using Zd.WMS.PGY.Util;

namespace Zd.WMS.PGY.Service.BOS
{
    /// <summary>
    /// 工艺路线
    /// </summary>

    public class RouteService : BaseService
    {

        /// <summary>
        /// 构造函数
        /// </summary>
        /// <param name="context">上下文对象</param>
        public RouteService(Context context) : base(context, FormConstants.ENG_Route)
        {

        }

        /// <summary>
        /// 创建Route
        /// </summary>
        /// <returns></returns>
        public virtual Route CreateRoute()
        {
            return new Route(new DynamicObject(this.BusinessInfo.GetDynamicObjectType()), this.Context);
        }

        /// <summary>
        /// 加载ById
        /// </summary>
        /// <param name="pkId">主键内码</param>
        /// <returns></returns>
        public virtual Route LoadById(long pkId)
        {
            if (pkId > 0)
            {
                DynamicObject dynamicObject = base.LoadSingle(pkId);

                if (dynamicObject != null)
                {
                    return new Route(dynamicObject, this.Context);
                }
            }

            return null;
        }

        /// <summary>
        /// 根据使用组织内码获取供应商信息集合
        /// </summary>
        /// <param name="useOrgId"></param>
        /// <returns></returns>
        public virtual List<Route> LoadByUseOrgId(long useOrgId)
        {
            string strSql = string.Empty;

            if (useOrgId > 0)
            {
                strSql = $"FUSEORGID = {useOrgId}";
            }

            DynamicObject[] dynamicObjectCollection = base.LoadEffectiveBaseData(strSql);

            if (dynamicObjectCollection != null && dynamicObjectCollection.Length > 0)
            {
                return InstanceHelper.BatchInstanceModel<Route>(dynamicObjectCollection, this.Context).OrderBy(p => p.Number).ToList();
            }

            return new List<Route>();
        }

        /// <summary>
        /// 加载ByIdList
        /// </summary>
        /// <param name="pkIdList">pkIdList</param>
        /// <returns></returns>
        public virtual List<Route> LoadByIdList(List<long> pkIdList)
        {
            if (pkIdList != null && pkIdList.Count > 0)
            {
                DynamicObject[] dynamicObjectCollection = base.LoadByFilterString($"FID IN ({string.Join(",", pkIdList)})");

                if (dynamicObjectCollection != null && dynamicObjectCollection.Length > 0)
                {
                    return InstanceHelper.BatchInstanceModel<Route>(dynamicObjectCollection, this.Context).OrderBy(p => p.Number).ToList();
                }
            }

            return new List<Route>();
        }

        /// <summary>
        /// 加载ByMaterialBomId
        /// </summary>
        /// <param name="materialId">物料内码</param>
        /// <param name="bomId">bomId</param>
        /// <returns></returns>
        public virtual List<Route> LoadByMaterialBomId(long materialId, long bomId)
        {
            if (materialId > 0 && bomId > 0)
            {
                DynamicObject[] dynamicObjectCollection = base.LoadByFilterString($"FMATERIALID = {materialId} AND FBOMID = {bomId}");

                if (dynamicObjectCollection != null && dynamicObjectCollection.Length > 0)
                {
                    return InstanceHelper.BatchInstanceModel<Route>(dynamicObjectCollection, this.Context).OrderBy(p => p.Number).ToList();
                }
            }

            return new List<Route>();
        }

        /// <summary>
        /// 根据工艺路线获取工序集合
        /// </summary>
        /// <param name="pkIdList"></param>
        /// <returns></returns>
        public virtual DynamicObjectCollection GetProcessListById(long routeId, long deptId)
        {
            string strSql = $@"/*dialect*/
SELECT T1.FNUMBER AS RouteNumber
        ,T11.FNAME AS RouteName
        ,T2.FENTRYID AS SeqId
        ,T2.FSEQNUMBER AS SeqNumber
        ,T3.FPROCESSID AS ProcessId
        ,T3.FISFIRSTPIECEINSPECT AS IsFirstPieceInspect
		,T31.FCHECKTYPE AS CheckType
		,T31.FPROCESSINGMODE AS ProcessingMode
FROM T_ENG_ROUTE T1
	LEFT JOIN T_ENG_ROUTE_L T11
	    ON T1.FID = T11.FID
	    AND T11.FLOCALEID = 2052
INNER JOIN T_ENG_ROUTEOPERSEQ T2
    ON T1.FID =  T2.FID
INNER JOIN T_ENG_ROUTEOPERDETAIL T3
    ON T2.FENTRYID = T3.FENTRYID
INNER JOIN T_ENG_OPTCTRLCODE AS T31
	ON t3.FOPTCTRLCODEID = t31.FID
WHERE  T1.FID = {routeId}";

            if (deptId > 0)
            {
                strSql += $" AND (T3.FDEPARTMENTID = {deptId} OR T3.FDEPARTMENTID = 0)";
            }

            return DBServiceHelper.ExecuteDynamicObject(this.Context, strSql);
        }

    }
}