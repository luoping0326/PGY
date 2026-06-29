using Kingdee.BOS.Orm.DataEntity;
using Kingdee.BOS;
using Zd.WMS.PGY.Model.Base;
using Zd.WMS.PGY.Model.BOS.BD;

namespace Zd.WMS.PGY.Model.PTM
{
    /// <summary>
    /// 标签配置
    /// </summary>
    public class LabelConfig : BaseData
    {
        public LabelConfig(DynamicObject entity, Context context) : base(entity, context)
        {
        }


        /// <summary>
        /// 标签类型
        /// </summary>
        public string LabelType
        {
            get { return base.GetPropertyValue<string>("LabelType"); }
            set { base.SetPropertyValue("LabelType", value); }
        }

        /// <summary>
        /// 物料品级
        /// </summary>
        public string MaterialLevel
        {
            get { return base.GetPropertyValue<string>("MaterialLevel"); }
            set { base.SetPropertyValue("MaterialLevel", value); }
        }

        /// <summary>
        /// 模板文件内码
        /// </summary>
        public long LabelTemplateId
        {
            get { return base.GetPropertyValue<long>("LabelTemplateId_Id"); }
            set { base.SetPropertyValue("LabelTemplateId_Id", value); }
        }

        /// <summary>
        /// 模板文件信息
        /// </summary>
        public LabelTemplate LabelTemplate
        {
            private get { return this.LabelTemplateId > 0 ? base.GetPropertyModel<LabelTemplate>("LabelTemplateId") : null; }
            set { base.SetPropertyValue("LabelTemplateId", value?.DynamicObject); }
        }

        /// <summary>
        /// 模板文件编码
        /// </summary>
        public string LabelTemplateNumber
        {
            get { return this.LabelTemplateId > 0 && this.LabelTemplate != null ? this.LabelTemplate.Number : string.Empty; }
        }

        /// <summary>
        /// 模板文件名称
        /// </summary>
        public string LabelTemplateName
        {
            get { return this.LabelTemplateId > 0 && this.LabelTemplate != null ? this.LabelTemplate.Name : string.Empty; }
        }


        /// <summary>
        /// 适用客户内码
        /// </summary>
        public long CustomerId
        {
            get { return base.GetPropertyValue<long>("CustomerId_Id"); }
            set { base.SetPropertyValue("CustomerId_Id", value); }
        }

        /// <summary>
        /// 适用客户信息
        /// </summary>
        public Customer Customer
        {
            private get { return this.CustomerId > 0 ? base.GetPropertyModel<Customer>("CustomerId") : null; }
            set { base.SetPropertyValue("CustomerId", value?.DynamicObject); }
        }

        /// <summary>
        /// 适用客户编码
        /// </summary>
        public string CustomerNumber
        {
            get { return this.CustomerId > 0 && this.Customer != null ? this.Customer.Number : string.Empty; }
        }

        /// <summary>
        /// 适用客户名称
        /// </summary>
        public string CustomerName
        {
            get { return this.CustomerId > 0 && this.Customer != null ? this.Customer.Name : string.Empty; }
        }


        /// <summary>
        /// 打印机类型内码
        /// </summary>
        public long PrinterTypeId
        {
            get { return base.GetPropertyValue<long>("PrinterTypeId_Id"); }
            set { base.SetPropertyValue("PrinterTypeId_Id", value); }
        }

        /// <summary>
        /// 打印机类型信息
        /// </summary>
        public PrinterType PrinterType
        {
            private get { return this.PrinterTypeId > 0 ? base.GetPropertyModel<PrinterType>("PrinterTypeId") : null; }
            set { base.SetPropertyValue("PrinterTypeId", value?.DynamicObject); }
        }

        /// <summary>
        /// 打印机类型编码
        /// </summary>
        public string PrinterTypeNumber
        {
            get { return this.PrinterTypeId > 0 && this.PrinterType != null ? this.PrinterType.Number : string.Empty; }
        }

        /// <summary>
        /// 打印机类型名称
        /// </summary>
        public string PrinterTypeName
        {
            get { return this.PrinterTypeId > 0 && this.PrinterType != null ? this.PrinterType.Name : string.Empty; }
        }


        /// <summary>
        /// 打印机名称
        /// </summary>
        public string PrinterName
        {
            get { return base.GetPropertyValue<string>("PrinterName"); }
            set { base.SetPropertyValue("PrinterName", value); }
        }


        /// <summary>
        /// 打印数量
        /// </summary>
        public long PrintCount
        {
            get { return base.GetPropertyValue<long>("PrintCount"); }
            set { base.SetPropertyValue("PrintCount", value); }
        }
    }
}