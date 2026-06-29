using Kingdee.BOS;
using Kingdee.BOS.Orm.DataEntity;
using System;
using Zd.WMS.PGY.Model.Base;
using Zd.WMS.PGY.Model.BOS.BD;
using Zd.WMS.PGY.Model.BOS.OEM;

namespace Zd.WMS.PGY.Model.EPN
{
    /// <summary>
    /// 异常记录
    /// </summary>
    public class ExceptionRecord : Bill
    {
        public ExceptionRecord(DynamicObject entity, Context context) : base(entity, context)
        {
        }

        /// <summary>
        /// 物料 
        /// </summary>
        public Material Material
        {
            get { return this.MaterialId > 0 ? this.GetPropertyModel<Material>("MaterialId") : null; }
            set { base.SetPropertyValue("MaterialId", value?.DynamicObject); }
        }

        /// <summary>
        /// 物料id
        /// </summary>      
        public long MaterialId
        {
            get { return this.GetPropertyValue<long>("MaterialId_Id"); }
            set { this.SetPropertyValue("MaterialId_Id", value); }
        }

        /// <summary>
        /// 物料编码
        /// </summary>      
        public string MaterialNumber
        {
            get { return this.MaterialId > 0 && this.Material != null ? this.Material.Number : string.Empty; }
        }

        /// <summary>
        /// 物料名称
        /// </summary>      
        public string MaterialName
        {
            get { return this.MaterialId > 0 && this.Material != null ? this.Material.Name : string.Empty; }
        }

        /// <summary>
        /// 规格型号
        /// </summary>      
        public string Specification
        {
            get { return this.MaterialId > 0 && this.Material != null ? this.Material.Specification : string.Empty; }
        }

        /// <summary>
        /// 工序id
        /// </summary>      
        public long ProcessId
        {
            get { return this.GetPropertyValue<long>("ProcessId_Id"); }
            set { this.SetPropertyValue("ProcessId_Id", value); }
        }

        /// <summary>
        /// 工序编码
        /// </summary>      
        public string ProcessNumber
        {
            get { return this.Process?.Number; }
        }

        /// <summary>
        /// 工序名称
        /// </summary>      
        public string ProcessName
        {
            get { return this.Process?.Name; }
        }

        /// <summary>
        /// 工序 
        /// </summary>
        public Process Process
        {
            get { return this.ProcessId > 0 ? this.GetPropertyModel<Process>("ProcessId") : null; }
            set { base.SetPropertyValue("ProcessId", value?.DynamicObject); }
        }

        /// <summary>
        /// 生产订单内码
        /// </summary>      
        public long MoId
        {
            get { return this.GetPropertyValue<long>("MoId"); }
            set { this.SetPropertyValue("MoId", value); }
        }

        /// <summary>
        /// 生产订单行内码
        /// </summary>      
        public long MoEntryId
        {
            get { return this.GetPropertyValue<long>("MoEntryId"); }
            set { this.SetPropertyValue("MoEntryId", value); }
        }

        /// <summary>
        /// 生产订单编号
        /// </summary>      
        public string MoOrderNo
        {
            get { return this.GetPropertyValue<string>("MoOrderNo"); }
            set { this.SetPropertyValue("MoOrderNo", value); }
        }

        /// <summary>
        /// 生产订单行号
        /// </summary>      
        public long MoOrderSeq
        {
            get { return this.GetPropertyValue<long>("MoOrderSeq"); }
            set { this.SetPropertyValue("MoOrderSeq", value); }
        }

        /// <summary>
        /// 工序计划编号
        /// </summary>      
        public string ProcessPlanNo
        {
            get { return this.GetPropertyValue<string>("ProcessPlanNo"); }
            set { this.SetPropertyValue("ProcessPlanNo", value); }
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
        /// 工序计划内码
        /// </summary>      
        public long ProcessPlanId
        {
            get { return this.GetPropertyValue<long>("ProcessPlanId"); }
            set { this.SetPropertyValue("ProcessPlanId", value); }
        }

        /// <summary>
        /// 工序列表内码
        /// </summary>      
        public long ProcessSubId
        {
            get { return this.GetPropertyValue<long>("ProcessSubId"); }
            set { this.SetPropertyValue("ProcessSubId", value); }
        }

        /// <summary>
        /// 工序序列内码
        /// </summary>      
        public long ProcessSeqId
        {
            get { return this.GetPropertyValue<long>("ProcessSeqId"); }
            set { this.SetPropertyValue("ProcessSeqId", value); }
        }

        /// <summary>
        /// 条码号
        /// </summary>
        public string BarcodeNumber
        {
            get { return this.GetPropertyValue<string>("BarcodeNumber"); }
            set { this.SetPropertyValue("BarcodeNumber", value); }
        }

        /// <summary>
        /// 异常发生时间
        /// </summary>
        public DateTime ExceptionTime
        {
            get { return this.GetPropertyValue<DateTime>("ExceptionTime"); }
            set { this.SetPropertyValue("ExceptionTime", value); }
        }

        /// <summary>
        /// 单据体
        /// </summary>
        public ItemList<ExceptionRecordEntity> ExceptionRecordEntityList
        {
            get { return new ItemList<ExceptionRecordEntity>(base.GetPropertyValue<DynamicObjectCollection>("Entity"), this.Context); }
        }

        /// <summary>
        /// 创建单据体
        /// </summary>
        public ExceptionRecordEntity CreateExceptionRecordEntity()
        {
            return new ExceptionRecordEntity(new DynamicObject(this.ExceptionRecordEntityList.DynamicCollectionItemPropertyType), this.Context);
        }
    }
}