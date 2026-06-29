using Kingdee.BOS;
using Kingdee.BOS.Orm.DataEntity;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Zd.WMS.PGY.Model.BOS.BD;

namespace Zd.WMS.PGY.Model.Base
{
    /// <summary>
    /// 单据状态配置 
    /// </summary>  
    public class BillStatusConfig : BaseData
    {
        public BillStatusConfig(DynamicObject entity, Context context) : base(entity, context)
        {
        }

        /// <summary>
        /// 用户 
        /// </summary>
        public User Operator
        {
            get { return this.OperatorId > 0 ? this.GetPropertyModel<User>("OperatorId") : null; }
            set { base.SetPropertyValue("OperatorId", value == null ? null : value.DynamicObject); }
        }

        /// <summary>
        /// 用户 id
        /// </summary>      
        public long OperatorId
        {
            get { return this.GetPropertyValue<long>("OperatorId_Id"); }
            set { this.SetPropertyValue("OperatorId_Id", value); }
        }

        /// <summary>
        /// 用户编码
        /// </summary>      
        public string OperatorNumber
        {
            get { return this.OperatorId > 0 && this.Operator != null ? this.Operator.Number : string.Empty; }
        }

        /// <summary>
        /// 用户名称
        /// </summary>      
        public string OperatorName
        {
            get { return this.OperatorId > 0 && this.Operator != null ? this.Operator.Name : string.Empty; }
        }

        /// <summary>
        /// 员工 
        /// </summary>
        public Empinfo Employee
        {
            get { return this.EmployeeId > 0 ? this.GetPropertyModel<Empinfo>("EmployeeId") : null; }
            set { base.SetPropertyValue("EmployeeId", value == null ? null : value.DynamicObject); }
        }

        /// <summary>
        /// 员工 id
        /// </summary>      
        public long EmployeeId
        {
            get { return this.GetPropertyValue<long>("EmployeeId_Id"); }
            set { this.SetPropertyValue("EmployeeId_Id", value); }
        }

        /// <summary>
        /// 员工编码
        /// </summary>      
        public string EmployeeNumber
        {
            get { return this.EmployeeId > 0 && this.Employee != null ? this.Employee.Number : string.Empty; }
        }

        /// <summary>
        /// 员工名称
        /// </summary>      
        public string EmployeeName
        {
            get { return this.EmployeeId > 0 && this.Employee != null ? this.Employee.Name : string.Empty; }
        }

        /// <summary>
        /// 单据体
        /// </summary>      
        public ItemList<BillStatusConfigEntity> BillStatusConfigEntityList
        {
            get { return new ItemList<BillStatusConfigEntity>(this.GetPropertyValue<DynamicObjectCollection>("Entity"), this.Context); }
        }

        /// <summary>
        /// 创建单据体
        /// </summary>      
        public BillStatusConfigEntity CreateBillStatusConfigEntity()
        {
            return new BillStatusConfigEntity(new DynamicObject(BillStatusConfigEntityList.DynamicCollectionItemPropertyType), this.Context);
        }
    }
}
