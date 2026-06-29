using Kingdee.BOS;
using Kingdee.BOS.Orm.DataEntity;
using System;
using Zd.WMS.PGY.Core;
using Zd.WMS.PGY.Model.Base;
using Zd.WMS.PGY.Model.BOS.BD;
using Zd.WMS.PGY.Model.BOS.SC;
using Zd.WMS.PGY.Model.PTM;

namespace Zd.WMS.PGY.Model.WMS
{
    /// <summary>
    /// 条码
    /// </summary>
    public class Barcode : BaseData
    {
        public Barcode(DynamicObject entity, Context context) : base(entity, context)
        {
        }

        #region 基本信息

        /// <summary>
        /// 当前组织
        /// </summary>
        public virtual long CurOrgId
        {
            get { return base.DynamicObject.DynamicObjectType.Properties.Contains("CurOrgId_Id") ? this.GetPropertyValue<long>("CurOrgId_Id") : 0; }
            set { if (base.DynamicObject.DynamicObjectType.Properties.Contains("CurOrgId_Id")) { this.SetPropertyValue("CurOrgId_Id", value); } }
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
        /// 仓库内码
        /// </summary>
        public long StockId
        {
            get { return this.GetPropertyValue<long>("StockId_Id"); }
            set { this.SetPropertyValue("StockId_Id", value); }
        }

        /// <summary>
        /// 仓库信息
        /// </summary>
        public Stock Stock
        {
            private get { return this.StockId > 0 ? this.GetPropertyModel<Stock>("StockId") : null; }
            set { base.SetPropertyValue("StockId", value == null ? null : value.DynamicObject); }
        }

        /// <summary>
        /// 仓库编码
        /// </summary>
        public string StockNumber
        {
            get { return this.StockId > 0 && this.Stock != null ? this.Stock.Number : string.Empty; }
        }

        /// <summary>
        /// 仓库名称
        /// </summary>
        public string StockName
        {
            get { return this.StockId > 0 && this.Stock != null ? this.Stock.Name : string.Empty; }
        }


        /// <summary>
        /// 仓位内码
        /// </summary>
        public long StockLocId
        {
            get { return this.GetPropertyValue<long>("StockLocId_Id"); }
            set { this.SetPropertyValue("StockLocId_Id", value); }
        }

        /// <summary>
        /// 物料内码
        /// </summary>
        public long MaterialId
        {
            get { return this.GetPropertyValue<long>("MaterialId_Id"); }
            set { this.SetPropertyValue("MaterialId_Id", value); }
        }

        /// <summary>
        /// 物料信息
        /// </summary>
        public Material Material
        {
            private get { return this.MaterialId > 0 ? this.GetPropertyModel<Material>("MaterialId") : null; }
            set { base.SetPropertyValue("MaterialId", value == null ? null : value.DynamicObject); }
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
        /// 辅助属性内码
        /// </summary>
        public long AuxPropId
        {
            get { return base.GetPropertyValue<long>("AuxPropId_Id"); }
            set { base.SetPropertyValue("AuxPropId_Id", value); }
        }


        /// <summary>
        /// 计量单位内码
        /// </summary>
        public long UnitId
        {
            get { return this.GetPropertyValue<long>("UnitId_Id"); }
            set { this.SetPropertyValue("UnitId_Id", value); }
        }

        /// <summary>
        /// 计量单位信息
        /// </summary>
        public Unit Unit
        {
            private get { return this.UnitId > 0 ? this.GetPropertyModel<Unit>("UnitId") : null; }
            set { base.SetPropertyValue("UnitId", value == null ? null : value.DynamicObject); }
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
        /// 辅助单位内码
        /// </summary>
        public long AuxUnitId
        {
            get { return this.GetPropertyValue<long>("AuxUnitId_Id"); }
            set { this.SetPropertyValue("AuxUnitId_Id", value); }
        }

        /// <summary>
        /// 辅助单位信息
        /// </summary>
        public Unit AuxUnit
        {
            private get { return this.AuxUnitId > 0 ? this.GetPropertyModel<Unit>("AuxUnitId") : null; }
            set { base.SetPropertyValue("AuxUnitId", value == null ? null : value.DynamicObject); }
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
        /// 来源数量
        /// </summary>
        public decimal SourceQty
        {
            get { return base.GetPropertyValue<decimal>("SourceQty"); }
            set { base.SetPropertyValue("SourceQty", value); }
        }

        /// <summary>
        /// 来源辅数量
        /// </summary>
        public decimal SourceAuxQty
        {
            get { return base.GetPropertyValue<decimal>("SourceAuxQty"); }
            set { base.SetPropertyValue("SourceAuxQty", value); }
        }

        /// <summary>
        /// 入库数量
        /// </summary>
        public decimal InStockQty
        {
            get { return base.GetPropertyValue<decimal>("InStockQty"); }
            set { base.SetPropertyValue("InStockQty", value); }
        }

        /// <summary>
        /// 入库辅数量
        /// </summary>
        public decimal InStockAuxQty
        {
            get { return base.GetPropertyValue<decimal>("InStockAuxQty"); }
            set { base.SetPropertyValue("InStockAuxQty", value); }
        }

        /// <summary>
        /// 出库数量
        /// </summary>
        public decimal OutStockQty
        {
            get { return base.GetPropertyValue<decimal>("OutStockQty"); }
            set { base.SetPropertyValue("OutStockQty", value); }
        }

        /// <summary>
        /// 出库辅数量
        /// </summary>
        public decimal OutStockAuxQty
        {
            get { return base.GetPropertyValue<decimal>("OutStockAuxQty"); }
            set { base.SetPropertyValue("OutStockAuxQty", value); }
        }

        /// <summary>
        /// 退库数量
        /// </summary>
        public decimal ReturnQty
        {
            get { return base.GetPropertyValue<decimal>("ReturnQty"); }
            set { base.SetPropertyValue("ReturnQty", value); }
        }

        /// <summary>
        /// 退库辅数量
        /// </summary>
        public decimal ReturnAuxQty
        {
            get { return base.GetPropertyValue<decimal>("ReturnAuxQty"); }
            set { base.SetPropertyValue("ReturnAuxQty", value); }
        }

        /// <summary>
        /// 当前数量
        /// </summary>
        public decimal Qty
        {
            get { return base.GetPropertyValue<decimal>("Qty"); }
            set { base.SetPropertyValue("Qty", value); }
        }

        /// <summary>
        /// 在库数量
        /// </summary>
        public decimal InventoryQty
        {
            get { return base.GetPropertyValue<decimal>("InventoryQty"); }
            set { base.SetPropertyValue("InventoryQty", value); }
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
        /// 箱码
        /// </summary>      
        public string BoxNumber
        {
            get { return base.GetPropertyValue<string>("BoxNumber"); }
            set { base.SetPropertyValue("BoxNumber", value); }
        }

        /// <summary>
        /// 托码
        /// </summary>      
        public string PalletNumber
        {
            get { return base.GetPropertyValue<string>("PalletNumber"); }
            set { base.SetPropertyValue("PalletNumber", value); }
        }

        /// <summary>
        /// 条码状态
        /// </summary>      
        public string Status
        {
            get { return base.GetPropertyValue<string>("Status"); }
            set { base.SetPropertyValue("Status", value); }
        }
        

        //====================================================================================================
        #endregion

        #region 初始状态
        /// <summary>
        /// 物料内码
        /// </summary>
        public long OrgMaterialId
        {
            get { return this.GetPropertyValue<long>("OrgMaterialId_Id"); }
            set { this.SetPropertyValue("OrgMaterialId_Id", value); }
        }

        /// <summary>
        /// 物料信息
        /// </summary>
        public Material OrgMaterial
        {
            private get { return this.OrgMaterialId > 0 ? this.GetPropertyModel<Material>("OrgMaterialId") : null; }
            set { base.SetPropertyValue("OrgMaterialId", value == null ? null : value.DynamicObject); }
        }

        /// <summary>
        /// 物料编码
        /// </summary>
        public string OrgMaterialNumber
        {
            get { return this.OrgMaterialId > 0 && this.OrgMaterial != null ? this.OrgMaterial.Number : string.Empty; }
        }

        /// <summary>
        /// 物料名称
        /// </summary>
        public string OrgMaterialName
        {
            get { return this.OrgMaterialId > 0 && this.OrgMaterial != null ? this.OrgMaterial.Name : string.Empty; }
        }

        /// <summary>
        /// 计量单位内码
        /// </summary>
        public long OrgUnitId
        {
            get { return this.GetPropertyValue<long>("OrgUnitId_Id"); }
            set { this.SetPropertyValue("OrgUnitId_Id", value); }
        }

        /// <summary>
        /// 计量单位信息
        /// </summary>
        public Unit OrgUnit
        {
            private get { return this.OrgUnitId > 0 ? this.GetPropertyModel<Unit>("OrgUnitId") : null; }
            set { base.SetPropertyValue("OrgUnitId", value == null ? null : value.DynamicObject); }
        }

        /// <summary>
        /// 计量单位编码
        /// </summary>
        public string OrgUnitNumber
        {
            get { return this.OrgUnitId > 0 && this.OrgUnit != null ? this.OrgUnit.Number : string.Empty; }
        }

        /// <summary>
        /// 计量单位名称
        /// </summary>
        public string OrgUnitName
        {
            get { return this.OrgUnitId > 0 && this.OrgUnit != null ? this.OrgUnit.Name : string.Empty; }
        }

        /// <summary>
        /// 初始数量
        /// </summary>
        public decimal OrgQty
        {
            get { return base.GetPropertyValue<decimal>("OrgQty"); }
            set { base.SetPropertyValue("OrgQty", value); }
        }

        /// <summary>
        /// 源单内码
        /// </summary>
        public long SourceBillId
        {
            get { return base.GetPropertyValue<long>("SourceBillId"); }
            set { base.SetPropertyValue("SourceBillId", value); }
        }

        /// <summary>
        /// 源单行内码
        /// </summary>
        public long SourceBillEntryId
        {
            get { return base.GetPropertyValue<long>("SourceBillEntryId"); }
            set { base.SetPropertyValue("SourceBillEntryId", value); }
        }

        /// <summary>
        /// 源单类型
        /// </summary>      
        public string SourceBillType
        {
            get { return this.GetPropertyValue<string>("SourceBillType"); }
            set { this.SetPropertyValue("SourceBillType", value); }
        }

        /// <summary>
        /// 源单编码
        /// </summary>      
        public string SourceBillNo
        {
            get { return this.GetPropertyValue<string>("SourceBillNo"); }
            set { this.SetPropertyValue("SourceBillNo", value); }
        }


        #endregion

        /// <summary>
        /// 明细
        /// </summary>      
        public ItemList<BarcodeEntity> BarcodeEntityList
        {
            get { return new ItemList<BarcodeEntity>(this.GetPropertyValue<DynamicObjectCollection>("Entity"), this.Context); }
        }

        /// <summary>
        /// 创建明细
        /// </summary>      
        public BarcodeEntity CreateBarcodeEntity()
        {
            return new BarcodeEntity(new DynamicObject(BarcodeEntityList.DynamicCollectionItemPropertyType), this.Context);
        }

    }
}