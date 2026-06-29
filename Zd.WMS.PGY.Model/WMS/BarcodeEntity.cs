using Kingdee.BOS;
using Kingdee.BOS.Orm.DataEntity;
using System;
using Zd.WMS.PGY.Model.Base;
using Zd.WMS.PGY.Model.BOS.BD;

namespace Zd.WMS.PGY.Model.WMS
{
    /// <summary>
    /// 条码明细
    /// </summary>
    public class BarcodeEntity : Entry
    {
        public BarcodeEntity(DynamicObject entity, Context context) : base(entity, context)
        {
        }

        /// <summary>
        /// 出入库业务
        /// </summary>
        public string InOutStockBill
        {
            get { return this.GetPropertyValue<string>("InOutStockBill"); }
            set { this.SetPropertyValue("InOutStockBill", value); }
        }

        /// <summary>
        /// 时间
        /// </summary>
        public DateTime OperateTime
        {
            get { return this.GetPropertyValue<DateTime>("OperateTime"); }
            set { this.SetPropertyValue("OperateTime", value); }
        }

        /// <summary>
        /// 单据编号
        /// </summary>
        public string BillNo
        {
            get { return this.GetPropertyValue<string>("BillNo"); }
            set { this.SetPropertyValue("BillNo", value); }
        }

        /// <summary>
        /// 入库组织内码
        /// </summary>
        public long InOrgId
        {
            get { return base.GetPropertyValue<long>("InOrgId_Id"); }
            set { base.SetPropertyValue("InOrgId_Id", value); }
        }

        /// <summary>
        /// 入库组织信息
        /// </summary>
        public Organization InOrg
        {
            private get { return this.InOrgId > 0 ? base.GetPropertyModel<Organization>("InOrgId") : null; }
            set { base.SetPropertyValue("InOrgId", value?.DynamicObject); }
        }

        /// <summary>
        /// 入库组织编码
        /// </summary>
        public string InOrgNumber
        {
            get { return this.InOrgId > 0 && this.InOrg != null ? this.InOrg.Number : string.Empty; }
        }

        /// <summary>
        /// 入库组织名称
        /// </summary>
        public string InOrgName
        {
            get { return this.InOrgId > 0 && this.InOrg != null ? this.InOrg.Name : string.Empty; }
        }

        /// <summary>
        /// 出库组织内码
        /// </summary>
        public long OutOrgId
        {
            get { return base.GetPropertyValue<long>("OutOrgId_Id"); }
            set { base.SetPropertyValue("OutOrgId_Id", value); }
        }

        /// <summary>
        /// 出库组织信息
        /// </summary>
        public Organization OutOrg
        {
            private get { return this.OutOrgId > 0 ? base.GetPropertyModel<Organization>("OutOrgId") : null; }
            set { base.SetPropertyValue("OutOrgId", value?.DynamicObject); }
        }

        /// <summary>
        /// 出库组织编码
        /// </summary>
        public string OutOrgNumber
        {
            get { return this.OutOrgId > 0 && this.OutOrg != null ? this.OutOrg.Number : string.Empty; }
        }

        /// <summary>
        /// 出库组织名称
        /// </summary>
        public string OutOrgName
        {
            get { return this.OutOrgId > 0 && this.OutOrg != null ? this.OutOrg.Name : string.Empty; }
        }

        /// <summary>
        /// 数量
        /// </summary>
        public decimal Qty
        {
            get { return this.GetPropertyValue<decimal>("DetailQty"); }
            set { this.SetPropertyValue("DetailQty", value); }
        }
    }
}