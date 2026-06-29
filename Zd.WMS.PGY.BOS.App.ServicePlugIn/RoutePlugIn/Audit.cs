using Kingdee.BOS.Core.DynamicForm.PlugIn;
using Kingdee.BOS.Core.DynamicForm.PlugIn.Args;
using Kingdee.BOS.Util;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Zd.WMS.PGY.Core;
using Zd.WMS.PGY.Dto.DataCapture;
using Zd.WMS.PGY.Model.BOS.BD;
using Zd.WMS.PGY.Model.BOS.OEM;
using Zd.WMS.PGY.Model.MNT;
using Zd.WMS.PGY.Service.DataCapture;
using Zd.WMS.PGY.Util;

namespace Zd.WMS.PGY.BOS.App.ServicePlugIn.RoutePlugIn
{
    [HotUpdate]
    [Description("工艺路线 审核插件")]
    public class Audit : AbstractOperationServicePlugIn
    {
        /// <summary>
        /// 准备属性，获取所有元素键
        /// </summary>
        /// <param name="e">准备属性事件参数</param>
        public override void OnPreparePropertys(PreparePropertysEventArgs e)
        {
            ElementsHelper.OnPreparePropertysGetAllElementsKey(this.BusinessInfo, e);
        }

        /// <summary>
        /// 结束操作事务，同步工艺路线数据
        /// </summary>
        /// <param name="e">结束操作事务事件参数</param>
        public override void EndOperationTransaction(EndOperationTransactionArgs e)
        {
            List<Route> routeList = e.DataEntitys.Select(p => new Route(p, this.Context)).ToList();

            SyncDataService service = new SyncDataService(this.Context);

            if (routeList != null && routeList.Count > 0)
            {
                foreach (Route entity in routeList)
                {
                    //ProductResponseData result = service.ProductDataSync(entity);
                }
            }

        }
    }
}
