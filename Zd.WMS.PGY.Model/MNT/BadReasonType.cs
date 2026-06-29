using Kingdee.BOS.Orm.DataEntity;
using Zd.WMS.PGY.Model.Base;
using Kingdee.BOS;
using System;
using Zd.WMS.PGY.Model.BOS.BD;
using Zd.WMS.PGY.Core;
using Zd.WMS.PGY.Model.BOS.OEM;

namespace Zd.WMS.PGY.Model.NNT
{
    /// <summary>
    /// 不良分类 
    /// </summary>  
    public class BadReasonType : BaseData
    {
        public BadReasonType(DynamicObject entity, Context context) : base(entity, context)
        {
        }

    }
}