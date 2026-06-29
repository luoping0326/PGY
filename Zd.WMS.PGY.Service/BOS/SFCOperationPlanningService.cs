using Kingdee.BOS;
using Kingdee.BOS.App.Data;
using Kingdee.BOS.Orm.DataEntity;
using Kingdee.BOS.ServiceHelper;
using System;
using System.Collections.Generic;
using System.Linq;
using Zd.WMS.PGY.Core;
using Zd.WMS.PGY.Dto.BOS;
using Zd.WMS.PGY.Model.BOS.BD;
using Zd.WMS.PGY.Model.BOS.OEM;
using Zd.WMS.PGY.Service.Base;
using Zd.WMS.PGY.Util;

namespace Zd.WMS.PGY.Service.BOS
{
    /// <summary>
    /// 工序计划
    /// </summary>

    public class SFCOperationPlanningService : BaseService
    {

        /// <summary>
        /// 构造函数
        /// </summary>
        /// <param name="context">上下文对象</param>
        public SFCOperationPlanningService(Context context) : base(context, FormConstants.SFC_OperationPlanning)
        {

        }

        /// <summary>
        /// 创建SFCOperationPlanning
        /// </summary>
        /// <returns></returns>
        public virtual SFCOperationPlanning CreateSFCOperationPlanning()
        {
            return new SFCOperationPlanning(new DynamicObject(this.BusinessInfo.GetDynamicObjectType()), this.Context);
        }

        /// <summary>
        /// 加载ById
        /// </summary>
        /// <param name="pkId">主键内码</param>
        /// <returns></returns>
        public virtual SFCOperationPlanning LoadById(long pkId)
        {
            if (pkId > 0)
            {
                DynamicObject dynamicObject = base.LoadSingle(pkId);

                if (dynamicObject != null)
                {
                    return new SFCOperationPlanning(dynamicObject, this.Context);
                }
            }

            return null;
        }

        /// <summary>
        /// 加载ByIdList
        /// </summary>
        /// <param name="pkIdList">pkIdList</param>
        /// <returns></returns>
        public virtual List<SFCOperationPlanning> LoadByIdList(List<long> pkIdList)
        {
            if (pkIdList != null && pkIdList.Count > 0)
            {
                DynamicObject[] dynamicObjectCollection = base.LoadByFilterString($"FID IN ({string.Join(",", pkIdList)})");

                if (dynamicObjectCollection != null && dynamicObjectCollection.Length > 0)
                {
                    return InstanceHelper.BatchInstanceModel<SFCOperationPlanning>(dynamicObjectCollection, this.Context).OrderBy(p => p.BillNo).ToList();
                }
            }

            return new List<SFCOperationPlanning>();
        }

        /// <summary>
        /// 根据工序计划单据编号获取数据
        /// </summary>
        /// <param name="optPlanBillNo"></param>
        /// <returns></returns>
        public virtual DynamicObject GetOptPlanInfoByBillNo(string optPlanBillNo)
        {
            if (!string.IsNullOrWhiteSpace(optPlanBillNo))
            {
                string sql = string.Format($@"/*dialect*/
SELECT TOP 1 A.FID,
             A.FPRODUCTID,
             A.FMOUNITID,
             A.FAUXPROPID,
             A.FLOT_TEXT,
             '1' + A.FPRODUCTTYPE AS FPRODUCTTYPE,
             A.FMOQTY,
             B.FSEQQTY
FROM   T_SFC_OPERPLANNING A
       LEFT JOIN T_SFC_OPERPLANNINGSEQ B
              ON B.FID = A.FID
                 AND B.FSEQTYPE = 'M' 
WHERE  A.FBILLNO = '{optPlanBillNo}'
ORDER  BY B.FSEQ 
");

                DynamicObjectCollection dynamicObjects = DBUtils.ExecuteDynamicObject(this.Context, sql);

                if (dynamicObjects != null && dynamicObjects.Count() > 0)
                {
                    return dynamicObjects[0];
                }
            }

            return null;
        }

        /// <summary>
        /// 获取PlanningControlInfo
        /// </summary>
        /// <param name="operationPlanningDetailId">operationPlanningDetailId</param>
        /// <returns></returns>
        public SFCOperationPlanningControlType GetPlanningControlInfo(long operationPlanningDetailId)
        {
            if (operationPlanningDetailId > 0)
            {
                string sql = string.Format($@"/*dialect*/
SELECT
    t1.FISFIRSTPIECEINSPECT AS IsFirstInspect,
    t2.FFIRSTINSPECTCONTROL AS FirstInspectControl,
	t1.FINSPECTSTATUS AS InspectStatus
FROM T_SFC_OPERPLANNINGDETAIL t1
INNER JOIN T_SFC_OPERPLANNINGDETAIL_D AS t2 ON t2.FDETAILID = t1.FDETAILID
WHERE t1.FDETAILID = {operationPlanningDetailId};");

                DynamicObjectCollection dynamicObjectCollection = DBUtils.ExecuteDynamicObject(this.Context, sql);

                if (dynamicObjectCollection != null && dynamicObjectCollection.Count() > 0)
                {
                    return new SFCOperationPlanningControlType()
                    {
                        IsFirstInspect = dynamicObjectCollection[0]["IsFirstInspect"].ToString() == "1",
                        InspectControlType = dynamicObjectCollection[0]["FirstInspectControl"].ToString(),
                        InspectStatus = dynamicObjectCollection[0]["InspectStatus"].ToString()
                    };
                }
            }

            return null;
        }

        /// <summary>
        /// 获取工序计划单据类型参数信息Sql语句
        /// </summary>
        /// <returns></returns>
        public virtual string GetSFCOperationPlanningBillTypeParameterSql()
        {
            string strSql = string.Empty;

            string reportSequenceControlKey = "RptSequence";

            string reportQuantityControlKey = "RptQtyControl";

            List<string> parameterNameList = new List<string> { reportSequenceControlKey, reportQuantityControlKey };

            List<BillTypeParameter> billTypeParameterList = ParameterHelper.GetBillTypeParamterListByBillFormId(this.Context, FormConstants.SFC_OperationPlanning, parameterNameList);

            if (billTypeParameterList != null && billTypeParameterList.Count > 0)
            {
                foreach (BillTypeParameter billTypeParameter in billTypeParameterList)
                {
                    if (!string.IsNullOrWhiteSpace(strSql))
                    {
                        strSql += " UNION ALL ";
                    }

                    string reportSequenceControlValue = billTypeParameter.KeyValuePairList.Find(p => p.Key.Equals(reportSequenceControlKey, StringComparison.OrdinalIgnoreCase)).Value.ToString();

                    string reportQuantityControlValue = billTypeParameter.KeyValuePairList.Find(p => p.Key.Equals(reportQuantityControlKey, StringComparison.OrdinalIgnoreCase)).Value.ToString();

                    strSql += $"SELECT '{billTypeParameter.BillTypeId}' AS FBILLTYPE, '{reportSequenceControlValue}' AS FREPORTSEQUENCECONTROL, '{reportQuantityControlValue}' AS FREPORTQTYCONTROL";
                }
            }

            return strSql;
        }

        /// <summary>
        /// 获取工序计划完整信息（工序计划、工序序列、本道工序、下道工序）集合
        /// </summary>
        /// <param name="query"></param>
        /// <returns></returns>
        public virtual List<SFCOperationPlanningFullOutput> GetSFCOperationPlanningFullOutputList(SFCOperationPlanningFullQuery query)
        {
            if (query == null)
            {
                throw new ValidateException("查询信息不能为空！");
            }

            if (string.IsNullOrWhiteSpace(query.OperateType))
            {
                throw new ValidateException("操作类型不能为空！");
            }

            if (string.IsNullOrWhiteSpace(SFC_OperationPlanning_OperateTypeEnum.GetName(query.OperateType)))
            {
                throw new ValidateException("操作类型信息无效！");
            }

            if (!(query.OrgId > 0))
            {
                throw new ValidateException("加工组织不能为空！");
            }

            string billTypeParameterSql = GetSFCOperationPlanningBillTypeParameterSql();

            string whereString1 = $"t1.FDOCUMENTSTATUS = '{DocumentStatusEnum.已审核}'";

            if (query.Id > 0)
            {
                whereString1 += $" AND t1.FID = {query.Id}";
            }

            if (query.IdList != null && query.IdList.Count > 0)
            {
                whereString1 += $" AND t1.FID IN ({string.Join(",", query.IdList)})";
            }

            if (!string.IsNullOrWhiteSpace(query.BillNo))
            {
                whereString1 += $" AND t1.FBILLNO = '{query.BillNo}'";
            }

            if (query.BillNoList != null && query.BillNoList.Count > 0)
            {
                whereString1 += $" AND t1.FBILLNO IN ('{string.Join("','", query.BillNoList)}')";
            }

            if (query.OrgId > 0)
            {
                whereString1 += $" AND t5.FPROCESSORGID = {query.OrgId}";
            }

            if (query.DepartmentId > 0)
            {
                whereString1 += $" AND t5.FDEPARTMENTID = {query.DepartmentId}";
            }

            if (query.WorkCenterId > 0)
            {
                whereString1 += $" AND t5.FWORKCENTERID = {query.WorkCenterId}";
            }

            if (query.ProcessId > 0)
            {
                whereString1 += $" AND t5.FPROCESSID = {query.ProcessId}";
            }

            whereString1 += $" AND t5.FOPERCANCEL = '{ForbidStatusEnum.否}'";

            whereString1 += $" AND t11.FREPORTMODE <> '{(int)ENG_OptCtrlCode_ReportModeEnum.不用汇报}'";

            string whereString2 = string.Empty;

            if (query.OperateType.Equals(SFC_OperationPlanning_OperateTypeEnum.工序汇报, StringComparison.OrdinalIgnoreCase))
            {
                whereString1 += $" AND t5.FOPERSTATUS IN ('{(int)SFC_OperationPlanning_OperStatusEnum.下达}', '{(int)SFC_OperationPlanning_OperStatusEnum.开工}', '{(int)SFC_OperationPlanning_OperStatusEnum.完工}')";

                //委外（不勾选）
                whereString1 += $" AND t7.FISOUTSRC = '{(int)BooleanEnum.否}'";

                //(工序计划单据类型：工序汇报/转移顺序控制 <> 严格控制 AND 工序计划单据类型：报工数量允许大于订单 <> 严格控制)
                //OR ((工序计划单据类型：工序汇报 / 转移顺序控制 = 严格控制 OR 工序计划单据类型：报工数量允许大于订单 = 严格控制) AND (((CASE WHEN 首道工序 AND 转入数量 <= 0.00 THEN 工序数量 ELSE 转入数量 END) + 可超额汇报数量) > 汇报选单数量))
                whereString2 += $"(t1.FREPORTSEQUENCECONTROL <> '{ERPReportControlEnum.严格控制}' AND t1.FREPORTQTYCONTROL <> '{ERPReportControlEnum.严格控制}') OR ((t1.FREPORTSEQUENCECONTROL = '{ERPReportControlEnum.严格控制}' OR t1.FREPORTQTYCONTROL = '{ERPReportControlEnum.严格控制}') AND (((CASE WHEN t1.FISFIRSTPROCESS = '1' AND t1.FTRANSINQTY <= 0.00 THEN t1.FOPERQTY ELSE t1.FTRANSINQTY END) + t1.FOPEREXCESSCTRLQTY) > t1.FREPORTQTY))";
            }
            else if (query.OperateType.Equals(SFC_OperationPlanning_OperateTypeEnum.工序转移, StringComparison.OrdinalIgnoreCase))
            {
                whereString1 += $" AND t5.FOPERSTATUS IN ('{(int)SFC_OperationPlanning_OperStatusEnum.开工}', '{(int)SFC_OperationPlanning_OperStatusEnum.完工}')";

                //委外（不勾选）
                whereString1 += $" AND t7.FISOUTSRC = '{(int)BooleanEnum.否}'";

                //(工序计划单据类型：工序汇报/转移顺序控制 <> 严格控制 AND 工序计划单据类型：报工数量允许大于订单 <> 严格控制)
                //OR ((工序计划单据类型：工序汇报 / 转移顺序控制 = 严格控制 OR 工序计划单据类型：报工数量允许大于订单 = 严格控制) AND (合格数量 > 转移选单数量))
                whereString2 += $"(t1.FREPORTSEQUENCECONTROL <> '{ERPReportControlEnum.严格控制}' AND t1.FREPORTQTYCONTROL <> '{ERPReportControlEnum.严格控制}') OR ((t1.FREPORTSEQUENCECONTROL = '{ERPReportControlEnum.严格控制}' OR t1.FREPORTQTYCONTROL = '{ERPReportControlEnum.严格控制}') AND (t1.FQUALIFIEDQTY > t1.FTRANSSELQTY))";
            }
            else if (query.OperateType.Equals(SFC_OperationPlanning_OperateTypeEnum.返修汇报, StringComparison.OrdinalIgnoreCase))
            {
                whereString1 += $" AND t5.FOPERSTATUS IN ('{(int)SFC_OperationPlanning_OperStatusEnum.下达}', '{(int)SFC_OperationPlanning_OperStatusEnum.开工}', '{(int)SFC_OperationPlanning_OperStatusEnum.完工}')";

                //委外（不勾选）
                whereString1 += $" AND t7.FISOUTSRC = '{(int)BooleanEnum.否}'";

                //待返修数量 > 返修汇报选单数量
                whereString1 += $" AND t9.FREWORKQTY > t9.FRESELQTY";

                //工序控制码：返修方式 <> 返修工作台
                whereString1 += $" AND t11.FREWORKTYPE <> '{(int)ENG_OptCtrlCode_ReworkTypeEnum.返修工作台}'";
            }
            else if (query.OperateType.Equals(SFC_OperationPlanning_OperateTypeEnum.委外转出, StringComparison.OrdinalIgnoreCase))
            {
                whereString1 += $" AND t5.FOPERSTATUS IN ('{(int)SFC_OperationPlanning_OperStatusEnum.开工}', '{(int)SFC_OperationPlanning_OperStatusEnum.完工}')";

                //委外（不勾选）
                whereString1 += $" AND t7.FISOUTSRC = '{(int)BooleanEnum.否}'";

                //(工序计划单据类型：工序汇报/转移顺序控制 <> 严格控制 AND 工序计划单据类型：报工数量允许大于订单 <> 严格控制)
                //OR ((工序计划单据类型：工序汇报 / 转移顺序控制 = 严格控制 OR 工序计划单据类型：报工数量允许大于订单 = 严格控制) AND (合格数量 > 转移选单数量))
                whereString2 += $"(t1.FREPORTSEQUENCECONTROL <> '{ERPReportControlEnum.严格控制}' AND t1.FREPORTQTYCONTROL <> '{ERPReportControlEnum.严格控制}') OR ((t1.FREPORTSEQUENCECONTROL = '{ERPReportControlEnum.严格控制}' OR t1.FREPORTQTYCONTROL = '{ERPReportControlEnum.严格控制}') AND (t1.FQUALIFIEDQTY > t1.FTRANSSELQTY))";
            }
            else if (query.OperateType.Equals(SFC_OperationPlanning_OperateTypeEnum.委外转入, StringComparison.OrdinalIgnoreCase))
            {
                whereString1 += $" AND t5.FOPERSTATUS IN ('{(int)SFC_OperationPlanning_OperStatusEnum.下达}', '{(int)SFC_OperationPlanning_OperStatusEnum.开工}', '{(int)SFC_OperationPlanning_OperStatusEnum.完工}')";

                //委外（勾选）
                whereString1 += $" AND t7.FISOUTSRC = '{(int)BooleanEnum.是}'";

                //(工序计划单据类型：工序汇报/转移顺序控制 <> 严格控制 AND 工序计划单据类型：报工数量允许大于订单 <> 严格控制)
                //OR ((工序计划单据类型：工序汇报 / 转移顺序控制 = 严格控制 OR 工序计划单据类型：报工数量允许大于订单 = 严格控制) AND ((转入数量+ 可超额汇报数量) > 转移选单数量))
                whereString2 += $"(t1.FREPORTSEQUENCECONTROL <> '{ERPReportControlEnum.严格控制}' AND t1.FREPORTQTYCONTROL <> '{ERPReportControlEnum.严格控制}') OR ((t1.FREPORTSEQUENCECONTROL = '{ERPReportControlEnum.严格控制}' OR t1.FREPORTQTYCONTROL = '{ERPReportControlEnum.严格控制}') AND ((t1.FTRANSINQTY + t1.FOPEREXCESSCTRLQTY) > t1.FTRANSSELQTY))";
            }

            List<SFCOperationPlanningFullOutput> operationPlanningFullOutputList = this.GetSFCOperationPlanningFullOutputList(query.OperateType, billTypeParameterSql, whereString1, whereString2);

            if (operationPlanningFullOutputList != null && operationPlanningFullOutputList.Count > 0)
            {
                operationPlanningFullOutputList = this.FillNextDetailDataToSFCOperationPlanningFullOutputList(query.OperateType, billTypeParameterSql, operationPlanningFullOutputList);

                if (query.OperateType.Equals(SFC_OperationPlanning_OperateTypeEnum.工序转移, StringComparison.OrdinalIgnoreCase))
                {
                    //下道工序的委外（不勾选）
                    operationPlanningFullOutputList = operationPlanningFullOutputList.FindAll(p => !p.NextIsOutSrc);
                }
                else if (query.OperateType.Equals(SFC_OperationPlanning_OperateTypeEnum.委外转出, StringComparison.OrdinalIgnoreCase))
                {
                    //下道工序的委外（勾选）
                    operationPlanningFullOutputList = operationPlanningFullOutputList.FindAll(p => p.NextIsOutSrc);
                }
            }

            return operationPlanningFullOutputList;
        }

        /// <summary>
        /// 加载下道工序信息到工序计划完整信息（工序计划、工序序列、本道工序、下道工序）集合
        /// </summary>
        /// <param name="operateType"></param>
        /// <param name="billTypeParameterSql"></param>
        /// <param name="operationPlanningFullOutputList"></param>
        /// <returns></returns>
        public virtual List<SFCOperationPlanningFullOutput> FillNextDetailDataToSFCOperationPlanningFullOutputList(string operateType, string billTypeParameterSql, List<SFCOperationPlanningFullOutput> operationPlanningFullOutputList)
        {
            if (!(operationPlanningFullOutputList != null && operationPlanningFullOutputList.Count > 0))
            {
                return operationPlanningFullOutputList;
            }

            List<long> operationPlanningEntryIdList = operationPlanningFullOutputList.Where(p => p.EntryId > 0).Select(p => p.EntryId).Distinct().ToList();

            if (!(operationPlanningEntryIdList != null && operationPlanningEntryIdList.Count > 0))
            {
                return operationPlanningFullOutputList;
            }

            List<SFCOperationPlanningFullOutput> operationPlanningFullOutputNextList = this.GetSFCOperationPlanningFullOutputListBySFCOperationPlanningEntryIdList(operateType, billTypeParameterSql, operationPlanningEntryIdList);

            if (!(operationPlanningFullOutputNextList != null && operationPlanningFullOutputNextList.Count > 0))
            {
                return operationPlanningFullOutputList;
            }

            foreach (SFCOperationPlanningFullOutput operationPlanningFullOutputItem in operationPlanningFullOutputList)
            {
                SFCOperationPlanningFullOutput operationPlanningFullOutputNext = operationPlanningFullOutputNextList.Find(p => p.Id == operationPlanningFullOutputItem.Id && p.EntryId == operationPlanningFullOutputItem.EntryId && !p.ReportMode.Equals(Convert.ToString((int)ENG_OptCtrlCode_ReportModeEnum.不用汇报), StringComparison.OrdinalIgnoreCase) && p.OperNumber > operationPlanningFullOutputItem.OperNumber);

                if (!(operationPlanningFullOutputNext != null && operationPlanningFullOutputNext.DetailId > 0))
                {
                    continue;
                }

                #region 下道工序
                //====================================================================================================

                operationPlanningFullOutputItem.NextDetailId = operationPlanningFullOutputNext.DetailId;

                operationPlanningFullOutputItem.NextOperStatus = operationPlanningFullOutputNext.OperStatus;
                operationPlanningFullOutputItem.NextOperStatusName = operationPlanningFullOutputNext.OperStatusName;

                operationPlanningFullOutputItem.NextOperCancel = operationPlanningFullOutputNext.OperCancel;
                operationPlanningFullOutputItem.NextOperCancelName = operationPlanningFullOutputNext.OperCancelName;

                operationPlanningFullOutputItem.NextOperNumber = operationPlanningFullOutputNext.OperNumber;

                operationPlanningFullOutputItem.NextProcessOrgId = operationPlanningFullOutputNext.ProcessOrgId;
                operationPlanningFullOutputItem.NextProcessOrgNumber = operationPlanningFullOutputNext.ProcessOrgNumber;
                operationPlanningFullOutputItem.NextProcessOrgName = operationPlanningFullOutputNext.ProcessOrgName;

                operationPlanningFullOutputItem.NextDepartmentId = operationPlanningFullOutputNext.DepartmentId;
                operationPlanningFullOutputItem.NextDepartmentNumber = operationPlanningFullOutputNext.DepartmentNumber;
                operationPlanningFullOutputItem.NextDepartmentName = operationPlanningFullOutputNext.DepartmentName;
                operationPlanningFullOutputItem.NextDepartmentFullName = operationPlanningFullOutputNext.DepartmentFullName;

                operationPlanningFullOutputItem.NextWorkCenterId = operationPlanningFullOutputNext.WorkCenterId;
                operationPlanningFullOutputItem.NextWorkCenterNumber = operationPlanningFullOutputNext.WorkCenterNumber;
                operationPlanningFullOutputItem.NextWorkCenterName = operationPlanningFullOutputNext.WorkCenterName;

                operationPlanningFullOutputItem.NextProcessId = operationPlanningFullOutputNext.ProcessId;
                operationPlanningFullOutputItem.NextProcessNumber = operationPlanningFullOutputNext.ProcessNumber;
                operationPlanningFullOutputItem.NextProcessName = operationPlanningFullOutputNext.ProcessName;

                operationPlanningFullOutputItem.NextOperDescription = operationPlanningFullOutputNext.OperDescription;

                operationPlanningFullOutputItem.NextOptCtrlCodeId = operationPlanningFullOutputNext.OptCtrlCodeId;
                operationPlanningFullOutputItem.NextOptCtrlCodeNumber = operationPlanningFullOutputNext.OptCtrlCodeNumber;
                operationPlanningFullOutputItem.NextOptCtrlCodeName = operationPlanningFullOutputNext.OptCtrlCodeName;

                operationPlanningFullOutputItem.NextCheckType = operationPlanningFullOutputNext.CheckType;
                operationPlanningFullOutputItem.NextCheckTypeName = operationPlanningFullOutputNext.CheckTypeName;

                operationPlanningFullOutputItem.NextReworkType = operationPlanningFullOutputNext.ReworkType;
                operationPlanningFullOutputItem.NextReworkTypeName = operationPlanningFullOutputNext.ReworkTypeName;

                operationPlanningFullOutputItem.NextReportMode = operationPlanningFullOutputNext.ReportMode;
                operationPlanningFullOutputItem.NextReportModeName = operationPlanningFullOutputNext.ReportModeName;

                operationPlanningFullOutputItem.NextReportSequenceControl = operationPlanningFullOutputNext.ReportSequenceControl;
                operationPlanningFullOutputItem.NextReportSequenceControlName = operationPlanningFullOutputNext.ReportSequenceControlName;

                operationPlanningFullOutputItem.NextReportQuantityControl = operationPlanningFullOutputNext.ReportQuantityControl;
                operationPlanningFullOutputItem.NextReportQuantityControlName = operationPlanningFullOutputNext.ReportQuantityControlName;

                operationPlanningFullOutputItem.NextScanFeatureCode = operationPlanningFullOutputNext.ScanFeatureCode;
                operationPlanningFullOutputItem.NextScanFeatureCodeName = operationPlanningFullOutputNext.ScanFeatureCodeName;

                operationPlanningFullOutputItem.NextIsOutSrc = operationPlanningFullOutputNext.IsOutSrc;
                operationPlanningFullOutputItem.NextIsOutSrcName = operationPlanningFullOutputNext.IsOutSrcName;

                operationPlanningFullOutputItem.NextOperQty = operationPlanningFullOutputNext.OperQty;
                operationPlanningFullOutputItem.NextOperExcessCtrlQty = operationPlanningFullOutputNext.OperExcessCtrlQty;
                operationPlanningFullOutputItem.NextTransInQty = operationPlanningFullOutputNext.TransInQty;
                operationPlanningFullOutputItem.NextReportQty = operationPlanningFullOutputNext.ReportQty;
                operationPlanningFullOutputItem.NextQualifiedQty = operationPlanningFullOutputNext.QualifiedQty;
                operationPlanningFullOutputItem.NextUnqualifiedQty = operationPlanningFullOutputNext.UnqualifiedQty;
                operationPlanningFullOutputItem.NextIndustrialWasteQty = operationPlanningFullOutputNext.IndustrialWasteQty;
                operationPlanningFullOutputItem.NextMaterialWasteQty = operationPlanningFullOutputNext.MaterialWasteQty;
                operationPlanningFullOutputItem.NextWastageQty = operationPlanningFullOutputNext.WastageQty;
                operationPlanningFullOutputItem.NextTransSelQty = operationPlanningFullOutputNext.TransSelQty;
                operationPlanningFullOutputItem.NextTransOutQty = operationPlanningFullOutputNext.TransOutQty;

                operationPlanningFullOutputItem.NextReworkQty = operationPlanningFullOutputNext.ReworkQty;
                operationPlanningFullOutputItem.NextReworkSelQty = operationPlanningFullOutputNext.ReworkSelQty;
                operationPlanningFullOutputItem.NextReworkFinishQty = operationPlanningFullOutputNext.ReworkFinishQty;
                operationPlanningFullOutputItem.NextReworkTransOutQty = operationPlanningFullOutputNext.ReworkTransOutQty;

                operationPlanningFullOutputItem.NextOperUnitId = operationPlanningFullOutputNext.OperUnitId;
                operationPlanningFullOutputItem.NextOperUnitNumber = operationPlanningFullOutputNext.OperUnitNumber;
                operationPlanningFullOutputItem.NextOperUnitName = operationPlanningFullOutputNext.OperUnitName;

                operationPlanningFullOutputItem.NextKeyOper = operationPlanningFullOutputNext.KeyOper;
                operationPlanningFullOutputItem.NextKeyOperName = operationPlanningFullOutputNext.KeyOperName;

                operationPlanningFullOutputItem.NextOperPlanStartTime = operationPlanningFullOutputNext.OperPlanStartTime;
                operationPlanningFullOutputItem.NextOperPlanFinishTime = operationPlanningFullOutputNext.OperPlanFinishTime;

                //====================================================================================================
                #endregion
            }

            return operationPlanningFullOutputList;
        }

        /// <summary>
        /// 获取工序计划完整信息（工序计划、工序序列、本道工序、下道工序）集合
        /// </summary>
        /// <param name="operateType"></param>
        /// <param name="billTypeParameterSql"></param>
        /// <param name="whereString1"></param>
        /// <returns></returns>
        public virtual List<SFCOperationPlanningFullOutput> GetSFCOperationPlanningFullOutputList(string operateType, string billTypeParameterSql, string whereString1, string whereString2 = "")
        {
            if (!string.IsNullOrWhiteSpace(whereString1))
            {
                whereString1 = $"WHERE {whereString1}";
            }

            if (!string.IsNullOrWhiteSpace(whereString2))
            {
                whereString2 = $"WHERE {whereString2}";
            }

            string strSql = $@"/*dialect*/
--单据类型参数集合
IF(OBJECT_ID('tempdb..#BillTypeParameter') IS NOT NULL)
BEGIN
	DROP TABLE #BillTypeParameter;
END;

--检验方式（1：免检）
DECLARE @CheckType1 AS CHAR(1);
SET @CheckType1 = '1';
--检验方式（2：车间检验）
DECLARE @CheckType2 AS CHAR(1);
SET @CheckType2 = '2';
--检验方式（3：质量检验）
DECLARE @CheckType3 AS CHAR(1);
SET @CheckType3 = '3';

--返修方式（1：返修工作台）
DECLARE @ReworkType1 AS CHAR(1);
SET @ReworkType1 = '1';
--返修方式（2：直接返修）
DECLARE @ReworkType2 AS CHAR(1);
SET @ReworkType2 = '2';
--返修方式（3：不控制）
DECLARE @ReworkType3 AS CHAR(1);
SET @ReworkType3 = '3';

--返修方式（10：必须汇报）
DECLARE @ReportMode10 AS CHAR(2);
SET @ReportMode10 = '10';
--返修方式（20：可选汇报）
DECLARE @ReportMode20 AS CHAR(2);
SET @ReportMode20 = '20';
--返修方式（40：不用汇报）
DECLARE @ReportMode40 AS CHAR(2);
SET @ReportMode40 = '40';

--工序汇报/转移顺序控制（A：不控制）
DECLARE @ReportSequenceControlA AS CHAR(1);
SET @ReportSequenceControlA = 'A';
--工序汇报/转移顺序控制（B：警告）
DECLARE @ReportSequenceControlB AS CHAR(1);
SET @ReportSequenceControlB = 'B';
--工序汇报/转移顺序控制（C：严格控制）
DECLARE @ReportSequenceControlC AS CHAR(1);
SET @ReportSequenceControlC = 'C';

--报工数量允许大于订单（A：不控制）
DECLARE @ReportQuantityControlA AS CHAR(1);
SET @ReportQuantityControlA = 'A';
--报工数量允许大于订单（B：警告）
DECLARE @ReportQuantityControlB AS CHAR(1);
SET @ReportQuantityControlB = 'B';
--报工数量允许大于订单（C：严格控制）
DECLARE @ReportQuantityControlC AS CHAR(1);
SET @ReportQuantityControlC = 'C';

--获取单据类型参数集合
WITH TemporaryTable
AS
(
	{billTypeParameterSql}
)
SELECT t.*
INTO   #BillTypeParameter
FROM   TemporaryTable AS t;

--获取工序计划信息集合
WITH TemporaryTable
AS
(
	SELECT t1.FID,
		   t1.FBILLNO,
		   t1.FBILLTYPE,

		   t1.FMOID,
		   t1.FMONUMBER,
		   t1.FMOENTRYID,
		   t1.FMOENTRYSEQ,

		   t2.FPRODUCETYPE,

		   t1.FPRODUCTID,

		   t1.FAUXPROPID,

		   t1.FMOQTY,

		   t1.FMOUNITID,

		   t1.FPLANSTARTTIME,
		   t1.FPLANFINISHTIME,

		   t3.FENTRYID,
		   t3.FSEQNUMBER,
		   t4.FSEQNAME,
		   t3.FSEQTYPE,
		   t3.FSEQALIGNMENT,
		   t3.FSEQREFER,
		   t3.FSEQOUT,
		   t3.FSEQIN,
		   t3.FSEQQTY,
		   t3.FSEQPLANSTARTTIME,
		   t3.FSEQPLANFINISHTIME,

		   t5.FDETAILID,
		   t5.FOPERSTATUS,
		   t5.FOPERCANCEL,
		   t5.FOPERNUMBER,

		   t5.FPROCESSORGID,

		   t5.FDEPARTMENTID,

		   t5.FWORKCENTERID,

		   t5.FPROCESSID,

		   t6.FOPERDESCRIPTION,

		   t5.FOPTCTRLCODEID,

		   t5.FSCANFEATURECODE,
		   t7.FISOUTSRC,

		   t5.FOPERQTY,                       --工序数量
		   t9.FOPEREXCESSCTRLQTY,             --可超额汇报数量
		   t8.FTRANSINQTY,                    --转入数量
		   t8.FREPORTQTY,                     --汇报选单数量
		   t8.FQUALIFIEDQTY,                  --合格数量
		   t8.FUNQUALIFIEDQTY,                --废品数量
		   t8.FSCRAPQTY,                      --工废数量
		   t8.FMATSCRAPQTY,                   --料废数量
		   t9.FWASTAGEQTY,                    --损耗数量
		   t8.FTRANSSELQTY,                   --转移选单数量
		   t8.FTRANSOUTQTY,                   --转出数量

		   t9.FREWORKQTY,                     --待返修数量
		   t9.FRESELQTY,                      --返修汇报选单数量
		   t9.FREFINISHQTY,                   --返修汇报完工数量
		   t9.FRETRANSOUTQTY,                 --返修转出数量

		   t5.FOPERUNITID,                    --工序控制码内码
		   t11.FCHECKTYPE,                    --工序控制码内码->检验方式
		   t11.FREWORKTYPE,                   --工序控制码内码->返修方式
		   t11.FREPORTMODE,                   --工序控制码内码->汇报方式
		   t5.FISFIRSTPIECEINSPECT,           --是否要首检
		   t5.FINSPECTSTATUS,                 --首检状态
		   ( CASE
			   WHEN t11.FREPORTSEQUENCECONTROL IN ('{ERPReportControlEnum.不控制}', '{ERPReportControlEnum.警告}', '{ERPReportControlEnum.严格控制}') THEN t11.FREPORTSEQUENCECONTROL
			   ELSE t12.FREPORTSEQUENCECONTROL
			 END ) AS FREPORTSEQUENCECONTROL, --工序汇报/转移顺序控制
		   t12.FREPORTQTYCONTROL,             --报工数量允许大于订单

		   t5.FKEYOPER,
		   t5.FOPERPLANSTARTTIME,
		   t5.FOPERPLANFINISHTIME,

		   ( CASE
			   WHEN EXISTS(SELECT 1
						   FROM   T_SFC_OPERPLANNINGDETAIL AS t
						   WHERE  t5.FENTRYID = t.FENTRYID
								  AND t5.FOPERNUMBER > t.FOPERNUMBER) THEN '0'
			   ELSE '1'
			 END ) AS FISFIRSTPROCESS
	FROM   T_SFC_OPERPLANNING AS t1
		   INNER JOIN T_SFC_OPERPLANNING_A AS t2
			 ON t1.FID = t2.FID

		   INNER JOIN T_SFC_OPERPLANNINGSEQ AS t3
			 ON t1.FID = t3.FID
		   INNER JOIN T_SFC_OPERPLANNINGSEQ_L AS t4
			 ON t3.FENTRYID = t4.FENTRYID
				AND t4.FLOCALEID = 2052

		   INNER JOIN T_SFC_OPERPLANNINGDETAIL AS t5
			 ON t3.FENTRYID = t5.FENTRYID
		   INNER JOIN T_SFC_OPERPLANNINGDETAIL_L AS t6
			 ON t5.FDETAILID = t6.FDETAILID
				AND t6.FLOCALEID = 2052
		   INNER JOIN T_SFC_OPERPLANNINGDETAIL_A AS t7
			 ON t5.FDETAILID = t7.FDETAILID
		   INNER JOIN T_SFC_OPERPLANNINGDETAIL_B AS t8
			 ON t5.FDETAILID = t8.FDETAILID
		   INNER JOIN T_SFC_OPERPLANNINGDETAIL_D AS t9
			 ON t5.FDETAILID = t9.FDETAILID

		   INNER JOIN T_ENG_OPTCTRLCODE AS t11
			 ON t5.FOPTCTRLCODEID = t11.FID
		   INNER JOIN #BillTypeParameter AS t12
			 ON t1.FBILLTYPE = t12.FBILLTYPE
	{whereString1}
)
SELECT t1.*,

       ISNULL(t11.FNUMBER, '')        AS FPRODUCTNUMBER,
	   ISNULL(t12.FNAME, '')          AS FPRODUCTNAME,
	   ISNULL(t12.FSPECIFICATION, '') AS FSPECIFICATION,

	   ISNULL(t21.FNUMBER, '')        AS FMOUNITNUMBER,
	   ISNULL(t22.FNAME, '')          AS FMOUNITNAME,

	   ISNULL(t31.FNUMBER, '')        AS FPROCESSORGNUMBER,
	   ISNULL(t32.FNAME, '')          AS FPROCESSORGNAME,

	   ISNULL(t41.FNUMBER, '')        AS FDEPARTMENTNUMBER,
	   ISNULL(t42.FNAME, '')          AS FDEPARTMENTNAME,
	   ISNULL(t42.FFULLNAME, '')      AS FDEPARTMENTFULLNAME,

	   ISNULL(t51.FNUMBER, '')        AS FWORKCENTERNUMBER,
	   ISNULL(t52.FNAME, '')          AS FWORKCENTERNAME,

	   ISNULL(t61.FNUMBER, '')        AS FPROCESSNUMBER,
	   T61.F_QHLO_BZGJ                AS FPROCESSStdWage,
	   ISNULL(t62.FNAME, '')          AS FPROCESSNAME,

	   ISNULL(t71.FNUMBER, '')        AS FOPTCTRLCODENUMBER,
	   ISNULL(t72.FNAME, '')          AS FOPTCTRLCODENAME,

	   ISNULL(t81.FNUMBER, '')        AS FOPERUNITNUMBER,
	   ISNULL(t82.FNAME, '')          AS FOPERUNITNAME
FROM   TemporaryTable AS t1

	   LEFT OUTER JOIN T_BD_MATERIAL AS t11
	     ON t1.FPRODUCTID = t11.FMATERIALID
	   LEFT OUTER JOIN T_BD_MATERIAL_L AS t12
	     ON t1.FPRODUCTID = t12.FMATERIALID
		    AND t12.FLOCALEID = 2052

       LEFT OUTER JOIN T_BD_UNIT AS t21
	     ON t1.FMOUNITID = t21.FUNITID
	   LEFT OUTER JOIN T_BD_UNIT_L AS t22
	     ON t1.FMOUNITID = t22.FUNITID
		    AND t22.FLOCALEID = 2052

	   LEFT OUTER JOIN T_ORG_ORGANIZATIONS AS t31
	     ON t1.FPROCESSORGID = t31.FORGID
	   LEFT OUTER JOIN T_ORG_ORGANIZATIONS_L AS t32
	     ON t1.FPROCESSORGID = t32.FORGID
		    AND t32.FLOCALEID = 2052

	   LEFT OUTER JOIN T_BD_DEPARTMENT AS t41
	     ON t1.FDEPARTMENTID = t41.FDEPTID
	   LEFT OUTER JOIN T_BD_DEPARTMENT_L AS t42
	     ON t1.FDEPARTMENTID = t42.FDEPTID
		    AND t42.FLOCALEID = 2052

	   LEFT OUTER JOIN T_ENG_WORKCENTER AS t51
	     ON t1.FWORKCENTERID = t51.FID
	   LEFT OUTER JOIN T_ENG_WORKCENTER_L AS t52
	     ON t1.FWORKCENTERID = t52.FID
		    AND t52.FLOCALEID = 2052

	   LEFT OUTER JOIN T_ENG_PROCESS AS t61
	     ON t1.FPROCESSID = t61.FID
	   LEFT OUTER JOIN T_ENG_PROCESS_L AS t62
	     ON t1.FPROCESSID = t62.FID
		    AND t62.FLOCALEID = 2052

       LEFT OUTER JOIN T_ENG_OPTCTRLCODE AS t71
	     ON t1.FOPTCTRLCODEID = t71.FID
	   LEFT OUTER JOIN T_ENG_OPTCTRLCODE_L AS t72
	     ON t1.FOPTCTRLCODEID = t72.FID
		    AND t72.FLOCALEID = 2052

       LEFT OUTER JOIN T_BD_UNIT AS t81
	     ON t1.FOPERUNITID = t81.FUNITID
	   LEFT OUTER JOIN T_BD_UNIT_L AS t82
	     ON t1.FOPERUNITID = t82.FUNITID
		    AND t82.FLOCALEID = 2052
{whereString2}
ORDER BY t1.FBILLNO,
         t1.FSEQNUMBER,
		 t1.FOPERNUMBER ASC;

--单据类型参数集合
IF(OBJECT_ID('tempdb..#BillTypeParameter') IS NOT NULL)
BEGIN
	DROP TABLE #BillTypeParameter;
END;";

            DynamicObjectCollection dynamicObjectCollection = DBServiceHelper.ExecuteDynamicObject(this.Context, strSql);

            if (dynamicObjectCollection != null && dynamicObjectCollection.Count > 0)
            {
                return this.ConvertSFCOperationPlanningFullToOutputDto(dynamicObjectCollection, operateType);
            }

            return new List<SFCOperationPlanningFullOutput>();
        }

        /// <summary>
        /// 根据工序计划内码集合获取工序计划完整信息（工序计划、工序序列、本道工序、下道工序）集合
        /// </summary>
        /// <param name="operateType"></param>
        /// <param name="billTypeParameterSql"></param>
        /// <param name="operationPlanningIdList"></param>
        /// <returns></returns>
        public virtual List<SFCOperationPlanningFullOutput> GetSFCOperationPlanningFullOutputListBySFCOperationPlanningIdList(string operateType, string billTypeParameterSql, List<long> operationPlanningIdList)
        {
            if (!(operationPlanningIdList != null && operationPlanningIdList.Count > 0))
            {
                return new List<SFCOperationPlanningFullOutput>();
            }

            if (string.IsNullOrWhiteSpace(billTypeParameterSql))
            {
                billTypeParameterSql = GetSFCOperationPlanningBillTypeParameterSql();
            }

            string whereString1 = $"t1.FID IN ({string.Join(",", operationPlanningIdList)}) AND t5.FOPERCANCEL = '{ForbidStatusEnum.否}'";

            return this.GetSFCOperationPlanningFullOutputList(operateType, billTypeParameterSql, whereString1);
        }

        /// <summary>
        /// 根据工序序列内码集合获取工序计划完整信息（工序计划、工序序列、本道工序、下道工序）集合
        /// </summary>
        /// <param name="operateType"></param>
        /// <param name="billTypeParameterSql"></param>
        /// <param name="operationPlanningEntryIdList"></param>
        /// <returns></returns>
        public virtual List<SFCOperationPlanningFullOutput> GetSFCOperationPlanningFullOutputListBySFCOperationPlanningEntryIdList(string operateType, string billTypeParameterSql, List<long> operationPlanningEntryIdList)
        {
            if (!(operationPlanningEntryIdList != null && operationPlanningEntryIdList.Count > 0))
            {
                return new List<SFCOperationPlanningFullOutput>();
            }

            if (string.IsNullOrWhiteSpace(billTypeParameterSql))
            {
                billTypeParameterSql = GetSFCOperationPlanningBillTypeParameterSql();
            }

            string whereString1 = $"t3.FENTRYID IN ({string.Join(",", operationPlanningEntryIdList)}) AND t5.FOPERCANCEL = '{ForbidStatusEnum.否}'";

            return this.GetSFCOperationPlanningFullOutputList(operateType, billTypeParameterSql, whereString1);
        }

        /// <summary>
        /// 根据工序列表内码集合获取工序计划完整信息（工序计划、工序序列、本道工序、下道工序）集合
        /// </summary>
        /// <param name="operateType"></param>
        /// <param name="billTypeParameterSql"></param>
        /// <param name="operationPlanningDetailIdList"></param>
        /// <returns></returns>
        public virtual List<SFCOperationPlanningFullOutput> GetSFCOperationPlanningFullOutputListBySFCOperationPlanningDetailIdList(string operateType, string billTypeParameterSql, List<long> operationPlanningDetailIdList)
        {
            if (!(operationPlanningDetailIdList != null && operationPlanningDetailIdList.Count > 0))
            {
                return new List<SFCOperationPlanningFullOutput>();
            }

            if (string.IsNullOrWhiteSpace(billTypeParameterSql))
            {
                billTypeParameterSql = GetSFCOperationPlanningBillTypeParameterSql();
            }

            string whereString1 = $"t5.FDETAILID IN ({string.Join(",", operationPlanningDetailIdList)}) AND t5.FOPERCANCEL = '{ForbidStatusEnum.否}'";

            return this.GetSFCOperationPlanningFullOutputList(operateType, billTypeParameterSql, whereString1);
        }

        /// <summary>
        /// 将工序计划完整信息（工序计划、工序序列、本道工序、下道工序）集合转换为输出Dto信息集合
        /// </summary>
        /// <param name="dynamicObjectCollection"></param>
        /// <param name="operateType"></param>
        /// <returns></returns>
        public virtual List<SFCOperationPlanningFullOutput> ConvertSFCOperationPlanningFullToOutputDto(DynamicObjectCollection dynamicObjectCollection, string operateType)
        {
            AuxPropertyService auxPropertyService = new AuxPropertyService(this.Context);

            if (!(dynamicObjectCollection != null && dynamicObjectCollection.Count > 0))
            {
                return new List<SFCOperationPlanningFullOutput>();
            }

            List<AuxProperty> auxPropertyList = new List<AuxProperty>();

            List<long> auxPropIdList = dynamicObjectCollection.Where(p => p.GetPropertyValue<long>("FAUXPROPID") > 0).Select(p => p.GetPropertyValue<long>("FAUXPROPID")).Distinct().ToList();

            if (auxPropIdList != null && auxPropIdList.Count > 0)
            {
                auxPropertyList = auxPropertyService.GetAuxPropertyListByIdList(auxPropIdList.Distinct().ToList());
            }

            return dynamicObjectCollection.Select(p => this.ConvertSFCOperationPlanningFullToOutputDto(p, operateType, auxPropertyList)).ToList();
        }

        /// <summary>
        /// 将工序计划完整信息（工序计划、工序序列、本道工序、下道工序）转换为输出Dto信息
        /// </summary>
        /// <param name="dynamicObject"></param>
        /// <param name="operateType"></param>
        /// <param name="auxPropertyList"></param>
        /// <returns></returns>
        public virtual SFCOperationPlanningFullOutput ConvertSFCOperationPlanningFullToOutputDto(DynamicObject dynamicObject, string operateType, List<AuxProperty> auxPropertyList = null)
        {
            if (dynamicObject == null)
            {
                return null;
            }

            //辅助属性
            AuxProperty auxProperty = new AuxProperty();
            AuxPropertyService auxPropertyService = new AuxPropertyService(this.Context);

            long auxPropId = dynamicObject.GetPropertyValue<long>("FAUXPROPID");

            if (auxPropId > 0)
            {
                if (auxPropertyList != null && auxPropertyList.Count > 0)
                {
                    auxProperty = auxPropertyList.Find(p => p.AuxPropertyId == auxPropId);
                }

                if (!(auxProperty != null && auxProperty.AuxPropertyId > 0))
                {
                    auxProperty = auxPropertyService.GetAuxPropertyById(auxPropId);
                }

                if (!(auxProperty != null && auxProperty.AuxPropertyId > 0))
                {
                    auxProperty = new AuxProperty();
                }
            }

            //本道工序可汇报数量
            decimal canReportQty = 0;

            if (operateType.Equals(SFC_OperationPlanning_OperateTypeEnum.工序汇报, StringComparison.OrdinalIgnoreCase))
            {
                //本道工序为首道工序 && 转入数量 <= 0.00
                if (dynamicObject.GetPropertyValue<string>("FISFIRSTPROCESS").Equals("1", StringComparison.OrdinalIgnoreCase) && !(dynamicObject.GetPropertyValue<decimal>("FTRANSINQTY") > 0))
                {
                    //本道工序可汇报数量 = 工序数量 + 可超额汇报数量 - 汇报选单数量
                    canReportQty = dynamicObject.GetPropertyValue<decimal>("FOPERQTY") + dynamicObject.GetPropertyValue<decimal>("FOPEREXCESSCTRLQTY") - dynamicObject.GetPropertyValue<decimal>("FREPORTQTY");
                }
                else
                {
                    //本道工序可汇报数量 = 转入数量 + 可超额汇报数量 - 汇报选单数量
                    canReportQty = dynamicObject.GetPropertyValue<decimal>("FTRANSINQTY") + dynamicObject.GetPropertyValue<decimal>("FOPEREXCESSCTRLQTY") - dynamicObject.GetPropertyValue<decimal>("FREPORTQTY");
                }
            }
            else if (operateType.Equals(SFC_OperationPlanning_OperateTypeEnum.工序转移, StringComparison.OrdinalIgnoreCase))
            {
                //本道工序可汇报数量 = 合格数量 - 转移选单数量
                canReportQty = dynamicObject.GetPropertyValue<decimal>("FQUALIFIEDQTY") - dynamicObject.GetPropertyValue<decimal>("FTRANSSELQTY");
            }
            else if (operateType.Equals(SFC_OperationPlanning_OperateTypeEnum.返修汇报, StringComparison.OrdinalIgnoreCase))
            {
                //本道工序可汇报数量 = 待返修数量 - 返修汇报选单数量
                canReportQty = dynamicObject.GetPropertyValue<decimal>("FREWORKQTY") - dynamicObject.GetPropertyValue<decimal>("FRESELQTY");
            }
            else if (operateType.Equals(SFC_OperationPlanning_OperateTypeEnum.委外转出, StringComparison.OrdinalIgnoreCase))
            {
                //本道工序可汇报数量 = 合格数量 - 转移选单数量
                canReportQty = dynamicObject.GetPropertyValue<decimal>("FQUALIFIEDQTY") - dynamicObject.GetPropertyValue<decimal>("FTRANSSELQTY");
            }
            else if (operateType.Equals(SFC_OperationPlanning_OperateTypeEnum.委外转入, StringComparison.OrdinalIgnoreCase))
            {
                //本道工序可汇报数量 = 转入数量 + 可超额汇报数量 - 转移选单数量
                canReportQty = dynamicObject.GetPropertyValue<decimal>("FTRANSINQTY") + dynamicObject.GetPropertyValue<decimal>("FOPEREXCESSCTRLQTY") - dynamicObject.GetPropertyValue<decimal>("FTRANSSELQTY");
            }

            return new SFCOperationPlanningFullOutput
            {
                #region 工序计划
                //====================================================================================================

                Id = dynamicObject.GetPropertyValue<long>("FID"),
                BillNo = dynamicObject.GetPropertyValue<string>("FBILLNO"),

                BillType = dynamicObject.GetPropertyValue<string>("FBILLTYPE"),

                MOId = dynamicObject.GetPropertyValue<long>("FMOID"),
                MOBillNo = dynamicObject.GetPropertyValue<string>("FMONUMBER"),
                MOEntryId = dynamicObject.GetPropertyValue<long>("FMOENTRYID"),
                MOEntrySeq = dynamicObject.GetPropertyValue<int>("FMOENTRYSEQ"),

                ProduceType = dynamicObject.GetPropertyValue<string>("FPRODUCETYPE"),
                ProduceTypeName = MFG_ProduceTypeEnum.GetName(dynamicObject.GetPropertyValue<string>("FPRODUCETYPE")),

                ProductId = dynamicObject.GetPropertyValue<long>("FPRODUCTID"),
                ProductNumber = dynamicObject.GetPropertyValue<string>("FPRODUCTNUMBER"),
                ProductName = dynamicObject.GetPropertyValue<string>("FPRODUCTNAME"),
                Specification = dynamicObject.GetPropertyValue<string>("FSPECIFICATION"),

                AuxPropId = auxPropId,
                AuxPropNumber = auxProperty.AuxPropertyNumber,
                AuxPropName = auxProperty.AuxPropertyName,
                AuxPropFullName = auxProperty.AuxPropertyFullName,

                MOQty = dynamicObject.GetPropertyValue<decimal>("FMOQTY"),

                MOUnitId = dynamicObject.GetPropertyValue<long>("FMOUNITID"),
                MOUnitNumber = dynamicObject.GetPropertyValue<string>("FMOUNITNUMBER"),
                MOUnitName = dynamicObject.GetPropertyValue<string>("FMOUNITNAME"),

                PlanStartTime = dynamicObject.GetPropertyValue<DateTime>("FPLANSTARTTIME"),
                PlanFinishTime = dynamicObject.GetPropertyValue<DateTime>("FPLANFINISHTIME"),

                //====================================================================================================
                #endregion

                #region 工序序列
                //====================================================================================================

                EntryId = dynamicObject.GetPropertyValue<long>("FENTRYID"),

                SeqNumber = dynamicObject.GetPropertyValue<string>("FSEQNUMBER"),
                SeqName = dynamicObject.GetPropertyValue<string>("FSEQNAME"),

                SeqType = dynamicObject.GetPropertyValue<string>("FSEQTYPE"),
                SeqTypeName = SFC_OperationPlanning_SequenceTypeEnum.GetName(dynamicObject.GetPropertyValue<string>("FSEQTYPE")),

                SeqAlignment = dynamicObject.GetPropertyValue<string>("FSEQALIGNMENT"),
                SeqAlignmentName = SFC_OperationPlanning_SequenceAlignmentEnum.GetName(dynamicObject.GetPropertyValue<string>("FSEQALIGNMENT")),

                SeqRefer = dynamicObject.GetPropertyValue<string>("FSEQREFER"),

                SeqOut = dynamicObject.GetPropertyValue<int>("FSEQOUT"),
                SeqIn = dynamicObject.GetPropertyValue<int>("FSEQIN"),

                SeqQty = dynamicObject.GetPropertyValue<decimal>("FSEQQTY"),

                SeqPlanStartTime = dynamicObject.GetPropertyValue<DateTime>("FSEQPLANSTARTTIME"),
                SeqPlanFinishTime = dynamicObject.GetPropertyValue<DateTime>("FSEQPLANFINISHTIME"),

                //====================================================================================================
                #endregion

                #region 本道工序
                //====================================================================================================

                DetailId = dynamicObject.GetPropertyValue<long>("FDETAILID"),

                IsFirstProcess = dynamicObject.GetPropertyValue<string>("FISFIRSTPROCESS").Equals("1", StringComparison.OrdinalIgnoreCase) ? true : false,

                OperStatus = dynamicObject.GetPropertyValue<string>("FOPERSTATUS"),
                OperStatusName = string.IsNullOrWhiteSpace(dynamicObject.GetPropertyValue<string>("FOPERSTATUS")) ? string.Empty : Enum.GetName(typeof(SFC_OperationPlanning_OperStatusEnum), Convert.ToInt32(dynamicObject.GetPropertyValue<string>("FOPERSTATUS"))),

                OperCancel = dynamicObject.GetPropertyValue<string>("FOPERCANCEL"),
                OperCancelName = ForbidStatusEnum.GetName(dynamicObject.GetPropertyValue<string>("FOPERCANCEL")),

                OperNumber = dynamicObject.GetPropertyValue<long>("FOPERNUMBER"),

                ProcessOrgId = dynamicObject.GetPropertyValue<long>("FPROCESSORGID"),
                ProcessOrgNumber = dynamicObject.GetPropertyValue<string>("FPROCESSORGNUMBER"),
                ProcessOrgName = dynamicObject.GetPropertyValue<string>("FPROCESSORGNAME"),

                DepartmentId = dynamicObject.GetPropertyValue<long>("FDEPARTMENTID"),
                DepartmentNumber = dynamicObject.GetPropertyValue<string>("FDEPARTMENTNUMBER"),
                DepartmentName = dynamicObject.GetPropertyValue<string>("FDEPARTMENTNAME"),
                DepartmentFullName = dynamicObject.GetPropertyValue<string>("FDEPARTMENTFULLNAME"),

                WorkCenterId = dynamicObject.GetPropertyValue<long>("FWORKCENTERID"),
                WorkCenterNumber = dynamicObject.GetPropertyValue<string>("FWORKCENTERNUMBER"),
                WorkCenterName = dynamicObject.GetPropertyValue<string>("FWORKCENTERNAME"),

                ProcessId = dynamicObject.GetPropertyValue<long>("FPROCESSID"),
                ProcessNumber = dynamicObject.GetPropertyValue<string>("FPROCESSNUMBER"),
                StandardPrice = decimal.TryParse(dynamicObject.GetPropertyValue<string>("FPROCESSStdWage"), out decimal stdPrice) ?
                    dynamicObject.GetPropertyValue<decimal>("FPROCESSStdWage") : 0,
                ProcessName = dynamicObject.GetPropertyValue<string>("FPROCESSNAME"),

                OperDescription = dynamicObject.GetPropertyValue<string>("FOPERDESCRIPTION"),

                OptCtrlCodeId = dynamicObject.GetPropertyValue<long>("FOPTCTRLCODEID"),
                OptCtrlCodeNumber = dynamicObject.GetPropertyValue<string>("FOPTCTRLCODENUMBER"),
                OptCtrlCodeName = dynamicObject.GetPropertyValue<string>("FOPTCTRLCODENAME"),

                CheckType = dynamicObject.GetPropertyValue<string>("FCHECKTYPE"),
                CheckTypeName = string.IsNullOrWhiteSpace(dynamicObject.GetPropertyValue<string>("FCHECKTYPE")) ? string.Empty : Enum.GetName(typeof(ENG_OptCtrlCode_CheckTypeEnum), Convert.ToInt32(dynamicObject.GetPropertyValue<string>("FCHECKTYPE"))),

                IsFirstInspect = dynamicObject.GetPropertyValue<string>("FISFIRSTPIECEINSPECT") == "1",
                FirstInspectStatus = dynamicObject.GetPropertyValue<string>("FINSPECTSTATUS"),

                ReworkType = dynamicObject.GetPropertyValue<string>("FREWORKTYPE"),
                ReworkTypeName = string.IsNullOrWhiteSpace(dynamicObject.GetPropertyValue<string>("FREWORKTYPE")) ? string.Empty : Enum.GetName(typeof(ENG_OptCtrlCode_ReworkTypeEnum), Convert.ToInt32(dynamicObject.GetPropertyValue<string>("FREWORKTYPE"))),

                ReportMode = dynamicObject.GetPropertyValue<string>("FREPORTMODE"),
                ReportModeName = string.IsNullOrWhiteSpace(dynamicObject.GetPropertyValue<string>("FREPORTMODE")) ? string.Empty : Enum.GetName(typeof(ENG_OptCtrlCode_ReportModeEnum), Convert.ToInt32(dynamicObject.GetPropertyValue<string>("FREPORTMODE"))),

                ReportSequenceControl = dynamicObject.GetPropertyValue<string>("FREPORTSEQUENCECONTROL"),
                ReportSequenceControlName = ERPReportControlEnum.GetName(dynamicObject.GetPropertyValue<string>("FREPORTSEQUENCECONTROL")),

                ReportQuantityControl = dynamicObject.GetPropertyValue<string>("FREPORTQTYCONTROL"),
                ReportQuantityControlName = ERPReportControlEnum.GetName(dynamicObject.GetPropertyValue<string>("FREPORTQTYCONTROL")),

                ScanFeatureCode = dynamicObject.GetPropertyValue<string>("FSCANFEATURECODE"),
                ScanFeatureCodeName = MFG_ScanFeatureCodeEnum.GetName(dynamicObject.GetPropertyValue<string>("FSCANFEATURECODE")),

                IsOutSrc = dynamicObject.GetPropertyValue<string>("FISOUTSRC").Equals(Convert.ToString((int)BooleanEnum.是), StringComparison.OrdinalIgnoreCase) ? true : false,
                IsOutSrcName = string.IsNullOrWhiteSpace(dynamicObject.GetPropertyValue<string>("FISOUTSRC")) ? string.Empty : Enum.GetName(typeof(BooleanEnum), Convert.ToInt32(dynamicObject.GetPropertyValue<string>("FISOUTSRC"))),

                OperQty = dynamicObject.GetPropertyValue<decimal>("FOPERQTY"),
                OperExcessCtrlQty = dynamicObject.GetPropertyValue<decimal>("FOPEREXCESSCTRLQTY"),
                TransInQty = dynamicObject.GetPropertyValue<decimal>("FTRANSINQTY"),
                ReportQty = dynamicObject.GetPropertyValue<decimal>("FREPORTQTY"),
                QualifiedQty = dynamicObject.GetPropertyValue<decimal>("FQUALIFIEDQTY"),
                UnqualifiedQty = dynamicObject.GetPropertyValue<decimal>("FUNQUALIFIEDQTY"),
                IndustrialWasteQty = dynamicObject.GetPropertyValue<decimal>("FSCRAPQTY"),
                MaterialWasteQty = dynamicObject.GetPropertyValue<decimal>("FMATSCRAPQTY"),
                WastageQty = dynamicObject.GetPropertyValue<decimal>("FWASTAGEQTY"),
                TransSelQty = dynamicObject.GetPropertyValue<decimal>("FTRANSSELQTY"),
                TransOutQty = dynamicObject.GetPropertyValue<decimal>("FTRANSOUTQTY"),

                ReworkQty = dynamicObject.GetPropertyValue<decimal>("FREWORKQTY"),
                ReworkSelQty = dynamicObject.GetPropertyValue<decimal>("FRESELQTY"),
                ReworkFinishQty = dynamicObject.GetPropertyValue<decimal>("FREFINISHQTY"),
                ReworkTransOutQty = dynamicObject.GetPropertyValue<decimal>("FRETRANSOUTQTY"),

                CanReportQty = canReportQty,

                OperUnitId = dynamicObject.GetPropertyValue<long>("FOPERUNITID"),
                OperUnitNumber = dynamicObject.GetPropertyValue<string>("FOPERUNITNUMBER"),
                OperUnitName = dynamicObject.GetPropertyValue<string>("FOPERUNITNAME"),

                KeyOper = dynamicObject.GetPropertyValue<string>("FKEYOPER"),
                KeyOperName = SFC_OperationPlanning_KeyOperEnum.GetName(dynamicObject.GetPropertyValue<string>("FKEYOPER")),

                OperPlanStartTime = dynamicObject.GetPropertyValue<DateTime>("FOPERPLANSTARTTIME"),
                OperPlanFinishTime = dynamicObject.GetPropertyValue<DateTime>("FOPERPLANFINISHTIME")

                //====================================================================================================
                #endregion
            };
        }

        /// <summary>
        /// 获取KeyMaterialListByProcessSubId
        /// </summary>
        /// <param name="subId">subId</param>
        /// <returns></returns>
        public DynamicObjectCollection GetKeyMaterialListByProcessSubId(long subId)
        {
            string sql = $@"/*dialect*/
SELECT FPROCESSMATERIALID AS MaterialId
,FISREPLACE AS IsReplace
,FMAINMATERIALID AS MainMaterialId
FROM MES_ZD_ProcessKeyMaSub
WHERE FDETAILID = {subId}
";
            return DBUtils.ExecuteDynamicObject(this.Context, sql);
        }

        /// <summary>
        /// 获取HasFeedMaterialListByProcessSubId
        /// </summary>
        /// <param name="subId">subId</param>
        /// <returns></returns>
        public DynamicObjectCollection GetHasFeedMaterialListByProcessSubId(long subId)
        {
            string sql = $@"/*dialect*/
SELECT DISTINCT t2.FMATERIALID AS MaterialId
FROM MES_ZD_WorkFeeding t1
INNER JOIN MES_ZD_WorkFeedingEntry t2
ON t1.FID = t2.FID
WHERE t1.FPROCESSSUBID = {subId}
";
            return DBUtils.ExecuteDynamicObject(this.Context, sql);
        }
    }
}