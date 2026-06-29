using Kingdee.BOS;
using Kingdee.BOS.Orm.DataEntity;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Zd.WMS.PGY.Domain.Model.MNT;
using Zd.WMS.PGY.Model.Base;
using Zd.WMS.PGY.Model.BOS.BD;
using Zd.WMS.PGY.Model.BOS.OEM;

namespace Zd.WMS.PGY.Model.MNT
{
    /// <summary>
    /// 工艺参数记录 
    /// </summary>  
    public partial class RouteParamRecord : Bill
    {
        public RouteParamRecord(DynamicObject entity, Context context) : base(entity, context)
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
        /// 设备 id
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
        /// 记录时间
        /// </summary>      
        public DateTime RecordTime
        {
            get { return this.GetPropertyValue<DateTime>("RecordTime"); }
            set { this.SetPropertyValue("RecordTime", value); }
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
        /// 工序 id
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
            get { return this.ProcessId > 0 && this.Process != null ? this.Process.Number : string.Empty; }
        }

        /// <summary>
        /// 工序名称
        /// </summary>      
        public string ProcessName
        {
            get { return this.ProcessId > 0 && this.Process != null ? this.Process.Name : string.Empty; }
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
        /// 参数采集方式
        /// </summary>      
        public string CaptureType
        {
            get { return this.GetPropertyValue<string>("CaptureType"); }
            set { this.SetPropertyValue("CaptureType", value); }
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
        /// 生产订单行内码
        /// </summary>      
        public long MoEntryId
        {
            get { return this.GetPropertyValue<long>("MoEntryId"); }
            set { this.SetPropertyValue("MoEntryId", value); }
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
        /// 生产订单内码
        /// </summary>      
        public long MoId
        {
            get { return this.GetPropertyValue<long>("MoId"); }
            set { this.SetPropertyValue("MoId", value); }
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
        /// 条码类型
        /// </summary>      
        public string BarcodeType
        {
            get { return this.GetPropertyValue<string>("BarcodeType"); }
            set { this.SetPropertyValue("BarcodeType", value); }
        }

        /// <summary>
        /// 物料条码 
        /// </summary>
        public BarcodeMainFile MaterialBarcode
        {
            get { return this.MaterialBarcodeId > 0 ? this.GetPropertyModel<BarcodeMainFile>("MaterialBarcodeId") : null; }
            set { base.SetPropertyValue("MaterialBarcodeId", value?.DynamicObject); }
        }

        /// <summary>
        /// 物料条码 id
        /// </summary>      
        public long MaterialBarcodeId
        {
            get { return this.GetPropertyValue<long>("MaterialBarcodeId_Id"); }
            set { this.SetPropertyValue("MaterialBarcodeId_Id", value); }
        }

        /// <summary>
        /// 物料条码编码
        /// </summary>      
        public string MaterialBarcodeNumber
        {
            get { return this.MaterialBarcodeId > 0 && this.MaterialBarcode != null ? this.MaterialBarcode.Number : string.Empty; }
        }

        /// <summary>
        /// 物料条码名称
        /// </summary>      
        public string MaterialBarcodeName
        {
            get { return this.MaterialBarcodeId > 0 && this.MaterialBarcode != null ? this.MaterialBarcode.Name : string.Empty; }
        }

        /// <summary>
        /// 周转条码 
        /// </summary>
        public TurnoverBarcode TurnoverBarcode
        {
            get { return this.TurnoverBarcodeId > 0 ? this.GetPropertyModel<TurnoverBarcode>("TurnoverBarcodeId") : null; }
            set { base.SetPropertyValue("TurnoverBarcodeId", value?.DynamicObject); }
        }

        /// <summary>
        /// 周转条码 id
        /// </summary>      
        public long TurnoverBarcodeId
        {
            get { return this.GetPropertyValue<long>("TurnoverBarcodeId_Id"); }
            set { this.SetPropertyValue("TurnoverBarcodeId_Id", value); }
        }

        /// <summary>
        /// 周转条码编码
        /// </summary>      
        public string TurnoverBarcodeNumber
        {
            get { return this.TurnoverBarcodeId > 0 && this.TurnoverBarcode != null ? this.TurnoverBarcode.Number : string.Empty; }
        }

        /// <summary>
        /// 周转条码名称
        /// </summary>      
        public string TurnoverBarcodeName
        {
            get { return this.TurnoverBarcodeId > 0 && this.TurnoverBarcode != null ? this.TurnoverBarcode.Name : string.Empty; }
        }

        /// <summary>
        /// 记录人内码
        /// </summary>      
        public long RecordEmployeeId
        {
            get { return this.GetPropertyValue<long>("RecordEmployeeId_Id"); }
            set { this.SetPropertyValue("RecordEmployeeId_Id", value); }
        }

        /// <summary>
        /// 记录人 
        /// </summary>
        public Empinfo RecordEmployee
        {
            get { return this.RecordEmployeeId > 0 ? this.GetPropertyModel<Empinfo>("RecordEmployeeId") : null; }
            set { base.SetPropertyValue("RecordEmployeeId", value?.DynamicObject); }
        }

        /// <summary>
        /// 明细信息
        /// </summary>      
        public ItemList<RouteParamRecordEntity> EntityList
        {
            get { return new ItemList<RouteParamRecordEntity>(this.GetPropertyValue<DynamicObjectCollection>("Entity"), this.Context); }
        }

        /// <summary>
        /// 创建明细信息
        /// </summary>      
        public RouteParamRecordEntity CreateEntityList()
        {
            return new RouteParamRecordEntity(new DynamicObject(EntityList.DynamicCollectionItemPropertyType), this.Context);
        }
    }
}
