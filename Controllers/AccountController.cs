using Microsoft.AspNetCore.Mvc;

namespace FloralShop.Controllers
{
    public class AccountController : Controller
    {
        public IActionResult Index()
        {
            return View();
        }
    }
}
