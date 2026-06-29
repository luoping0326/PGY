using System.Collections.Generic;
using Kingdee.BOS.Orm.DataEntity;
using Kingdee.BOS.ServiceHelper;
using Kingdee.BOS;
using System.Linq;
using Zd.WMS.PGY.Dto;
using Zd.WMS.PGY.Core;
using Zd.WMS.PGY.Util;

namespace Zd.WMS.PGY.Service.Base
{
    /// <summary>
    /// 辅助资料领域服务
    /// </summary>

    public class AssistantDataDetailService
    {
        private readonly Context _Context;
        /// <summary>
        /// 上下文对象
        /// </summary>
        public virtual Context Context
        {
            get { return this._Context; }
        }

        /// <summary>
        /// 构造函数
        /// </summary>
        /// <param name="context">上下文对象</param>

        public AssistantDataDetailService(Context context)
        {
            this._Context = context;
        }

        /// <summary>
        /// 获取辅助资料信息集合
        /// </summary>
        /// <param name="query">查询参数</param>
        /// <returns>辅助资料明细输出集合</returns>
        public virtual List<AssistantDataDetailOutput> GetAssistantDataDetailOutputList(AssistantDataDetailQuery query)
        {
            if (query == null)
            {
                throw new ValidateException("查询信息不能为空！");
            }

            if (string.IsNullOrWhiteSpace(query.AssistantDataNumber))
            {
                throw new ValidateException("辅助资料类别信息不能为空！");
            }

            string strSql = $@"/*dialect*/
SELECT t11.FID                       AS FASSISTANTDATAID,
       t11.FNUMBER                   AS FASSISTANTDATANUMBER,
	   ISNULL(t12.FNAME, '')         AS FASSISTANTDATANAME,
	   ISNULL(t12.FDESCRIPTION, '')  AS FASSISTANTDATADESCRIPTION,

       t21.FUSEORGID,
       t21.FENTRYID                  AS FASSISTANTDATADETAILID,
	   t21.FSEQ                      AS FASSISTANTDATADETAILSEQ,
	   t21.FNUMBER                   AS FASSISTANTDATADETAILNUMBER,
	   ISNULL(t22.FDATAVALUE, '')    AS FASSISTANTDATADETAILNAME,
	   ISNULL(t22.FDESCRIPTION, '')  AS FASSISTANTDATADETAILDESCRIPTION
FROM   T_BAS_ASSISTANTDATA AS t11
       LEFT OUTER JOIN T_BAS_ASSISTANTDATA_L AS t12
	     ON t11.FID = t12.FID
		    AND t12.FLOCALEID = 2052

       INNER JOIN T_BAS_ASSISTANTDATAENTRY AS t21
	     ON t11.FID = t21.FID
	   LEFT OUTER JOIN T_BAS_ASSISTANTDATAENTRY_L AS t22
	     ON t21.FENTRYID = t22.FENTRYID
		    AND t22.FLOCALEID = 2052
WHERE  t11.FNUMBER = '{query.AssistantDataNumber}'
       AND t21.FDOCUMENTSTATUS = 'C'
       AND t21.FFORBIDSTATUS = 'A'
ORDER BY t11.FNUMBER,
         t21.FSEQ ASC;";

            DynamicObjectCollection dynamicObjectCollection = DBServiceHelper.ExecuteDynamicObject(this._Context, strSql);

            if (dynamicObjectCollection != null && dynamicObjectCollection.Count > 0)
            {
                return this.ConvertAssistantDataDetailToOutput(dynamicObjectCollection); ;
            }

            return new List<AssistantDataDetailOutput>();
        }

        /// <summary>
        /// 将动态对象转换为辅助资料明细输出
        /// </summary>
        /// <param name="dynamicObject">动态对象</param>
        /// <returns>辅助资料明细输出</returns>
        private AssistantDataDetailOutput ConvertAssistantDataDetailToOutput(DynamicObject dynamicObject)
        {
            if (dynamicObject == null)
            {
                return null;
            }

            return new AssistantDataDetailOutput
            {
                UseOrgId = dynamicObject.GetPropertyValue<long>("FUSEORGID"),

                AssistantDataId = dynamicObject.GetPropertyValue<string>("FASSISTANTDATAID"),
                AssistantDataNumber = dynamicObject.GetPropertyValue<string>("FASSISTANTDATANUMBER"),
                AssistantDataName = dynamicObject.GetPropertyValue<string>("FASSISTANTDATANAME"),
                AssistantDataDescription = dynamicObject.GetPropertyValue<string>("FASSISTANTDATADESCRIPTION"),

                AssistantDataDetailSeq = dynamicObject.GetPropertyValue<int>("FASSISTANTDATADETAILSEQ"),
                AssistantDataDetailId = dynamicObject.GetPropertyValue<string>("FASSISTANTDATADETAILID"),
                AssistantDataDetailNumber = dynamicObject.GetPropertyValue<string>("FASSISTANTDATADETAILNUMBER"),
                AssistantDataDetailName = dynamicObject.GetPropertyValue<string>("FASSISTANTDATADETAILNAME"),
                AssistantDataDetailDescription = dynamicObject.GetPropertyValue<string>("FASSISTANTDATADETAILDESCRIPTION")
            };
        }

        /// <summary>
        /// 将动态对象集合转换为辅助资料明细输出集合
        /// </summary>
        /// <param name="dynamicObjectCollection">动态对象集合</param>
        /// <returns>辅助资料明细输出集合</returns>
        private List<AssistantDataDetailOutput> ConvertAssistantDataDetailToOutput(DynamicObjectCollection dynamicObjectCollection)
        {
            if (!(dynamicObjectCollection != null && dynamicObjectCollection.Count > 0))
            {
                return new List<AssistantDataDetailOutput>();
            }

            return dynamicObjectCollection.Select(p => this.ConvertAssistantDataDetailToOutput(p)).ToList();
        }
    }
}