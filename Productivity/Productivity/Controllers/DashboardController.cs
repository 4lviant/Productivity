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
    public class DashboardController : Controller
    {
        private readonly ILogger<DashboardController> _logger;

        public DashboardController(ILogger<DashboardController> logger)
        {
            _logger = logger;
        }

        [HttpGet]
        [Authorize]
        public IActionResult Index()
        {
            ViewBag.IsAlertResponse = true;

            var responser = new ActivityResponsMessage()
            {
                Message = $"Hi {User.Identity.Name}, Welcome to Web Productivity!",
                RequestTime = DateTime.Now,
                ResponseTime = DateTime.Now,
                Type = "success"
            };

            ViewBag.ActivityResponsMessage = responser;
            return View();
        }
       
    }
}
