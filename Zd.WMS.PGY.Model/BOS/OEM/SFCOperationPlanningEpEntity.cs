using Kingdee.BOS;
using Kingdee.BOS.Orm.DataEntity;
using Zd.WMS.PGY.Model.Base;
using Zd.WMS.PGY.Model.BOS.BD;
using Zd.WMS.PGY.Model.MDL;

namespace Zd.WMS.PGY.Model.BOS.OEM
{
    /// <summary>
    /// 工序计划->工序序列->工序列表->设备列表
    /// </summary>
    public class SFCOperationPlanningEpEntity : Entry
    {
        public SFCOperationPlanningEpEntity(DynamicObject entity, Context context) : base(entity, context)
        {
        }

        /// <summary>
        /// 设备
        /// </summary>
        public Equipment Equipment
        {
            get { return this.EquipmentId > 0 ? this.GetPropertyModel<Equipment>("ProcessEpId") : null; }
            set { base.SetPropertyValue("ProcessEpId", value?.DynamicObject); }
        }

        /// <summary>
        /// 设备id
        /// </summary>      
        public long EquipmentId
        {
            get { return this.GetPropertyValue<long>("ProcessEpId_Id"); }
            set { this.SetPropertyValue("ProcessEpId_Id", value); }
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
            get { return this.ParamEquipmentTypeId > 0 ? this.GetPropertyModel<EqumCategory>("ProcessEpCateId") : null; }
            set { base.SetPropertyValue("ProcessEpCateId", value?.DynamicObject); }
        }

        /// <summary>
        /// 设备类别 id
        /// </summary>      
        public long ParamEquipmentTypeId
        {
            get { return this.GetPropertyValue<long>("ProcessEpCateId_Id"); }
            set { this.SetPropertyValue("ProcessEpCateId_Id", value); }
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