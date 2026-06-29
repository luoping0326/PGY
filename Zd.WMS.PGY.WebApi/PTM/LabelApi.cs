using Kingdee.BOS.ServiceFacade.KDServiceFx;
using Kingdee.BOS.WebApi.ServicesStub;
using System;
using System.Collections.Generic;
using System.Linq;
using Zd.WMS.PGY.Core;
using Zd.WMS.PGY.Dto;
using Zd.WMS.PGY.Dto.PTM;
using Zd.WMS.PGY.Model.PTM;
using Zd.WMS.PGY.Service.PTM;

namespace Zd.WMS.PGY.WebApi.PTM
{
    /// <summary>
    /// 标签配置
    /// </summary>
    public class LabelApi : BaseApi
    {

        public LabelApi(KDServiceContext context) : base(context)
        {
        }

        /// <summary>
        /// 根据标签类型获取标签配置信息
        /// </summary>
        /// <param name="orgId">使用组织内码</param>
        /// <param name="labelType">标签类型</param>
        /// <param name="customerId">适用客户内码</param>
        /// <returns></returns>
        public HttpResult GetLabelConfigByLabelType(long orgId, string labelType, long customerId)
        {
            HttpResult httpResult = new HttpResult();

            try
            {
                LabelConfigService service = new LabelConfigService(this.KDContext.Session.AppContext);

                if (!(orgId > 0))
                {
                    throw new ValidateException("使用组织不能为空！");
                }

                if (string.IsNullOrWhiteSpace(labelType))
                {
                    throw new ValidateException("标签类型不能为空！");
                }

                httpResult.success = true;
                httpResult.message = string.Empty;

                httpResult.data = service.GetLabelConfigOutput(orgId, labelType, customerId);
            }
            catch (ValidateException ex)
            {
                httpResult.success = false;
                httpResult.message = ex.Message;
            }
            catch (Exception ex)
            {
                httpResult.success = false;
                httpResult.message = ex.ToString();
            }
            finally
            {
                if (!httpResult.success)
                {
                    httpResult.data = null;
                }
            }

            return httpResult;
        }

        /// <summary>
        /// 根据标签类型获取标签配置信息列表
        /// </summary>
        /// <param name="orgId"></param>
        /// <param name="labelType"></param>
        /// <param name="customerId"></param>
        /// <returns></returns>
        public HttpResult GetLabelConfigListByLabelType(long orgId, string labelType, long customerId)
        {
            HttpResult httpResult = new HttpResult();

            try
            {
                LabelConfigService service = new LabelConfigService(this.KDContext.Session.AppContext);

                if (!(orgId > 0))
                {
                    throw new ValidateException("使用组织不能为空！");
                }

                if (string.IsNullOrWhiteSpace(labelType))
                {
                    throw new ValidateException("标签类型不能为空！");
                }

                httpResult.success = true;
                httpResult.message = string.Empty;

                httpResult.data = service.GetLabelConfigListOutputByLabelType(orgId, labelType, customerId);
            }
            catch (ValidateException ex)
            {
                httpResult.success = false;
                httpResult.message = ex.Message;
            }
            catch (Exception ex)
            {
                httpResult.success = false;
                httpResult.message = ex.ToString();
            }
            finally
            {
                if (!httpResult.success)
                {
                    httpResult.data = null;
                }
            }

            return httpResult;
        }

        /// <summary>
        /// 根据标签类型获取标签配置信息列表
        /// </summary>
        /// <param name="orgId"></param>
        /// <param name="labelType"></param>
        /// <param name="customerId"></param>
        /// <returns></returns>
        public HttpResult GetDefaultLabelConfigByLabelType(long orgId, string labelType, long customerId)
        {
            HttpResult httpResult = new HttpResult();

            try
            {
                LabelConfigService service = new LabelConfigService(this.KDContext.Session.AppContext);

                if (!(orgId > 0))
                {
                    throw new ValidateException("使用组织不能为空！");
                }

                if (string.IsNullOrWhiteSpace(labelType))
                {
                    throw new ValidateException("标签类型不能为空！");
                }

                httpResult.success = true;
                httpResult.message = string.Empty;

                httpResult.data = service.GetLabelConfigListOutputByLabelType(orgId, labelType, customerId);
            }
            catch (ValidateException ex)
            {
                httpResult.success = false;
                httpResult.message = ex.Message;
            }
            catch (Exception ex)
            {
                httpResult.success = false;
                httpResult.message = ex.ToString();
            }
            finally
            {
                if (!httpResult.success)
                {
                    httpResult.data = null;
                }
            }

            return httpResult;
        }

        /// <summary>
        /// 根据标签配置内码获取标签配置信息
        /// </summary>
        /// <param name="labelConfigIdList"></param>
        /// <returns></returns>
        public HttpResult GetLabelConfigListByIdList(List<long> labelConfigIdList)
        {
            HttpResult httpResult = new HttpResult();

            try
            {
                LabelTemplateService service = new LabelTemplateService(this.KDContext.Session.AppContext);

                if (!(labelConfigIdList != null && labelConfigIdList.Count > 0))
                {
                    throw new ValidateException("标签配置内码不能为空！");
                }

                httpResult.success = true;
                httpResult.message = string.Empty;

                httpResult.data = service.LoadLabelConfigListByIdList(labelConfigIdList);
            }
            catch (ValidateException ex)
            {
                httpResult.success = false;
                httpResult.message = ex.Message;
            }
            catch (Exception ex)
            {
                httpResult.success = false;
                httpResult.message = ex.ToString();
            }
            finally
            {
                if (!httpResult.success)
                {
                    httpResult.data = null;
                }
            }

            return httpResult;
        }

        /// <summary>
        /// 根据标签模板内码获取标签模板信息
        /// </summary>
        /// <param name="labelTemplateId"></param>
        /// <returns></returns>
        public HttpResult GetLabelTemplateById(long labelTemplateId)
        {
            HttpResult httpResult = new HttpResult();

            try
            {
                LabelTemplateService service = new LabelTemplateService(this.KDContext.Session.AppContext);

                if (!(labelTemplateId > 0))
                {
                    throw new ValidateException("标签模板文件信息不能为空！");
                }

                httpResult.success = true;
                httpResult.message = string.Empty;

                httpResult.data = service.GetLabelTemplateOutputById(labelTemplateId);
            }
            catch (ValidateException ex)
            {
                httpResult.success = false;
                httpResult.message = ex.Message;
            }
            catch (Exception ex)
            {
                httpResult.success = false;
                httpResult.message = ex.ToString();
            }
            finally
            {
                if (!httpResult.success)
                {
                    httpResult.data = null;
                }
            }

            return httpResult;
        }

        /// <summary>
        /// 根据标签模板内码集合获取标签模板信息集合
        /// </summary>
        /// <param name="labelTemplateId"></param>
        /// <returns></returns>
        public HttpResult GetLabelTemplateListByIdList(List<long> labelTemplateIdList)
        {
            HttpResult httpResult = new HttpResult();

            try
            {
                if (!(labelTemplateIdList != null && labelTemplateIdList.Count > 0))
                {
                    throw new ValidateException("标签模板文件信息不能为空！");
                }
                LabelTemplateService service = new LabelTemplateService(this.KDContext.Session.AppContext);
                httpResult.success = true;
                httpResult.message = string.Empty;

                httpResult.data = service.GetLabelTemplateListByIdList(labelTemplateIdList);
            }
            catch (ValidateException ex)
            {
                httpResult.success = false;
                httpResult.message = ex.Message;
            }
            catch (Exception ex)
            {
                httpResult.success = false;
                httpResult.message = ex.ToString();
            }
            finally
            {
                if (!httpResult.success)
                {
                    httpResult.data = null;
                }
            }

            return httpResult;
        }

        /// <summary>
        /// 获取标签K3Cloud套打数据
        /// </summary>
        /// <param name="labelSourceBill">来源单据</param>
        /// <param name="pkIdList">内码集合</param>
        /// <returns></returns>
        public HttpResult GetLabelPrintDataArrayByLabelSourceBillIdList(string labelSourceBill, List<long> pkIdList)
        {
            HttpResult httpResult = new HttpResult();

            try
            {
                LabelConfigService service = new LabelConfigService(this.KDContext.Session.AppContext);

                if (string.IsNullOrWhiteSpace(labelSourceBill))
                {
                    throw new ValidateException("来源单据不能为空！");
                }

                if (!(pkIdList != null && pkIdList.Count > 0))
                {
                    throw new ValidateException("来源内码不能为空！");
                }

                httpResult.success = true;
                httpResult.message = string.Empty;

                httpResult.data = service.GetLabelPrintDataArrayByLabelSourceBillIdList(labelSourceBill, pkIdList);
            }
            catch (ValidateException ex)
            {
                httpResult.success = false;
                httpResult.message = ex.Message;
            }
            catch (Exception ex)
            {
                httpResult.success = false;
                httpResult.message = ex.ToString();
            }
            finally
            {
                if (!httpResult.success)
                {
                    httpResult.data = null;
                }
            }

            return httpResult;
        }
    }
}