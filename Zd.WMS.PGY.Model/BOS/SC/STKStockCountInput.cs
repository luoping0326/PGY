using Kingdee.BOS;
using Kingdee.BOS.Orm.DataEntity;
using System;
using Zd.WMS.PGY.Model.Base;
using Zd.WMS.PGY.Model.BOS.BD;

namespace Zd.WMS.PGY.Model.BOS.SC
{
	/// <summary>
	/// 物料盘点作业 
	/// </summary>  
	public class STKStockCountInput : Bill
	{
		public STKStockCountInput(DynamicObject entity, Context context) : base(entity, context)
		{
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
		/// 财务日期
		/// </summary>      
		public DateTime FinDate
		{
			get { return this.GetPropertyValue<DateTime>("FinDate"); }
			set { this.SetPropertyValue("FinDate", value); }
		}

		/// <summary>
		/// 账存日期
		/// </summary>      
		public DateTime BackUpDate
		{
			get { return this.GetPropertyValue<DateTime>("BackUpDate"); }
			set { this.SetPropertyValue("BackUpDate", value); }
		}

		/// <summary>
		/// 盘点来源编码
		/// </summary>      
		public string SchemeNo
		{
			get { return this.GetPropertyValue<string>("SchemeNo"); }
			set { this.SetPropertyValue("SchemeNo", value); }
		}

		/// <summary>
		/// 盘点来源名称
		/// </summary>      
		public string SchemeName
		{
			get { return this.GetPropertyValue<string>("SchemeName"); }
			set { this.SetPropertyValue("SchemeName", value); }
		}

		/// <summary>
		/// 盘点来源内码
		/// </summary>      
		public long SchemeId
		{
			get { return this.GetPropertyValue<long>("SchemeId"); }
			set { this.SetPropertyValue("SchemeId", value); }
		}

		/// <summary>
		/// 创建人 
		/// </summary>
		public User Creator
		{
			get { return this.CreatorId > 0 ? this.GetPropertyModel<User>("CreatorId") : null; }
			set { base.SetPropertyValue("CreatorId", value?.DynamicObject); }
		}

		/// <summary>
		/// 创建人编码
		/// </summary>      
		public string CreatorNumber
		{
			get { return this.CreatorId > 0 && this.Creator != null ? this.Creator.Number : string.Empty; }
		}

		/// <summary>
		/// 创建人名称
		/// </summary>      
		public string CreatorName
		{
			get { return this.CreatorId > 0 && this.Creator != null ? this.Creator.Name : string.Empty; }
		}

		/// <summary>
		/// 最后修改人 
		/// </summary>
		public User Modifier
		{
			get { return this.ModifierId > 0 ? this.GetPropertyModel<User>("ModifierId") : null; }
			set { base.SetPropertyValue("ModifierId", value?.DynamicObject); }
		}

		/// <summary>
		/// 最后修改人编码
		/// </summary>      
		public string ModifierNumber
		{
			get { return this.ModifierId > 0 ? this.Modifier.Number : string.Empty; }
		}

		/// <summary>
		/// 最后修改人名称
		/// </summary>      
		public string ModifierName
		{
			get { return this.ModifierId > 0 ? this.Modifier.Name : string.Empty; }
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
		public string Source
		{
			get { return this.GetPropertyValue<string>("Source"); }
			set { this.SetPropertyValue("Source", value); }
		}

		/// <summary>
		/// 周期盘点计划序号
		/// </summary>      
		public long CycleCountSeq
		{
			get { return this.GetPropertyValue<long>("CycleCountSeq"); }
			set { this.SetPropertyValue("CycleCountSeq", value); }
		}

		/// <summary>
		/// 更新库存
		/// </summary>      
		public bool UpdateStock
		{
			get { return this.GetPropertyValue<bool>("UpdateStock"); }
			set { this.SetPropertyValue("UpdateStock", value); }
		}

		/// <summary>
		/// 零库存参与盘点
		/// </summary>      
		public bool ZeroStockInCount
		{
			get { return this.GetPropertyValue<bool>("ZeroStockInCount"); }
			set { this.SetPropertyValue("ZeroStockInCount", value); }
		}

		/// <summary>
		/// 物料盘点作业允许增加物料
		/// </summary>      
		public bool AllowAddMaterial
		{
			get { return this.GetPropertyValue<bool>("AllowAddMaterial"); }
			set { this.SetPropertyValue("AllowAddMaterial", value); }
		}

		/// <summary>
		/// 周期盘点计划编码
		/// </summary>      
		public string CycleCountNo
		{
			get { return this.GetPropertyValue<string>("CycleCountNo"); }
			set { this.SetPropertyValue("CycleCountNo", value); }
		}

		/// <summary>
		/// 执行状态
		/// </summary>      
		public string ExecuteStatus
		{
			get { return this.GetPropertyValue<string>("ExecuteStatus"); }
			set { this.SetPropertyValue("ExecuteStatus", value); }
		}

		/// <summary>
		/// 单据类型
		/// </summary>      
		public string BillTypeID
		{
			get { return this.GetPropertyValue<string>("BillTypeID"); }
			set { this.SetPropertyValue("BillTypeID", value); }
		}

		/// <summary>
		/// 在库
		/// </summary>      
		public bool Status
		{
			get { return this.GetPropertyValue<bool>("Status"); }
			set { this.SetPropertyValue("Status", value); }
		}

		/// <summary>
		/// 盘盈
		/// </summary>      
		public bool IsGain
		{
			get { return this.GetPropertyValue<bool>("IsGain"); }
			set { this.SetPropertyValue("IsGain", value); }
		}

		/// <summary>
		/// 盘亏
		/// </summary>      
		public bool IsLoss
		{
			get { return this.GetPropertyValue<bool>("IsLoss"); }
			set { this.SetPropertyValue("IsLoss", value); }
		}

		/// <summary>
		/// 备注
		/// </summary>      
		public string SNNote
		{
			get { return this.GetPropertyValue<string>("SNNote"); }
			set { this.SetPropertyValue("SNNote", value); }
		}

		/// <summary>
		/// 是否账存
		/// </summary>      
		public bool IsAccount
		{
			get { return this.GetPropertyValue<bool>("IsAccount"); }
			set { this.SetPropertyValue("IsAccount", value); }
		}

		/// <summary>
		/// 是否扫描中
		/// </summary>      
		public bool IsScaning
		{
			get { return this.GetPropertyValue<bool>("IsScaning"); }
			set { this.SetPropertyValue("IsScaning", value); }
		}

		/// <summary>
		/// 物料明细
		/// </summary>      
		public ItemList<STKStockCountInputEntry> STKStockCountInputStkCountInputEntryList
		{
			get { return new ItemList<STKStockCountInputEntry>(this.GetPropertyValue<DynamicObjectCollection>("StkCountInputEntry"), this.Context); }
		}

		/// <summary>
		/// 创建物料明细
		/// </summary>      
		public STKStockCountInputEntry CreateSTKStockCountInputStkCountInputEntry()
		{
			return new STKStockCountInputEntry(new DynamicObject(STKStockCountInputStkCountInputEntryList.DynamicCollectionItemPropertyType), this.Context);
		}
	}
}