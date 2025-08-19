using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Logging;
using Productivity.Models;
using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using Productivity.Extensions.Hashing;
using Productivity.Services;
using System.Linq;
using System.Security.Claims;

namespace Monitoring.Controllers
{
    public class MonitoringController : Controller
    {
        private readonly ILogger<MonitoringController> _logger;
        private readonly Service _service;


        public MonitoringController(ILogger<MonitoringController> logger,Service service)
        {
            _logger = logger;
            _service = service;
        }

        [HttpGet]
        [Authorize]
        public async Task<IActionResult> Index(string typeKey, string valueKey, MonitoringSearch search)
        {
            string Name = null;
            var role = User.FindFirst(ClaimTypes.Role).Value;
            if (role == "2")
            {
                Name = User.Identity.Name;
            }
            ViewBag.Monitoring = await _service.GetMonitoring(search.EmployeeName, search.PolicyInfo, search.Hospital, search.StartDate, search.EndDate, Name);

            if (!string.IsNullOrEmpty(valueKey))
            {
                ViewBag.IsAlertResponse = true;

                var responser = new ActivityResponsMessage()
                {
                    Message = Cryptography.Base64Decode(valueKey),
                    RequestTime = DateTime.Now,
                    ResponseTime = DateTime.Now,
                    Type = Cryptography.Base64Decode(typeKey)
                };

                ViewBag.ActivityResponsMessage = responser;
            }
            return View(search);
        }

        [HttpGet]
        public async Task<IActionResult> Create()
        {
            return View();
        }

        [HttpPost]
        public async Task<IActionResult> Create(MonitoringViewModel model)
        {
            if (ModelState.IsValid)
            {
                bool isSuccess =  await _service.MonitoringInsert(model);
                if(isSuccess)
                {
                    return RedirectToAction(nameof(Index), new { typeKey = Cryptography.Base64Encode("success"), valueKey = Cryptography.Base64Encode("The Data has been Inserted successfully!") });
                }
                else
                {
                    ViewBag.IsAlertResponse = true;
                    var responser = new ActivityResponsMessage()
                    {
                        Message = "Failed to Insert Data",
                        RequestTime = DateTime.Now,
                        ResponseTime = DateTime.Now,
                        Type = "error"
                    };
                    ViewBag.ActivityResponsMessage = responser;
                    ViewBag.Category = await _service.GetCategory();
                    return View(model);
                }
            }
            else
            {
                ViewBag.IsAlertResponse = true;
                var responser = new ActivityResponsMessage()
                {
                    Message = "please fill the required fields",
                    RequestTime = DateTime.Now,
                    ResponseTime = DateTime.Now,
                    Type = "error"
                };
                ViewBag.ActivityResponsMessage = responser;
                ViewBag.Category = await _service.GetCategory();
                return View(model);
            }
        }

        [HttpGet]
        public async Task<IActionResult> Edit(int Id)
        {
            ViewBag.Category = await _service.GetCategory();
            var Monitoring = await _service.GetMonitoring(Id);
            return View(Monitoring);
        }

        [HttpPost]
        public async Task<IActionResult> Edit(MonitoringViewModel model)
        {
            if (ModelState.IsValid)
            {
                bool isSuccess = await _service.MonitoringUpdate(model);
                if (isSuccess)
                {
                    return RedirectToAction(nameof(Index), new { typeKey = Cryptography.Base64Encode("success"), valueKey = Cryptography.Base64Encode("The Data has been Updated successfully!") });
                }
                else
                {
                    ViewBag.IsAlertResponse = true;
                    var responser = new ActivityResponsMessage()
                    {
                        Message = "Failed to update Data",
                        RequestTime = DateTime.Now,
                        ResponseTime = DateTime.Now,
                        Type = "error"
                    };
                    ViewBag.ActivityResponsMessage = responser;
                    ViewBag.Category = await _service.GetCategory();
                    return View(model);
                }
            }
            else
            {
                ViewBag.IsAlertResponse = true;
                var responser = new ActivityResponsMessage()
                {
                    Message = "please fill the required fields",
                    RequestTime = DateTime.Now,
                    ResponseTime = DateTime.Now,
                    Type = "error"
                };
                ViewBag.ActivityResponsMessage = responser;
                ViewBag.Category = await _service.GetCategory();
                return View(model);
            }
        }

        [HttpGet]
        public async Task<IActionResult> Detail(int Id)
        {
            var Monitoring = await _service.GetMonitoring(Id);
            return View(Monitoring);
        }

        public async Task<IActionResult> Delete(int Id)
        {
            bool isSuccess = await _service.DeleteMonitoring(Id);
            if (isSuccess)
            {
                return RedirectToAction(nameof(Index), new {typeKey= Cryptography.Base64Encode("success"), valueKey = Cryptography.Base64Encode("Data has been deleted") });
            }
            else
            {;
                return RedirectToAction(nameof(Index), new { typeKey = Cryptography.Base64Encode("error"), valueKey = Cryptography.Base64Encode("failed delete data") });
            }
            
        }

        [HttpGet]
        public async Task<JsonResult> SearchbyCaseId(int CaseId)
        {
            try
            {
                var result = await _service.MonitoringSearchbyCases(CaseId);
                return Json(result);
            }
            catch (Exception ex)
            {
                Console.WriteLine(ex.Message);

            }
            return Json(null);
        }

    }
}
