using Kingdee.BOS.Core.DynamicForm.PlugIn.Args;
using System.Collections.Generic;
using Kingdee.BOS.Core.Metadata;
using Kingdee.BOS.Contracts;
using Kingdee.BOS.App;
using Kingdee.BOS;
using System.Linq;

namespace Zd.WMS.PGY.Util
{
    /// <summary>
    /// 业务对象元素信息
    /// </summary>
    public class ElementsHelper
    {
        /// <summary>
        /// 获取单据所有key的集合
        /// </summary>
        /// <param name="context"></param>
        /// <param name="billId"></param>
        /// <returns></returns>
        public static List<string> GetAllElementsKey(Context context, string billId)
        {
            return !(ServiceHelper.GetService<IMetaDataService>().Load(context, billId) is FormMetadata formMetadata) ? new List<string>() : formMetadata.BusinessInfo.Elements.Select(p => p.Key).ToList();
        }

        /// <summary>
        /// 操作插件OnPreparePropertys加载所有字段元素
        /// </summary>
        public static void OnPreparePropertysGetAllElementsKey(BusinessInfo businessInfo, PreparePropertysEventArgs e)
        {
            List<string> fieldKeyList = businessInfo.GetFieldList().Where(p => p.Entity != null && p.BusinessServiceType == 4).Select(p => p.Key).ToList();

            if (fieldKeyList != null && fieldKeyList.Count() > 0)
            {
                foreach (string fieldKey in fieldKeyList)
                {
                    e.FieldKeys.Add(fieldKey);
                }
            }
        }
    }
}