using Microsoft.AspNetCore.Mvc;

namespace Projeto_JS.Controllers
{
    public class AboutController : Controller
    {
        public IActionResult Index() => View();

        public IActionResult LoadSection(string section, string part)
        {
            string viewName = (section, part) switch
            {
                ("About", "img") => "_AboutImg",
                ("About", "text") => "_AboutText",

                ("Leadership", "img") => "_LeadershipImg",
                ("Leadership", "text") => "_LeadershipText",

                ("Culture", "img") => "_CultureImg",
                ("Culture", "text") => "_CultureText",

                ("Mission", "img") => "_MissionImg",
                ("Mission", "text") => "_MissionText",
                _ => null
            };



            if (viewName == null)
                return Content("Not found");

            return PartialView(viewName);
        }

    }
}
