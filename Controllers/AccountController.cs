using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using RealTimeChatApp.Services;

namespace RealTimeChatApp.Controllers
{
    public class AccountController : Controller
    {
        private readonly IUserService _userService;

        public AccountController(IUserService userService)
        {
            _userService = userService;
        }

        [HttpGet]
        public IActionResult Login()
        {
            return View(new RealTimeChatApp.Models.LoginViewModel());
        }

        [HttpPost]
        public IActionResult Login(RealTimeChatApp.Models.LoginViewModel model)
        {
            if (!ModelState.IsValid)
            {
                return View(model);
            }

            var result = _userService.LoginUser(model.UserName, model.Password);
            if (result.UserId > 0)
            {
                HttpContext.Session.SetInt32("UserId", result.UserId);
                HttpContext.Session.SetString("UserName", model.UserName);
                return RedirectToAction("Index", "Chat");
            }

            ViewBag.Error = result.Message;
            return View(model);
        }

        [HttpGet]
        public IActionResult Signup()
        {
            return View(new RealTimeChatApp.Models.RegisterViewModel());
        }

        [HttpPost]
        public IActionResult Signup(RealTimeChatApp.Models.RegisterViewModel model)
        {
            if (!ModelState.IsValid)
            {
                return View(model);
            }

            var result = _userService.RegisterUser(model.UserName, model.Password);
            if (result.UserId > 0)
            {
                HttpContext.Session.SetInt32("UserId", result.UserId);
                HttpContext.Session.SetString("UserName", model.UserName);
                return RedirectToAction("Index", "Chat");
            }

            ViewBag.Error = result.Message;
            return View(model);
        }

        public IActionResult Logout()
        {
            int? userId = HttpContext.Session.GetInt32("UserId");
            if (userId.HasValue)
            {
                _userService.UpdateUserConnection(userId.Value, null, false);
            }
            HttpContext.Session.Clear();
            return RedirectToAction("Login");
        }
    }
}
