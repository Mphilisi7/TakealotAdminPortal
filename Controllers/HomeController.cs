using Microsoft.AspNetCore.Mvc;

namespace TakealotAdminPortal.Controllers
{
    public class HomeController : Controller
    {
        public IActionResult Index() => View();
    }
}
