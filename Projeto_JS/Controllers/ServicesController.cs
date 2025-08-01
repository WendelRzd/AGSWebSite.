using Microsoft.AspNetCore.Mvc;

namespace Projeto_JS.Controllers
{
    public class ServicesController : Controller
    {
        public IActionResult Index()
        {
            return View();
        }
    }
}
