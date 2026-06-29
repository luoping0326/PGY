using Kingdee.BOS.ServiceFacade.KDServiceFx;
using Kingdee.BOS.WebApi.ServicesStub;

namespace Zd.WMS.PGY.WebApi
{
    public class BaseApi : AbstractWebApiBusinessService
    {
        public BaseApi(KDServiceContext context) : base(context)
        {
            if (context.WebContext.Context.Request.RequestType == "OPTIONS")
            {
                context.WebContext.Context.Response.StatusCode = 200;
                context.WebContext.Context.Response.End();
            }
            else if (context.Session.AppContext == null)
            {
                context.WebContext.Context.Response.StatusCode = 480;   //连接失效 
                context.WebContext.Context.Response.StatusDescription = "session已过期！";
                context.WebContext.Context.Response.End();
            }
        }
    }
}
