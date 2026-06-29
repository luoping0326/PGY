using Kingdee.BOS;
using Kingdee.BOS.Orm.DataEntity;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Zd.WMS.PGY.Model.Base
{
    /// <summary>
    /// 单据状态配置--单据体 
    /// </summary>  
    public partial class BillStatusConfigEntity : Entry
    {
        public BillStatusConfigEntity(DynamicObject entity, Context context) : base(entity, context)
        {
        }

        /// <summary>
        /// 单据类型
        /// </summary>      
        public string BillType
        {
            get { return this.GetPropertyValue<string>("BillType"); }
            set { this.SetPropertyValue("BillType", value); }
        }

        /// <summary>
        /// 单据状态
        /// </summary>      
        public string BillStatus
        {
            get { return this.GetPropertyValue<string>("BillStatus"); }
            set { this.SetPropertyValue("BillStatus", value); }
        }
    }
}
