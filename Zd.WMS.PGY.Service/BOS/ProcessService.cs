using System.Collections.Generic;
using Kingdee.BOS.Orm.DataEntity;
using Kingdee.BOS.ServiceHelper;
using Kingdee.BOS;
using System.Linq;
using Zd.WMS.PGY.Service.Base;
using Zd.WMS.PGY.Core;
using Zd.WMS.PGY.Model.BOS.BD;
using Zd.WMS.PGY.Util;
using Zd.WMS.PGY.Dto.BOS;
using Zd.WMS.PGY.Model.BOS.OEM;

namespace Zd.WMS.PGY.Service.BOS
{
    /// <summary>
    /// 作业（工序）
    /// </summary>

    public class ProcessService : BaseService
    {

        /// <summary>
        /// 构造函数
        /// </summary>
        /// <param name="context">上下文对象</param>
        public ProcessService(Context context) : base(context, FormConstants.ENG_Process)
        {

        }

        /// <summary>
        /// 创建Process
        /// </summary>
        /// <returns></returns>
        public virtual Process CreateProcess()
        {
            return new Process(new DynamicObject(this.BusinessInfo.GetDynamicObjectType()), this.Context);
        }

        /// <summary>
        /// 加载ById
        /// </summary>
        /// <param name="pkId">主键内码</param>
        /// <returns></returns>
        public virtual Process LoadById(long pkId)
        {
            if (pkId > 0)
            {
                DynamicObject dynamicObject = base.LoadSingle(pkId);

                if (dynamicObject != null)
                {
                    return new Process(dynamicObject, this.Context);
                }
            }

            return null;
        }

        /// <summary>
        /// 根据使用组织内码获取客户信息集合
        /// </summary>
        /// <param name="useOrgId"></param>
        /// <returns></returns>
        public virtual List<Process> LoadByUseOrgId(long useOrgId)
        {
            string strSql = string.Empty;

            if (useOrgId > 0)
            {
                strSql = $"FUSEORGID = {useOrgId}";
            }

            DynamicObject[] dynamicObjectCollection = base.LoadEffectiveBaseData(strSql);

            if (dynamicObjectCollection != null && dynamicObjectCollection.Length > 0)
            {
                return InstanceHelper.BatchInstanceModel<Process>(dynamicObjectCollection, this.Context).OrderBy(p => p.Number).ToList();
            }

            return new List<Process>();
        }

        /// <summary>
        /// 加载ByIdList
        /// </summary>
        /// <param name="pkIdList">pkIdList</param>
        /// <returns></returns>
        public virtual List<Process> LoadByIdList(List<long> pkIdList)
        {
            if (pkIdList != null && pkIdList.Count > 0)
            {
                DynamicObject[] dynamicObjectCollection = base.LoadByFilterString($"FID IN ({string.Join(",", pkIdList)})");

                if (dynamicObjectCollection != null && dynamicObjectCollection.Length > 0)
                {
                    return InstanceHelper.BatchInstanceModel<Process>(dynamicObjectCollection, this.Context).OrderBy(p => p.Number).ToList();
                }
            }

            return new List<Process>();
        }

    }
}