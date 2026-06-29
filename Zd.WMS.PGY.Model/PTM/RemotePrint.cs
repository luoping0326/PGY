using Kingdee.BOS.Orm.DataEntity;
using Kingdee.BOS;
using Zd.WMS.PGY.Model.Base;
using Zd.WMS.PGY.Model.BOS.BD;
using System;
using Zd.WMS.PGY.Model.MDL;
using Zd.WMS.PGY.Core;

namespace Zd.WMS.PGY.Model.PTM
{
    /// <summary>
    /// 远程打印记录
    /// </summary>
    public class RemotePrint : Bill
    {
        
        public RemotePrint(DynamicObject entity, Context context) : base(entity, context)
        {
            
        }


        /// <summary>
        /// 业务组织信息
        /// </summary>
        public Organization Organization
        {
            get { return this.OrgId > 0 ? this.GetPropertyModel<Organization>("OrgId") : null; }
            set { base.SetPropertyValue("OrgId", value?.DynamicObject); }
        }

        /// <summary>
        /// 业务组织编码
        /// </summary>
        public string OrgNumber
        {
            get { return this.OrgId > 0 ? this.Organization.Number : string.Empty; }
        }

        /// <summary>
        /// 业务组织名称
        /// </summary>
        public string OrgName
        {
            get { return this.OrgId > 0 ? this.Organization.Name : string.Empty; }
        }


        /// <summary>
        /// 操作时间
        /// </summary>
        public DateTime OperateTime
        {
            get { return this.GetPropertyValue<DateTime>("OperateTime"); }
            set { this.SetPropertyValue("OperateTime", value); }
        }


        /// <summary>
        /// 操作终端内码
        /// </summary>
        public long TerminalId
        {
            get { return this.GetPropertyValue<long>("TerminalId_Id"); }
            set { this.SetPropertyValue("TerminalId_Id", value); }
        }

        /// <summary>
        /// 操作终端信息
        /// </summary>
        public Terminal Terminal
        {
            get { return this.TerminalId > 0 ? this.GetPropertyModel<Terminal>("TerminalId") : null; }
            set { base.SetPropertyValue("TerminalId", value?.DynamicObject); }
        }

        /// <summary>
        /// 操作终端编号
        /// </summary>
        public string TerminalNumber
        {
            get { return this.TerminalId > 0 && this.Terminal != null ? this.Terminal.Number : string.Empty; }
        }

        /// <summary>
        /// 操作终端姓名
        /// </summary>
        public string TerminalName
        {
            get { return this.TerminalId > 0 && this.Terminal != null ? this.Terminal.Name : string.Empty; }
        }


        /// <summary>
        /// 操作用户内码
        /// </summary>
        public long OperatorId
        {
            get { return this.GetPropertyValue<long>("OperatorId_Id"); }
            set { this.SetPropertyValue("OperatorId_Id", value); }
        }

        /// <summary>
        /// 操作用户 
        /// </summary>
        public User Operator
        {
            get { return this.OperatorId > 0 ? this.GetPropertyModel<User>("OperatorId") : null; }
            set { base.SetPropertyValue("OperatorId", value?.DynamicObject); }
        }

        /// <summary>
        /// 操作用户编码
        /// </summary>
        public string OperatorNumber
        {
            get { return this.OperatorId > 0 && this.Operator != null ? this.Operator.Number : string.Empty; }
        }

        /// <summary>
        /// 操作用户名称
        /// </summary>
        public string OperatorName
        {
            get { return this.OperatorId > 0 && this.Operator != null ? this.Operator.Name : string.Empty; }
        }


        /// <summary>
        /// 操作员工内码
        /// </summary>
        public long EmployeeId
        {
            get { return this.GetPropertyValue<long>("EmployeeId_Id"); }
            set { this.SetPropertyValue("EmployeeId_Id", value); }
        }

        /// <summary>
        /// 操作员工信息
        /// </summary>
        public Empinfo Employee
        {
            get { return this.EmployeeId > 0 ? this.GetPropertyModel<Empinfo>("EmployeeId") : null; }
            set { base.SetPropertyValue("EmployeeId", value?.DynamicObject); }
        }

        /// <summary>
        /// 操作员工编号
        /// </summary>
        public string EmployeeNumber
        {
            get { return this.EmployeeId > 0 && this.Employee != null ? this.Employee.Number : string.Empty; }
        }

        /// <summary>
        /// 操作员工姓名
        /// </summary>
        public string EmployeeName
        {
            get { return this.EmployeeId > 0 && this.Employee != null ? this.Employee.Name : string.Empty; }
        }


        /// <summary>
        /// 打印服务内码
        /// </summary>
        public long PrintServerId
        {
            get { return this.GetPropertyValue<long>("PrintServerId_Id"); }
            set { this.SetPropertyValue("PrintServerId_Id", value); }
        }

        /// <summary>
        /// 打印服务信息
        /// </summary>
        public PrintServer PrintServer
        {
            get { return this.PrintServerId > 0 ? this.GetPropertyModel<PrintServer>("PrintServerId") : null; }
            set { base.SetPropertyValue("PrintServerId", value?.DynamicObject); }
        }

        /// <summary>
        /// 打印服务编号
        /// </summary>
        public string PrintServerNumber
        {
            get { return this.PrintServerId > 0 && this.PrintServer != null ? this.PrintServer.Number : string.Empty; }
        }

        /// <summary>
        /// 打印服务姓名
        /// </summary>
        public string PrintServerName
        {
            get { return this.PrintServerId > 0 && this.PrintServer != null ? this.PrintServer.Name : string.Empty; }
        }


        /// <summary>
        /// 打印机名称
        /// </summary>
        public string PrinterName
        {
            get { return this.GetPropertyValue<string>("PrinterName"); }
            set { this.SetPropertyValue("PrinterName", value); }
        }


        /// <summary>
        /// 条码类型内码
        /// </summary>
        public string PrintFormId
        {
            get { return this.GetPropertyValue<string>("PrintFormId"); }
            set { this.SetPropertyValue("PrintFormId", value); }
        }

        /// <summary>
        /// 打印条码内码
        /// </summary>
        public long PrintDataId
        {
            get { return this.GetPropertyValue<long>("PrintDataId_Id"); }
            set { this.SetPropertyValue("PrintDataId_Id", value); }
        }


        /// <summary>
        /// 父级条码内码
        /// </summary>
        public long ParentDataId
        {
            get { return this.GetPropertyValue<long>("ParentDataId_Id"); }
            set { this.SetPropertyValue("ParentDataId_Id", value); }
        }

        /// <summary>
        /// 标签配置内码
        /// </summary>
        public long LabelConfigId
        {
            get { return this.GetPropertyValue<long>("LabelConfigId_Id"); }
            set { this.SetPropertyValue("LabelConfigId_Id", value); }
        }

        /// <summary>
        /// 标签配置信息
        /// </summary>
        public LabelConfig LabelConfig
        {
            get { return this.LabelConfigId > 0 ? this.GetPropertyModel<LabelConfig>("LabelConfigId") : null; }
            set { base.SetPropertyValue("LabelConfigId", value?.DynamicObject); }
        }

        /// <summary>
        /// 标签配置编号
        /// </summary>
        public string LabelConfigNumber
        {
            get { return this.LabelConfigId > 0 && this.LabelConfig != null ? this.LabelConfig.Number : string.Empty; }
        }

        /// <summary>
        /// 标签配置姓名
        /// </summary>
        public string LabelConfigName
        {
            get { return this.LabelConfigId > 0 && this.LabelConfig != null ? this.LabelConfig.Name : string.Empty; }
        }


        /// <summary>
        /// 打印份数
        /// </summary>
        public long PrintCount
        {
            get { return this.GetPropertyValue<long>("PrintCount"); }
            set { this.SetPropertyValue("PrintCount", value); }
        }


        /// <summary>
        /// 发送结果
        /// </summary>
        public string OperateResult
        {
            get { return this.GetPropertyValue<string>("OperateResult"); }
            set { this.SetPropertyValue("OperateResult", value); }
        }

        /// <summary>
        /// 发送结果名称
        /// </summary>
        public string OperateResultName
        {
            get { return string.IsNullOrWhiteSpace(this.OperateResult) ? string.Empty : Enum.GetName(typeof(OperateResultEnum), Convert.ToInt32(this.OperateResult)); }
        }


        /// <summary>
        /// 发送结果
        /// </summary>
        public string OperateMessage
        {
            get { return this.GetPropertyValue<string>("OperateMessage"); }
            set { this.SetPropertyValue("OperateMessage", value?.Length > 2000 ? value.Substring(0, 2000) : value); }
        }
    }
}