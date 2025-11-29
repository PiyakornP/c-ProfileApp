using Microsoft.AspNetCore.Mvc;
using ProjectC.Services;

namespace ProjectC.Controllers
{
    public class ProfileController : Controller
    {
        private const string AuthCookieName = "AuthSession";


            [HttpGet("Profile")]
            public IActionResult Index()
            {
                if (!Request.Cookies.TryGetValue(AuthCookieName, out var sid)) return RedirectToAction("Login", "Account");
                var user = InMemoryUserStore.GetUserBySessionId(sid);
                if (user == null) return RedirectToAction("Login", "Account");
                return View(user);
            }
        }
    }