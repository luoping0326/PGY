using Kingdee.BOS;
using Kingdee.BOS.Orm.DataEntity;

using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

using Zd.WMS.PGY.Model.Base;

namespace Zd.WMS.PGY.Model.BOS.BD
{
    /// <summary>
    /// 客户物料
    /// </summary>
    public class CustMatMappingView : BaseData
    {
        public CustMatMappingView(DynamicObject entity, Context context) : base(entity, context)
        {
        }
    }
}
