using Kingdee.BOS;
using Kingdee.BOS.Orm.DataEntity;
using System.Collections.Generic;
using System.Linq;
using Zd.WMS.PGY.Core;
using Zd.WMS.PGY.Dto.MQ;
using Zd.WMS.PGY.Model.Model.MQ;
using Zd.WMS.PGY.Service.Base;
using Zd.WMS.PGY.Util;

namespace Zd.WMS.PGY.Service.MQ
{
    /// <summary>
    /// MQ服务器
    /// </summary>

    public class MQServerService : BaseService
    {

        /// <summary>
        /// 构造函数
        /// </summary>
        /// <param name="context">上下文对象</param>
        public MQServerService(Context context) : base(context, FormConstants.MQServer)
        {

        }

        /// <summary>
        /// 创建MQServer
        /// </summary>
        /// <returns></returns>
        public virtual MQServer CreateMQServer()
        {
            return new MQServer(new DynamicObject(this.BusinessInfo.GetDynamicObjectType()), this.Context);
        }

        /// <summary>
        /// 加载ById
        /// </summary>
        /// <param name="pkId">主键内码</param>
        /// <returns></returns>
        public virtual MQServer LoadById(long pkId)
        {
            if (pkId > 0)
            {
                DynamicObject dynamicObject = base.LoadSingle(pkId);

                if (dynamicObject != null)
                {
                    return new MQServer(dynamicObject, this.Context);
                }
            }

            return null;
        }

        /// <summary>
        /// 加载ListByUseOrgId
        /// </summary>
        /// <param name="useOrgId">useOrgId</param>
        /// <returns></returns>
        public virtual List<MQServer> LoadListByUseOrgId(long useOrgId)
        {
            if (useOrgId > 0)
            {
                DynamicObject[] dynamicObjectCollection = base.LoadByFilterString(string.Format("FUSEORGID = {0}", useOrgId));

                if (dynamicObjectCollection != null && dynamicObjectCollection.Length > 0)
                {
                    return InstanceHelper.BatchInstanceModel<MQServer>(dynamicObjectCollection, this.Context).OrderBy(p => p.Number).ToList();
                }
            }

            return new List<MQServer>();
        }

        /// <summary>
        /// 加载ByUseOrgId
        /// </summary>
        /// <param name="useOrgId">useOrgId</param>
        /// <returns></returns>
        public virtual MQServer LoadByUseOrgId(long useOrgId)
        {
            if (useOrgId > 0)
            {
                DynamicObject[] dynamicObjectCollection = base.LoadByFilterString(string.Format("FUSEORGID = {0}", useOrgId));

                if (dynamicObjectCollection != null && dynamicObjectCollection.Length > 0)
                {
                    return new MQServer(dynamicObjectCollection[0], this.Context);
                }
            }

            return null;
        }

        /// <summary>
        /// 加载ByIdList
        /// </summary>
        /// <param name="pkIdList">pkIdList</param>
        /// <returns></returns>
        public virtual List<MQServer> LoadByIdList(List<long> pkIdList)
        {
            if (pkIdList != null && pkIdList.Count > 0)
            {
                DynamicObject[] dynamicObjectCollection = base.LoadByFilterString(string.Format("FID IN ({0})", string.Join(",", pkIdList)));

                if (dynamicObjectCollection != null && dynamicObjectCollection.Length > 0)
                {
                    return InstanceHelper.BatchInstanceModel<MQServer>(dynamicObjectCollection, this.Context).OrderBy(p => p.Number).ToList();
                }
            }

            return new List<MQServer>();
        }

        /// <summary>
        /// 转换MQServerToOutputDto
        /// </summary>
        /// <param name="mqServer">mqServer</param>
        /// <returns></returns>
        public virtual MQServerOutput ConvertMQServerToOutputDto(MQServer mqServer)
        {
            if (mqServer != null)
            {
                return new MQServerOutput
                {
                    HostName = mqServer.HostName,
                    Port = mqServer.Port,

                    UserName = mqServer.UserName,
                    Password = mqServer.Password
                };
            }

            return null;
        }
    }
}