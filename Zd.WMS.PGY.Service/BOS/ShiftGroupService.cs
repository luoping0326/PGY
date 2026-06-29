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

namespace Zd.WMS.PGY.Service.BOS
{
    /// <summary>
    /// 班组
    /// </summary>

    public class ShiftGroupService : BaseService
    {

        /// <summary>
        /// 构造函数
        /// </summary>
        /// <param name="context">上下文对象</param>
        public ShiftGroupService(Context context) : base(context, FormConstants.PRD_ShiftGroup)
        {

        }

        /// <summary>
        /// 创建ShiftGroup
        /// </summary>
        /// <returns></returns>
        public virtual ShiftGroup CreateShiftGroup()
        {
            return new ShiftGroup(new DynamicObject(this.BusinessInfo.GetDynamicObjectType()), this.Context);
        }

        /// <summary>
        /// 加载ById
        /// </summary>
        /// <param name="pkId">主键内码</param>
        /// <returns></returns>
        public virtual ShiftGroup LoadById(long pkId)
        {
            if (pkId > 0)
            {
                DynamicObject dynamicObject = base.LoadSingle(pkId);

                if (dynamicObject != null)
                {
                    return new ShiftGroup(dynamicObject, this.Context);
                }
            }

            return null;
        }

        /// <summary>
        /// 根据使用组织内码获取客户信息集合
        /// </summary>
        /// <param name="useOrgId"></param>
        /// <returns></returns>
        public virtual List<ShiftGroup> LoadByUseOrgId(long useOrgId)
        {
            string strSql = string.Empty;

            if (useOrgId > 0)
            {
                strSql = $"FUSEORGID = {useOrgId}";
            }

            DynamicObject[] dynamicObjectCollection = base.LoadEffectiveBaseData(strSql);

            if (dynamicObjectCollection != null && dynamicObjectCollection.Length > 0)
            {
                return InstanceHelper.BatchInstanceModel<ShiftGroup>(dynamicObjectCollection, this.Context).OrderBy(p => p.Number).ToList();
            }

            return new List<ShiftGroup>();
        }

        /// <summary>
        /// 加载ByIdList
        /// </summary>
        /// <param name="pkIdList">pkIdList</param>
        /// <returns></returns>
        public virtual List<ShiftGroup> LoadByIdList(List<long> pkIdList)
        {
            if (pkIdList != null && pkIdList.Count > 0)
            {
                DynamicObject[] dynamicObjectCollection = base.LoadByFilterString($"FID IN ({string.Join(",", pkIdList)})");

                if (dynamicObjectCollection != null && dynamicObjectCollection.Length > 0)
                {
                    return InstanceHelper.BatchInstanceModel<ShiftGroup>(dynamicObjectCollection, this.Context).OrderBy(p => p.Number).ToList();
                }
            }

            return new List<ShiftGroup>();
        }

        /// <summary>
        /// 根据内码集合，获取客户编码集合（仅ID和编码）
        /// </summary>
        /// <param name="pkIdList"></param>
        /// <returns></returns>
        public virtual DynamicObjectCollection GetShiftGroupNumberListByIdList(List<long> pkIdList)
        {
            if (pkIdList != null && pkIdList.Count() > 0)
            {
                string strSql = $@"/*dialect*/
SELECT FID,
       FNUMBER
FROM   T_PRD_SHIFTGROUP
WHERE  FID IN ({string.Join(",", pkIdList)})";

                return DBServiceHelper.ExecuteDynamicObject(this.Context, strSql);
            }

            return null;
        }

        /// <summary>
        /// 转换ShiftGroupToOutputDto
        /// </summary>
        /// <param name="shiftGroup">shiftGroup</param>
        /// <returns></returns>
        public virtual ShiftGroupOutput ConvertShiftGroupToOutputDto(ShiftGroup shiftGroup)
        {
            if (shiftGroup != null)
            {
                return new ShiftGroupOutput
                {
                    ShiftGroupId = shiftGroup.Id,
                    ShiftGroupNumber = shiftGroup.Number,
                    ShiftGroupName = shiftGroup.Name
                };
            }

            return null;
        }

        /// <summary>
        /// 转换ShiftGroupToOutputDto
        /// </summary>
        /// <param name="shiftGroupList">shiftGroupList</param>
        /// <returns></returns>
        public virtual List<ShiftGroupOutput> ConvertShiftGroupToOutputDto(List<ShiftGroup> shiftGroupList)
        {
            if (shiftGroupList != null && shiftGroupList.Count > 0)
            {
                return shiftGroupList.Select(p => this.ConvertShiftGroupToOutputDto(p)).ToList();
            }

            return new List<ShiftGroupOutput>();
        }
    }
}