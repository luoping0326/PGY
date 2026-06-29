using Kingdee.BOS.Orm.DataEntity;
using Kingdee.BOS;
using Zd.WMS.PGY.Model.Base;

namespace Zd.WMS.PGY.Model.PTM
{
    /// <summary>
    /// 打印机类型
    /// </summary>
    public class PrinterType : BaseData
    {
        public PrinterType(DynamicObject entity, Context context) : base(entity, context)
        {
        }
    }
}