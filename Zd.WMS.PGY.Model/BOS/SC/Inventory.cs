using Kingdee.BOS.Orm.DataEntity;
using Kingdee.BOS;
using Zd.WMS.PGY.Model.Base;
using System;

namespace Zd.WMS.PGY.Model.BOS.SC
{
    /// <summary>
    /// 即时库存 
    /// </summary>  
    public class Inventory : BaseData
    {
        public Inventory(DynamicObject entity, Context context) : base(entity, context)
        {
        }

        /// <summary>
        /// 物料内码
        /// </summary>
        public long MaterialId
        {
            get { return base.GetPropertyValue<long>("FMATERIALID"); }
        }

        /// <summary>
        /// 物料编码
        /// </summary>
        public string MaterialNumber
        {
            get { return base.GetPropertyValue<string>("FMATERIALNUMBER"); }
        }

        /// <summary>
        /// 旧物料编码
        /// </summary>
        public string MaterialOldNumber
        {
            get { return base.GetPropertyValue<string>("FMATERIALOLDNUMBER"); }
        }

        /// <summary>
        /// 物料名称
        /// </summary>
        public string MaterialName
        {
            get { return base.GetPropertyValue<string>("FMATERIALNAME"); }
        }

        /// <summary>
        /// 规格型号
        /// </summary>
        public string Specification
        {
            get { return base.GetPropertyValue<string>("FSPECIFICATION"); }
        }

        /// <summary>
        /// 批号
        /// </summary>
        public long LotId
        {
            get { return base.GetPropertyValue<long>("FLOT"); }
        }

        /// <summary>
        /// 批号编码
        /// </summary>
        public string LotText
        {
            get { return base.GetPropertyValue<string>("FLOTNUMBER"); }
        }

        /// <summary>
        /// 辅助属性
        /// </summary>
        public long AuxPropId
        {
            get { return base.GetPropertyValue<long>("FAUXPROPID"); }
        }

        /// <summary>
        /// 仓库编码
        /// </summary>      
        public long StockId
        {
            get { return this.GetPropertyValue<long>("FSTOCKID"); }
        }

        /// <summary>
        /// 仓库编码
        /// </summary>
        public string StockNumber
        {
            get { return base.GetPropertyValue<string>("FSTOCKNUMBER"); }
        }

        /// <summary>
        /// 仓库名称
        /// </summary>
        public string StockName
        {
            get { return base.GetPropertyValue<string>("FSTOCKNAME"); }
        }

        /// <summary>
        /// 仓位编码
        /// </summary>      
        public long StockLocId
        {
            get { return this.GetPropertyValue<long>("FSTOCKLOCID"); }
        }

        /// <summary>
        /// 库存量(基本单位)
        /// </summary>      
        public decimal BaseQty
        {
            get { return this.GetPropertyValue<decimal>("FBASEQTY"); }
        }

        /// <summary>
        /// 库存量(主单位)
        /// </summary>      
        public decimal Qty
        {
            get { return this.GetPropertyValue<decimal>("FQTY"); }
        }

        /// <summary>
        /// 可用量(基本单位)
        /// </summary>      
        public decimal BaseAVBQty
        {
            get { return this.GetPropertyValue<decimal>("FBASEAVBQTY"); }
        }

        /// <summary>
        /// 可用量(主单位)
        /// </summary>      
        public decimal AVBQty
        {
            get { return this.GetPropertyValue<decimal>("FAVBQTY"); }
        }

        /// <summary>
        /// 基本单位内码
        /// </summary>
        public long UnitId
        {
            get { return base.GetPropertyValue<long>("FBASEUNITID"); }
        }

        /// <summary>
        /// 基本单位编码
        /// </summary>
        public string UnitNumber
        {
            get { return base.GetPropertyValue<string>("FBASEUNITNUMBER"); }
        }

        /// <summary>
        /// 基本单位名称
        /// </summary>
        public string UnitName
        {
            get { return base.GetPropertyValue<string>("FBASEUNITNAME"); }
        }

        /// <summary>
        /// 货主类型
        /// </summary>      
        public string OwnerTypeId
        {
            get { return this.GetPropertyValue<string>("FOWNERTYPEID"); }
            set { this.SetPropertyValue("FOWNERTYPEID", value); }
        }

        /// <summary>
        /// 货主
        /// </summary>      
        public long OwnerId
        {
            get { return this.GetPropertyValue<long>("FOWNERID"); }
            set { this.SetPropertyValue("FOWNERID", value); }
        }

        /// <summary>
        /// 保管者类型
        /// </summary>      
        public string KeeperTypeId
        {
            get { return this.GetPropertyValue<string>("FKEEPERTYPEID"); }
            set { this.SetPropertyValue("FKEEPERTYPEID", value); }
        }

        /// <summary>
        /// 保管者
        /// </summary>      
        public long KeeperId
        {
            get { return this.GetPropertyValue<long>("FKEEPERID"); }
            set { this.SetPropertyValue("FKEEPERID", value); }
        }

        public DateTime? ProduceDate
        {
            get { return this.GetPropertyValue<DateTime?>("FPRODUCEDATE"); }
            set { this.SetPropertyValue("FPRODUCEDATE", value); }
        }
    }
}