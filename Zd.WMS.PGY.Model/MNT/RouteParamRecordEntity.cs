using Kingdee.BOS;
using Kingdee.BOS.Orm.DataEntity;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Zd.WMS.PGY.Model.Base;
using Zd.WMS.PGY.Model.MDL;

namespace Zd.WMS.PGY.Model.MNT
{
    /// <summary>
    /// 工艺参数记录 -明细信息 
    /// </summary>  
    public partial class RouteParamRecordEntity : Entry
    {
        public RouteParamRecordEntity(DynamicObject entity, Context context) : base(entity, context)
        {
        }

        /// <summary>
        /// 参数 
        /// </summary>
        public EquipmentParam EquipmentParam
        {
            get { return this.EquipmentParamId > 0 ? this.GetPropertyModel<EquipmentParam>("EquipmentParamId") : null; }
            set { base.SetPropertyValue("EquipmentParamId", value?.DynamicObject); }
        }

        /// <summary>
        /// 参数 id
        /// </summary>      
        public long EquipmentParamId
        {
            get { return this.GetPropertyValue<long>("EquipmentParamId_Id"); }
            set { this.SetPropertyValue("EquipmentParamId_Id", value); }
        }

        /// <summary>
        /// 参数编码
        /// </summary>      
        public string EquipmentParamNumber
        {
            get { return this.EquipmentParamId > 0 && this.EquipmentParam != null ? this.EquipmentParam.Number : string.Empty; }
        }

        /// <summary>
        /// 参数名称
        /// </summary>      
        public string EquipmentParName
        {
            get { return this.EquipmentParamId > 0 && this.EquipmentParam != null ? this.EquipmentParam.Name : string.Empty; }
        }

        /// <summary>
        /// 标准值
        /// </summary>      
        public string StandardValue
        {
            get { return this.GetPropertyValue<string>("StandardValue"); }
            set { this.SetPropertyValue("StandardValue", value); }
        }

        /// <summary>
        /// 实际值
        /// </summary>      
        public string RealValue
        {
            get { return this.GetPropertyValue<string>("RealValue"); }
            set { this.SetPropertyValue("RealValue", value); }
        }
    }
}
