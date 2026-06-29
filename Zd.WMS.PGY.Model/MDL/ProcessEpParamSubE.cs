using Kingdee.BOS.Orm.DataEntity;
using Zd.WMS.PGY.Model.Base;
using Kingdee.BOS;
using Zd.WMS.PGY.Model.BOS.OEM;

namespace Zd.WMS.PGY.Model.MDL
{
    /// <summary>
    /// 工序设备参数配置->设备子单据体
    /// </summary>  
    public class ProcessEpParamSubE : Entry
    {
        public ProcessEpParamSubE(DynamicObject entity, Context context) : base(entity, context)
        {
        }

        /// <summary>
        /// 设备
        /// </summary>
		public Equipment Equipment
        {
            get { return this.EquipmentId > 0 ? this.GetPropertyModel<Equipment>("EquipmentId") : null; }
            set { base.SetPropertyValue("EquipmentId", value?.DynamicObject); }
        }

        /// <summary>
        /// 设备id
        /// </summary>      
        public long EquipmentId
        {
            get { return this.GetPropertyValue<long>("EquipmentId_Id"); }
            set { this.SetPropertyValue("EquipmentId_Id", value); }
        }

        /// <summary>
        /// 设备编码
        /// </summary>      
        public string EquipmentNumber
        {
            get { return this.EquipmentId > 0 && this.Equipment != null ? this.Equipment.Number : string.Empty; }
        }

        /// <summary>
        /// 设备名称
        /// </summary>      
        public string EquipmentName
        {
            get { return this.EquipmentId > 0 && this.Equipment != null ? this.Equipment.Name : string.Empty; }
        }

        /// <summary>
        /// 设备类别 
        /// </summary>
        public EqumCategory ParamEquipmentType
        {
            get { return this.ParamEquipmentTypeId > 0 ? this.GetPropertyModel<EqumCategory>("ParamEquipmentTypeId") : null; }
            set { base.SetPropertyValue("ParamEquipmentTypeId", value?.DynamicObject); }
        }

        /// <summary>
        /// 设备类别 id
        /// </summary>      
        public long ParamEquipmentTypeId
        {
            get { return this.GetPropertyValue<long>("ParamEquipmentTypeId_Id"); }
            set { this.SetPropertyValue("ParamEquipmentTypeId_Id", value); }
        }

        /// <summary>
        /// 设备类别编码
        /// </summary>      
        public string ParamEquipmentTypeNumber
        {
            get { return this.ParamEquipmentTypeId > 0 && this.ParamEquipmentType != null ? this.ParamEquipmentType.Number : string.Empty; }
        }

        /// <summary>
        /// 设备类别名称
        /// </summary>      
        public string ParamEquipmentTypeName
        {
            get { return this.ParamEquipmentTypeId > 0 && this.ParamEquipmentType != null ? this.ParamEquipmentType.Name : string.Empty; }
        }
    }
}