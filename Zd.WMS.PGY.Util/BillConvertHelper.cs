using Kingdee.BOS.Core.Metadata.ConvertElement.ServiceArgs;
using Kingdee.BOS.Core.DynamicForm.PlugIn.ControlModel;
using Kingdee.BOS.Core.Metadata.ConvertElement;
using Kingdee.BOS.Core.DynamicForm.Operation;
using Kingdee.BOS.Core.Metadata.FormElement;
using System.Collections.ObjectModel;
using System.Collections.Generic;
using Kingdee.BOS.Orm.DataEntity;
using Kingdee.BOS.ServiceHelper;
using Kingdee.BOS.Contracts;
using Kingdee.BOS.Core.Bill;
using Kingdee.BOS.Core.List;
using Kingdee.BOS.Core;
using Kingdee.BOS.App;
using Kingdee.BOS.Orm;
using Kingdee.BOS;
using System.Linq;
using System;
using Kingdee.BOS.App.Core;

namespace Zd.WMS.PGY.Util
{
    /// <summary>
    /// 单据转换
    /// </summary>
    public class BillConvertHelper
    {
        /// <summary>
        /// 判断是否有源单
        /// </summary>
        /// <param name="billView">当前表单view</param>
        /// <returns>返回bool</returns>
        public static bool IsHaveSourceBill(IBillView billView)
        {
            Form form = billView.BusinessInfo.GetForm();

            if (form.LinkSet != null && form.LinkSet.LinkEntitys != null && form.LinkSet.LinkEntitys.Count > 0)
            {
                ExtendedDataEntitySet extendedDataEntitySet = new ExtendedDataEntitySet();

                extendedDataEntitySet.Parse(new DynamicObject[] { billView.Model.DataObject }, billView.BusinessInfo);

                ExtendedDataEntity[] extendedDataEntitys = extendedDataEntitySet.FindByEntityKey(form.LinkSet.LinkEntitys[0].Key);

                return (extendedDataEntitys != null && extendedDataEntitys.Length > 0);
            }

            return false;
        }

        /// <summary>
        /// 重新构建下推操作构建的选中行参数
        /// </summary>
        /// <param name="billView"></param>
        /// <param name="entryKey"></param>
        /// <returns></returns>
        public static List<ListSelectedRow> ReCreateSelectedRowList(IBillView billView, string entryKey)
        {
            // 把所选行，全部添加到下推参数中
            List<ListSelectedRow> listSelectedRowList = new List<ListSelectedRow>();

            // 获取当前单据内码
            string primaryKeyValue = Convert.ToString(billView.Model.GetPKValue());

            // 获取单据体当前所选行
            int[] selectRowIndexs = billView.GetControl<EntryGrid>(entryKey).GetSelectedRows();

            DynamicObjectCollection dynamicObjectCollection = billView.Model.GetEntityDataObject(billView.BillBusinessInfo.GetEntity(entryKey));

            foreach (int selectRowIndex in selectRowIndexs)
            {
                string entityId = Convert.ToString(dynamicObjectCollection[selectRowIndex][0]);

                if (!entityId.Equals("0", StringComparison.OrdinalIgnoreCase))
                {
                    // 重新构建下推操作构建的选中行参数
                    listSelectedRowList.Add(new ListSelectedRow(primaryKeyValue, entityId, 0, billView.BillBusinessInfo.GetForm().Id)
                    {
                        EntryEntityKey = entryKey
                    });
                }
            }

            return listSelectedRowList;
        }

        /// <summary>
        /// 选单操作
        /// </summary>
        /// <param name="context">上下文对象</param>
        /// <param name="sourceBillId">源单内码，多个内码用英文逗号分隔，如果是多个内码则必须要有对应的行内码</param>
        /// <param name="sourceFormId">源单标识</param>
        /// <param name="targetFormId">目标单标识</param>
        /// <param name="dataObject">目标单数据包</param>
        /// <param name="sourceEntryKey">(可选)源单单据体（或子单据体）标识</param>
        /// <param name="sourceEntryId">(可选)源单行内码（或子单据体行内码），多个内码用英文逗号分隔</param>
        /// <param name="convertRuleId">(可选)单据转换标识（若同一源单到目标单存在多个不同的单据转换，则该参数需要指定，否则取默认的单据转换规则）</param>
        public static void Draw(Context context, string sourceBillId, string sourceFormId, string targetFormId, DynamicObject dataObject, string sourceEntryId = "", string sourceEntryKey = "", string convertRuleId = "")
        {
            List<ConvertRuleElement> convertRuleElementList = ConvertServiceHelper.GetConvertRules(context, sourceFormId, targetFormId);

            ConvertRuleElement convertRuleElement = null;

            if (string.IsNullOrWhiteSpace(convertRuleId))
            {
                convertRuleElement = convertRuleElementList.Where(p => p.Invisible == false && p.IsDefault == true).FirstOrDefault();

                if (convertRuleElement == null)
                {
                    convertRuleElement = convertRuleElementList.Where(p => p.IsDefault == true).FirstOrDefault();
                }
            }
            else
            {
                convertRuleElement = convertRuleElementList.Where(p => p.Id == convertRuleId).FirstOrDefault();
            }

            if (convertRuleElement == null)
            {
                convertRuleElement = convertRuleElementList.FirstOrDefault();
            }

            if (string.IsNullOrWhiteSpace(sourceEntryKey))
            {
                sourceEntryKey = ((DefaultConvertPolicyElement)convertRuleElement.Policies.Where(p => p.GetType().Name == "DefaultConvertPolicyElement").FirstOrDefault()).SourceEntryKey;
            }

            List<ListSelectedRow> listSelectedRowList = new List<ListSelectedRow>();

            string[] srcBillIds = sourceBillId.Split(',');
            string[] srcEntryIds = sourceEntryId.Split(',');

            if (string.IsNullOrWhiteSpace(sourceEntryId))
            {
                foreach (string srcBillId in srcBillIds)
                {
                    listSelectedRowList.Add(new ListSelectedRow(srcBillId, sourceEntryId, 0, sourceFormId));
                }
            }
            else
            {
                if (srcBillIds.Count() != srcEntryIds.Count())
                {
                    throw new KDException("", "选单参数错误，如果sourceEntryId有值，为了保证单据头和单据体行行对应，sourceBillId的单据内码数量要和sourceEntryId的行内码数量相等，比如：sourceBillId=10001,10001,10001 sourceEntryId=10023,10024,10025");
                }

                int index = 0;

                foreach (string srcEntryId in srcEntryIds)
                {
                    ListSelectedRow listSelectedRow = new ListSelectedRow(srcBillIds[index++], srcEntryId, 0, sourceFormId)
                    {
                        EntryEntityKey = sourceEntryKey
                    };

                    listSelectedRow.FieldValues.Add(sourceEntryKey, srcEntryId);

                    listSelectedRowList.Add(listSelectedRow);
                }
            }

            try
            {
                ConvertServiceHelper.Draw(context, new DrawArgs(convertRuleElement, dataObject, listSelectedRowList.ToArray()));
            }
            catch (KDExceptionValidate ex)
            {
                throw ex;
            }
            catch (KDException ex)
            {
                throw ex;
            }
            catch
            {
                throw;
            }

        }

        /// <summary>
        /// 下推操作
        /// </summary>
        /// <param name="context"></param>
        /// <param name="sourceBillId">源单内码</param>
        /// <param name="sourceFormId">源单FormId</param>
        /// <param name="targetFormId">目标单FormId</param>
        /// <param name="sourceEntryId">源单单据体内码(若源单为子单据体下推，则为子单据体内码)</param>
        /// <param name="sourceEntryKey">源单单据体Key(若源单为子单据体下推，则为子单据体key)</param>
        /// <param name="convertRuleId">单据转换标识（若同一源单到目标单存在多个不同的单据转换规则，则该参数需指定，否则取默认的单据转换规则）</param>
        /// <param name="sourceBillTypeId">源单单据类型</param>
        /// <param name="targetBillTypeId">目标单单据类型</param>
        /// <returns></returns>
        /// <exception cref="KDException"></exception>
        public static DynamicObject[] Push(Context context, string sourceBillId, string sourceFormId, string targetFormId, string sourceEntryId = "", string sourceEntryKey = "", string convertRuleId = "", string sourceBillTypeId = "", string targetBillTypeId = "")
        {
            IConvertService convertService = ServiceHelper.GetService<IConvertService>();

            List<ConvertRuleElement> convertRuleElementList = convertService.GetConvertRules(context, sourceFormId, targetFormId);

            ConvertRuleElement convertRuleElement = null;

            if (string.IsNullOrWhiteSpace(convertRuleId))
            {
                convertRuleElement = convertRuleElementList.Where(p => p.Invisible == false && p.IsDefault == true).FirstOrDefault();

                if (convertRuleElement == null)
                {
                    convertRuleElement = convertRuleElementList.Where(p => p.IsDefault == true).FirstOrDefault();
                }
            }
            else
            {
                convertRuleElement = convertRuleElementList.Where(p => p.Id == convertRuleId).FirstOrDefault();
            }

            if (convertRuleElement == null)
            {
                convertRuleElement = convertRuleElementList.FirstOrDefault();
            }

            if (string.IsNullOrWhiteSpace(sourceEntryKey))
            {
                sourceEntryKey = ((DefaultConvertPolicyElement)convertRuleElement.Policies.Where(r => r.GetType().Name == "DefaultConvertPolicyElement").FirstOrDefault()).SourceEntryKey;
            }

            if (!string.IsNullOrWhiteSpace(sourceBillTypeId))
            {
                //如果规则设置了目标单据类型，必须设置TargetBillTypeId
                Collection<ConvertPolicyElement> convertPolicyElementCollection = convertRuleElement.Policies;

                //单据类型映射
                ConvertPolicyElement convertPolicyElement = convertPolicyElementCollection.Where(p => p is BillTypeMapPolicyElement).FirstOrDefault();

                if (convertPolicyElement != null)
                {
                    if (convertPolicyElement is BillTypeMapPolicyElement billTypeMapPolicyElement)
                    {
                        Collection<BillTypeMapElement> billTypeMapElementCollection = billTypeMapPolicyElement.BillTypeMaps;

                        if (billTypeMapElementCollection != null && billTypeMapElementCollection.Count > 0)
                        {
                            foreach (BillTypeMapElement billTypeMap in billTypeMapElementCollection)
                            {
                                //单据类型如果为全部，可以写(All)
                                if (billTypeMap.SourceBillTypeId == sourceBillTypeId || billTypeMap.SourceBillTypeId == "(All)")
                                {
                                    targetBillTypeId = billTypeMap.TargetBillTypeId;
                                    continue;
                                }
                            }
                        }
                    }
                }
            }

            ConvertOperationResult convertOperationResult = null;

            List<ListSelectedRow> listSelectedRowList = new List<ListSelectedRow>();

            string[] srcBillIds = sourceBillId.Split(',');
            string[] srcEntryIds = sourceEntryId.Split(',');

            if (string.IsNullOrWhiteSpace(sourceEntryId))
            {
                foreach (string srcBillId in srcBillIds)
                {
                    listSelectedRowList.Add(new ListSelectedRow(srcBillId, sourceEntryId, 0, sourceFormId));
                }
            }
            else
            {
                if (srcBillIds.Count() != srcEntryIds.Count())
                {
                    throw new KDException("", "下推参数错误，如果sourceEntryId有值，为了保证单据头和单据体行行对应，sourceBillId的单据内码数量要和sourceEntryId的行内码数量相等，比如：sourceBillId=10001,10001,10001 sourceEntryId=10023,10024,10025");
                }

                int index = 0;

                foreach (string srcEntryId in srcEntryIds)
                {
                    ListSelectedRow listSelectedRow = new ListSelectedRow(srcBillIds[index++], srcEntryId, 0, sourceFormId)
                    {
                        EntryEntityKey = sourceEntryKey
                    };

                    listSelectedRow.FieldValues.Add(sourceEntryKey, srcEntryId);

                    listSelectedRowList.Add(listSelectedRow);
                }
            }
            try
            {
                PushArgs pushArgs = new PushArgs(convertRuleElement, listSelectedRowList.ToArray())
                {
                    // 请设定目标单据单据类型。如无单据类型，可以空字符
                    TargetBillTypeId = targetBillTypeId,
                    // 请设定目标单据主业务组织。如无主业务组织，可以为0
                    TargetOrgId = context.CurrentOrganizationInfo.ID,
                    // 可以传递额外附加的参数给单据转换插件，如无此需求，可以忽略
                    CustomParams = null,
                };

                //执行下推操作，并获取下推结果
                convertOperationResult = convertService.Push(context, pushArgs, OperateOption.Create());
            }
            catch (KDExceptionValidate ex)
            {
                throw ex;
            }
            catch (KDException ex)
            {
                throw ex;
            }
            catch
            {
                throw;
            }

            // 获取生成的目标单据数据包
            return (from p in convertOperationResult.TargetDataEntities select p.DataEntity).ToArray();
        }
    }
}