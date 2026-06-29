using Kingdee.BOS;
using Kingdee.BOS.Orm.DataEntity;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Zd.WMS.PGY.Model.Base;

namespace Zd.WMS.PGY.Model.MDL
{
    public partial class EquipmentParam : BaseData
    {
        /// <summary>
        /// 设备参数
        /// </summary>
        /// <param name="entity"></param>
        /// <param name="context"></param>
        public EquipmentParam(DynamicObject entity, Context context) : base(entity, context)
        {
        }

        /// <summary>
        /// 值类型
        /// </summary>      
        public string ValueType
        {
            get { return this.GetPropertyValue<string>("ValueType"); }
            set { this.SetPropertyValue("ValueType", value); }
        }

        /// <summary>
        /// 采集方式
        /// </summary>      
        public string CaptureType
        {
            get { return this.GetPropertyValue<string>("CaptureType"); }
            set { this.SetPropertyValue("CaptureType", value); }
        }
    }
}
