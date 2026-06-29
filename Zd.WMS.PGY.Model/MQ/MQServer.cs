using Kingdee.BOS;
using Kingdee.BOS.Orm.DataEntity;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Zd.WMS.PGY.Model.Base;

namespace Zd.WMS.PGY.Model.Model.MQ
{
    /// <summary>
    /// MQ服务器
    /// </summary>
    public class MQServer : BaseData
    {
        public MQServer(DynamicObject entity, Context context) : base(entity, context)
        {
        }

        /// <summary>
        /// 主机名
        /// </summary>
        public string HostName
        {
            get { return base.GetPropertyValue<string>("HostName"); }
            set { base.SetPropertyValue("HostName", value); }
        }

        /// <summary>
        /// 端口号
        /// </summary>
        public int Port
        {
            get { return base.GetPropertyValue<int>("Port"); }
            set { base.SetPropertyValue("Port", value); }
        }

        /// <summary>
        /// 用户名
        /// </summary>
        public string UserName
        {
            get { return base.GetPropertyValue<string>("UserName"); }
            set { base.SetPropertyValue("UserName", value); }
        }

        /// <summary>
        /// 密码
        /// </summary>
        public string Password
        {
            get { return base.GetPropertyValue<string>("Password"); }
            set { base.SetPropertyValue("Password", value); }
        }
    }
}
