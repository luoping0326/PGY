using System.Collections.Generic;
using Kingdee.BOS.Orm.DataEntity;
using Kingdee.BOS.ServiceHelper;
using Kingdee.BOS;
using System.Linq;
using Zd.WMS.PGY.Core;
using Zd.WMS.PGY.Service.Base;
using Zd.WMS.PGY.Model.BOS.BD;

namespace Zd.WMS.PGY.Service.BOS
{
    /// <summary>
    /// 计量单位
    /// </summary>

    public class UnitService : BaseService
    {

        /// <summary>
        /// 构造函数
        /// </summary>
        /// <param name="context">上下文对象</param>
        public UnitService(Context context) : base(context, FormConstants.BD_UNIT)
        {

        }

        /// <summary>
        /// 创建Unit
        /// </summary>
        /// <returns></returns>
        public virtual Unit CreateUnit()
        {
            return new Unit(new DynamicObject(this.BusinessInfo.GetDynamicObjectType()), this.Context);
        }

        /// <summary>
        /// 加载ById
        /// </summary>
        /// <param name="pkId">主键内码</param>
        /// <returns></returns>
        public virtual Unit LoadById(long pkId)
        {
            if (pkId > 0)
            {
                DynamicObject dynamicObject = base.LoadSingle(pkId);

                if (dynamicObject != null)
                {
                    return new Unit(dynamicObject, this.Context);
                }
            }

            return null;
        }

        /// <summary>
        /// 根据内码集合，获取计量单位编码集合（仅ID和编码）
        /// </summary>
        /// <param name="pkIdList"></param>
        /// <returns></returns>
        public virtual DynamicObjectCollection GetUnitNumberListByIdList(List<long> pkIdList)
        {
            if (pkIdList != null && pkIdList.Count() > 0)
            {
                string strSql = $@"/*dialect*/
SELECT FUNITID,
       FNUMBER
FROM   T_BD_UNIT
WHERE  FUNITID IN ({string.Join(",", pkIdList)})";

                return DBServiceHelper.ExecuteDynamicObject(this.Context, strSql);
            }

            return null;
        }
    }
}