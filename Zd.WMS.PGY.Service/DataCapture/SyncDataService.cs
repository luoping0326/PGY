using Kingdee.BOS;
using Kingdee.BOS.Core.BosCheck.Dto;
using Kingdee.BOS.Core.BusinessFlow;
using Kingdee.BOS.Workflow.Assignment;
using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Xml.Linq;
using Zd.WMS.PGY.Core;
using Zd.WMS.PGY.Dto.DataCapture;
using Zd.WMS.PGY.Model.BOS.BD;
using Zd.WMS.PGY.Model.BOS.OEM;
using Zd.WMS.PGY.Model.MDL;
using Zd.WMS.PGY.Service.Base;
using Zd.WMS.PGY.Util;

namespace Zd.WMS.PGY.Service.DataCapture
{

    /// <summary>
    /// 同步数据到数采
    /// </summary>

    public class SyncDataService
    {
        private readonly Context _Context;

        /// <summary>
        /// 构造函数
        /// </summary>
        /// <param name="context">上下文对象</param>
        public SyncDataService(Context context)
        {
            this._Context = context;
        }

        /// <summary>
        /// 同步产品信息
        /// </summary>
        /// <returns></returns>
        public SimpleResponseData ProductDataSync(Material material)
        {
            SimpleResponseData output = new SimpleResponseData();

            try
            {
                ProductInput input = new ProductInput();
                input.Code = material.Number;
                input.Name = material.Name;
                input.Internal_code = material.Id;
                input.Unit = material.BaseUnitName;
                input.Model = material.Specification;
                input.Remark = material.Description;
                input.Org_code = material.UseOrgNumber;
                input.Org_name = material.UseOrgName;

                string data = JsonConvert.SerializeObject(input);
                OperationLogger.WriteLog("同步产品：" + data);

                ApiResponseResult<ResponseData<SimpleResponseData>> result = ApiClientHelper.Post<ProductInput, ResponseData<SimpleResponseData>>(url: "", requestData: input);

                if (result.Success)
                {
                    // 自定义配置
                    var settings = new JsonSerializerSettings
                    {
                        NullValueHandling = NullValueHandling.Ignore, // 忽略空值
                    };
                    string jsonString = result.RawResponse;

                    ResponseData<SimpleResponseData> outData = JsonConvert.DeserializeObject<ResponseData<SimpleResponseData>>(jsonString, settings);
                    output = outData.Data;

                    OperationLogger.WriteLog("同步产品成功：" + JsonConvert.SerializeObject(outData));
                }
            }
            catch (Exception ex)
            {
                OperationLogger.WriteLog("同步产品失败：" + ex.Message);
            }

            return output;
        }

    }
}
