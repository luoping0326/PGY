using System.Collections.Generic;
using Kingdee.BOS.Orm.DataEntity;
using Kingdee.BOS.ServiceHelper;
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
    /// 打印服务 
    /// </summary>  

    public class PrintServerService : BaseService
    {

        /// <summary>
        /// 构造函数
        /// </summary>
        /// <param name="context">上下文对象</param>
        public PrintServerService(Context context) : base(context, FormConstants.MES_PrintServer)
        {

        }

        /// <summary>
        /// 创建PrintServer
        /// </summary>
        /// <returns></returns>
        public virtual PrintServer CreatePrintServer()
        {
            return new PrintServer(new DynamicObject(this.BusinessInfo.GetDynamicObjectType()), this.Context);
        }

        /// <summary>
        /// 加载ById
        /// </summary>
        /// <param name="pkId">主键内码</param>
        /// <returns></returns>
        public virtual PrintServer LoadById(long pkId)
        {
            if (pkId > 0)
            {
                DynamicObject dynamicObject = base.LoadSingle(pkId);

                if (dynamicObject != null)
                {
                    return new PrintServer(dynamicObject, this.Context);
                }
            }

            return null;
        }

        /// <summary>
        /// 加载IdByEntryId
        /// </summary>
        /// <param name="entryId">entryId</param>
        /// <returns></returns>
        public virtual long LoadIdByEntryId(long entryId)
        {
            long result = 0;

            string strSql = string.Format(@"/*dialect*/
SELECT FID 
FROM   MES_T_PRINTSERVERENTRY 
WHERE  FEntryID = {0}", entryId);

            DynamicObjectCollection dynamicObjectCollection = DBServiceHelper.ExecuteDynamicObject(this.Context, strSql);

            if (dynamicObjectCollection != null && dynamicObjectCollection.Count > 0)
            {
                return long.Parse(dynamicObjectCollection[0]["FID"].ToString());
            }

            return result;
        }

        /// <summary>
        /// 加载ByUniqueCode
        /// </summary>
        /// <param name="useOrgId">useOrgId</param>
        /// <param name="uniqueCode">uniqueCode</param>
        /// <returns></returns>
        public virtual PrintServer LoadByUniqueCode(long useOrgId, string uniqueCode)
        {
            if (useOrgId > 0 && !string.IsNullOrWhiteSpace(uniqueCode))
            {
                DynamicObject[] dynamicObjectCollection = base.LoadByFilterString(string.Format("FUSEORGID = {0} AND FUNIQUECODE = '{1}'", useOrgId, uniqueCode));

                if (dynamicObjectCollection != null && dynamicObjectCollection.Length > 0)
                {
                    return new PrintServer(dynamicObjectCollection[0], this.Context);
                }
            }

            return null;
        }

        /// <summary>
        /// 加载ByIdList
        /// </summary>
        /// <param name="pkIdList">pkIdList</param>
        /// <returns></returns>
        public virtual List<PrintServer> LoadByIdList(List<long> pkIdList)
        {
            if (pkIdList != null && pkIdList.Count > 0)
            {
                string strSql = string.Format("FID IN ({0})", string.Join(",", pkIdList));

                DynamicObject[] dynamicObjectCollection = base.LoadByFilterString(strSql);

                if (dynamicObjectCollection != null && dynamicObjectCollection.Length > 0)
                {
                    return InstanceHelper.BatchInstanceModel<PrintServer>(dynamicObjectCollection, this.Context).OrderBy(p => p.Number).ToList();
                }
            }

            return new List<PrintServer>();
        }

        /// <summary>
        /// 转换PrintServerToOutputDto
        /// </summary>
        /// <param name="printServer">打印服务器</param>
        /// <returns></returns>
        public virtual PrintServerOutput ConvertPrintServerToOutputDto(PrintServer printServer)
        {
            if (printServer != null)
            {
                List<PrintServerItemOutput> printServerItemOutputList = printServer.PrintServerEntityList.Select(p => new PrintServerItemOutput()
                {
                    EntryId = p.Id,
                    PrinterName = p.PrinterName,
                    PrinterTypeId = p.PrinterTypeId,
                    PrinterTypeNumber = p.PrinterTypeNumber,
                    PrinterTypeName = p.PrinterTypeName,
                }).ToList();

                return new PrintServerOutput
                {
                    PrintServerId = printServer.Id,
                    PrintServerNumber = printServer.Number,
                    PrintServerName = printServer.Name,
                    UniqueCode = printServer.UniqueCode,

                    MQServerId = printServer.MQServerId,
                    MQServerNumber = printServer.MQServerNumber,
                    MQServerName = printServer.MQServerName,
                    HostName = printServer.HostName,
                    Port = printServer.Port,
                    UserName = printServer.UserName,
                    Password = printServer.Password,

                    PrintServerItemOutputList = printServerItemOutputList
                };
            }

            return null;
        }

        /// <summary>
        /// 转换PrintServerToOutputDto
        /// </summary>
        /// <param name="printServerList">printServerList</param>
        /// <returns></returns>
        public virtual List<PrintServerOutput> ConvertPrintServerToOutputDto(List<PrintServer> printServerList)
        {
            if (printServerList != null && printServerList.Count > 0)
            {
                return printServerList.Select(p => this.ConvertPrintServerToOutputDto(p)).ToList();
            }

            return new List<PrintServerOutput>();
        }
    }
}