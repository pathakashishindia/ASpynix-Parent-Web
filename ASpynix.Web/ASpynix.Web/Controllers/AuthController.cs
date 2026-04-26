using Microsoft.AspNetCore.Mvc;

namespace ASpynix.Web.Controllers
{
    public class AuthController : Controller
    {
        [HttpGet]
        public IActionResult Login() => View();

        [HttpGet]
        public IActionResult Register() => View();
    }
}