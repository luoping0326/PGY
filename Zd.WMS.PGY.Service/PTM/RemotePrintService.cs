using System.Collections.Generic;
using Kingdee.BOS.Orm.DataEntity;
using Kingdee.BOS;
using System.Linq;
using System.Data;
using System;
using Zd.WMS.PGY.Dto.PTM;
using Zd.WMS.PGY.Service.Base;
using Zd.WMS.PGY.Core;
using Zd.WMS.PGY.Model.PTM;
using Zd.WMS.PGY.Util;

namespace Zd.WMS.PGY.Service.PTM
{
    /// <summary>
    /// 远程打印记录
    /// </summary>

    public class RemotePrintService : BaseService
    {

        /// <summary>
        /// 构造函数
        /// </summary>
        /// <param name="context">上下文对象</param>
        public RemotePrintService(Context context) : base(context, FormConstants.MES_RemotePrint)
        {

        }

        /// <summary>
        /// 创建RemotePrint
        /// </summary>
        /// <returns></returns>
        public virtual RemotePrint CreateRemotePrint()
        {
            return new RemotePrint(new DynamicObject(this.BusinessInfo.GetDynamicObjectType()), this.Context);
        }

        /// <summary>
        /// 加载ById
        /// </summary>
        /// <param name="pkId">主键内码</param>
        /// <returns></returns>
        public virtual RemotePrint LoadById(long pkId)
        {
            if (pkId > 0)
            {
                DynamicObject dynamicObject = base.LoadSingle(pkId);

                if (dynamicObject != null)
                {
                    return new RemotePrint(dynamicObject, this.Context);
                }
            }

            return null;
        }

        /// <summary>
        /// 加载ByIdList
        /// </summary>
        /// <param name="pkIdList">pkIdList</param>
        /// <returns></returns>
        public virtual List<RemotePrint> LoadByIdList(List<long> pkIdList)
        {
            if (pkIdList != null && pkIdList.Count > 0)
            {
                DynamicObject[] dynamicObjectCollection = base.LoadByFilterString($"FID IN ({string.Join(",", pkIdList)})");

                if (dynamicObjectCollection != null && dynamicObjectCollection.Length > 0)
                {
                    return InstanceHelper.BatchInstanceModel<RemotePrint>(dynamicObjectCollection, this.Context);
                }
            }

            return new List<RemotePrint>();
        }

        /// <summary>
        /// 根据查询信息获取24小时内码的远程打印记录
        /// </summary>
        /// <param name="remotePrintQuery"></param>
        /// <returns></returns>
        public virtual List<RemotePrint> LoadLast24HourRemotePrintListByQuery(RemotePrintQuery remotePrintQuery)
        {
            if (remotePrintQuery != null)
            {
                string strSql = $"FOPERATETIME >= '{DateTime.Now.AddDays(-1).ToString("yyyy-MM-dd HH:mm:ss.fff")}'";

                if (remotePrintQuery.Id > 0)
                {
                    if (string.IsNullOrWhiteSpace(strSql))
                    {
                        strSql += " AND ";
                    }

                    strSql += $"FID = {remotePrintQuery.Id}";
                }

                if (remotePrintQuery.OrgId > 0)
                {
                    if (string.IsNullOrWhiteSpace(strSql))
                    {
                        strSql += " AND ";
                    }

                    strSql += $"FORGID = {remotePrintQuery.OrgId}";
                }

                if (remotePrintQuery.TerminalId > 0)
                {
                    if (string.IsNullOrWhiteSpace(strSql))
                    {
                        strSql += " AND ";
                    }

                    strSql += $"FTERMINALID = {remotePrintQuery.TerminalId}";
                }

                if (!string.IsNullOrWhiteSpace(remotePrintQuery.PrintFormId))
                {
                    if (string.IsNullOrWhiteSpace(strSql))
                    {
                        strSql += " AND ";
                    }

                    strSql += $"FPRINTFORMID = '{remotePrintQuery.PrintFormId}'";
                }

                if (remotePrintQuery.ParentDataId > 0)
                {
                    if (string.IsNullOrWhiteSpace(strSql))
                    {
                        strSql += " AND ";
                    }

                    strSql += $"FPARENTDATAID = {remotePrintQuery.ParentDataId}";
                }

                DynamicObject[] dynamicObjectCollection = base.LoadByFilterString(strSql);

                if (dynamicObjectCollection != null && dynamicObjectCollection.Length > 0)
                {
                    return InstanceHelper.BatchInstanceModel<RemotePrint>(dynamicObjectCollection, this.Context);
                }
            }

            return new List<RemotePrint>();
        }

        /// <summary>
        /// 转换RemotePrintToOutputDto
        /// </summary>
        /// <param name="remotePrint">remotePrint</param>
        /// <returns></returns>
        public virtual RemotePrintOutput ConvertRemotePrintToOutputDto(RemotePrint remotePrint)
        {
            if (remotePrint != null)
            {
                return new RemotePrintOutput
                {
                    Id = remotePrint.Id,
                    BillNo = remotePrint.BillNo,
                    Date = remotePrint.Date,

                    OrgId = remotePrint.OrgId,
                    OrgNumber = remotePrint.OrgNumber,
                    OrgName = remotePrint.OrgName,

                    OperateTime = remotePrint.OperateTime,

                    TerminalId = remotePrint.TerminalId,
                    TerminalNumber = remotePrint.TerminalNumber,
                    TerminalName = remotePrint.TerminalName,

                    OperatorId = remotePrint.OperatorId,
                    OperatorNumber = remotePrint.OperatorNumber,
                    OperatorName = remotePrint.OperatorName,

                    EmployeeId = remotePrint.EmployeeId,
                    EmployeeNumber = remotePrint.EmployeeNumber,
                    EmployeeName = remotePrint.EmployeeName,

                    PrintServerId = remotePrint.PrintServerId,
                    PrintServerNumber = remotePrint.PrintServerNumber,
                    PrintServerName = remotePrint.PrintServerName,

                    PrinterName = remotePrint.PrinterName,

                    PrintFormId = remotePrint.PrintFormId,

                    PrintDataId = remotePrint.PrintDataId,

                    ParentDataId = remotePrint.ParentDataId,

                    LabelConfigId = remotePrint.LabelConfigId,
                    LabelConfigNumber = remotePrint.LabelConfigNumber,
                    LabelConfigName = remotePrint.LabelConfigName,

                    PrintCount = remotePrint.PrintCount,

                    OperateResult = remotePrint.OperateResult,
                    OperateResultName = remotePrint.OperateResultName,

                    OperateMessage = remotePrint.OperateMessage
                };
            }

            return null;
        }

        /// <summary>
        /// 转换RemotePrintToOutputDto
        /// </summary>
        /// <param name="remotePrintList">remotePrintList</param>
        /// <returns></returns>
        public virtual List<RemotePrintOutput> ConvertRemotePrintToOutputDto(List<RemotePrint> remotePrintList)
        {
            if (remotePrintList != null && remotePrintList.Count > 0)
            {
                return remotePrintList.Select(p => this.ConvertRemotePrintToOutputDto(p)).OrderByDescending(p => p.BillNo).ToList();
            }

            return new List<RemotePrintOutput>();
        }
    }
}