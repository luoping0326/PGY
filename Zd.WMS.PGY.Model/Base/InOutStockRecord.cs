using Kingdee.BOS;
using Kingdee.BOS.Orm.DataEntity;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Zd.WMS.PGY.Model.BOS.BD;
using Zd.WMS.PGY.Model.MDL;

namespace Zd.WMS.PGY.Model.Base
{
    public class InOutStockRecord : Bill
    {
        public InOutStockRecord(DynamicObject entity, Context context) : base(entity, context)
        {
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
        /// 操作用户内码
        /// </summary>
        public long OperatorId
        {
            get { return this.GetPropertyValue<long>("OperatorId_Id"); }
            set { this.SetPropertyValue("OperatorId_Id", value); }
        }

        /// <summary>
        /// 操作用户信息
        /// </summary>
        public User Operator
        {
            private get { return this.OperatorId > 0 ? this.GetPropertyModel<User>("OperatorId") : null; }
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
            private get { return this.TerminalId > 0 ? this.GetPropertyModel<Terminal>("TerminalId") : null; }
            set { base.SetPropertyValue("TerminalId", value?.DynamicObject); }
        }

        /// <summary>
        /// 操作终端编码
        /// </summary>
        public string TerminalNumber
        {
            get { return this.TerminalId > 0 && this.Terminal != null ? this.Terminal.Number : string.Empty; }
        }

        /// <summary>
        /// 操作终端名称
        /// </summary>
        public string TerminalName
        {
            get { return this.TerminalId > 0 && this.Terminal != null ? this.Terminal.Name : string.Empty; }
        }

    }
}
