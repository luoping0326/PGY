using Kingdee.BOS.Orm.DataEntity;
using Kingdee.BOS;
using Zd.WMS.PGY.Model.Base;

namespace Zd.WMS.PGY.Model.PTM
{
    /// <summary>
    /// 打印服务-打印机信息单据体 
    /// </summary>  
    public class PrintServerEntity : Entry
    {
        public PrintServerEntity(DynamicObject entity, Context context) : base(entity, context)
        {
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
        /// 打印机类型 
        /// </summary>
        public PrinterType PrinterType
        {
            get { return this.PrinterTypeId > 0 ? this.GetPropertyModel<PrinterType>("PrinterTypeId") : null; }
            set { base.SetPropertyValue("PrinterTypeId", value?.DynamicObject); }
        }

        /// <summary>
        /// 打印机类型 id
        /// </summary>      
        public long PrinterTypeId
        {
            get { return this.GetPropertyValue<long>("PrinterTypeId_Id"); }
            set { this.SetPropertyValue("PrinterTypeId_Id", value); }
        }

        /// <summary>
        /// 打印机类型编码
        /// </summary>      
        public string PrinterTypeNumber
        {
            get { return this.PrinterTypeId > 0 ? this.PrinterType.Number : string.Empty; }
        }

        /// <summary>
        /// 打印机类型名称
        /// </summary>      
        public string PrinterTypeName
        {
            get { return this.PrinterTypeId > 0 ? this.PrinterType.Name : string.Empty; }
        }
    }
}