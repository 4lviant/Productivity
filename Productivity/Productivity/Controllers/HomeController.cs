using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Logging;
using Productivity.Models;
using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using System.Reflection.PortableExecutable;
using System.Security.Claims;
using System.Text.Json.Serialization;
using System.Threading.Tasks;
using Productivity.OAuthification;
using System.IO;
using Productivity.Extensions.Hashing;
using Newtonsoft.Json.Linq;

namespace Productivity.Controllers
{
    public class HomeController : Controller
    {
        private readonly ILogger<HomeController> _logger;
        private readonly OAuth _auth;

        public HomeController(ILogger<HomeController> logger, OAuth OAuth)
        {
            _logger = logger;
            _auth = OAuth;
        }

        public IActionResult Index()
        {
            return View();
        }

        [HttpGet]
        public IActionResult Login(string returnUrl)
        {
            if (User.Identity.IsAuthenticated)
                return RedirectToAction(nameof(HomeController.Index), "Home");
                ViewBag.ReturnUrl = returnUrl;

            return View();
        }

        [HttpPost]
        [AllowAnonymous]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Login(Login login, string returnUrl)
        {
            ViewBag.IsAlertResponse = false;
            ViewBag.ActivityResponsMessage = null;
            ActivityResponsMessage responser = new ActivityResponsMessage();
            try
            {
                if (!string.IsNullOrEmpty(login.Username) && !string.IsNullOrEmpty(login.Password))
                {
                    JObject response = await _auth.UsersAuthentificationLogin(login.Username, Cryptography.Base64Encode(login.Password));
                    if (response["isSuccess"].Value<bool>())
                    {
                        JObject Userresponse = await _auth.GetUserAccountDetail(login.Username);
                        var claims = new List<Claim>
                                {
                                    new Claim(ClaimTypes.PrimarySid, $"{response["data"]["id"].Value<int>()}"),
                                    new Claim(ClaimTypes.Role, Userresponse["data"]["roleID"].Value<string>()),
                                    new Claim(ClaimTypes.Name,  response["data"]["fullName"].Value<string>()),
                                    new Claim(ClaimTypes.Authentication,  response["data"]["username"].Value<string>()),
                                    new Claim(ClaimTypes.Role,  $"{response["data"]["roleID"].Value<int>()}"),
                                    new Claim(ClaimTypes.GroupSid,  $"{response["data"]["providerID"].Value<int>()}"),
                                };

                        var identity = new ClaimsIdentity(claims, CookieAuthenticationDefaults.AuthenticationScheme);
                        var principal = new ClaimsPrincipal(identity);

                        var authProps = new AuthenticationProperties { IsPersistent = false };

                        if (!string.IsNullOrEmpty(returnUrl))
                            authProps.RedirectUri = returnUrl;

                        await HttpContext.SignInAsync(CookieAuthenticationDefaults.AuthenticationScheme, principal);
                        return RedirectToAction(nameof(DashboardController.Index), "Dashboard");

                    }
                    else
                    {
                        ViewBag.IsAlertResponse = true;
                        responser.Message = response["description"].Value<string>();
                        responser.Type = "error";
                        ViewBag.ActivityResponsMessage = responser;
                    }
                }

                return View();
            }
            catch (Exception ex)
            {
                ViewBag.IsAlertResponse = true;
                responser.Message = "An error occured when request to API:" + ex.Message;
                responser.RequestTime = DateTime.Now;
                responser.ResponseTime = DateTime.Now;
                responser.Type = "error";
                ViewBag.ActivityResponsMessage = responser;

                return View();
            }

        }


        [HttpGet]
        public async Task<IActionResult> Logout()
        {            
            await HttpContext.SignOutAsync(CookieAuthenticationDefaults.AuthenticationScheme);
            return RedirectToAction("Login", "Home");
        }
    }
}
