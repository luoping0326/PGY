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
using Zd.WMS.PGY.Model.NNT;

namespace Zd.WMS.PGY.Model.MNT
{
    /// <summary>
    /// 工序汇报记录-操作工 
    /// </summary>  
    public partial class ReportRecordEmployee : Entry
    {
        public ReportRecordEmployee(DynamicObject entity, Context context) : base(entity, context)
        {
        }

        /// <summary>
        /// 操作工内码
        /// </summary>      
        public long OperEmployeeId
        {
            get { return base.GetPropertyValue<long>("OperEmployeeId_Id"); }
            set { base.SetPropertyValue("OperEmployeeId_Id", value); }
        }

        /// <summary>
        /// 操作工
        /// </summary>
        public Empinfo OperEmployee
        {
            get { return this.OperEmployeeId > 0 ? this.GetPropertyModel<Empinfo>("OperEmployeeId") : null; }
            set { base.SetPropertyValue("OperEmployeeId", value?.DynamicObject); }
        }

        /// <summary>
        /// 操作工编码
        /// </summary>      
        public string OperEmployeeNumber
        {
            get { return this.OperEmployeeId > 0 && this.OperEmployee != null ? this.OperEmployee.Number : string.Empty; }
        }

        /// <summary>
        /// 操作工名称
        /// </summary>      
        public string OperEmployeeName
        {
            get { return this.OperEmployeeId > 0 && this.OperEmployee != null ? this.OperEmployee.Name : string.Empty; }
        }

        /// <summary>
        /// 实作工时（h）
        /// </summary>      
        public decimal EmpWorkHours
        {
            get { return base.GetPropertyValue<decimal>("EmpWorkHours"); }
            set { base.SetPropertyValue("EmpWorkHours", value); }
        }

    }
}
