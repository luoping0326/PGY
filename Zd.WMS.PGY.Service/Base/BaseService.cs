using Kingdee.BOS.Workflow.Models.EnumStatus;
using Kingdee.BOS.Workflow.Models.Template;
using Kingdee.BOS.Workflow.Contracts;
using Kingdee.BOS.Core.DynamicForm;
using Kingdee.BOS.Core.Interaction;
using Kingdee.BOS.Core.SqlBuilder;
using System.Collections.Generic;
using Kingdee.BOS.Orm.DataEntity;
using Kingdee.BOS.Core.Metadata;
using Kingdee.BOS.Contracts;
using Kingdee.BOS.App.Data;
using Kingdee.BOS.Util;
using Kingdee.BOS.Orm;
using Kingdee.BOS.App;
using Kingdee.BOS;
using System.Linq;
using Zd.WMS.PGY.Util;
using Kingdee.BOS.ServiceHelper;

namespace Zd.WMS.PGY.Service.Base
{
    /// <summary>
    /// 基础资料领域服务基类，提供单据的增删改查、提交、审核等通用操作
    /// </summary>

    public class BaseService
    {
        private readonly string _FormId;
        /// <summary>
        /// 单据标识
        /// </summary>
        public virtual string FormId
        {
            get { return this._FormId; }
        }

        private readonly Context _Context = null;
        /// <summary>
        /// 上下文对象
        /// </summary>
        public virtual Context Context
        {
            get { return this._Context; }
        }

        private BusinessInfo _BusinessInfo = null;
        /// <summary>
        /// 业务对象元数据信息
        /// </summary>
        public virtual BusinessInfo BusinessInfo
        {
            get
            {
                if (this._BusinessInfo == null)
                {
                    IMetaDataService metaDataServcie = ServiceHelper.GetService<IMetaDataService>();

                    var formMetadata = metaDataServcie.Load(this.Context, this._FormId) as FormMetadata;

                    this._BusinessInfo = formMetadata.BusinessInfo;
                }

                return this._BusinessInfo;
            }
        }

        /// <summary>
        /// 构造函数
        /// </summary>
        /// <param name="context">上下文对象</param>
        /// <param name="formId">单据标识</param>
        public BaseService(Context context, string formId)
        {
            this._FormId = formId;
            this._Context = context;
        }

        /// <summary>
        /// 根据组织编码获取组织内码
        /// </summary>
        /// <param name="orgNo">组织编码</param>
        /// <returns>组织内码</returns>
        public long GetOrgIdByOrgNo(string orgNo)
        {
            string strSql = $"/*dialect*/SELECT Top 1 FORGID FROM T_ORG_ORGANIZATIONS where FNUMBER = '{orgNo}'";

            DynamicObjectCollection dynamicObjects = DBServiceHelper.ExecuteDynamicObject(this.Context, strSql);

            if (dynamicObjects != null && dynamicObjects.Count > 0)
            {
                return dynamicObjects[0].GetPropertyValue<long>("FORGID");
            }

            return 0;
        }

        /// <summary>
        /// 创建动态对象
        /// </summary>
        /// <returns>动态对象</returns>
        public DynamicObject CreateDynamicObject()
        {
            DynamicObject dynamicObject = new DynamicObject(this.BusinessInfo.GetDynamicObjectType());

            if (dynamicObject.DynamicObjectType.Properties.Contains("FFormId"))
            {
                dynamicObject.SetPropertyValue("FFormId", this.BusinessInfo.GetForm().Id);
            }

            return dynamicObject;
        }

        #region Save
        //============================================================

        /// <summary>
        /// 保存单个动态对象
        /// </summary>
        /// <param name="dynamicObject">动态对象</param>
        /// <returns>操作结果</returns>
        public virtual IOperationResult Save(DynamicObject dynamicObject)
        {
            return this.Save(new DynamicObject[] { dynamicObject }, null);
        }

        /// <summary>
        /// 保存单个动态对象（带操作选项）
        /// </summary>
        /// <param name="dynamicObject">动态对象</param>
        /// <param name="operateOption">操作选项</param>
        /// <returns>操作结果</returns>
        public virtual IOperationResult Save(DynamicObject dynamicObject, OperateOption operateOption)
        {
            return this.Save(new DynamicObject[] { dynamicObject }, operateOption);
        }

        /// <summary>
        /// 保存动态对象数组
        /// </summary>
        /// <param name="dynamicObjectCollection">动态对象数组</param>
        /// <returns>操作结果</returns>
        public virtual IOperationResult Save(DynamicObject[] dynamicObjectCollection)
        {
            return this.Save(dynamicObjectCollection, null);
        }

        /// <summary>
        /// 保存动态对象数组（带操作选项）
        /// </summary>
        /// <param name="dynamicObjectCollection">动态对象数组</param>
        /// <param name="operateOption">操作选项</param>
        /// <returns>操作结果</returns>
        public virtual IOperationResult Save(DynamicObject[] dynamicObjectCollection, OperateOption operateOption)
        {
            ISaveService saveService = ServiceHelper.GetService<ISaveService>();

            if (operateOption == null)
            {
                operateOption = OperateOption.Create();
            }

            operateOption.SetIgnoreWarning(true);
            operateOption.SetIgnoreInteractionFlag(true);

            return saveService.Save(this.Context, this.BusinessInfo, dynamicObjectCollection, operateOption);
        }

        /// <summary>
        /// 保存动态对象列表
        /// </summary>
        /// <param name="dynamicObjectList">动态对象列表</param>
        /// <returns>操作结果</returns>
        public virtual IOperationResult Save(List<DynamicObject> dynamicObjectList)
        {
            return this.Save(dynamicObjectList.ToArray(), null);
        }

        /// <summary>
        /// 保存动态对象列表（带操作选项）
        /// </summary>
        /// <param name="dynamicObjectList">动态对象列表</param>
        /// <param name="operateOption">操作选项</param>
        /// <returns>操作结果</returns>
        public virtual IOperationResult Save(List<DynamicObject> dynamicObjectList, OperateOption operateOption)
        {
            return this.Save(dynamicObjectList.ToArray(), operateOption);
        }

        //============================================================
        #endregion

        #region Submit
        //============================================================

        public virtual IOperationResult Submit(long pkId)
        {
            return this.Submit(new object[] { pkId }, null);
        }

        public virtual IOperationResult Submit(long pkId, OperateOption operateOption)
        {
            return this.Submit(new object[] { pkId }, operateOption);
        }

        public virtual IOperationResult Submit(long[] pkIds)
        {
            return this.Submit(pkIds.Select(p => (object)p).ToArray(), null);
        }

        public virtual IOperationResult Submit(long[] pkIds, OperateOption operateOption)
        {
            return this.Submit(pkIds.Select(p => (object)p).ToArray(), operateOption);
        }

        public virtual IOperationResult Submit(List<long> pkIdList)
        {
            return this.Submit(pkIdList.Select(p => (object)p).ToArray(), null);
        }

        public virtual IOperationResult Submit(List<long> pkIdList, OperateOption operateOption)
        {
            return this.Submit(pkIdList.Select(p => (object)p).ToArray(), operateOption);
        }

        public virtual IOperationResult Submit(string pkId)
        {
            return this.Submit(new object[] { pkId }, null);
        }

        public virtual IOperationResult Submit(string pkId, OperateOption operateOption)
        {
            return this.Submit(new object[] { pkId }, operateOption);
        }

        public virtual IOperationResult Submit(string[] pkIds)
        {
            return this.Submit(pkIds.Select(p => (object)p).ToArray(), null);
        }

        public virtual IOperationResult Submit(string[] pkIds, OperateOption operateOption)
        {
            return this.Submit(pkIds.Select(p => (object)p).ToArray(), operateOption);
        }

        public virtual IOperationResult Submit(List<string> pkIdList)
        {
            return this.Submit(pkIdList.Select(p => (object)p).ToArray(), null);
        }

        public virtual IOperationResult Submit(List<string> pkIdList, OperateOption operateOption)
        {
            return this.Submit(pkIdList.Select(p => (object)p).ToArray(), operateOption);
        }

        public virtual IOperationResult Submit<T>(T pkId)
        {
            return this.Submit(new object[] { pkId }, null);
        }

        public virtual IOperationResult Submit<T>(T pkId, OperateOption operateOption)
        {
            return this.Submit(new object[] { pkId }, operateOption);
        }

        public virtual IOperationResult Submit<T>(T[] pkIds)
        {
            return this.Submit(pkIds.Select(p => (object)p).ToArray(), null);
        }

        public virtual IOperationResult Submit<T>(T[] pkIds, OperateOption operateOption)
        {
            return this.Submit(pkIds.Select(p => (object)p).ToArray(), operateOption);
        }

        public virtual IOperationResult Submit<T>(List<T> pkIdList)
        {
            return this.Submit(pkIdList.Select(p => (object)p).ToArray(), null);
        }

        public virtual IOperationResult Submit<T>(List<T> pkIdList, OperateOption operateOption)
        {
            return this.Submit(pkIdList.Select(p => (object)p).ToArray(), operateOption);
        }

        public virtual IOperationResult Submit(object pkId)
        {
            return this.Submit(new object[] { pkId }, null);
        }

        public virtual IOperationResult Submit(object pkId, OperateOption operateOption)
        {
            return this.Submit(new object[] { pkId }, operateOption);
        }

        public virtual IOperationResult Submit(object[] pkIds)
        {
            return this.Submit(pkIds, null);
        }

        public virtual IOperationResult Submit(object[] pkIds, OperateOption operateOption)
        {
            ISubmitService submitService = ServiceHelper.GetService<ISubmitService>();

            if (operateOption == null)
            {
                operateOption = OperateOption.Create();
            }

            operateOption.SetIgnoreWarning(true);
            operateOption.SetIgnoreInteractionFlag(true);

            return submitService.Submit(this.Context, this.BusinessInfo, pkIds, "Submit", operateOption);
        }

        //============================================================
        #endregion

        #region UnSubmit
        //============================================================

        public virtual IOperationResult UnSubmit(long pkId)
        {
            return this.UnSubmit(new object[] { pkId }, null);
        }

        public virtual IOperationResult UnSubmit(long pkId, OperateOption operateOption)
        {
            return this.UnSubmit(new object[] { pkId }, operateOption);
        }

        public virtual IOperationResult UnSubmit(long[] pkIds)
        {
            return this.UnSubmit(pkIds.Select(p => (object)p).ToArray(), null);
        }

        public virtual IOperationResult UnSubmit(long[] pkIds, OperateOption operateOption)
        {
            return this.UnSubmit(pkIds.Select(p => (object)p).ToArray(), operateOption);
        }

        public virtual IOperationResult UnSubmit(List<long> pkIdList)
        {
            return this.UnSubmit(pkIdList.Select(p => (object)p).ToArray(), null);
        }

        public virtual IOperationResult UnSubmit(List<long> pkIdList, OperateOption operateOption)
        {
            return this.UnSubmit(pkIdList.Select(p => (object)p).ToArray(), operateOption);
        }

        public virtual IOperationResult UnSubmit(string pkId)
        {
            return this.UnSubmit(new object[] { pkId }, null);
        }

        public virtual IOperationResult UnSubmit(string pkId, OperateOption operateOption)
        {
            return this.UnSubmit(new object[] { pkId }, operateOption);
        }

        public virtual IOperationResult UnSubmit(string[] pkIds)
        {
            return this.UnSubmit(pkIds.Select(p => (object)p).ToArray(), null);
        }

        public virtual IOperationResult UnSubmit(string[] pkIds, OperateOption operateOption)
        {
            return this.UnSubmit(pkIds.Select(p => (object)p).ToArray(), operateOption);
        }

        public virtual IOperationResult UnSubmit(List<string> pkIdList)
        {
            return this.UnSubmit(pkIdList.Select(p => (object)p).ToArray(), null);
        }

        public virtual IOperationResult UnSubmit(List<string> pkIdList, OperateOption operateOption)
        {
            return this.UnSubmit(pkIdList.Select(p => (object)p).ToArray(), operateOption);
        }

        public virtual IOperationResult UnSubmit<T>(T pkId)
        {
            return this.UnSubmit(new object[] { pkId }, null);
        }

        public virtual IOperationResult UnSubmit<T>(T pkId, OperateOption operateOption)
        {
            return this.UnSubmit(new object[] { pkId }, operateOption);
        }

        public virtual IOperationResult UnSubmit<T>(T[] pkIds)
        {
            return this.UnSubmit(pkIds.Select(p => (object)p).ToArray(), null);
        }

        public virtual IOperationResult UnSubmit<T>(T[] pkIds, OperateOption operateOption)
        {
            return this.UnSubmit(pkIds.Select(p => (object)p).ToArray(), operateOption);
        }

        public virtual IOperationResult UnSubmit<T>(List<T> pkIdList)
        {
            return this.UnSubmit(pkIdList.Select(p => (object)p).ToArray(), null);
        }

        public virtual IOperationResult UnSubmit<T>(List<T> pkIdList, OperateOption operateOption)
        {
            return this.UnSubmit(pkIdList.Select(p => (object)p).ToArray(), operateOption);
        }

        public virtual IOperationResult UnSubmit(object pkId)
        {
            return this.UnSubmit(new object[] { pkId }, null);
        }

        public virtual IOperationResult UnSubmit(object pkId, OperateOption operateOption)
        {
            return this.UnSubmit(new object[] { pkId }, operateOption);
        }

        public virtual IOperationResult UnSubmit(object[] pkIds)
        {
            return this.UnSubmit(pkIds, null);
        }

        public virtual IOperationResult UnSubmit(object[] pkIds, OperateOption operateOption)
        {
            // 构建单据主键参数
            List<KeyValuePair<object, object>> pkEntityIds = new List<KeyValuePair<object, object>>();

            if (pkIds != null && pkIds.Length > 0)
            {
                pkEntityIds = pkIds.Select(p => new KeyValuePair<object, object>(p, "")).ToList();
            }

            ISetStatusService setStatusService = ServiceHelper.GetService<ISetStatusService>();

            return setStatusService.SetBillStatus(this.Context, this.BusinessInfo, pkEntityIds, null, "CancelAssign", operateOption);
        }

        //============================================================
        #endregion

        #region Audit
        //============================================================

        public virtual IOperationResult Audit(long pkId)
        {
            return this.Audit(new object[] { pkId }, null);
        }

        public virtual IOperationResult Audit(long pkId, OperateOption operateOption)
        {
            return this.Audit(new object[] { pkId }, operateOption);
        }

        public virtual IOperationResult Audit(long[] pkIds)
        {
            return this.Audit(pkIds.Select(p => (object)p).ToArray(), null);
        }

        public virtual IOperationResult Audit(long[] pkIds, OperateOption operateOption)
        {
            return this.Audit(pkIds.Select(p => (object)p).ToArray(), operateOption);
        }

        public virtual IOperationResult Audit(List<long> pkIdList)
        {
            return this.Audit(pkIdList.Select(p => (object)p).ToArray(), null);
        }

        public virtual IOperationResult Audit(List<long> pkIdList, OperateOption operateOption)
        {
            return this.Audit(pkIdList.Select(p => (object)p).ToArray(), operateOption);
        }

        public virtual IOperationResult Audit(string pkId)
        {
            return this.Audit(new object[] { pkId }, null);
        }

        public virtual IOperationResult Audit(string pkId, OperateOption operateOption)
        {
            return this.Audit(new object[] { pkId }, operateOption);
        }

        public virtual IOperationResult Audit(string[] pkIds, OperateOption operateOption)
        {
            return this.Audit(pkIds.Select(p => (object)p).ToArray(), operateOption);
        }

        public virtual IOperationResult Audit(string[] pkIds)
        {
            return this.Audit(pkIds.Select(p => (object)p).ToArray(), null);
        }

        public virtual IOperationResult Audit(List<string> pkIdList)
        {
            return this.Audit(pkIdList.Select(p => (object)p).ToArray(), null);
        }

        public virtual IOperationResult Audit(List<string> pkIdList, OperateOption operateOption)
        {
            return this.Audit(pkIdList.Select(p => (object)p).ToArray(), operateOption);
        }

        public virtual IOperationResult Audit<T>(T pkId)
        {
            return this.Audit(new object[] { pkId }, null);
        }

        public virtual IOperationResult Audit<T>(T pkId, OperateOption operateOption)
        {
            return this.Audit(new object[] { pkId }, operateOption);
        }

        public virtual IOperationResult Audit<T>(T[] pkIds)
        {
            return this.Audit(pkIds.Select(p => (object)p).ToArray(), null);
        }

        public virtual IOperationResult Audit<T>(T[] pkIds, OperateOption operateOption)
        {
            return this.Audit(pkIds.Select(p => (object)p).ToArray(), operateOption);
        }

        public virtual IOperationResult Audit<T>(List<T> pkIdList)
        {
            return this.Audit(pkIdList.Select(p => (object)p).ToArray(), null);
        }

        public virtual IOperationResult Audit<T>(List<T> pkIdList, OperateOption operateOption)
        {
            return this.Audit(pkIdList.Select(p => (object)p).ToArray(), operateOption);
        }

        public virtual IOperationResult Audit(object pkId)
        {
            return this.Audit(new object[] { pkId }, null);
        }

        public virtual IOperationResult Audit(object pkId, OperateOption operateOption)
        {
            return this.Audit(new object[] { pkId }, operateOption);
        }

        public virtual IOperationResult Audit(object[] pkIds)
        {
            return this.Audit(pkIds, null);
        }

        public virtual IOperationResult Audit(object[] pkIds, OperateOption operateOption)
        {
            // 构建单据主键参数
            List<KeyValuePair<object, object>> pkEntityIds = new List<KeyValuePair<object, object>>();

            if (pkIds != null && pkIds.Length > 0)
            {
                pkEntityIds = pkIds.Select(p => new KeyValuePair<object, object>(p, "")).ToList();
            }

            List<object> parameterList = new List<object>
            {
                "1",
                ""
            };

            if (operateOption == null)
            {
                operateOption = OperateOption.Create();
            }

            operateOption.SetIgnoreWarning(true);
            operateOption.SetIgnoreInteractionFlag(true);

            ISetStatusService setStatusService = ServiceHelper.GetService<ISetStatusService>();

            return setStatusService.SetBillStatus(this.Context, this.BusinessInfo, pkEntityIds, parameterList, "Audit", operateOption);
        }

        //============================================================
        #endregion

        #region UnAudit
        //============================================================

        public virtual IOperationResult UnAudit(long pkId)
        {
            return this.UnAudit(new object[] { pkId }, null);
        }

        public virtual IOperationResult UnAudit(long pkId, OperateOption operateOption)
        {
            return this.UnAudit(new object[] { pkId }, operateOption);
        }

        public virtual IOperationResult UnAudit(long[] pkIds)
        {
            return this.UnAudit(pkIds.Select(p => (object)p).ToArray(), null);
        }

        public virtual IOperationResult UnAudit(long[] pkIds, OperateOption operateOption)
        {
            return this.UnAudit(pkIds.Select(p => (object)p).ToArray(), operateOption);
        }

        public virtual IOperationResult UnAudit(List<long> pkIdList)
        {
            return this.UnAudit(pkIdList.Select(p => (object)p).ToArray(), null);
        }

        public virtual IOperationResult UnAudit(List<long> pkIdList, OperateOption operateOption)
        {
            return this.UnAudit(pkIdList.Select(p => (object)p).ToArray(), operateOption);
        }

        public virtual IOperationResult UnAudit(string pkId)
        {
            return this.UnAudit(new object[] { pkId }, null);
        }

        public virtual IOperationResult UnAudit(string pkId, OperateOption operateOption)
        {
            return this.UnAudit(new object[] { pkId }, operateOption);
        }

        public virtual IOperationResult UnAudit(string[] pkIds)
        {
            return this.UnAudit(pkIds.Select(p => (object)p).ToArray(), null);
        }

        public virtual IOperationResult UnAudit(string[] pkIds, OperateOption operateOption)
        {
            return this.UnAudit(pkIds.Select(p => (object)p).ToArray(), operateOption);
        }

        public virtual IOperationResult UnAudit(List<string> pkIdList)
        {
            return this.UnAudit(pkIdList.Select(p => (object)p).ToArray(), null);
        }

        public virtual IOperationResult UnAudit(List<string> pkIdList, OperateOption operateOption)
        {
            return this.UnAudit(pkIdList.Select(p => (object)p).ToArray(), operateOption);
        }

        public virtual IOperationResult UnAudit<T>(T pkId)
        {
            return this.UnAudit(new object[] { pkId }, null);
        }

        public virtual IOperationResult UnAudit<T>(T pkId, OperateOption operateOption)
        {
            return this.UnAudit(new object[] { pkId }, operateOption);
        }

        public virtual IOperationResult UnAudit<T>(T[] pkIds, OperateOption operateOption)
        {
            return this.UnAudit(pkIds.Select(p => (object)p).ToArray(), operateOption);
        }

        public virtual IOperationResult UnAudit<T>(T[] pkIds)
        {
            return this.UnAudit(pkIds.Select(p => (object)p).ToArray(), null);
        }

        public virtual IOperationResult UnAudit<T>(List<T> pkIdList)
        {
            return this.UnAudit(pkIdList.Select(p => (object)p).ToArray(), null);
        }

        public virtual IOperationResult UnAudit<T>(List<T> pkIdList, OperateOption operateOption)
        {
            return this.UnAudit(pkIdList.Select(p => (object)p).ToArray(), operateOption);
        }

        public virtual IOperationResult UnAudit(object pkId)
        {
            return this.UnAudit(new object[] { pkId }, null);
        }

        public virtual IOperationResult UnAudit(object pkId, OperateOption operateOption)
        {
            return this.UnAudit(new object[] { pkId }, operateOption);
        }

        public virtual IOperationResult UnAudit(object[] pkIds)
        {
            return this.UnAudit(pkIds, null);
        }

        public virtual IOperationResult UnAudit(object[] pkIds, OperateOption operateOption)
        {
            // 构建单据主键参数
            List<KeyValuePair<object, object>> pkEntityIds = new List<KeyValuePair<object, object>>();

            if (pkIds != null && pkIds.Length > 0)
            {
                pkEntityIds = pkIds.Select(p => new KeyValuePair<object, object>(p, "")).ToList();
            }

            List<object> parameterList = new List<object>
            {
                "2",
                ""
            };

            if (operateOption == null)
            {
                operateOption = OperateOption.Create();
            }

            operateOption.SetIgnoreWarning(true);
            operateOption.SetIgnoreInteractionFlag(true);

            ISetStatusService setStatusService = ServiceHelper.GetService<ISetStatusService>();

            return setStatusService.SetBillStatus(Context, BusinessInfo, pkEntityIds, parameterList, "UnAudit", operateOption);
        }

        //============================================================
        #endregion

        #region Delete
        //============================================================

        public virtual IOperationResult Delete(long pkId)
        {
            return this.Delete(new object[] { pkId }, null, string.Empty);
        }

        public virtual IOperationResult Delete(long pkId, OperateOption operateOption, string operationNumber = "")
        {
            return this.Delete(new object[] { pkId }, operateOption, operationNumber);
        }

        public virtual IOperationResult Delete(long[] pkIds)
        {
            return this.Delete(pkIds.Select(p => (object)p).ToArray(), null, string.Empty);
        }

        public virtual IOperationResult Delete(long[] pkIds, OperateOption operateOption, string operationNumber = "")
        {
            return this.Delete(pkIds.Select(p => (object)p).ToArray(), operateOption, operationNumber);
        }

        public virtual IOperationResult Delete(List<long> pkIdList)
        {
            return this.Delete(pkIdList.Select(p => (object)p).ToArray(), null, string.Empty);
        }

        public virtual IOperationResult Delete(List<long> pkIdList, OperateOption operateOption, string operationNumber = "")
        {
            return this.Delete(pkIdList.Select(p => (object)p).ToArray(), operateOption, operationNumber);
        }

        public virtual IOperationResult Delete(string pkId)
        {
            return this.Delete(new object[] { pkId }, null, string.Empty);
        }

        public virtual IOperationResult Delete(string pkId, OperateOption operateOption, string operationNumber = "")
        {
            return this.Delete(new object[] { pkId }, operateOption, operationNumber);
        }

        public virtual IOperationResult Delete(string[] pkIds)
        {
            return this.Delete(pkIds.Select(p => (object)p).ToArray(), null, string.Empty);
        }

        public virtual IOperationResult Delete(string[] pkIds, OperateOption operateOption, string operationNumber = "")
        {
            return this.Delete(pkIds.Select(p => (object)p).ToArray(), operateOption, operationNumber);
        }

        public virtual IOperationResult Delete(List<string> pkIdList)
        {
            return this.Delete(pkIdList.Select(p => (object)p).ToArray(), null, string.Empty);
        }

        public virtual IOperationResult Delete(List<string> pkIdList, OperateOption operateOption, string operationNumber = "")
        {
            return this.Delete(pkIdList.Select(p => (object)p).ToArray(), operateOption, operationNumber);
        }

        public virtual IOperationResult Delete<T>(T pkId)
        {
            return this.Delete(new object[] { pkId }, null, string.Empty);
        }

        public virtual IOperationResult Delete<T>(T pkId, OperateOption operateOption, string operationNumber = "")
        {
            return this.Delete(new object[] { pkId }, operateOption, operationNumber);
        }

        public virtual IOperationResult Delete<T>(T[] pkIds)
        {
            return this.Delete(pkIds.Select(p => (object)p).ToArray(), null, string.Empty);
        }

        public virtual IOperationResult Delete<T>(T[] pkIds, OperateOption operateOption, string operationNumber = "")
        {
            return this.Delete(pkIds.Select(p => (object)p).ToArray(), operateOption, operationNumber);
        }

        public virtual IOperationResult Delete<T>(List<T> pkIdList)
        {
            return this.Delete(pkIdList.Select(p => (object)p).ToArray(), null, string.Empty);
        }

        public virtual IOperationResult Delete<T>(List<T> pkIdList, OperateOption operateOption, string operationNumber = "")
        {
            return this.Delete(pkIdList.Select(p => (object)p).ToArray(), operateOption, operationNumber);
        }

        public virtual IOperationResult Delete(object pkId)
        {
            return this.Delete(new object[] { pkId }, null, string.Empty);
        }

        public virtual IOperationResult Delete(object pkId, OperateOption operateOption, string operationNumber = "")
        {
            return this.Delete(new object[] { pkId }, operateOption, operationNumber);
        }

        public virtual IOperationResult Delete(object[] pkIds)
        {
            return this.Delete(pkIds, null, string.Empty);
        }

        public virtual IOperationResult Delete(object[] pkIds, OperateOption operateOption, string operationNumber = "")
        {
            IDeleteService deleteService = ServiceHelper.GetService<IDeleteService>();

            return deleteService.Delete(this.Context, this.BusinessInfo, pkIds, operateOption, operationNumber);
        }

        //============================================================
        #endregion

        #region SaveAndSubmit
        //============================================================

        public virtual IOperationResult SaveAndSubmit(DynamicObject dynamicObject)
        {
            IOperationResult operationResult = this.Save(dynamicObject);

            if (!operationResult.OperateResult())
            {
                return operationResult;
            }

            object pkId = operationResult.SuccessDataEnity.FirstOrDefault().GetPropertyValue<object>("ID");

            if (pkId == null)
            {
                return operationResult;
            }

            operationResult = this.Submit(pkId);

            if (!operationResult.OperateResult())
            {
                return operationResult;
            }

            return operationResult;
        }

        public virtual IOperationResult SaveAndSubmit(DynamicObject dynamicObject, OperateOption operateOption)
        {
            OperateOption saveOperateOption = operateOption.Copy();

            IOperationResult operationResult = this.Save(dynamicObject, saveOperateOption);

            if (!operationResult.OperateResult())
            {
                return operationResult;
            }

            object pkId = operationResult.SuccessDataEnity.FirstOrDefault().GetPropertyValue<object>("ID");

            if (pkId == null)
            {
                return operationResult;
            }

            operationResult = this.Submit(pkId, operateOption);

            if (!operationResult.OperateResult())
            {
                return operationResult;
            }

            return operationResult;
        }

        public virtual IOperationResult SaveAndSubmit(DynamicObject[] dynamicObjectCollection)
        {
            IOperationResult operationResult = this.Save(dynamicObjectCollection);

            if (!operationResult.OperateResult())
            {
                return operationResult;
            }

            object[] pkIds = operationResult.SuccessDataEnity.Select(p => p.GetPropertyValue<object>("ID")).ToArray();

            if (!(pkIds != null && pkIds.Length > 0))
            {
                return operationResult;
            }

            operationResult = this.Submit(pkIds);

            if (!operationResult.OperateResult())
            {
                return operationResult;
            }

            return operationResult;
        }

        public virtual IOperationResult SaveAndSubmit(DynamicObject[] dynamicObjectCollection, OperateOption operateOption)
        {
            OperateOption saveOperateOption = operateOption.Copy();
            IOperationResult operationResult = this.Save(dynamicObjectCollection, saveOperateOption);

            if (!operationResult.OperateResult())
            {
                return operationResult;
            }

            object[] pkIds = operationResult.SuccessDataEnity.Select(p => p.GetPropertyValue<object>("ID")).ToArray();

            if (!(pkIds != null && pkIds.Length > 0))
            {
                return operationResult;
            }

            operationResult = this.Submit(pkIds, operateOption);

            if (!operationResult.OperateResult())
            {
                return operationResult;
            }

            return operationResult;
        }

        //============================================================
        #endregion

        #region SaveAndAudit
        //============================================================

        public virtual IOperationResult SaveAndAudit(DynamicObject dynamicObject)
        {
            IOperationResult operationResult = this.Save(dynamicObject);

            if (!operationResult.OperateResult())
            {
                return operationResult;
            }

            object pkId = operationResult.SuccessDataEnity.FirstOrDefault().GetPropertyValue<object>("ID");

            if (pkId == null)
            {
                return operationResult;
            }

            operationResult = this.Submit(pkId);

            if (!operationResult.OperateResult())
            {
                return operationResult;
            }

            operationResult = this.Audit(pkId);

            return operationResult;
        }

        public virtual IOperationResult SaveAndAudit(DynamicObject dynamicObject, OperateOption operateOption)
        {
            OperateOption copyOperateOption = operateOption.Copy();

            IOperationResult operationResult = this.Save(dynamicObject, copyOperateOption);

            if (!operationResult.OperateResult())
            {
                return operationResult;
            }

            object pkId = operationResult.SuccessDataEnity.FirstOrDefault().GetPropertyValue<object>("ID");

            if (pkId == null)
            {
                return operationResult;
            }

            copyOperateOption = operateOption.Copy();
            operationResult = this.Submit(pkId, copyOperateOption);

            if (!operationResult.OperateResult())
            {
                return operationResult;
            }

            operationResult = this.Audit(pkId, operateOption);

            return operationResult;
        }

        public virtual IOperationResult SaveAndAudit(DynamicObject[] dynamicObjectCollection)
        {
            IOperationResult operationResult = this.Save(dynamicObjectCollection);

            if (!operationResult.OperateResult())
            {
                return operationResult;
            }

            object[] pkIds = operationResult.SuccessDataEnity.Select(p => p.GetPropertyValue<object>("ID")).ToArray();

            if (!(pkIds != null && pkIds.Length > 0))
            {
                return operationResult;
            }

            operationResult = this.Submit(pkIds);

            if (!operationResult.OperateResult())
            {
                return operationResult;
            }

            operationResult = this.Audit(pkIds);

            return operationResult;
        }

        public virtual IOperationResult SaveAndAudit(DynamicObject[] dynamicObjectCollection, OperateOption operateOption)
        {
            OperateOption copyOperateOption = operateOption.Copy();

            IOperationResult operationResult = this.Save(dynamicObjectCollection, copyOperateOption);

            if (!operationResult.OperateResult())
            {
                return operationResult;
            }

            object[] pkIds = operationResult.SuccessDataEnity.Select(p => p.GetPropertyValue<object>("ID")).ToArray();

            if (!(pkIds != null && pkIds.Length > 0))
            {
                return operationResult;
            }

            copyOperateOption = operateOption.Copy();
            operationResult = this.Submit(pkIds, copyOperateOption);

            if (!operationResult.OperateResult())
            {
                return operationResult;
            }

            operationResult = this.Audit(pkIds, operateOption);

            return operationResult;
        }

        //============================================================
        #endregion

        #region SaveDataOnly
        //============================================================

        public virtual DynamicObject[] SaveDataOnly(DynamicObject dynamicObject)
        {
            return this.SaveDataOnly(new DynamicObject[] { dynamicObject });
        }

        public virtual DynamicObject[] SaveDataOnly(DynamicObject[] dynamicObjectCollection)
        {
            ISaveService saveService = ServiceHelper.GetService<ISaveService>();

            return saveService.Save(this.Context, dynamicObjectCollection);
        }

        //============================================================
        #endregion

        #region DoNothing
        //============================================================

        public virtual IOperationResult DoNothing(long pkId, string operationNumber, OperateOption operateOption)
        {
            return this.DoNothing(new object[] { pkId }, operationNumber, operateOption);
        }

        public virtual IOperationResult DoNothing(long[] pkIds, string operationNumber, OperateOption operateOption)
        {
            return this.DoNothing(pkIds.Select(p => (object)p).ToArray(), operationNumber, operateOption);
        }

        public virtual IOperationResult DoNothing(List<long> pkIdList, string operationNumber, OperateOption operateOption)
        {
            return this.DoNothing(pkIdList.Select(p => (object)p).ToArray(), operationNumber, operateOption);
        }

        public virtual IOperationResult DoNothing(string pkId, string operationNumber, OperateOption operateOption)
        {
            return this.DoNothing(new object[] { pkId }, operationNumber, operateOption);
        }

        public virtual IOperationResult DoNothing(string[] pkIds, string operationNumber, OperateOption operateOption)
        {
            return this.DoNothing(pkIds.Select(p => (object)p).ToArray(), operationNumber, operateOption);
        }

        public virtual IOperationResult DoNothing(List<string> pkIdList, string operationNumber, OperateOption operateOption)
        {
            return this.DoNothing(pkIdList.Select(p => (object)p).ToArray(), operationNumber, operateOption);
        }

        public virtual IOperationResult DoNothing<T>(T pkId, string operationNumber, OperateOption operateOption)
        {
            return this.DoNothing(new object[] { pkId }, operationNumber, operateOption);
        }

        public virtual IOperationResult DoNothing<T>(T[] pkIds, string operationNumber, OperateOption operateOption)
        {
            return this.DoNothing(pkIds.Select(p => (object)p).ToArray(), operationNumber, operateOption);
        }

        public virtual IOperationResult DoNothing<T>(List<T> pkIdList, string operationNumber, OperateOption operateOption)
        {
            return this.DoNothing(pkIdList.Select(p => (object)p).ToArray(), operationNumber, operateOption);
        }

        public virtual IOperationResult DoNothing(object pkId, string operationNumber, OperateOption operateOption)
        {
            return this.DoNothing(new object[] { pkId }, operationNumber, operateOption);
        }

        public virtual IOperationResult DoNothing(object[] pkIds, string operationNumber, OperateOption operateOption)
        {
            IDoNothingService doNothingService = ServiceHelper.GetService<IDoNothingService>();

            return doNothingService.DoNothing(this.Context, this.BusinessInfo, pkIds, operationNumber, operateOption);
        }

        //============================================================
        #endregion

        #region LoadData
        //============================================================

        public virtual DynamicObject LoadSingle(object pkId)
        {
            if (!(pkId != null && !string.IsNullOrWhiteSpace(pkId.ToString())))
            {
                return null;
            }

            string tableName = this.BusinessInfo.RootTable.Entity.TableName;

            string pkFieldName = this.BusinessInfo.RootTable.Entity.EntryPkFieldName;

            string strSql = $"/*dialect*/SELECT {pkFieldName} FROM {tableName} WHERE {pkFieldName} = '{pkId}';";

            string pkFieldValue = DBUtils.ExecuteScalar<string>(this.Context, strSql, "");

            if (string.IsNullOrWhiteSpace(pkFieldValue))
            {
                return null;
            }

            return ServiceHelper.GetService<IViewService>().LoadSingle(this.Context, pkId, this.BusinessInfo.GetDynamicObjectType());
        }

        public virtual DynamicObject[] LoadDataByFilterString(string filter)
        {
            return this.LoadByFilterString(filter);
        }

        public virtual DynamicObject[] LoadByFilterString(string filter, string orderBy = "")
        {
            QueryBuilderParemeter queryBuilderParemeter = new QueryBuilderParemeter()
            {
                BusinessInfo = this.BusinessInfo,
                FilterClauseWihtKey = filter
            };

            if (!string.IsNullOrWhiteSpace(orderBy))
            {
                queryBuilderParemeter.OrderByClauseWihtKey = orderBy;
            }

            return ServiceHelper.GetService<IViewService>().Load(this.Context, this.BusinessInfo.GetDynamicObjectType(), queryBuilderParemeter);
        }

        /// <summary>
        /// 根据传入的条件加载已经审核并且没有禁用的基础数据
        /// </summary>
        /// <param name="filter"></param>
        /// <param name="orderBy"></param>
        /// <returns></returns>
        public virtual DynamicObject[] LoadEffectiveBaseData(string filter, string orderBy = "")
        {
            if (!string.IsNullOrWhiteSpace(filter))
            {
                filter += " AND ";
            }

            filter += "FDOCUMENTSTATUS = 'C' AND FFORBIDSTATUS = 'A'";

            QueryBuilderParemeter queryBuilderParemeter = new QueryBuilderParemeter()
            {
                BusinessInfo = this.BusinessInfo,
                FilterClauseWihtKey = filter
            };

            if (!string.IsNullOrWhiteSpace(orderBy))
            {
                queryBuilderParemeter.OrderByClauseWihtKey = orderBy;
            }

            return ServiceHelper.GetService<IViewService>().Load(this.Context, this.BusinessInfo.GetDynamicObjectType(), queryBuilderParemeter);
        }

        /// <summary>
        /// 根据传入的编码查询基础资料数据
        /// </summary>
        /// <param name="filter"></param>
        /// <param name="orderBy"></param>
        /// <returns></returns>
        public virtual DynamicObject[] LoadAuditedBaseDatasByNumber(string number, string orderBy = "")
        {
            QueryBuilderParemeter queryBuilderParemeter = new QueryBuilderParemeter()
            {
                BusinessInfo = this.BusinessInfo,
                FilterClauseWihtKey = $"FNUMBER = '{number}' AND FDOCUMENTSTATUS = 'C'"
            };

            if (!string.IsNullOrWhiteSpace(orderBy))
            {
                queryBuilderParemeter.OrderByClauseWihtKey = orderBy;
            }

            return ServiceHelper.GetService<IViewService>().Load(this.Context, this.BusinessInfo.GetDynamicObjectType(), queryBuilderParemeter);
        }

        /// <summary>
        /// 根据传入的单据编码查询单据数据
        /// </summary>
        /// <param name="filter"></param>
        /// <param name="orderBy"></param>
        /// <returns></returns>
        public virtual DynamicObject[] LoadBillDatasByNumber(string billNumber, string orderBy = "")
        {
            QueryBuilderParemeter queryBuilderParemeter = new QueryBuilderParemeter()
            {
                BusinessInfo = this.BusinessInfo,
                FilterClauseWihtKey = $"FBILLNO = '{billNumber}'"
            };

            if (!string.IsNullOrWhiteSpace(orderBy))
            {
                queryBuilderParemeter.OrderByClauseWihtKey = orderBy;
            }

            return ServiceHelper.GetService<IViewService>().Load(this.Context, this.BusinessInfo.GetDynamicObjectType(), queryBuilderParemeter);
        }

        /// <summary>
        /// 根据传入的条件查询已审核的单据数据
        /// </summary>
        /// <param name="filter"></param>
        /// <param name="orderBy"></param>
        /// <returns></returns>
        public virtual DynamicObject[] LoadAuditedBillData(string filter, string orderBy = "")
        {
            if (!string.IsNullOrWhiteSpace(filter))
            {
                filter += " AND ";
            }

            filter += "FDOCUMENTSTATUS = 'C'";

            QueryBuilderParemeter queryBuilderParemeter = new QueryBuilderParemeter()
            {
                BusinessInfo = this.BusinessInfo,
                FilterClauseWihtKey = filter
            };

            if (!string.IsNullOrWhiteSpace(orderBy))
            {
                queryBuilderParemeter.OrderByClauseWihtKey = orderBy;
            }

            return ServiceHelper.GetService<IViewService>().Load(this.Context, this.BusinessInfo.GetDynamicObjectType(), queryBuilderParemeter);
        }

        /// <summary>
        /// 根据传入的单据编码查询已审核的单据数据
        /// </summary>
        /// <param name="filter"></param>
        /// <param name="orderBy"></param>
        /// <returns></returns>
        public virtual DynamicObject[] LoadAuditedBillDatasByNumber(string billNumber, string orderBy = "")
        {
            QueryBuilderParemeter queryBuilderParemeter = new QueryBuilderParemeter()
            {
                BusinessInfo = this.BusinessInfo,
                FilterClauseWihtKey = $"FBILLNO = '{billNumber}' AND FDOCUMENTSTATUS = 'C'"
            };

            if (!string.IsNullOrWhiteSpace(orderBy))
            {
                queryBuilderParemeter.OrderByClauseWihtKey = orderBy;
            }

            return ServiceHelper.GetService<IViewService>().Load(this.Context, this.BusinessInfo.GetDynamicObjectType(), queryBuilderParemeter);
        }

        //============================================================
        #endregion
    }
}
