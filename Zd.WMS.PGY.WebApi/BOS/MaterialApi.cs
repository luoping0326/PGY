using Kingdee.BOS.ServiceFacade.KDServiceFx;
using System;
using Zd.WMS.PGY.Core;
using Zd.WMS.PGY.Dto;
using Zd.WMS.PGY.Dto.BOS;
using Zd.WMS.PGY.Model.BOS.BD;
using Zd.WMS.PGY.Service.BOS;

namespace Zd.WMS.PGY.WebApi.BOS
{
    /// <summary>
    /// 物料
    /// </summary>
    public class MaterialApi : BaseApi
    {
        public MaterialApi(KDServiceContext context) : base(context)
        {
        }


        /// <summary>
        /// 根据使用组织内码和物料编码获取物料信息
        /// </summary>
        /// <param name="orgId"></param>
        /// <param name="number"></param>
        /// <returns></returns>
        public HttpResult GetMaterialByNumber(long orgId, string number)
        {
            HttpResult httpResult = new HttpResult();

            try
            {
                if (!(orgId > 0))
                {
                    throw new ValidateException("使用组织不能为空！");
                }

                if (string.IsNullOrWhiteSpace(number))
                {
                    throw new ValidateException("物料编码不能为空！");
                }

                httpResult.success = true;
                httpResult.message = string.Empty;

                MaterialService materialService = new MaterialService(this.KDContext.Session.AppContext);
                Material material = materialService.LoadByNumber(orgId, number);

                if (material == null)
                {
                    throw new ValidateException($"获取物料：{number} 信息失败！");
                }

                httpResult.data = materialService.ConvertMaterialToOutputDto(material);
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
        /// 根据使用组织内码和物料编码获取物料信息集合（模糊匹配）
        /// </summary>
        /// <param name="orgId"></param>
        /// <param name="number"></param>
        /// <returns></returns>
        public HttpResult GetMaterialListByNumberFuzzy(long orgId, string number)
        {
            HttpResult httpResult = new HttpResult();

            try
            {
                if (!(orgId > 0))
                {
                    throw new ValidateException("使用组织不能为空！");
                }

                if (string.IsNullOrWhiteSpace(number))
                {
                    throw new ValidateException("物料编码不能为空！");
                }

                MaterialService materialService = new MaterialService(this.KDContext.Session.AppContext);
                httpResult.data = materialService.ConvertMaterialToOutputDto(materialService.LoadByNumberFuzzy(orgId, number));

                httpResult.success = true;
                httpResult.message = string.Empty;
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
        /// 根据使用组织内码和物料查询条件物料信息集合（模糊匹配）
        /// </summary>
        /// <param name="input"></param>
        /// <returns></returns>
        public HttpResult GetMaterialListByFilter(MaterialInput input)
        {
            HttpResult httpResult = new HttpResult();

            try
            {
                if (!(input.OrgId > 0))
                {
                    throw new ValidateException("使用组织不能为空！");
                }

                if (string.IsNullOrWhiteSpace(input.SearchInfo))
                {
                    throw new ValidateException("查询条件不能为空！");
                }

                MaterialService materialService = new MaterialService(this.KDContext.Session.AppContext);

                httpResult.data = materialService.GetMaterialOutputList(input);

                httpResult.success = true;
                httpResult.message = string.Empty;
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