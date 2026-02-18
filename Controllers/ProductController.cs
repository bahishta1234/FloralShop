using Microsoft.AspNetCore.Mvc;

namespace FloralShop.Controllers
{
    public class ProductController : Controller
    {
        public IActionResult Index()
        {
            return View();
        }
    }
}
