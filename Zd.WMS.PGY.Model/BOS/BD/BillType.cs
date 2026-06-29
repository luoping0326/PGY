using Kingdee.BOS.Orm.DataEntity;
using Kingdee.BOS;
using Zd.WMS.PGY.Model.Base;

namespace Zd.WMS.PGY.Model.BOS.BD
{
    /// <summary>
    /// 单据类型 
    /// </summary>  
    public class BillType : BaseData
    {
        public BillType(DynamicObject entity, Context context) : base(entity, context)
        {
        }
    }
}