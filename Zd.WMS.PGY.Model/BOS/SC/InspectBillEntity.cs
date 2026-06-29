using Kingdee.BOS;
using Kingdee.BOS.Orm.DataEntity;
using Zd.WMS.PGY.Model.Base;
using Zd.WMS.PGY.Model.BOS.BD;
using Zd.WMS.PGY.Model.MDL;

namespace Zd.WMS.PGY.Model.BOS.SC
{
    /// <summary>
    /// 检验单--明细信息
    /// </summary>
    public class InspectBillEntity : Entry
    {
        public InspectBillEntity(DynamicObject entity, Context context) : base(entity, context)
        {
        }


    }
}