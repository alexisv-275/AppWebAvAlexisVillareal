using System.Web;
using System.Web.Http;
using System.Web.Mvc;
using System.Web.Routing;

namespace WebApiPoliMusicRestXMLV4
{
    public class WebApplication : HttpApplication
    {
        protected void Application_Start()
        {
            GlobalConfiguration.Configure(WebApiConfig.Register);
            RouteTable.Routes.MapRoute("Help", "Help", new { controller = "Help", action = "Index" });
            RouteTable.Routes.MapRoute("Home", "", new { controller = "Help", action = "Index" });
        }
    }
}