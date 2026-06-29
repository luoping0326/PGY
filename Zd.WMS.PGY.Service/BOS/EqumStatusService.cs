using Kingdee.BOS;
using Kingdee.BOS.Orm.DataEntity;
using System.Collections.Generic;
using System.Linq;
using System.Security.Cryptography;
using Zd.WMS.PGY.Core;
using Zd.WMS.PGY.Dto.BOS;
using Zd.WMS.PGY.Model.BOS.OEM;
using Zd.WMS.PGY.Model.MDL;
using Zd.WMS.PGY.Service.Base;
using Zd.WMS.PGY.Util;

namespace Zd.WMS.PGY.Service.BOS
{

    public class EqumStatusService : BaseService
    {

        /// <summary>
        /// 构造函数
        /// </summary>
        /// <param name="context">上下文对象</param>
        public EqumStatusService(Context context) : base(context, FormConstants.MES_EpStatus)
        {
        }

        /// <summary>
        /// 加载ById
        /// </summary>
        /// <param name="pkId">主键内码</param>
        /// <returns></returns>
        public EqumStatus LoadById(long pkId)
        {
            if (pkId > 0)
            {
                DynamicObject dynamicObject = base.LoadSingle(pkId);

                if (dynamicObject != null)
                {
                    return new EqumStatus(dynamicObject, this.Context);
                }
            }

            return null;
        }

        /// <summary>
        /// 加载ByIdList
        /// </summary>
        /// <param name="pkIdList">pkIdList</param>
        /// <returns></returns>
        public List<EqumStatus> LoadByIdList(List<long> pkIdList)
        {
            if (pkIdList != null && pkIdList.Count > 0)
            {
                DynamicObject[] dynamicObjectCollection = base.LoadByFilterString(string.Format("FID IN ({0})", string.Join(",", pkIdList)));

                if (dynamicObjectCollection != null && dynamicObjectCollection.Length > 0)
                {
                    return InstanceHelper.BatchInstanceModel<EqumStatus>(dynamicObjectCollection, this.Context);
                }
            }

            return new List<EqumStatus>();
        }

    }
}
