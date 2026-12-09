using System.Linq;
using System.Web.Http;
using System.Web.Mvc;

namespace WebApiPoliMusicRestXMLV4.Controllers
{
    public class HelpController : Controller
    {
        public ActionResult Index()
        {
            var operations = GlobalConfiguration.Configuration.Services.GetApiExplorer().ApiDescriptions
                .OrderBy(api => api.HttpMethod.Method).ThenBy(api => api.RelativePath).ToList();
            return View(operations);
        }
    }
}