using Kingdee.BOS;
using Kingdee.BOS.Orm.DataEntity;
using System;
using Zd.WMS.PGY.Model.Base;
using Zd.WMS.PGY.Model.BOS.BD;
using Zd.WMS.PGY.Model.EPN;

namespace Zd.WMS.PGY.Model.BOS.OEM
{
    /// <summary>
    /// 班次->工作时段单据体
    /// </summary>
    public class ExceptionRecordEntity : Entry
    {
        public ExceptionRecordEntity(DynamicObject entity, Context context) : base(entity, context)
        {
        }

        /// <summary>
        /// 异常事件
        /// </summary>
        public ExceptionEvent ExceptionEvent
        {
            get { return this.ExceptionEventId > 0 ? this.GetPropertyModel<ExceptionEvent>("ExceptionEventId") : null; }
            set { base.SetPropertyValue("ExceptionEventId", value?.DynamicObject); }
        }

        /// <summary>
        /// 物异常事件内码
        /// </summary>      
        public long ExceptionEventId
        {
            get { return this.GetPropertyValue<long>("ExceptionEventId_Id"); }
            set { this.SetPropertyValue("ExceptionEventId_Id", value); }
        }

        /// <summary>
        /// 异常事件编码
        /// </summary>      
        public string ExceptionEventNumber
        {
            get { return this.ExceptionEventId > 0 && this.ExceptionEvent != null ? this.ExceptionEvent.Number : string.Empty; }
        }

        /// <summary>
        /// 异常事件补充说明
        /// </summary>      
        public string ExceptionEventRemark
        {
            get { return this.ExceptionEventId > 0 && this.ExceptionEvent != null ? this.ExceptionEvent.Remark : string.Empty; }
        }

        /// <summary>
        /// 异常事件名称
        /// </summary>      
        public string ExceptionEventName
        {
            get { return this.ExceptionEventId > 0 && this.ExceptionEvent != null ? this.ExceptionEvent.Name : string.Empty; }
        }

        /// <summary>
        /// 关闭
        /// </summary>      
        public bool IsClosed
        {
            get { return base.GetPropertyValue<bool>("IsClosed"); }
            set { base.SetPropertyValue("IsClosed", value); }
        }

        /// <summary>
        /// 关闭时间
        /// </summary>      
        public DateTime? CloseTime
        {
            get { return base.GetPropertyValue<DateTime?>("CloseTime"); }
            set { base.SetPropertyValue("CloseTime", value); }
        }

        /// <summary>
        /// 关闭人内码
        /// </summary>      
        public long CloseEmployeeId
        {
            get { return base.GetPropertyValue<long>("CloseEmployeeId_Id"); }
            set { base.SetPropertyValue("CloseEmployeeId_Id", value); }
        }

        /// <summary>
        /// 关闭人
        /// </summary>
        public Empinfo CloseEmployee
        {
            get { return this.CloseEmployeeId > 0 ? this.GetPropertyModel<Empinfo>("CloseEmployeeId") : null; }
            set { base.SetPropertyValue("CloseEmployeeId", value?.DynamicObject); }
        }

        /// <summary>
        /// 关闭人编码
        /// </summary>      
        public string CloseEmployeeNumber
        {
            get { return this.CloseEmployeeId > 0 && this.CloseEmployee != null ? this.CloseEmployee.Number : string.Empty; }
        }

        /// <summary>
        /// 关闭人名称
        /// </summary>      
        public string CloseEmployeeName
        {
            get { return this.CloseEmployeeId > 0 && this.CloseEmployee != null ? this.CloseEmployee.Name : string.Empty; }
        }


        /// <summary>
        /// 设备状态码
        /// </summary>      
        public string EpStatusCode
        {
            get { return base.GetPropertyValue<string>("EpStatusCode"); }
            set { base.SetPropertyValue("EpStatusCode", value); }
        }

        /// <summary>
        /// 设备状态
        /// </summary>      
        public string EpStatus
        {
            get { return base.GetPropertyValue<string>("EpStatus"); }
            set { base.SetPropertyValue("EpStatus", value); }
        }
    }
}