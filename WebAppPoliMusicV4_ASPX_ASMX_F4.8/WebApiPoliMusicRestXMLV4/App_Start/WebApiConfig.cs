using System.Web.Http;
using System.Web.Http.Routing;
using System.Web.Http.Routing.Constraints;

namespace WebApiPoliMusicRestXMLV4
{
    public static class WebApiConfig
    {
        public static void Register(HttpConfiguration config)
        {
            var xml = config.Formatters.XmlFormatter;
            xml.UseXmlSerializer = true;
            // XML es la respuesta predeterminada; Accept permite seleccionar JSON.
            config.Formatters.Remove(xml);
            config.Formatters.Insert(0, xml);
            config.Routes.MapHttpRoute("DefaultApi", "api/{controller}/{id}",
                new { id = RouteParameter.Optional },
                new { id = new OptionalRouteConstraint(new IntRouteConstraint()) });
        }
    }
}