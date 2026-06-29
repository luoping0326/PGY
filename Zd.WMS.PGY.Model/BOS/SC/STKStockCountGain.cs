using Kingdee.BOS;
using Kingdee.BOS.Orm.DataEntity;
using System;
using Zd.WMS.PGY.Model.Base;
using Zd.WMS.PGY.Model.BOS.BD;

namespace Zd.WMS.PGY.Model.BOS.SC
{
    /// <summary>
    /// 盘盈单 
    /// </summary>  
    public class STKStockCountGain : Bill
    {
        public STKStockCountGain(DynamicObject entity, Context context) : base(entity, context)
        {
        }

        /// <summary>
        /// 部门 
        /// </summary>
        public Department Dept
        {
            get { return this.DeptId > 0 ? this.GetPropertyModel<Department>("DeptId") : null; }
            set { base.SetPropertyValue("DeptId", value?.DynamicObject); }
        }

        /// <summary>
        /// 部门 id
        /// </summary>      
        public long DeptId
        {
            get { return this.GetPropertyValue<long>("DeptId_Id"); }
            set { this.SetPropertyValue("DeptId_Id", value); }
        }

        /// <summary>
        /// 部门编码
        /// </summary>      
        public string DeptNumber
        {
            get { return this.DeptId > 0 ? this.Dept.Number : string.Empty; }
        }

        /// <summary>
        /// 部门名称
        /// </summary>      
        public string DeptName
        {
            get { return this.DeptId > 0 ? this.Dept.Name : string.Empty; }
        }

        /// <summary>
        /// 本位币 id
        /// </summary>      
        public long BaseCurrId
        {
            get { return this.GetPropertyValue<long>("BaseCurrId_Id"); }
            set { this.SetPropertyValue("BaseCurrId_Id", value); }
        }

        /// <summary>
        /// 盘点来源代码
        /// </summary>      
        public string StkCountSchemeNo
        {
            get { return this.GetPropertyValue<string>("StkCountSchemeNo"); }
            set { this.SetPropertyValue("StkCountSchemeNo", value); }
        }

        /// <summary>
        /// 盘点来源名称
        /// </summary>      
        public string StkCountSchemeName
        {
            get { return this.GetPropertyValue<string>("StkCountSchemeName"); }
            set { this.SetPropertyValue("StkCountSchemeName", value); }
        }

        /// <summary>
        /// 盘点来源内码
        /// </summary>      
        public long StkCountSchemeId
        {
            get { return this.GetPropertyValue<long>("StkCountSchemeId"); }
            set { this.SetPropertyValue("StkCountSchemeId", value); }
        }

        /// <summary>
        /// 创建人 
        /// </summary>
        public User FCreator
        {
            get { return this.FCreatorId > 0 ? this.GetPropertyModel<User>("FCreatorId") : null; }
            set { base.SetPropertyValue("FCreatorId", value?.DynamicObject); }
        }

        /// <summary>
        /// 创建人 id
        /// </summary>      
        public long FCreatorId
        {
            get { return this.GetPropertyValue<long>("FCreatorId_Id"); }
            set { this.SetPropertyValue("FCreatorId_Id", value); }
        }

        /// <summary>
        /// 创建人编码
        /// </summary>      
        public string FCreatorNumber
        {
            get { return this.FCreatorId > 0 ? this.FCreator.Number : string.Empty; }
        }

        /// <summary>
        /// 创建人名称
        /// </summary>      
        public string FCreatorName
        {
            get { return this.FCreatorId > 0 ? this.FCreator.Name : string.Empty; }
        }

        /// <summary>
        /// 创建日期
        /// </summary>      
        public DateTime FCreateDate
        {
            get { return this.GetPropertyValue<DateTime>("FCreateDate"); }
            set { this.SetPropertyValue("FCreateDate", value); }
        }

        /// <summary>
        /// 最后修改人 
        /// </summary>
        public User FModifier
        {
            get { return this.FModifierId > 0 ? this.GetPropertyModel<User>("FModifierId") : null; }
            set { base.SetPropertyValue("FModifierId", value?.DynamicObject); }
        }

        /// <summary>
        /// 最后修改人 id
        /// </summary>      
        public long FModifierId
        {
            get { return this.GetPropertyValue<long>("FModifierId_Id"); }
            set { this.SetPropertyValue("FModifierId_Id", value); }
        }

        /// <summary>
        /// 最后修改人编码
        /// </summary>      
        public string FModifierNumber
        {
            get { return this.FModifierId > 0 ? this.FModifier.Number : string.Empty; }
        }

        /// <summary>
        /// 最后修改人名称
        /// </summary>      
        public string FModifierName
        {
            get { return this.FModifierId > 0 ? this.FModifier.Name : string.Empty; }
        }

        /// <summary>
        /// 最后修改日期
        /// </summary>      
        public DateTime FModifyDate
        {
            get { return this.GetPropertyValue<DateTime>("FModifyDate"); }
            set { this.SetPropertyValue("FModifyDate", value); }
        }

        /// <summary>
        /// 审核人 
        /// </summary>
        public User Approver
        {
            get { return this.ApproverId > 0 ? this.GetPropertyModel<User>("ApproverId") : null; }
            set { base.SetPropertyValue("ApproverId", value?.DynamicObject); }
        }

        /// <summary>
        /// 审核人编码
        /// </summary>      
        public string ApproverNumber
        {
            get { return this.ApproverId > 0 && this.Approver != null ? this.Approver.Number : string.Empty; }
        }

        /// <summary>
        /// 审核人名称
        /// </summary>      
        public string ApproverName
        {
            get { return this.ApproverId > 0 && this.Approver != null ? this.Approver.Name : string.Empty; }
        }

        /// <summary>
        /// 备注
        /// </summary>      
        public string NoteHead
        {
            get { return this.GetPropertyValue<string>("NoteHead"); }
            set { this.SetPropertyValue("NoteHead", value); }
        }

        /// <summary>
        /// 来源
        /// </summary>      
        public string SourceType
        {
            get { return this.GetPropertyValue<string>("SourceType"); }
            set { this.SetPropertyValue("SourceType", value); }
        }

        /// <summary>
        /// 周期盘点计划序号
        /// </summary>      
        public long CyclePlanSeq
        {
            get { return this.GetPropertyValue<long>("CyclePlanSeq"); }
            set { this.SetPropertyValue("CyclePlanSeq", value); }
        }

        /// <summary>
        /// 物料盘点作业编码
        /// </summary>      
        public string StockCountInputNo
        {
            get { return this.GetPropertyValue<string>("StockCountInputNo"); }
            set { this.SetPropertyValue("StockCountInputNo", value); }
        }

        /// <summary>
        /// 计划跟踪号
        /// </summary>      
        public string FProxyField
        {
            get { return this.GetPropertyValue<string>("FProxyField"); }
            set { this.SetPropertyValue("FProxyField", value); }
        }

        /// <summary>
        /// 规格型号
        /// </summary>      
        public string FPrMode
        {
            get { return this.GetPropertyValue<string>("FPrMode"); }
            set { this.SetPropertyValue("FPrMode", value); }
        }

        /// <summary>
        /// 物料名称
        /// </summary>      
        public string FPMatName
        {
            get { return this.GetPropertyValue<string>("FPMatName"); }
            set { this.SetPropertyValue("FPMatName", value); }
        }

        /// <summary>
        /// 物料编码
        /// </summary>      
        public string FPrMatId
        {
            get { return this.GetPropertyValue<string>("FPrMatId"); }
            set { this.SetPropertyValue("FPrMatId", value); }
        }

        /// <summary>
        /// 序列号单位
        /// </summary>      
        public string FPrSNUNITID
        {
            get { return this.GetPropertyValue<string>("FPrSNUNITID"); }
            set { this.SetPropertyValue("FPrSNUNITID", value); }
        }

        /// <summary>
        /// 序列号数量
        /// </summary>      
        public string FPrSNQty
        {
            get { return this.GetPropertyValue<string>("FPrSNQty"); }
            set { this.SetPropertyValue("FPrSNQty", value); }
        }

        /// <summary>
        /// 序列号
        /// </summary>      
        public string SerialNo
        {
            get { return this.GetPropertyValue<string>("SerialNo"); }
            set { this.SetPropertyValue("SerialNo", value); }
        }

        /// <summary>
        /// 备注
        /// </summary>      
        public string SerialNote
        {
            get { return this.GetPropertyValue<string>("SerialNote"); }
            set { this.SetPropertyValue("SerialNote", value); }
        }

        /// <summary>
        /// 序列号上传
        /// </summary>      
        public string ScanBox
        {
            get { return this.GetPropertyValue<string>("ScanBox"); }
            set { this.SetPropertyValue("ScanBox", value); }
        }

        /// <summary>
        /// 第三方源单编码
        /// </summary>      
        public string FThirdSrcBillNo
        {
            get { return this.GetPropertyValue<string>("FThirdSrcBillNo"); }
            set { this.SetPropertyValue("FThirdSrcBillNo", value); }
        }

        /// <summary>
        /// 第三方源单内码
        /// </summary>      
        public string FThirdSrcId
        {
            get { return this.GetPropertyValue<string>("FThirdSrcId"); }
            set { this.SetPropertyValue("FThirdSrcId", value); }
        }

        /// <summary>
        /// 第三方系统
        /// </summary>      
        public string FThirdSystem
        {
            get { return this.GetPropertyValue<string>("FThirdSystem"); }
            set { this.SetPropertyValue("FThirdSystem", value); }
        }

        /// <summary>
        /// 库存组织 
        /// </summary>
        public Organization StockOrg
        {
            get { return this.StockOrgId > 0 ? this.GetPropertyModel<Organization>("StockOrgId") : null; }
            set { base.SetPropertyValue("StockOrgId", value?.DynamicObject); }
        }

        /// <summary>
        /// 库存组织 id
        /// </summary>      
        public long StockOrgId
        {
            get { return this.GetPropertyValue<long>("StockOrgId_Id"); }
            set { this.SetPropertyValue("StockOrgId_Id", value); }
        }

        /// <summary>
        /// 库存组织编码
        /// </summary>      
        public string StockOrgNumber
        {
            get { return this.StockOrgId > 0 ? this.StockOrg.Number : string.Empty; }
        }

        /// <summary>
        /// 库存组织名称
        /// </summary>      
        public string StockOrgName
        {
            get { return this.StockOrgId > 0 ? this.StockOrg.Name : string.Empty; }
        }

        /// <summary>
        /// 单据类型
        /// </summary>      
        public string BillTypeID
        {
            get { return this.GetPropertyValue<string>("BillTypeID_Id"); }
            set { this.SetPropertyValue("BillTypeID_Id", value); }
        }

        /// <summary>
        /// 货主类型
        /// </summary>      
        public long OwnerTypeIdHead
        {
            get { return this.GetPropertyValue<long>("OwnerTypeIdHead"); }
            set { this.SetPropertyValue("OwnerTypeIdHead", value); }
        }

        /// <summary>
        /// 货主
        /// </summary>      
        public long OwnerIdHead
        {
            get { return this.GetPropertyValue<long>("OwnerIdHead"); }
            set { this.SetPropertyValue("OwnerIdHead", value); }
        }

        /// <summary>
        /// 明细信息
        /// </summary>      
        public ItemList<STKStockCountGainEntry> STKStockCountGainBillEntryList
        {
            get { return new ItemList<STKStockCountGainEntry>(this.GetPropertyValue<DynamicObjectCollection>("BillEntry"), this.Context); }
        }

        /// <summary>
        /// 创建明细信息
        /// </summary>      
        public STKStockCountGainEntry CreateSTKStockCountGainBillEntry()
        {
            return new STKStockCountGainEntry(new DynamicObject(STKStockCountGainBillEntryList.DynamicCollectionItemPropertyType), this.Context);
        }
    }
}