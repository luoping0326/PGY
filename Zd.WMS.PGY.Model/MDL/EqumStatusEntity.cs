using Kingdee.BOS.Orm.DataEntity;
using Zd.WMS.PGY.Model.Base;
using Kingdee.BOS;
using Zd.WMS.PGY.Model.BOS.OEM;

namespace Zd.WMS.PGY.Model.MDL
{
    /// <summary>
    /// 设备状态码->明细
    /// </summary>  
    public class EqumStatusEntity : Entry
    {
        public EqumStatusEntity(DynamicObject entity, Context context) : base(entity, context)
        {
        }

        /// <summary>
        /// 设备状态码
        /// </summary>      
        public string EpStatusCode
        {
            get { return this.GetPropertyValue<string>("EpStatusCode"); }
            set { this.SetPropertyValue("EpStatusCode", value); }
        }

        /// <summary>
        /// 状态
        /// </summary>      
        public string EpStatusName
        {
            get { return this.GetPropertyValue<string>("EpStatusName"); }
            set { this.SetPropertyValue("EpStatusName", value); }
        }

        /// <summary>
        /// 描述
        /// </summary>      
        public string StatusDesc
        {
            get { return this.GetPropertyValue<string>("StatusDesc"); }
            set { this.SetPropertyValue("StatusDesc", value); }
        }

        /// <summary>
        /// 备注
        /// </summary>      
        public string StatusRemark
        {
            get { return this.GetPropertyValue<string>("StatusRemark"); }
            set { this.SetPropertyValue("StatusRemark", value); }
        }
    }
}