using Microsoft.AspNetCore.Mvc;

namespace Projeto_JS.Controllers
{
    public class ContactController : Controller
    {
        public IActionResult Index()
        {
            return View();
        }
    }
}
