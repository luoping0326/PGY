using Kingdee.BOS.Core.DynamicForm;
using System.Collections.Generic;
using Kingdee.BOS;
using System.Linq;
using System.Text;
using Zd.WMS.PGY.Core;

namespace Zd.WMS.PGY.Util
{
    /// <summary>
    /// 操作结果扩展
    /// </summary>
    /// <summary>
    /// 操作结果扩展类
    /// </summary>
    public static class OperationResultHelper
    {
        /// <summary>
        /// 检查操作结果（失败时抛出错误信息）
        /// </summary>
        /// <param name="operationResult"></param>
        /// <returns></returns>
        public static bool CheckResult(this IOperationResult operationResult)
        {
            bool result = OperateResult(operationResult);

            if (!result)
            {
                if (operationResult.InteractionContext != null && !string.IsNullOrEmpty(operationResult.InteractionContext.SimpleMessage))
                {
                    throw new InteractionException(operationResult.InteractionContext.SimpleMessage, operationResult.InteractionContext.InteractionFormId);
                }
                else
                {
                    // 操作失败，拼接失败原因，然后抛出中断
                    throw new KDBusinessException("错误信息", ErrorMessage(operationResult));
                }
            }
            return result;
        }

        /// <summary>
        /// 获取操作结果（失败时不抛出错误信息）
        /// </summary>
        /// <param name="operationResult"></param>
        /// <returns>True：成功；False：失败</returns>
        public static bool OperateResult(this IOperationResult operationResult)
        {
            if (operationResult.IsSuccess)
            {
                return true;
            }
            else
            {
                return false;
            }
        }

        /// <summary>
        /// 获取错误信息
        /// </summary>
        /// <param name="operationResult"></param>
        /// <returns>错误信息</returns>
        public static string ErrorMessage(this IOperationResult operationResult)
        {
            string result = string.Empty;

            if (!OperateResult(operationResult))
            {
                operationResult.MergeValidateErrors();

                StringBuilder stringBuilder = new StringBuilder();

                if (operationResult.OperateResult != null && operationResult.OperateResult.Count > 0)
                {
                    List<OperateResult> operateResultList = operationResult.OperateResult.Where(p => !p.SuccessStatus).ToList();

                    if (operateResultList != null && operateResultList.Count > 0)
                    {
                        foreach (var operateResult in operateResultList)
                        {
                            stringBuilder.AppendLine(operateResult.Message);
                        }
                    }
                }

                if (operationResult.ValidationErrors != null && operationResult.ValidationErrors.Count > 0)
                {
                    foreach (var ValidationErrorInfo in operationResult.ValidationErrors)
                    {
                        stringBuilder.AppendLine(ValidationErrorInfo.Message);
                    }
                }

                if (operationResult.InteractionContext != null && !string.IsNullOrEmpty(operationResult.InteractionContext.SimpleMessage))
                {
                    stringBuilder.AppendLine(operationResult.InteractionContext.SimpleMessage);
                }

                result = stringBuilder.ToString();

                if (string.IsNullOrEmpty(result))
                {
                    result = "未知原因导致操作失败！";
                }
            }

            return result;
        }
    }
}