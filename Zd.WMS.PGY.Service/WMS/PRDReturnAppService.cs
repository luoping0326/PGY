using Kingdee.BOS;
using Kingdee.BOS.App.Data;
using Kingdee.BOS.Orm.DataEntity;
using System;
using System.Collections.Generic;
using System.Linq;
using Zd.WMS.PGY.Core;
using Zd.WMS.PGY.Model.WMS;
using Zd.WMS.PGY.Service.Base;

namespace Zd.WMS.PGY.Service.WMS
{
    /// <summary>
    /// 生产退料申请领域服务
    /// </summary>
    public class PRDReturnAppService : BaseService
    {
        /// <summary>
        /// 构造函数
        /// </summary>
        public PRDReturnAppService(Context context) : base(context, FormConstants.WMS_PRDReturnApp) { }

        /// <summary>
        /// 手工操作（表头的下达、反下达、关闭、反关闭、挂起、反挂起）时，根据内码更新业务状态
        /// </summary>
        /// <param name="applyId">申请单头内码</param>
        /// <param name="lastStatus">上一业务状态</param>
        /// <param name="newStatus">新业务状态</param>
        /// <param name="operateType">操作方向</param>
        /// <returns>影响行数</returns>
        public virtual int UpdateStatus(long applyId, string lastStatus, string newStatus, OperateDirectionEnum operateType)
        {
            if (applyId <= 0) return 0;

            string sql = $@"/*dialect*/
UPDATE {TableConstants.WMS_PRDReturnApp}
SET FLASTSTATUS = '{lastStatus}',
    FSTATUS = '{newStatus}'";

            if (operateType == OperateDirectionEnum.正向
                && newStatus.Equals(((int)BillStatusEnum.关闭).ToString(), StringComparison.OrdinalIgnoreCase))
            {
                sql += $" ,FCLOSETYPE = '{((int)BillStatusEnum.关闭).ToString()}' ";
            }

            if (operateType == OperateDirectionEnum.反向
                && lastStatus.Equals(((int)BillStatusEnum.关闭).ToString(), StringComparison.OrdinalIgnoreCase))
            {
                sql += $" ,FCLOSETYPE = '0' ";
            }

            sql += $" WHERE FID = {applyId}";

            return DBUtils.Execute(this.Context, sql);
        }

        /// <summary>
        /// 根据表体执行状态更新表头业务状态、上一业务状态、关闭类型
        /// </summary>
        /// <param name="applyIdList">申请单头内码集合</param>
        /// <returns>影响行数</returns>
        public virtual int UpdateHeadStatusByEntryStatus(List<long> applyIdList)
        {
            if (applyIdList == null || applyIdList.Count <= 0) return 0;

            string applyIdStr = string.Join(",", applyIdList);

            //更新所有行的合计已执行数量、可生成条码数量
            string sql = $@"/*dialect*/
UPDATE {TableConstants.WMS_PRDReturnAppEntry} T1
SET T1.FCOMPLETEQTY = (SELECT ISNULL(SUM(T2.FQTY),0)
                         FROM {TableConstants.WMS_PRDReturnMtrlEntry} T2
                        WHERE T2.FID = T1.FID
                          AND T2.FERPSOURCEENTRYID = T1.FERPSOURCEENTRYID),
    T1.FCANDCREATEBARCODEQTY = T1.FTOTALQTY - T1.FCOMPLETEQTY
WHERE T1.FID IN ({applyIdStr})";
            DBUtils.Execute(this.Context, sql);

            //根据表体执行状态汇聚更新表头业务状态
            sql = $@"/*dialect*/
UPDATE {TableConstants.WMS_PRDReturnApp}
SET FSTATUS =
    CASE
        WHEN (SELECT COUNT(1) FROM {TableConstants.WMS_PRDReturnAppEntry}
               WHERE FID = {TableConstants.WMS_PRDReturnApp}.FID
                 AND (FCOMPLETETYPE IS NULL OR FCOMPLETETYPE = '')) > 0
        THEN '{(int)BillStatusEnum.下达}'
        ELSE '{(int)BillStatusEnum.关闭}'
    END,
    FLASTSTATUS = FSTATUS
WHERE FID IN ({applyIdStr})";
            DBUtils.Execute(this.Context, sql);

            return 0;
        }

        /// <summary>
        /// 加载ById
        /// </summary>
        /// <param name="applyId">主键内码</param>
        /// <returns></returns>
        public virtual PRDReturnApp LoadById(long applyId)
        {
            if (applyId > 0)
            {
                DynamicObject dynamicObject = base.LoadSingle(applyId);
                if (dynamicObject != null)
                {
                    return new PRDReturnApp(dynamicObject, this.Context);
                }
            }
            return null;
        }

        /// <summary>
        /// 手工操作行完成/反完成时更新申请行的完成类型、完成时间
        /// </summary>
        /// <param name="applyId">申请单头内码</param>
        /// <param name="entryIdList">分录内码集合</param>
        /// <param name="operateType">操作方向</param>
        /// <returns>影响行数</returns>
        public virtual int UpdateEntryCompleteStatus(long applyId, List<long> entryIdList, OperateDirectionEnum operateType)
        {
            if (applyId <= 0 || entryIdList == null || entryIdList.Count <= 0) return 0;

            string entryIdStr = string.Join(",", entryIdList);

            if (operateType == OperateDirectionEnum.正向)
            {
                string sql = $@"/*dialect*/
UPDATE {TableConstants.WMS_PRDReturnAppEntry}
SET FCOMPLETETYPE = '{((int)BillCompleteTypeEnum.人工结束)}',
    FCOMPLETETIME = '{DateTime.Now:yyyy-MM-dd HH:mm:ss}'
WHERE FID = {applyId}
  AND FENTRYID IN ({entryIdStr})";
                return DBUtils.Execute(this.Context, sql);
            }
            else if (operateType == OperateDirectionEnum.反向)
            {
                string sql = $@"/*dialect*/
UPDATE {TableConstants.WMS_PRDReturnAppEntry}
SET FCOMPLETETYPE = '',
    FCOMPLETETIME = NULL
WHERE FID = {applyId}
  AND FENTRYID IN ({entryIdStr})";
                return DBUtils.Execute(this.Context, sql);
            }

            return 0;
        }
    }
}
