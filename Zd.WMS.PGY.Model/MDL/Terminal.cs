using Kingdee.BOS.Orm.DataEntity;
using Zd.WMS.PGY.Model.Base;
using Kingdee.BOS;
using System;
using Zd.WMS.PGY.Model.BOS.BD;
using Zd.WMS.PGY.Core;
using Zd.WMS.PGY.Model.BOS.OEM;

namespace Zd.WMS.PGY.Model.MDL
{
    /// <summary>
    /// 操作终端 
    /// </summary>  
    public class Terminal : BaseData
    {
        public Terminal(DynamicObject entity, Context context) : base(entity, context)
        {
        }

        /// <summary>
        /// 绑定车间内码
        /// </summary>
        public long DeptId
        {
            get { return base.GetPropertyValue<long>("DeptId_Id"); }
            set { base.SetPropertyValue("DeptId_Id", value); }
        }

        /// <summary>
        /// 绑定部门信息
        /// </summary>
        public Department Department
        {
            private get { return this.DeptId > 0 ? base.GetPropertyModel<Department>("DeptId") : null; }
            set { base.SetPropertyValue("DeptId", value?.DynamicObject); }
        }

        /// <summary>
        /// 绑定部门编码
        /// </summary>
        public string DeptNumber
        {
            get { return this.DeptId > 0 && this.Department != null ? this.Department.Number : string.Empty; }
        }

        /// <summary>
        /// 绑定部门名称
        /// </summary>
        public string DeptName
        {
            get { return this.DeptId > 0 && this.Department != null ? this.Department.Name : string.Empty; }
        }

        /// <summary>
        /// 工序内码
        /// </summary>
        public long ProcessId
        {
            get { return base.GetPropertyValue<long>("ProcessId_Id"); }
            set { base.SetPropertyValue("ProcessId_Id", value); }
        }

        /// <summary>
        /// 工序信息
        /// </summary>
        public Process Process
        {
            private get { return this.ProcessId > 0 ? base.GetPropertyModel<Process>("ProcessId") : null; }
            set { base.SetPropertyValue("ProcessId", value?.DynamicObject); }
        }

        /// <summary>
        /// 工序编码
        /// </summary>
        public string ProcessNumber
        {
            get { return this.ProcessId > 0 && this.Process != null ? this.Process.Number : string.Empty; }
        }

        /// <summary>
        /// 工序名称
        /// </summary>
        public string ProcessName
        {
            get { return this.ProcessId > 0 && this.Process != null ? this.Process.Name : string.Empty; }
        }

        /// <summary>
        /// 终端功能
        /// </summary>
        public ItemList<TerminalEntity> TerminalEntityList
        {
            get { return new ItemList<TerminalEntity>(base.GetPropertyValue<DynamicObjectCollection>("Entity"), this.Context); }
        }

        /// <summary>
        /// 创建终端功能单据体
        /// </summary>
        public TerminalEntity CreateTerminalEntityList()
        {
            return new TerminalEntity(new DynamicObject(TerminalEntityList.DynamicCollectionItemPropertyType), this.Context);
        }

        /// <summary>
        /// 终端工序
        /// </summary>
        public ItemList<TerminalProcessEntity> TerminalProcessEntityList
        {
            get { return new ItemList<TerminalProcessEntity>(base.GetPropertyValue<DynamicObjectCollection>("ProcessEntity"), this.Context); }
        }

        /// <summary>
        /// 创建终端工序单据体
        /// </summary>
        public TerminalProcessEntity CreateTerminalProcessEntity()
        {
            return new TerminalProcessEntity(new DynamicObject(TerminalProcessEntityList.DynamicCollectionItemPropertyType), this.Context);
        }
    }
}