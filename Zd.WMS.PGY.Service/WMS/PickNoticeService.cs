using Kingdee.BOS;
using Kingdee.BOS.App.Data;
using Kingdee.BOS.Core.DynamicForm;
using Kingdee.BOS.Orm.DataEntity;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Transactions;
using Zd.WMS.PGY.Core;
using Zd.WMS.PGY.Dto;
using Zd.WMS.PGY.Dto.WMS;
using Zd.WMS.PGY.Model.BOS.BD;
using Zd.WMS.PGY.Model.WMS;
using Zd.WMS.PGY.Service.Base;
using Zd.WMS.PGY.Service.BOS;
using Zd.WMS.PGY.Util;

namespace Zd.WMS.PGY.Service.WMS
{
    /// <summary>
    /// 拣货通知 服务
    /// </summary>

    public class PickNoticeService : BaseService
    {

        /// <summary>
        /// 构造函数
        /// </summary>
        /// <param name="context">上下文对象</param>
        public PickNoticeService(Context context) : base(context, FormConstants.WMS_PickNotice)
        {
        }

        /// <summary>
        /// 创建PickNotice
        /// </summary>
        /// <returns></returns>
        public virtual PickNotice CreatePickNotice()
        {
            return new PickNotice(new DynamicObject(this.BusinessInfo.GetDynamicObjectType()), this.Context);
        }

        /// <summary>
        /// 加载ById
        /// </summary>
        /// <param name="pkId">主键内码</param>
        /// <returns></returns>
        public virtual PickNotice LoadById(long pkId)
        {
            if (pkId > 0)
            {
                DynamicObject dynamicObject = base.LoadSingle(pkId);

                if (dynamicObject != null)
                {
                    return new PickNotice(dynamicObject, this.Context);
                }
            }

            return null;
        }

        /// <summary>
        /// 创建拣货通知事务
        /// </summary>
        public virtual HttpResult CreatePickNoticeTransation(PickNoticeInput input)
        {
            HttpResult httpResult = new HttpResult();

            if (input == null)
            {
                throw new ValidateException("拣货通知信息不能为空！");
            }

            using (KDTransactionScope transactionScope = new KDTransactionScope(TransactionScopeOption.Required))
            {
                try
                {
                    MaterialService materialService = new MaterialService(this.Context);
                    DateTime dateTime = DateTime.Now;

                    input.OrgId = GetOrgIdByOrgNo(input.OrgNumber);

                    if (input.OrgId <= 0)
                    {
                        throw new ValidateException("组织机构信息不存在！");
                    }

                    PickNotice record = this.CreatePickNotice();

                    record.CreateDate = dateTime;
                    record.CreatorId = this.Context.UserId;
                    record.OrgId = input.OrgId;
                    record.OperateTime = dateTime;

                    record.BillNo = input.BillNo;
                    record.Date = dateTime;
                    record.CreateDate = dateTime;
                    record.SendType = input.SendType;
                    record.OutStockType = input.OrderType;

                    record.PickNoticeEntityList.Clear();

                    if (input.EntityList != null && input.EntityList.Count > 0)
                    {
                        foreach (var entityInput in input.EntityList)
                        {
                            PickNoticeEntity newEntity = record.CreatePickNoticeEntity();

                            Material material =materialService.LoadByNumber(input.OrgId,entityInput.MaterialNumber);

                            if (material != null)
                            {
                                newEntity.UnitId = material.BaseUnitId;
                                newEntity.MaterialId = material.Id;
                            }

                            newEntity.Seq = (record.PickNoticeEntityList.Count > 0 ? record.PickNoticeEntityList.Max(p => p.Seq) : 0) + 1;
                            newEntity.LotText = entityInput.LotText;
                            newEntity.Qty = entityInput.Qty;

                            record.PickNoticeEntityList.Add(newEntity);
                        }
                    }

                    IOperationResult operationResult = this.SaveAndAudit(record.DynamicObject);

                    if (!(operationResult != null && operationResult.OperateResult()))
                    {
                        throw new ValidateException(operationResult == null ? "新增拣货通知失败！" : operationResult.ErrorMessage());
                    }

                    long pkId = operationResult.SuccessDataEnity.FirstOrDefault().GetPropertyValue<long>("ID");

                    if (!(pkId > 0))
                    {
                        throw new ValidateException("新增拣货通知失败！");
                    }

                    httpResult.data = pkId;

                    transactionScope.Complete();

                    httpResult.success = true;
                }
                catch (ValidateException ex)
                {
                    throw ex;
                }
                catch (Exception ex)
                {
                    throw ex;
                }
                finally
                {
                    transactionScope.Dispose();
                }
            }

            return httpResult;
        }
    }
}
