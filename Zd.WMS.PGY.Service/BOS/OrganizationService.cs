using System.Collections.Generic;
using Kingdee.BOS.Orm.DataEntity;
using Kingdee.BOS.ServiceHelper;
using Kingdee.BOS;
using System.Linq;
using Zd.WMS.PGY.Service.Base;
using Zd.WMS.PGY.Core;
using Zd.WMS.PGY.Dto.BOS;
using Zd.WMS.PGY.Util;

namespace Zd.WMS.PGY.Service.BOS
{

    public class OrganizationService : BaseService
    {

        /// <summary>
        /// 构造函数
        /// </summary>
        /// <param name="context">上下文对象</param>
        public OrganizationService(Context context) : base(context, FormConstants.ORG_Organizations_ERP)
        {

        }

        /// <summary>
        /// 根据用户信息内码获取组织机构信息集合
        /// </summary>
        /// <param name="userId"></param>
        /// <returns></returns>
        public virtual List<OrganizationOutput> GetOrganizationOutputListByUserId(long userId)
        {
            DynamicObjectCollection dynamicObjectCollection = this.GetOrganizationDynamicObjectCollectionByUserId(userId);

            if (dynamicObjectCollection != null && dynamicObjectCollection.Count > 0)
            {
                return dynamicObjectCollection.Select(p => new OrganizationOutput
                {
                    OrgId = p.GetPropertyValue<long>("FORGID"),
                    OrgNumber = p.GetPropertyValue<string>("FORGNUMBER"),
                    OrgName = p.GetPropertyValue<string>("FORGNAME")
                }).ToList();
            }

            return new List<OrganizationOutput>();
        }

        /// <summary>
        /// 根据用户信息内码获取组织机构信息集合
        /// </summary>
        /// <param name="userId">用户信息内码</param>
        /// <returns></returns>
        public virtual DynamicObjectCollection GetOrganizationDynamicObjectCollectionByUserId(long userId)
        {
            string strSql = $@"/*dialect*/
SELECT t1.FORGID,
       t2.FNUMBER AS FORGNUMBER,
       t3.FNAME   AS FORGNAME
FROM   T_SEC_USERORG AS t1
       INNER JOIN T_ORG_ORGANIZATIONS AS t2
         ON t1.FORGID = t2.FORGID
       INNER JOIN T_ORG_ORGANIZATIONS_L AS t3
         ON t1.FORGID = t3.FORGID
            AND t3.FLOCALEID = 2052
WHERE  t1.FUSERID = {userId}
ORDER BY t2.FNUMBER ASC";

            return DBServiceHelper.ExecuteDynamicObject(this.Context, strSql);
        }
    }
}