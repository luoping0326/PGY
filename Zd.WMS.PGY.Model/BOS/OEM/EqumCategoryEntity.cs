using Kingdee.BOS.Orm.DataEntity;
using Kingdee.BOS;
using Zd.WMS.PGY.Model.Base;
using Zd.WMS.PGY.Model.MDL;

namespace Zd.WMS.PGY.Model.BOS.OEM
{
    /// <summary>
    /// 设备类别->参数列表
    /// </summary>
    public class EqumCategoryEntity : Entry
    {
        public EqumCategoryEntity(DynamicObject entity, Context context) : base(entity, context)
        {
        }

        /// <summary>
        /// 参数编码 
        /// </summary>
        public EquipmentParam EquipmentParam
        {
            get { return this.EquipmentParamId > 0 ? this.GetPropertyModel<EquipmentParam>("EquipmentParamId") : null; }
            set { base.SetPropertyValue("EquipmentParamId", value?.DynamicObject); }
        }

        /// <summary>
        /// 参数编码 id
        /// </summary>      
        public long EquipmentParamId
        {
            get { return this.GetPropertyValue<long>("EquipmentParamId_Id"); }
            set { this.SetPropertyValue("EquipmentParamId_Id", value); }
        }

        /// <summary>
        /// 参数编码编码
        /// </summary>      
        public string EquipmentParamNumber
        {
            get { return this.EquipmentParamId > 0 && this.EquipmentParam != null ? this.EquipmentParam.Number : string.Empty; }
        }

        /// <summary>
        /// 参数编码名称
        /// </summary>      
        public string EquipmentParamName
        {
            get { return this.EquipmentParamId > 0 && this.EquipmentParam != null ? this.EquipmentParam.Name : string.Empty; }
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