using Kingdee.BOS.Orm.DataEntity;
using Kingdee.BOS;
using Zd.WMS.PGY.Model.Base;


namespace Zd.WMS.PGY.Model.BOS.OEM
{
    /// <summary>
    /// 工序转移单
    /// </summary>
    public class SFCOperationTransfer : Bill
    {
        public SFCOperationTransfer(DynamicObject entity, Context context) : base(entity, context)
        {
        }
    }
}