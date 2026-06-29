using Kingdee.BOS.Orm.DataEntity;
using Zd.WMS.PGY.Model.Base;
using Kingdee.BOS;
using Zd.WMS.PGY.Model.BOS.OEM;

namespace Zd.WMS.PGY.Model.MDL
{
    /// <summary>
    /// 工序设备参数配置->参数子单据体
    /// </summary>  
    public class ProcessEpParamSubP : Entry
    {
        public ProcessEpParamSubP(DynamicObject entity, Context context) : base(entity, context)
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
        /// 标准值
        /// </summary>      
        public string StandardValue
        {
            get { return this.GetPropertyValue<string>("StandardValue"); }
            set { this.SetPropertyValue("StandardValue", value); }
        }

        /// <summary>
        /// 比对参数
        /// </summary>      
        public bool IsCompareParam
        {
            get { return this.GetPropertyValue<bool>("IsCompareParam"); }
            set { this.SetPropertyValue("IsCompareParam", value); }
        }

        /// <summary>
        /// 是否首件确认参数
        /// </summary>      
        public bool IsFirstConfirmParam
        {
            get { return this.GetPropertyValue<bool>("IsFirstConfirmParam"); }
            set { this.SetPropertyValue("IsFirstConfirmParam", value); }
        }
    }
}