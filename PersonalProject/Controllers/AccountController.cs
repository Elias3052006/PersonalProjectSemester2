using Microsoft.AspNetCore.Mvc;

namespace ViewLayer.Controllers
{
    // Frontend only: these actions just serve the Login and Register pages.
    // The POST actions (Login, Register, Logout) and the account settings page
    // still have to be built together with the authentication backend.
    public class AccountController : Controller
    {
        [HttpGet]
        public IActionResult Login()
        {
            return View();
        }

        [HttpGet]
        public IActionResult Register()
        {
            return View();
        }
    }
}
