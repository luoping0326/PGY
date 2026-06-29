using Kingdee.BOS.Orm.DataEntity;
using Zd.WMS.PGY.Model.Base;
using Kingdee.BOS;
using Zd.WMS.PGY.Model.BOS.OEM;

namespace Zd.WMS.PGY.Model.MDL
{
    /// <summary>
    /// 操作终端->终端工序
    /// </summary>  
    public class TerminalProcessEntity : Entry
    {
        public TerminalProcessEntity(DynamicObject entity, Context context) : base(entity, context)
        {
        }

        /// <summary>
        /// 工序内码
        /// </summary>
        public long RowProcessId
        {
            get { return base.GetPropertyValue<long>("RowProcessId_Id"); }
            set { base.SetPropertyValue("RowProcessId_Id", value); }
        }

        /// <summary>
        /// 工序信息
        /// </summary>
        public Process Process
        {
            private get { return this.RowProcessId > 0 ? base.GetPropertyModel<Process>("RowProcessId") : null; }
            set { base.SetPropertyValue("RowProcessId", value?.DynamicObject); }
        }

        /// <summary>
        /// 工序编码
        /// </summary>
        public string ProcessNumber
        {
            get { return this.RowProcessId > 0 && this.Process != null ? this.Process.Number : string.Empty; }
        }

        /// <summary>
        /// 工序名称
        /// </summary>
        public string ProcessName
        {
            get { return this.RowProcessId > 0 && this.Process != null ? this.Process.Name : string.Empty; }
        }

    }
}