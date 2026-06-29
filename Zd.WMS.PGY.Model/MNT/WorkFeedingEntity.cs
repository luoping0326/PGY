using Kingdee.BOS;
using Kingdee.BOS.Orm.DataEntity;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Zd.WMS.PGY.Domain.Model.MNT;
using Zd.WMS.PGY.Model.Base;
using Zd.WMS.PGY.Model.BOS.BD;

namespace Zd.WMS.PGY.Model.MNT
{
    /// <summary>
    /// 明细信息 
    /// </summary>  
    public partial class WorkFeedingEntity : Entry
    {
        public WorkFeedingEntity(DynamicObject entity, Context context) : base(entity, context)
        {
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
        public string MateiralBarcodeNumber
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
        /// 条码号
        /// </summary>      
        public string BarcodeNumber
        {
            get { return this.GetPropertyValue<string>("BarcodeNumber"); }
            set { this.SetPropertyValue("BarcodeNumber", value); }
        }

        /// <summary>
        /// 物料编码 
        /// </summary>
        public Material Material
        {
            get { return this.MaterialId > 0 ? this.GetPropertyModel<Material>("MaterialId") : null; }
            set { base.SetPropertyValue("MaterialId", value?.DynamicObject); }
        }

        /// <summary>
        /// 物料 id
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
        /// 条码数量
        /// </summary>      
        public decimal BarcodeQty
        {
            get { return this.GetPropertyValue<decimal>("BarcodeQty"); }
            set { this.SetPropertyValue("BarcodeQty", value); }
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
        /// 生产领料单号
        /// </summary>      
        public string PickMtrlNo
        {
            get { return this.GetPropertyValue<string>("PickMtrlNo"); }
            set { this.SetPropertyValue("PickMtrlNo", value); }
        }

        /// <summary>
        /// BOM单件用量
        /// </summary>      
        public decimal BomQty
        {
            get { return this.GetPropertyValue<decimal>("BomQty"); }
            set { this.SetPropertyValue("BomQty", value); }
        }

        /// <summary>
        /// 已耗用数量
        /// </summary>      
        public decimal UsedQty
        {
            get { return this.GetPropertyValue<decimal>("UsedQty"); }
            set { this.SetPropertyValue("UsedQty", value); }
        }

        /// <summary>
        /// 剩余数量
        /// </summary>      
        public decimal RemainQty
        {
            get { return this.GetPropertyValue<decimal>("RemainQty"); }
            set { this.SetPropertyValue("RemainQty", value); }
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
