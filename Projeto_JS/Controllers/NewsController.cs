using Microsoft.AspNetCore.Mvc;

namespace Projeto_JS.Controllers
{
    public class NewsController : Controller
    {
        public IActionResult Index()
        {
            return View();
        }
    }
}
