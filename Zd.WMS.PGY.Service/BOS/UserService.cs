using System.Collections.Generic;
using Kingdee.BOS.Orm.DataEntity;
using Kingdee.BOS;
using Zd.WMS.PGY.Service.Base;
using Zd.WMS.PGY.Core;
using Zd.WMS.PGY.Model.BOS.BD;
using Zd.WMS.PGY.Util;

namespace Zd.WMS.PGY.Service.BOS
{
    /// <summary>
    /// 用户
    /// </summary>

    public class UserService : BaseService
    {

        /// <summary>
        /// 构造函数
        /// </summary>
        /// <param name="context">上下文对象</param>
        public UserService(Context context) : base(context, FormConstants.BOS_User)
        {

        }

        /// <summary>
        /// 创建User
        /// </summary>
        /// <returns></returns>
        public virtual User CreateUser()
        {
            return new User(new DynamicObject(this.BusinessInfo.GetDynamicObjectType()), this.Context);
        }

        /// <summary>
        /// 加载ById
        /// </summary>
        /// <param name="pkId">主键内码</param>
        /// <returns></returns>
        public virtual User LoadById(long pkId)
        {
            if (pkId > 0)
            {
                DynamicObject dynamicObject = base.LoadSingle(pkId);

                if (dynamicObject != null)
                {
                    return new User(dynamicObject, this.Context);
                }
            }

            return null;
        }

        /// <summary>
        /// 加载ByIdList
        /// </summary>
        /// <param name="pkIdList">pkIdList</param>
        /// <returns></returns>
        public virtual List<User> LoadByIdList(List<long> pkIdList)
        {
            if (pkIdList != null && pkIdList.Count > 0)
            {
                DynamicObject[] dynamicObjectCollection = base.LoadByFilterString(string.Format($@"FUSERID IN ({string.Join(",", pkIdList)})"));

                if (dynamicObjectCollection != null && dynamicObjectCollection.Length > 0)
                {
                    return InstanceHelper.BatchInstanceModel<User>(dynamicObjectCollection, this.Context);
                }
            }

            return new List<User>();
        }
    }
}