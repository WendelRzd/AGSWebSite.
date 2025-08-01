using Microsoft.AspNetCore.Mvc;

namespace Projeto_JS.Controllers
{
    public class ProjectsController : Controller
    {
        public IActionResult Index()
        {
            return View();
        }
    }
}
