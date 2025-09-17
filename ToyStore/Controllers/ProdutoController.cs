using Microsoft.AspNetCore.Mvc;

namespace ToyStore.Controllers
{
    public class ProdutoController : Controller
    {
        public IActionResult Index()
        {
            return View();
        }
    }
}
