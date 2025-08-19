using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Logging;
using Productivity.Models;
using System;
using System.Threading.Tasks;
using Productivity.Extensions.Hashing;
using Productivity.Services;
using System.Linq;
using System.Collections.Generic;
using System.Security.Claims;

namespace Productivity.Controllers
{
    public class ProductivityController : Controller
    {
        private readonly ILogger<ProductivityController> _logger;
        private readonly Service _service;


        public ProductivityController(ILogger<ProductivityController> logger,Service service)
        {
            _logger = logger;
            _service = service;
        }

        [HttpGet]
        [Authorize]
        public async Task<IActionResult> Index(string typeKey, string valueKey, Search search)
        {
            string Name = null;            
            var role = User.FindFirst(ClaimTypes.Role).Value;
            if(role == "2")
            {
                Name = User.Identity.Name;
            }
            ViewBag.Category = await _service.GetCategory();
            ViewBag.Productivity = await _service.GetProductivity(search.PartisipantName, search.IdCategory, search.Hospital, search.StartDate, search.EndDate, Name);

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
            ViewBag.Category = await _service.GetCategory();
            ViewBag.Provider = await _service.GetProvider();
            return View();
        }

        [HttpPost]
        public async Task<IActionResult> Create(ProductivityViewModel model)
        {
            if (ModelState.IsValid)
            {
                bool isSuccess = await _service.ProductivityInsert(model);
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
                    ViewBag.Provider = await _service.GetProvider();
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
            ViewBag.Provider = await _service.GetProvider();
            var Productivity = await _service.GetProductivity(Id);
            return View(Productivity);
        }

        [HttpPost]
        public async Task<IActionResult> Edit(ProductivityViewModel model)
        {
            if (ModelState.IsValid)
            {
                bool isSuccess = await _service.ProductivityUpdate(model);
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
            ViewBag.Category = await _service.GetCategory();
            var Productivity = await _service.GetProductivity(Id);
            return View(Productivity);
        }

        public async Task<IActionResult> Delete(int Id)
        {
            bool isSuccess = await _service.DeleteProductivity(Id);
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
        public async Task<JsonResult> SearchbyCardNo(string CardNo)
        {
            try
            {
                var result = await _service.productivitySearchbyCardNo(CardNo);
                return Json(result);
            }
            catch(Exception ex)
            {
                Console.WriteLine(ex.Message);

            }            
            return Json(null);           
        }

       

    }
}
