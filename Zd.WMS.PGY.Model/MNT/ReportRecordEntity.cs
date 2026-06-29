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

namespace Zd.WMS.PGY.Model.MNT
{
    /// <summary>
    /// 汇报记录-明细信息 
    /// </summary>  
    public partial class ReportRecordEntity : Entry
    {
        public ReportRecordEntity(DynamicObject entity, Context context) : base(entity, context)
        {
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
            set { base.SetPropertyValue("BarcodeId", value?.DynamicObject); }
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
        /// 周转条码 
        /// </summary>
        public TurnoverBarcode TurnoverBarcode
        {
            get { return this.TurnoverBarcodeId > 0 ? this.GetPropertyModel<TurnoverBarcode>("BarcodeId") : null; }
            set { base.SetPropertyValue("BarcodeId", value?.DynamicObject ); }
        }

        /// <summary>
        /// 周转条码 id
        /// </summary>      
        public long TurnoverBarcodeId
        {
            get { return this.GetPropertyValue<long>("BarcodeId_Id"); }
            set { this.SetPropertyValue("BarcodeId_Id", value); }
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
        public string BarcodeName
        {
            get { return this.TurnoverBarcodeId > 0 && this.TurnoverBarcode != null ? this.TurnoverBarcode.Name : string.Empty; }
        }

        /// <summary>
        /// 条码数量
        /// </summary>      
        public decimal BarcodeQty
        {
            get { return this.GetPropertyValue<decimal>("BarcodeQty"); }
            set { this.SetPropertyValue("BarcodeQty", value); }
        }

        /// <summary>
        /// 完工数量
        /// </summary>      
        public decimal FinishQty
        {
            get { return this.GetPropertyValue<decimal>("FinishQty"); }
            set { this.SetPropertyValue("FinishQty", value); }
        }

        /// <summary>
        /// 合格数量
        /// </summary>      
        public decimal QualifiedQty
        {
            get { return this.GetPropertyValue<decimal>("QualifiedQty"); }
            set { this.SetPropertyValue("QualifiedQty", value); }
        }

        /// <summary>
        /// 不良数量
        /// </summary>      
        public decimal UnQualifiedQty
        {
            get { return this.GetPropertyValue<decimal>("UnQualifiedQty"); }
            set { this.SetPropertyValue("UnQualifiedQty", value); }
        }

        /// <summary>
        /// 工废数量
        /// </summary>      
        public decimal IndustrialWasteQty
        {
            get { return this.GetPropertyValue<decimal>("IndustrialWasteQty"); }
            set { this.SetPropertyValue("IndustrialWasteQty", value); }
        }

        /// <summary>
        /// 料废数量
        /// </summary>      
        public decimal MaterialWasteQty
        {
            get { return this.GetPropertyValue<decimal>("MaterialWasteQty"); }
            set { this.SetPropertyValue("MaterialWasteQty", value); }
        }

        /// <summary>
        /// 待返工数量
        /// </summary>      
        public decimal ReworkQty
        {
            get { return this.GetPropertyValue<decimal>("ReworkQty"); }
            set { this.SetPropertyValue("ReworkQty", value); }
        }

        /// <summary>
        /// 实作工时
        /// </summary>      
        public decimal WorkHours
        {
            get { return this.GetPropertyValue<decimal>("WorkHours"); }
            set { this.SetPropertyValue("WorkHours", value); }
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
        /// 投料记录内码
        /// </summary>
        public long FeedingRecordId
        {
            get { return this.GetPropertyValue<long>("FeedingRecordId"); }
            set { this.SetPropertyValue("FeedingRecordId", value); }
        }

        /// <summary>
        /// 投料记录行内码
        /// </summary>
        public long FeedingRecordEntryId
        {
            get { return this.GetPropertyValue<long>("FeedingRecordEntryId"); }
            set { this.SetPropertyValue("FeedingRecordEntryId", value); }
        }

        /// <summary>
        /// 全部耗用
        /// </summary>      
        public bool IsOver
        {
            get { return this.GetPropertyValue<bool>("IsOver"); }
            set { this.SetPropertyValue("IsOver", value); }
        }
    }
}
