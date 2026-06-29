using Kingdee.BOS.Orm.DataEntity;
using Kingdee.BOS;
using System;
using Zd.WMS.PGY.Model.Base;
using Zd.WMS.PGY.Model.Model.MQ;
using Zd.WMS.PGY.Model.BOS.BD;

namespace Zd.WMS.PGY.Model.PTM
{
    /// <summary>
    /// 打印服务 
    /// </summary>  
    public class PrintServer : BaseData
    {
        public PrintServer(DynamicObject entity, Context context) : base(entity, context)
        {
        }

        /// <summary>
        /// 标识
        /// </summary>      
        public string UniqueCode
        {
            get { return this.GetPropertyValue<string>("UniqueCode"); }
            set { this.SetPropertyValue("UniqueCode", value); }
        }

        /// <summary>
        /// MQ服务内码
        /// </summary>
        public long MQServerId
        {
            get { return this.GetPropertyValue<long>("MQServerId_Id"); }
            set { this.SetPropertyValue("MQServerId_Id", value); }
        }

        /// <summary>
        /// MQ服务信息
        /// </summary>
        public MQServer MQServer
        {
            get { return this.ApproverId > 0 ? this.GetPropertyModel<MQServer>("MQServerId") : null; }
            set { base.SetPropertyValue("MQServerId", value?.DynamicObject); }
        }

        /// <summary>
        /// MQ服务编码
        /// </summary>
        public string MQServerNumber
        {
            get { return this.MQServerId > 0 && this.MQServer != null ? this.MQServer.Number : string.Empty; }
        }

        /// <summary>
        /// MQ服务名称
        /// </summary>
        public string MQServerName
        {
            get { return this.MQServerId > 0 && this.MQServer != null ? this.MQServer.Name : string.Empty; }
        }

        /// <summary>
        /// 主机名
        /// </summary>
        public string HostName
        {
            get { return this.MQServerId > 0 && this.MQServer != null ? this.MQServer.HostName : string.Empty; }
        }

        /// <summary>
        /// 端口号
        /// </summary>
        public int Port
        {
            get { return this.MQServerId > 0 && this.MQServer != null ? this.MQServer.Port : 0; }
        }

        /// <summary>
        /// 用户名
        /// </summary>
        public string UserName
        {
            get { return this.MQServerId > 0 && this.MQServer != null ? this.MQServer.UserName : string.Empty; }
        }

        /// <summary>
        /// 密码
        /// </summary>
        public string Password
        {
            get { return this.MQServerId > 0 && this.MQServer != null ? this.MQServer.Password : string.Empty; }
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
        /// 描述
        /// </summary>      
        public string Description
        {
            get { return this.GetPropertyValue<string>("Description"); }
            set { this.SetPropertyValue("Description", value); }
        }

        /// <summary>
        /// 创建组织 
        /// </summary>
        public Organization CreateOrg
        {
            get { return this.CreateOrgId > 0 ? this.GetPropertyModel<Organization>("CreateOrgId") : null; }
            set { base.SetPropertyValue("CreateOrgId", value?.DynamicObject); }
        }

        /// <summary>
        /// 创建组织编码
        /// </summary>      
        public string CreateOrgNumber
        {
            get { return this.CreateOrgId > 0 ? this.CreateOrg.Number : string.Empty; }
        }

        /// <summary>
        /// 创建组织名称
        /// </summary>      
        public string CreateOrgName
        {
            get { return this.CreateOrgId > 0 ? this.CreateOrg.Name : string.Empty; }
        }

        /// <summary>
        /// 使用组织 
        /// </summary>
        public Organization UseOrg
        {
            get { return this.UseOrgId > 0 ? this.GetPropertyModel<Organization>("UseOrgId") : null; }
            set { base.SetPropertyValue("UseOrgId", value?.DynamicObject); }
        }

        /// <summary>
        /// 使用组织编码
        /// </summary>      
        public string UseOrgNumber
        {
            get { return this.UseOrgId > 0 ? this.UseOrg.Number : string.Empty; }
        }

        /// <summary>
        /// 使用组织名称
        /// </summary>      
        public string UseOrgName
        {
            get { return this.UseOrgId > 0 ? this.UseOrg.Name : string.Empty; }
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
        /// 修改人 
        /// </summary>
        public User Modifier
        {
            get { return this.ModifierId > 0 ? this.GetPropertyModel<User>("ModifierId") : null; }
            set { base.SetPropertyValue("ModifierId", value?.DynamicObject); }
        }

        /// <summary>
        /// 修改人编码
        /// </summary>      
        public string ModifierNumber
        {
            get { return this.ModifierId > 0 ? this.Modifier.Number : string.Empty; }
        }

        /// <summary>
        /// 修改人名称
        /// </summary>      
        public string ModifierName
        {
            get { return this.ModifierId > 0 ? this.Modifier.Name : string.Empty; }
        }

        /// <summary>
        /// 单据体
        /// </summary>      
        public ItemList<PrintServerEntity> PrintServerEntityList
        {
            get { return new ItemList<PrintServerEntity>(this.GetPropertyValue<DynamicObjectCollection>("Entity"), this.Context); }
        }

        /// <summary>
        /// 创建单据体
        /// </summary>      
        public PrintServerEntity CreatePrintServerEntity()
        {
            return new PrintServerEntity(new DynamicObject(PrintServerEntityList.DynamicCollectionItemPropertyType), this.Context);
        }
    }
}