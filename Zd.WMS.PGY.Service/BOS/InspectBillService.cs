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
using Zd.WMS.PGY.Model.BOS.SC;

namespace Zd.WMS.PGY.Service.BOS
{
    /// <summary>
    /// 检验单
    /// </summary>

    public class InspectBillService : BaseService
    {

        /// <summary>
        /// 构造函数
        /// </summary>
        /// <param name="context">上下文对象</param>
        public InspectBillService(Context context) : base(context, FormConstants.QM_InspectBill)
        {

        }

        /// <summary>
        /// 创建Inspect
        /// </summary>
        /// <returns></returns>
        public virtual InspectBill CreateInspect()
        {
            return new InspectBill(new DynamicObject(this.BusinessInfo.GetDynamicObjectType()), this.Context);
        }

        /// <summary>
        /// 加载ById
        /// </summary>
        /// <param name="pkId">主键内码</param>
        /// <returns></returns>
        public virtual InspectBill LoadById(long pkId)
        {
            if (pkId > 0)
            {
                DynamicObject dynamicObject = base.LoadSingle(pkId);

                if (dynamicObject != null)
                {
                    return new InspectBill(dynamicObject, this.Context);
                }
            }

            return null;
        }

        /// <summary>
        /// 加载ByIdList
        /// </summary>
        /// <param name="pkIdList">pkIdList</param>
        /// <returns></returns>
        public virtual List<InspectBill> LoadByIdList(List<long> pkIdList)
        {
            if (pkIdList != null && pkIdList.Count > 0)
            {
                DynamicObject[] dynamicObjectCollection = base.LoadByFilterString($"FID IN ({string.Join(",", pkIdList)})");

                if (dynamicObjectCollection != null && dynamicObjectCollection.Length > 0)
                {
                    return InstanceHelper.BatchInstanceModel<InspectBill>(dynamicObjectCollection, this.Context).OrderBy(p => p.BillNo).ToList();
                }
            }

            return new List<InspectBill>();
        }

    }
}