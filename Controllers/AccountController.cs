using Microsoft.AspNetCore.Mvc;
using ProjectC.Models;
using ProjectC.Services;
using System.IO;
using Microsoft.AspNetCore.Http;
using System;
using System.Threading.Tasks;

namespace ProjectC.Controllers
{
    public class AccountController : Controller
    {
        private const string AuthCookieName = "AuthSession";

        [HttpGet]
        public IActionResult Register()
        {
            return View();
        }

        [HttpPost]
        public async Task<IActionResult> Register(RegisterModel model)
        {
            if (!ModelState.IsValid) return View(model);
            string? savedPath = null;
            if (model.ProfileImage != null && model.ProfileImage.Length > 0)
            {
                var uploads = Path.Combine(Directory.GetCurrentDirectory(), "wwwroot", "uploads");
                Directory.CreateDirectory(uploads);
                var fileName = Path.GetRandomFileName() + Path.GetExtension(model.ProfileImage.FileName);
                var filePath = Path.Combine(uploads, fileName);
                await using var fs = System.IO.File.Create(filePath);
                await model.ProfileImage.CopyToAsync(fs);
                savedPath = "/uploads/" + fileName;
            }

            var created = InMemoryUserStore.CreateUser(model.Username, model.Password, model.DateOfBirth, savedPath);
            if (!created)
            {
                ModelState.AddModelError("", "Username already exists");
                return View(model);
            }

            var sessionId = InMemoryUserStore.ValidateCredentialsAndCreateSession(model.Username, model.Password);
            if (sessionId != null)
            {
                Response.Cookies.Append(AuthCookieName, sessionId, new CookieOptions { HttpOnly = true, Expires = DateTimeOffset.UtcNow.AddDays(30) });
                return RedirectToAction("Index", "Profile");
            }

            return RedirectToAction("Login");
        }

        [HttpGet]
        public IActionResult Login()
        {
            // If cookie exists and maps to a user, skip to profile
            if (Request.Cookies.TryGetValue(AuthCookieName, out var sid))
            {
                var u = InMemoryUserStore.GetUserBySessionId(sid);
                if (u != null) return RedirectToAction("Index", "Profile");
            }
            return View();
        }

        [HttpPost]
        public IActionResult Login(LoginModel model)
        {
            if (!ModelState.IsValid) return View(model);
            var sessionId = InMemoryUserStore.ValidateCredentialsAndCreateSession(model.Username, model.Password);
            if (sessionId == null)
            {
                ModelState.AddModelError("", "Invalid username or password");
                return View(model);
            }
            Response.Cookies.Append(AuthCookieName, sessionId, new CookieOptions { HttpOnly = true, Expires = DateTimeOffset.UtcNow.AddDays(30) });
            return RedirectToAction("Index", "Profile");
        }

        [HttpPost]
        public IActionResult Logout()
        {
            if (Request.Cookies.TryGetValue(AuthCookieName, out var sid))
            {
                InMemoryUserStore.RemoveSession(sid);
                Response.Cookies.Delete(AuthCookieName);
            }
            return RedirectToAction("Login");
        }
    }
}
