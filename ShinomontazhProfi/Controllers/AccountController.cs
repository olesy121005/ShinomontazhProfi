using Microsoft.AspNetCore.Mvc;
using ShinomontazhProfi.Models;

namespace ShinomontazhProfi.Controllers
{
    public class AccountController : Controller
    {
        private const string USER_LOGIN = "admin";
        private const string USER_PASSWORD = "12345";

        public IActionResult Login() => View();

        [HttpPost]
        public IActionResult Login(LoginViewModel model)
        {
            if (model.Login == USER_LOGIN && model.Password == USER_PASSWORD)
            {
                HttpContext.Session.SetString("Auth", "true");
                return RedirectToAction("Index", "Orders");
            }

            ViewBag.Error = "Неверный логин или пароль";
            return View();
        }

        public IActionResult Logout()
        {
            HttpContext.Session.Clear();
            return RedirectToAction("Login");
        }
    }
}
