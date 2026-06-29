using Kingdee.BOS;
using Kingdee.BOS.Orm.DataEntity;
using Zd.WMS.PGY.Domain.Model.MNT;
using Zd.WMS.PGY.Model.Base;
using Zd.WMS.PGY.Model.BOS.BD;

namespace Zd.WMS.PGY.Model.MNT
{
    /// <summary>
    /// 条码拆装箱明细信息 
    /// </summary>  
    public partial class PackagingEntity : Entry
    {
        public PackagingEntity(DynamicObject entity, Context context) : base(entity, context)
        {
        }

    }
}
