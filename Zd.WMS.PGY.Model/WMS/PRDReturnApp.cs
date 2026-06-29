using Kingdee.BOS;
using Kingdee.BOS.Orm.DataEntity;
using System;
using Zd.WMS.PGY.Model.Base;
using Zd.WMS.PGY.Model.BOS.BD;
using Zd.WMS.PGY.Model.BOS.SC;

namespace Zd.WMS.PGY.Model.WMS
{
    /// <summary>
    /// 生产退料申请
    /// </summary>
    public class PRDReturnApp : Bill
    {
        public PRDReturnApp(DynamicObject entity, Context context) : base(entity, context)
        {
        }

        #region 业务状态

        /// <summary>
        /// 业务状态
        /// </summary>
        public string Status
        {
            get { return this.GetPropertyValue<string>("Status"); }
            set { this.SetPropertyValue("Status", value); }
        }

        /// <summary>
        /// 上一业务状态
        /// </summary>
        public string LastStatus
        {
            get { return this.GetPropertyValue<string>("LastStatus"); }
            set { this.SetPropertyValue("LastStatus", value); }
        }

        /// <summary>
        /// 关闭类型
        /// </summary>
        public string CloseType
        {
            get { return this.GetPropertyValue<string>("CloseType"); }
            set { this.SetPropertyValue("CloseType", value); }
        }

        #endregion

        #region 组织信息

        /// <summary>
        /// 库存组织内码
        /// </summary>
        public long StockOrgId
        {
            get { return this.GetPropertyValue<long>("StockOrgId_Id"); }
            set { this.SetPropertyValue("StockOrgId_Id", value); }
        }

        /// <summary>
        /// 部门内码
        /// </summary>
        public long DeptId
        {
            get { return this.GetPropertyValue<long>("DeptId_Id"); }
            set { this.SetPropertyValue("DeptId_Id", value); }
        }

        /// <summary>
        /// 员工内码
        /// </summary>
        public long EmpInfoId
        {
            get { return this.GetPropertyValue<long>("EmpInfoId_Id"); }
            set { this.SetPropertyValue("EmpInfoId_Id", value); }
        }

        /// <summary>
        /// 班组内码
        /// </summary>
        public long ShiftGroupId
        {
            get { return this.GetPropertyValue<long>("ShiftGroupId_Id"); }
            set { this.SetPropertyValue("ShiftGroupId_Id", value); }
        }

        #endregion

        #region 其他

        /// <summary>
        /// 需求日期
        /// </summary>
        public DateTime? NeedDate
        {
            get { return this.GetPropertyValue<DateTime?>("NeedDate"); }
            set { this.SetPropertyValue("NeedDate", value); }
        }

        /// <summary>
        /// 备注
        /// </summary>
        public string Remark
        {
            get { return this.GetPropertyValue<string>("Remark"); }
            set { this.SetPropertyValue("Remark", value); }
        }

        #endregion

        #region 单据体

        /// <summary>
        /// 源单信息单据体
        /// </summary>
        public ItemList<PRDReturnAppEntity> EntityList
        {
            get { return new ItemList<PRDReturnAppEntity>(this.GetPropertyValue<DynamicObjectCollection>("Entity"), this.Context); }
        }

        #endregion
    }
}
