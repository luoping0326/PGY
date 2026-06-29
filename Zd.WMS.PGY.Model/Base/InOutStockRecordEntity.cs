using Kingdee.BOS;
using Kingdee.BOS.Orm.DataEntity;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Zd.WMS.PGY.Model.Base;
using Zd.WMS.PGY.Model.BOS.BD;
using Zd.WMS.PGY.Model.BOS.OEM;
using Zd.WMS.PGY.Model.BOS.SC;
using Zd.WMS.PGY.Core;

namespace Zd.WMS.PGY.Model.WMS
{
    public class InOutStockRecordEntity : Entry
    {
        public InOutStockRecordEntity(DynamicObject entity, Context context) : base(entity, context)
        {
        }

        /// <summary>
        /// 勾选
        /// </summary>      
        public bool IsChecked
        {
            get { return this.GetPropertyValue<bool>("IsChecked"); }
            set { this.SetPropertyValue("IsChecked", value); }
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
        /// 数据来源
        /// </summary>      
        public string DataSource
        {
            get { return this.GetPropertyValue<string>("DataSource"); }
            set { this.SetPropertyValue("DataSource", value); }
        }

        /// <summary>
        /// 条码 
        /// </summary>
        public Barcode Barcode
        {
            private get { return this.BarcodeId > 0 ? this.GetPropertyModel<Barcode>("BarcodeId") : null; }
            set { base.SetPropertyValue("BarcodeId", value == null ? null : value.DynamicObject); }
        }

        /// <summary>
        /// 物料条码 id
        /// </summary>      
        public long BarcodeId
        {
            get { return this.GetPropertyValue<long>("BarcodeId_Id"); }
            set { this.SetPropertyValue("BarcodeId_Id", value); }
        }

        /// <summary>
        /// 物料条码编码
        /// </summary>      
        public string BarcodeNumber
        {
            get { return BarcodeId > 0 && this.Barcode != null ? this.Barcode.Number : string.Empty; }
        }

        /// <summary>
        /// 物料编码 
        /// </summary>
		public Material Material
        {
            private get { return this.MaterialId > 0 ? this.GetPropertyModel<Material>("MaterialId") : null; }
            set { base.SetPropertyValue("MaterialId", value == null ? null : value.DynamicObject); }
        }

        /// <summary>
        /// 物料编码 id
        /// </summary>      
        public long MaterialId
        {
            get { return this.GetPropertyValue<long>("MaterialId_Id"); }
            set { this.SetPropertyValue("MaterialId_Id", value); }
        }

        /// <summary>
        /// 物料编码编码
        /// </summary>      
        public string MaterialNumber
        {
            get { return this.MaterialId > 0 && this.Material != null ? this.Material.Number : string.Empty; }
        }

        /// <summary>
        /// 物料编码名称
        /// </summary>      
        public string MaterialName
        {
            get { return this.MaterialId > 0 && this.Material != null ? this.Material.Name : string.Empty; }
        }

        /// <summary>
        /// 计量单位 
        /// </summary>
        public Unit Unit
        {
            private get { return this.UnitId > 0 ? this.GetPropertyModel<Unit>("UnitId") : null; }
            set { base.SetPropertyValue("UnitId", value == null ? null : value.DynamicObject); }
        }

        /// <summary>
        /// 计量单位 id
        /// </summary>      
        public long UnitId
        {
            get { return this.GetPropertyValue<long>("UnitId_Id"); }
            set { this.SetPropertyValue("UnitId_Id", value); }
        }

        /// <summary>
        /// 计量单位编码
        /// </summary>      
        public string UnitNumber
        {
            get { return this.UnitId > 0 && this.Unit != null ? this.Unit.Number : string.Empty; }
        }

        /// <summary>
        /// 计量单位名称
        /// </summary>      
        public string UnitName
        {
            get { return this.UnitId > 0 && this.Unit != null ? this.Unit.Name : string.Empty; }
        }

        /// <summary>
        /// 辅助单位 
        /// </summary>
        public Unit AuxUnit
        {
            private get { return this.AuxUnitId > 0 ? this.GetPropertyModel<Unit>("AuxUnitId") : null; }
            set { base.SetPropertyValue("AuxUnitId", value == null ? null : value.DynamicObject); }
        }

        /// <summary>
        /// 辅助单位 id
        /// </summary>      
        public long AuxUnitId
        {
            get { return this.GetPropertyValue<long>("AuxUnitId_Id"); }
            set { this.SetPropertyValue("AuxUnitId_Id", value); }
        }

        /// <summary>
        /// 辅助单位编码
        /// </summary>      
        public string AuxUnitNumber
        {
            get { return this.AuxUnitId > 0 && this.AuxUnit != null ? this.AuxUnit.Number : string.Empty; }
        }

        /// <summary>
        /// 辅助单位名称
        /// </summary>      
        public string AuxUnitName
        {
            get { return this.AuxUnitId > 0 && this.AuxUnit != null ? this.AuxUnit.Name : string.Empty; }
        }

        /// <summary>
        /// 批号
        /// </summary>      
        public string LotText
        {
            get { return this.GetPropertyValue<string>("LotText"); }
            set { this.SetPropertyValue("LotText", value); }
        }

        /// <summary>
        /// 辅助属性
        /// </summary>
        public long AuxPropId
        {
            get { return base.GetPropertyValue<long>("AuxPropId_Id"); }
            set { base.SetPropertyValue("AuxPropId_Id", value); }
        }

        /// <summary>
        /// 出库仓库 
        /// </summary>
        public Stock OutStock
        {
            private get { return this.OutStockId > 0 ? this.GetPropertyModel<Stock>("OutStockId") : null; }
            set { base.SetPropertyValue("OutStockId", value == null ? null : value.DynamicObject); }
        }

        /// <summary>
        /// 出库仓库 id
        /// </summary>      
        public long OutStockId
        {
            get { return this.GetPropertyValue<long>("OutStockId_Id"); }
            set { this.SetPropertyValue("OutStockId_Id", value); }
        }

        /// <summary>
        /// 出库仓库编码
        /// </summary>      
        public string OutStockNumber
        {
            get { return this.OutStockId > 0 && this.OutStock != null ? this.OutStock.Number : string.Empty; }
        }

        /// <summary>
        /// 出库仓库名称
        /// </summary>      
        public string OutStockName
        {
            get { return this.OutStockId > 0 && this.OutStock != null ? this.OutStock.Name : string.Empty; }
        }

        /// <summary>
        /// 出库仓位内码
        /// </summary>
        public long OutStockLocId
        {
            get { return this.GetPropertyValue<long>("OutStockLocId_Id"); }
            set { this.SetPropertyValue("OutStockLocId_Id", value); }
        }

        /// <summary>
        /// 入库仓库 
        /// </summary>
        public Stock InStock
        {
            private get { return this.InStockId > 0 ? this.GetPropertyModel<Stock>("InStockId") : null; }
            set { base.SetPropertyValue("InStockId", value == null ? null : value.DynamicObject); }
        }

        /// <summary>
        /// 入库仓库 id
        /// </summary>      
        public long InStockId
        {
            get { return this.GetPropertyValue<long>("InStockId_Id"); }
            set { this.SetPropertyValue("InStockId_Id", value); }
        }

        /// <summary>
        /// 入库仓库编码
        /// </summary>      
        public string InStockNumber
        {
            get { return this.InStockId > 0 && this.InStock != null ? this.InStock.Number : string.Empty; }
        }

        /// <summary>
        /// 入库仓库名称
        /// </summary>      
        public string InStockName
        {
            get { return this.InStockId > 0 && this.InStock != null ? this.InStock.Name : string.Empty; }
        }

        /// <summary>
        /// 入库仓位内码
        /// </summary>
        public long InStockLocId
        {
            get { return this.GetPropertyValue<long>("InStockLocId_Id"); }
            set { this.SetPropertyValue("InStockLocId_Id", value); }
        }

        /// <summary>
        /// 数量
        /// </summary>      
        public decimal Qty
        {
            get { return this.GetPropertyValue<decimal>("Qty"); }
            set { this.SetPropertyValue("Qty", value); }
        }

        /// <summary>
        /// 辅助数量
        /// </summary>      
        public decimal AuxQty
        {
            get { return this.GetPropertyValue<decimal>("AuxQty"); }
            set { this.SetPropertyValue("AuxQty", value); }
        }

        /// <summary>
        /// 生产日期
        /// </summary>
        public DateTime? ProduceDate
        {
            get { return this.GetPropertyValue<DateTime?>("ProduceDate"); }
            set { this.SetPropertyValue("ProduceDate", value); }
        }

        /// <summary>
        /// 失效日期
        /// </summary>
        public DateTime? ExpiryDate
        {
            get { return this.GetPropertyValue<DateTime?>("ExpiryDate"); }
            set { this.SetPropertyValue("ExpiryDate", value); }
        }


        /// <summary>
        /// 库存状态内码
        /// </summary>
        public long StockStatusId
        {
            get { return base.GetPropertyValue<long>("StockStatusId_Id"); }
            set { base.SetPropertyValue("StockStatusId_Id", value); }
        }

        /// <summary>
        /// 库存状态信息
        /// </summary>
        public StockStatus StockStatus
        {
            private get { return this.StockStatusId > 0 ? this.GetPropertyModel<StockStatus>("StockStatusId") : null; }
            set { base.SetPropertyValue("StockStatusId", value == null ? null : value.DynamicObject); }
        }

        /// <summary>
        /// 库存状态编码
        /// </summary>
        public string StockStatusNumber
        {
            get { return this.StockStatusId > 0 && this.StockStatus != null ? this.StockStatus.Number : string.Empty; }
        }

        /// <summary>
        /// 库存状态名称
        /// </summary>
        public string StockStatusName
        {
            get { return this.StockStatusId > 0 && this.StockStatus != null ? this.StockStatus.Name : string.Empty; }
        }


        /// <summary>
        /// 货主类型内码
        /// </summary>
        public string OwnerTypeId
        {
            get { return base.GetPropertyValue<string>("OwnerTypeId"); }
            set { base.SetPropertyValue("OwnerTypeId", value); }
        }

        /// <summary>
        /// 货主类型名称
        /// </summary>
        public string OwnerTypeName
        {
            get { return ERPOwnerTypeEnum.GetName(this.OwnerTypeId); }
        }


        /// <summary>
        /// 货主内码
        /// </summary>
        public long OwnerId
        {
            get { return base.GetPropertyValue<long>("OwnerId_Id"); }
            set { base.SetPropertyValue("OwnerId_Id", value); }
        }

        /// <summary>
        /// 货主编码
        /// </summary>
        public string OwnerNumber
        {
            get
            {
                if (!string.IsNullOrWhiteSpace(this.OwnerTypeId) && this.OwnerId > 0)
                {
                    if (this.OwnerTypeId.Equals(ERPOwnerTypeEnum.业务组织, StringComparison.OrdinalIgnoreCase))
                    {
                        Organization organization = base.GetPropertyModel<Organization>("OwnerId");

                        if (organization != null && organization.Id > 0)
                        {
                            return organization.Number;
                        }
                    }
                    else if (this.OwnerTypeId.Equals(ERPOwnerTypeEnum.供应商, StringComparison.OrdinalIgnoreCase))
                    {
                        Supplier supplier = base.GetPropertyModel<Supplier>("OwnerId");

                        if (supplier != null && supplier.Id > 0)
                        {
                            return supplier.Number;
                        }
                    }
                    else if (this.OwnerTypeId.Equals(ERPOwnerTypeEnum.客户, StringComparison.OrdinalIgnoreCase))
                    {
                        Customer customer = base.GetPropertyModel<Customer>("OwnerId");

                        if (customer != null && customer.Id > 0)
                        {
                            return customer.Number;
                        }
                    }
                }

                return string.Empty;
            }
        }

        /// <summary>
        /// 货主名称
        /// </summary>
        public string OwnerName
        {
            get
            {
                if (!string.IsNullOrWhiteSpace(this.OwnerTypeId) && this.OwnerId > 0)
                {
                    if (this.OwnerTypeId.Equals(ERPOwnerTypeEnum.业务组织, StringComparison.OrdinalIgnoreCase))
                    {
                        Organization organization = base.GetPropertyModel<Organization>("OwnerId");

                        if (organization != null && organization.Id > 0)
                        {
                            return organization.Name;
                        }
                    }
                    else if (this.OwnerTypeId.Equals(ERPOwnerTypeEnum.供应商, StringComparison.OrdinalIgnoreCase))
                    {
                        Supplier supplier = base.GetPropertyModel<Supplier>("OwnerId");

                        if (supplier != null && supplier.Id > 0)
                        {
                            return supplier.Name;
                        }
                    }
                    else if (this.OwnerTypeId.Equals(ERPOwnerTypeEnum.客户, StringComparison.OrdinalIgnoreCase))
                    {
                        Customer customer = base.GetPropertyModel<Customer>("OwnerId");

                        if (customer != null && customer.Id > 0)
                        {
                            return customer.Name;
                        }
                    }
                }

                return string.Empty;
            }
        }


        /// <summary>
        /// 保管者类型内码
        /// </summary>
        public string KeeperTypeId
        {
            get { return base.GetPropertyValue<string>("KeeperTypeId"); }
            set { base.SetPropertyValue("KeeperTypeId", value); }
        }

        /// <summary>
        /// 保管者类型名称
        /// </summary>
        public string KeeperTypeName
        {
            get { return ERPKeeperTypeEnum.GetName(this.KeeperTypeId); }
        }


        /// <summary>
        /// 保管者内码
        /// </summary>
        public long KeeperId
        {
            get { return base.GetPropertyValue<long>("KeeperId_Id"); }
            set { base.SetPropertyValue("KeeperId_Id", value); }
        }

        /// <summary>
        /// 保管者编码
        /// </summary>
        public string KeeperNumber
        {
            get
            {
                if (!string.IsNullOrWhiteSpace(this.KeeperTypeId) && this.KeeperId > 0)
                {
                    if (this.KeeperTypeId.Equals(ERPKeeperTypeEnum.业务组织, StringComparison.OrdinalIgnoreCase))
                    {
                        Organization organization = base.GetPropertyModel<Organization>("KeeperId");

                        if (organization != null && organization.Id > 0)
                        {
                            return organization.Number;
                        }
                    }
                    else if (this.KeeperTypeId.Equals(ERPKeeperTypeEnum.供应商, StringComparison.OrdinalIgnoreCase))
                    {
                        Supplier supplier = base.GetPropertyModel<Supplier>("KeeperId");

                        if (supplier != null && supplier.Id > 0)
                        {
                            return supplier.Number;
                        }
                    }
                    else if (this.KeeperTypeId.Equals(ERPKeeperTypeEnum.客户, StringComparison.OrdinalIgnoreCase))
                    {
                        Customer customer = base.GetPropertyModel<Customer>("KeeperId");

                        if (customer != null && customer.Id > 0)
                        {
                            return customer.Number;
                        }
                    }
                }

                return string.Empty;
            }
        }

        /// <summary>
        /// 保管者名称
        /// </summary>
        public string KeeperName
        {
            get
            {
                if (!string.IsNullOrWhiteSpace(this.KeeperTypeId) && this.KeeperId > 0)
                {
                    if (this.KeeperTypeId.Equals(ERPKeeperTypeEnum.业务组织, StringComparison.OrdinalIgnoreCase))
                    {
                        Organization organization = base.GetPropertyModel<Organization>("KeeperId");

                        if (organization != null && organization.Id > 0)
                        {
                            return organization.Name;
                        }
                    }
                    else if (this.KeeperTypeId.Equals(ERPKeeperTypeEnum.供应商, StringComparison.OrdinalIgnoreCase))
                    {
                        Supplier supplier = base.GetPropertyModel<Supplier>("KeeperId");

                        if (supplier != null && supplier.Id > 0)
                        {
                            return supplier.Name;
                        }
                    }
                    else if (this.KeeperTypeId.Equals(ERPKeeperTypeEnum.客户, StringComparison.OrdinalIgnoreCase))
                    {
                        Customer customer = base.GetPropertyModel<Customer>("KeeperId");

                        if (customer != null && customer.Id > 0)
                        {
                            return customer.Name;
                        }
                    }
                }

                return string.Empty;
            }
        }


        /// <summary>
        /// BOM内码
        /// </summary>
        public long BomId
        {
            get { return base.GetPropertyValue<long>("BomId_Id"); }
            set { base.SetPropertyValue("BomId_Id", value); }
        }

        /// <summary>
        /// BOM信息
        /// </summary>
        public BOM Bom
        {
            private get { return this.BomId > 0 ? this.GetPropertyModel<BOM>("BomId") : null; }
            set { base.SetPropertyValue("BomId", value == null ? null : value.DynamicObject); }
        }

        /// <summary>
        /// BOM版本
        /// </summary>
        public string BomNumber
        {
            get { return this.BomId > 0 && this.Bom != null ? this.Bom.Number : string.Empty; }
        }

        /// <summary>
        /// BOM简称
        /// </summary>
        public string BomName
        {
            get { return this.BomId > 0 && this.Bom != null ? this.Bom.Name : string.Empty; }
        }


        /// <summary>
        /// 计划跟踪号
        /// </summary>
        public string MtoNo
        {
            get { return base.GetPropertyValue<string>("MtoNo"); }
            set { base.SetPropertyValue("MtoNo", (!string.IsNullOrWhiteSpace(value) && value.Length > 255) ? value.Substring(0, 255) : value); }
        }


        /// <summary>
        /// ERP源单类型
        /// </summary>      
        public string ERPSourceBillType
        {
            get { return this.GetPropertyValue<string>("ERPSourceBillType"); }
            set { this.SetPropertyValue("ERPSourceBillType", value); }
        }

        /// <summary>
        /// ERP源单编号
        /// </summary>      
        public string ERPSourceBillNo
        {
            get { return this.GetPropertyValue<string>("ERPSourceBillNo"); }
            set { this.SetPropertyValue("ERPSourceBillNo", value); }
        }

        /// <summary>
        /// ERP源单内码
        /// </summary>      
        public long ERPSourceBillId
        {
            get { return this.GetPropertyValue<long>("ERPSourceBillId"); }
            set { this.SetPropertyValue("ERPSourceBillId", value); }
        }

        /// <summary>
        /// ERP源单行号
        /// </summary>      
        public int ERPSourceEntrySeq
        {
            get { return this.GetPropertyValue<int>("ERPSourceEntrySeq"); }
            set { this.SetPropertyValue("ERPSourceEntrySeq", value); }
        }

        /// <summary>
        /// ERP源单行内码
        /// </summary>      
        public long ERPSourceEntryId
        {
            get { return this.GetPropertyValue<long>("ERPSourceEntryId"); }
            set { this.SetPropertyValue("ERPSourceEntryId", value); }
        }

        /// <summary>
        /// ERP源单子行内码
        /// </summary>      
        public long ERPSourceDetailId
        {
            get { return this.GetPropertyValue<long>("ERPSourceDetailId"); }
            set { this.SetPropertyValue("ERPSourceDetailId", value); }
        }

        /// <summary>
        /// ERP目标单类型
        /// </summary>      
        public string ERPTargetBillType
        {
            get { return this.GetPropertyValue<string>("ERPTargetBillType"); }
            set { this.SetPropertyValue("ERPTargetBillType", value); }
        }

        /// <summary>
        /// ERP目标单编码
        /// </summary>      
        public string ERPTargetBillNo
        {
            get { return this.GetPropertyValue<string>("ERPTargetBillNo"); }
            set { this.SetPropertyValue("ERPTargetBillNo", value); }
        }

        /// <summary>
        /// ERP目标单内码
        /// </summary>      
        public long ERPTargetBillId
        {
            get { return this.GetPropertyValue<long>("ERPTargetBillId"); }
            set { this.SetPropertyValue("ERPTargetBillId", value); }
        }

        /// <summary>
        /// ERP目标单行内码
        /// </summary>      
        public long ERPTargetEntryId
        {
            get { return this.GetPropertyValue<long>("ERPTargetEntryId"); }
            set { this.SetPropertyValue("ERPTargetEntryId", value); }
        }


        /// <summary>
        /// ERP订单类型
        /// </summary>
        public string ERPOrderBillType
        {
            get { return this.GetPropertyValue<string>("ERPOrderBillType"); }
            set { this.SetPropertyValue("ERPOrderBillType", value); }
        }

        /// <summary>
        /// ERP订单类型名称
        /// </summary>
        public string ERPOrderBillTypeName
        {
            get { return ERPInStockOrderBillTypeEnum.GetName(this.ERPOrderBillType); }
        }

        /// <summary>
        /// ERP订单编号
        /// </summary>
        public string ERPOrderBillNo
        {
            get { return this.GetPropertyValue<string>("ERPOrderBillNo"); }
            set { this.SetPropertyValue("ERPOrderBillNo", value); }
        }

        /// <summary>
        /// ERP订单行号
        /// </summary>
        public int ERPOrderEntrySeq
        {
            get { return this.GetPropertyValue<int>("ERPOrderEntrySeq"); }
            set { this.SetPropertyValue("ERPOrderEntrySeq", value); }
        }

        /// <summary>
        /// ERP订单内码
        /// </summary>
        public long ERPOrderBillId
        {
            get { return this.GetPropertyValue<long>("ERPOrderBillId"); }
            set { this.SetPropertyValue("ERPOrderBillId", value); }
        }

        /// <summary>
        /// ERP订单行内码
        /// </summary>
        public long ERPOrderEntryId
        {
            get { return this.GetPropertyValue<long>("ERPOrderEntryId"); }
            set { this.SetPropertyValue("ERPOrderEntryId", value); }
        }

        /// <summary>
        /// ERP订单物料编码 
        /// </summary>
		public Material ERPOrderMaterial
        {
            private get { return this.ERPOrderMaterialId > 0 ? this.GetPropertyModel<Material>("ERPOrderMaterialId") : null; }
            set { base.SetPropertyValue("ERPOrderMaterialId", value == null ? null : value.DynamicObject); }
        }

        /// <summary>
        /// ERP订单物料编码 id
        /// </summary>      
        public long ERPOrderMaterialId
        {
            get { return this.GetPropertyValue<long>("ERPOrderMaterialId_Id"); }
            set { this.SetPropertyValue("ERPOrderMaterialId_Id", value); }
        }

        /// <summary>
        /// ERP订单物料编码编码
        /// </summary>      
        public string ERPOrderMaterialNumber
        {
            get { return this.ERPOrderMaterialId > 0 && this.ERPOrderMaterial != null ? this.ERPOrderMaterial.Number : string.Empty; }
        }

        /// <summary>
        /// ERP订单物料编码名称
        /// </summary>      
        public string ERPOrderMaterialName
        {
            get { return this.ERPOrderMaterialId > 0 && this.ERPOrderMaterial != null ? this.ERPOrderMaterial.Name : string.Empty; }
        }

        /// <summary>
        /// ERP订单计量单位 
        /// </summary>
        public Unit ERPOrderUnit
        {
            private get { return this.ERPOrderUnitId > 0 ? this.GetPropertyModel<Unit>("ERPOrderUnitId") : null; }
            set { base.SetPropertyValue("ERPOrderUnitId", value == null ? null : value.DynamicObject); }
        }

        /// <summary>
        /// ERP订单计量单位 id
        /// </summary>      
        public long ERPOrderUnitId
        {
            get { return this.GetPropertyValue<long>("ERPOrderUnitId_Id"); }
            set { this.SetPropertyValue("ERPOrderUnitId_Id", value); }
        }

        /// <summary>
        /// ERP订单计量单位编码
        /// </summary>      
        public string ERPOrderUnitNumber
        {
            get { return this.ERPOrderUnitId > 0 ? this.ERPOrderUnit.Number : string.Empty; }
        }

        /// <summary>
        /// ERP订单计量单位名称
        /// </summary>      
        public string ERPOrderUnitName
        {
            get { return this.ERPOrderUnitId > 0 ? this.ERPOrderUnit.Name : string.Empty; }
        }

        /// <summary>
        /// ERP订单辅助属性
        /// </summary>
        public long ERPOrderAuxPropId
        {
            get { return base.GetPropertyValue<long>("ERPOrderAuxPropId_Id"); }
            set { base.SetPropertyValue("ERPOrderAuxPropId_Id", value); }
        }

        /// <summary>
        /// MES源单类型
        /// </summary>      
        public string MESSourceBillType
        {
            get { return this.GetPropertyValue<string>("MESSourceBillType"); }
            set { this.SetPropertyValue("MESSourceBillType", value); }
        }

        /// <summary>
        /// MES源单编号
        /// </summary>      
        public string MESSourceBillNo
        {
            get { return this.GetPropertyValue<string>("MESSourceBillNo"); }
            set { this.SetPropertyValue("MESSourceBillNo", value); }
        }

        /// <summary>
        /// MES源单内码
        /// </summary>      
        public long MESSourceBillId
        {
            get { return this.GetPropertyValue<long>("MESSourceBillId"); }
            set { this.SetPropertyValue("MESSourceBillId", value); }
        }

        /// <summary>
        /// MES源单行内码
        /// </summary>      
        public long MESSourceEntryId
        {
            get { return this.GetPropertyValue<long>("MESSourceEntryId"); }
            set { this.SetPropertyValue("MESSourceEntryId", value); }
        }

        /// <summary>
        /// MES源单子行内码
        /// </summary>      
        public long MESSourceDetailId
        {
            get { return this.GetPropertyValue<long>("MESSourceDetailId"); }
            set { this.SetPropertyValue("MESSourceDetailId", value); }
        }

        /// <summary>
        /// 源单类型
        /// </summary>
        public string SourceBillType
        {
            get { return base.GetPropertyValue<string>("SourceBillType"); }
            set { base.SetPropertyValue("SourceBillType", value); }
        }

        /// <summary>
        /// 源单编号
        /// </summary>
        public string SourceBillNo
        {
            get { return base.GetPropertyValue<string>("SourceBillNo"); }
            set { base.SetPropertyValue("SourceBillNo", value); }
        }
    }
}
