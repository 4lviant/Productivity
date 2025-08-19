using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Logging;
using Productivity.Models;
using System;
using System.Threading.Tasks;
using Productivity.Extensions.Hashing;
using Productivity.Services;
using System.Linq;
using OfficeOpenXml;
using OfficeOpenXml.Style;
using System.Drawing;
using System.IO;
using OfficeOpenXml.Drawing;
using Microsoft.AspNetCore.Hosting;
using System.Collections.Generic;
using Microsoft.Extensions.Configuration;
using System.Security.Claims;

namespace Productivity.Controllers
{
    public class ReportingController : Controller
    {
        private readonly ILogger<ReportingController> _logger;
        private readonly Service _service;
        private readonly IWebHostEnvironment _env;
        private IConfiguration Configuration;


        public ReportingController(ILogger<ReportingController> logger,Service service, IWebHostEnvironment env, IConfiguration configuration)
        {
            _logger = logger;
            _service = service;
            _env = env;
            Configuration = configuration;
        }


        [HttpGet]
        [Authorize]
        public async Task<IActionResult> Index()
        {
            var role = User.FindFirst(ClaimTypes.Role).Value;
            ViewBag.RoleID = role;
            if(role == "1")
            {
                ViewBag.UsersOps = await _service.GetUsersOps();
            }
            return View();
        }

        [HttpGet]
        public async Task<IActionResult> Download(ReportSearch report)
        {
            string Name = null;
            var role = User.FindFirst(ClaimTypes.Role).Value;
            if (role == "1")
            {
                Name = report.Username;
                if (report.Month == 0 || report.Year == 0 || string.IsNullOrEmpty(report.Username))
                {
                    ViewBag.IsAlertResponse = true;
                    var responser = new ActivityResponsMessage()
                    {
                        Message = "please select user Month Year for Report",
                        RequestTime = DateTime.Now,
                        ResponseTime = DateTime.Now,
                        Type = "error"
                    };
                    ViewBag.ActivityResponsMessage = responser;
                    ViewBag.Category = await _service.GetCategory();
                    return View(report);
                }
            }
            else
            {
                Name = User.Identity.Name;
                if (report.Month == 0 || report.Year == 0)
                {
                    ViewBag.IsAlertResponse = true;
                    var responser = new ActivityResponsMessage()
                    {
                        Message = "please select Month Year for Report",
                        RequestTime = DateTime.Now,
                        ResponseTime = DateTime.Now,
                        Type = "error"
                    };
                    ViewBag.ActivityResponsMessage = responser;
                    ViewBag.Category = await _service.GetCategory();
                    return View(report);
                }
            }

            ExcelPackage.LicenseContext = LicenseContext.NonCommercial;
            var imagePath = Path.Combine(_env.WebRootPath, "img", "logo", "syntech-logo.png");

            using (var package = new ExcelPackage())
            {
                #region Category
                List<Category> category = await _service.GetCategory();
                List<ProductivityViewModel> productivities = new List<ProductivityViewModel>();
                foreach (var item in category)
                {
                    var ws = package.Workbook.Worksheets.Add(item.name);
                    // Add image if exists
                    if (System.IO.File.Exists(imagePath))
                    {
                        var picture = ws.Drawings.AddPicture("Logo", new FileInfo(imagePath));
                        picture.SetPosition(0, 0, 0, 0);
                        picture.SetSize(30);
                    }

                    // Set title
                    ws.Cells["A1"].Value = item.name + "\n" + new DateTime(report.Year, report.Month, 1).ToString("MMMM yyyy", new System.Globalization.CultureInfo("id-ID"));
                    ws.Cells["A1"].Style.WrapText = true;
                    ws.Cells["A1:N4"].Merge = true;
                    ws.Cells["A1:N4"].Style.Font.Bold = true;
                    ws.Cells["A1:N4"].Style.Font.Size = 14;
                    ws.Cells["A1:N4"].Style.HorizontalAlignment = ExcelHorizontalAlignment.Center;
                    ws.Cells["A1:N4"].Style.VerticalAlignment = ExcelVerticalAlignment.Center;

                    // Set headers
                    ws.Cells["A5"].Value = "TANGGAL PRODUCTIVITY";
                    ws.Cells["B5"].Value = "NO.";
                    ws.Cells["C5"].Value = "ASURANSI";
                    ws.Cells["D5"].Value = "CARD NO.";
                    ws.Cells["E5"].Value = "NAMA PESERTA";
                    ws.Cells["F5"].Value = "HOSPITAL";
                    ws.Cells["G5"].Value = "ADMISSION DATE";
                    ws.Cells["G6"].Value = "DD/MM/YY";
                    ws.Cells["H6"].Value = "TIME";
                    ws.Cells["I5"].Value = "Medical information received\n(Doc.lengkap)";
                    ws.Cells["I5"].Style.WrapText = true;
                    ws.Cells["I6"].Value = "DD/MM/YY";
                    ws.Cells["J6"].Value = "TIME";
                    ws.Cells["K5"].Value = "LOG / JSPT ISSUE";
                    ws.Cells["K6"].Value = "DD/MM/YY";
                    ws.Cells["L6"].Value = "TIME";
                    ws.Cells["M5"].Value = "Issue Letter of Guarantee after receiving a medical information hospital (30 minutes)";
                    ws.Cells["N5"].Value = "SLA";

                    //// Merge headers
                    ws.Cells["A5:A6"].Merge = true;
                    ws.Cells["B5:B6"].Merge = true;
                    ws.Cells["C5:C6"].Merge = true;
                    ws.Cells["D5:D6"].Merge = true;
                    ws.Cells["E5:E6"].Merge = true;
                    ws.Cells["F5:F6"].Merge = true;
                    ws.Cells["G5:H5"].Merge = true;
                    ws.Cells["I5:J5"].Merge = true;
                    ws.Cells["K5:L5"].Merge = true;
                    ws.Cells["M5:M6"].Merge = true;
                    ws.Cells["N5:N6"].Merge = true;

                    // Style header
                    using (var range = ws.Cells["A5:N6"])
                    {
                        range.Style.Font.Bold = true;
                        range.Style.Fill.PatternType = ExcelFillStyle.Solid;
                        range.Style.Fill.BackgroundColor.SetColor(Color.Gray);
                        range.Style.Font.Color.SetColor(Color.White);
                        range.Style.HorizontalAlignment = ExcelHorizontalAlignment.Center;
                        range.Style.VerticalAlignment = ExcelVerticalAlignment.Center;
                        range.Style.Border.Top.Style = ExcelBorderStyle.Thin;
                        range.Style.Border.Bottom.Style = ExcelBorderStyle.Thin;
                        range.Style.Border.Left.Style = ExcelBorderStyle.Thin;
                        range.Style.Border.Right.Style = ExcelBorderStyle.Thin;
                    }

                    // Fill sample dates
                    
                    productivities = await _service.ProductivityReport(item.id, report.Month, report.Year, Name);

                    int CellCounter = 0;
                    int counter = 1;

                    foreach (var prod in productivities.OrderBy(x => x.CreatedDate))
                    {
                        int cell = CellCounter++;
                        ws.Cells[cell + 7, 1].Value = Convert.ToDateTime(prod.CreatedDate).ToString("d MMMM yyyy", new System.Globalization.CultureInfo("id-ID"));
                        ws.Cells[cell + 7, 2].Value = counter++;
                        ws.Cells[cell + 7, 3].Value = prod.Asurance;
                        ws.Cells[cell + 7, 4].Value = prod.CardNo;
                        ws.Cells[cell + 7, 5].Value = prod.Name;
                        ws.Cells[cell + 7, 6].Value = prod.Hospital;
                        ws.Cells[cell + 7, 7].Value = Convert.ToDateTime(prod.AdmissionDate).ToString("dd/MM/yy");
                        ws.Cells[cell + 7, 8].Value = Convert.ToDateTime(prod.AdmissionDate).ToString("HH:mm");
                        ws.Cells[cell + 7, 9].Value = Convert.ToDateTime(prod.MedicalInformationReceivedDate).ToString("dd/MM/yy");
                        ws.Cells[cell + 7, 10].Value = Convert.ToDateTime(prod.MedicalInformationReceivedDate).ToString("HH:mm");
                        ws.Cells[cell + 7, 11].Value = Convert.ToDateTime(prod.IssueDate).ToString("dd/MM/yy");
                        ws.Cells[cell + 7, 12].Value = Convert.ToDateTime(prod.IssueDate).ToString("HH:mm");
                        ws.Cells[cell + 7, 13].Value = prod.IssueRangeTime;
                        ws.Cells[cell + 7, 14].Value = prod.SLA;
                    }

                    ws.Cells[ws.Dimension.Address].AutoFitColumns();
                    var all = ws.Cells[ws.Dimension.Address];
                    all.Style.Border.Top.Style = ExcelBorderStyle.Thin;
                    all.Style.Border.Bottom.Style = ExcelBorderStyle.Thin;
                    all.Style.Border.Left.Style = ExcelBorderStyle.Thin;
                    all.Style.Border.Right.Style = ExcelBorderStyle.Thin;

                    #region TANDA TANGAN
                    CellCounter = CellCounter + 1;
                    ws.Cells[CellCounter + 7, 1].Value = "DISETUJUI & DIKETAHUI";
                    ws.Cells[CellCounter + 7, 1, CellCounter + 7, 14].Merge = true;
                    ws.Cells[CellCounter + 7, 1, CellCounter + 7, 14].Style.HorizontalAlignment = ExcelHorizontalAlignment.Center;
                    ws.Cells[CellCounter + 7, 1, CellCounter + 7, 14].Style.VerticalAlignment = ExcelVerticalAlignment.Center;
                    ws.Cells[CellCounter + 7, 1, CellCounter + 7, 14].Style.Border.BorderAround(ExcelBorderStyle.Thin);
                    ws.Cells[CellCounter + 7, 1, CellCounter + 7, 14].Style.Font.Bold = true;



                    CellCounter = CellCounter + 1;
                    ws.Cells[CellCounter + 7, 1].Value = "NAMA";
                    ws.Cells[CellCounter + 7, 1, CellCounter + 7, 6].Merge = true;

                    ws.Cells[CellCounter + 1 + 7, 1].Value = "PEKERJA";
                    ws.Cells[CellCounter + 2 + 7, 1].Value = "ATASAN 1";
                    ws.Cells[CellCounter + 3 + 7, 1].Value = "ATASAN 2";

                    ws.Cells[CellCounter + 1 + 7, 3].Value = Name;
                    ws.Cells[CellCounter + 2 + 7, 3].Value = Configuration["Report:Atasan1"];
                    ws.Cells[CellCounter + 3 + 7, 3].Value = Configuration["Report:Atasan2"];

                    ws.Cells[CellCounter + 1 + 7, 3, CellCounter + 1 + 7, 6].Merge = true;
                    ws.Cells[CellCounter + 2 + 7, 3, CellCounter + 2 + 7, 6].Merge = true;
                    ws.Cells[CellCounter + 3 + 7, 3, CellCounter + 3 + 7, 6].Merge = true;

                    ws.Cells[CellCounter + 7, 7].Value = "TANDA TANGAN";
                    ws.Cells[CellCounter + 7, 7, CellCounter + 7, 8].Merge = true;
                    ws.Cells[CellCounter + 1 + 7, 7, CellCounter + 1 + 7, 8].Merge = true;
                    ws.Cells[CellCounter + 2 + 7, 7, CellCounter + 2 + 7, 8].Merge = true;
                    ws.Cells[CellCounter + 3 + 7, 7, CellCounter + 3 + 7, 8].Merge = true;

                    ws.Cells[CellCounter + 7, 9].Value = "TANGGAL";
                    ws.Cells[CellCounter + 7, 9, CellCounter + 7, 14].Merge = true;
                    ws.Cells[CellCounter + 1 + 7, 9, CellCounter + 1 + 7, 14].Merge = true;
                    ws.Cells[CellCounter + 2 + 7, 9, CellCounter + 2 + 7, 14].Merge = true;
                    ws.Cells[CellCounter + 3 + 7, 9, CellCounter + 3 + 7, 14].Merge = true;

                    using (var range = ws.Cells[CellCounter + 7, 1, CellCounter + 7, 14])
                    {
                        range.Style.Font.Bold = true;
                        range.Style.Fill.PatternType = ExcelFillStyle.Solid;
                        range.Style.Fill.BackgroundColor.SetColor(Color.Black);
                        range.Style.Font.Color.SetColor(Color.White);
                        range.Style.HorizontalAlignment = ExcelHorizontalAlignment.Center;
                        range.Style.VerticalAlignment = ExcelVerticalAlignment.Center;
                        range.Style.Border.Top.Style = ExcelBorderStyle.Thin;
                        range.Style.Border.Bottom.Style = ExcelBorderStyle.Thin;
                        range.Style.Border.Left.Style = ExcelBorderStyle.Thin;
                        range.Style.Border.Right.Style = ExcelBorderStyle.Thin;
                    }

                    using (var range = ws.Cells[CellCounter + 1 + 7, 1, CellCounter + 3 + 7, 14])
                    {
                        range.Style.Border.Top.Style = ExcelBorderStyle.Thin;
                        range.Style.Border.Bottom.Style = ExcelBorderStyle.Thin;
                        range.Style.Border.Left.Style = ExcelBorderStyle.Thin;
                        range.Style.Border.Right.Style = ExcelBorderStyle.Thin;
                    }
                    #endregion
                }

                #endregion

                #region summery

                var wsSumm = package.Workbook.Worksheets.Add("SUMMARY");
                // Add image if exists
                if (System.IO.File.Exists(imagePath))
                {
                    var picture = wsSumm.Drawings.AddPicture("Logo", new FileInfo(imagePath));
                    picture.SetPosition(0, 0, 0, 0);
                    picture.SetSize(30);
                }

                // Set title
                var day = DateTime.DaysInMonth(report.Year, report.Month);
                wsSumm.Cells["A1"].Value = "PRODUCTIVITY" + "\n" + new DateTime(report.Year, report.Month, 1).ToString("MMMM yyyy", new System.Globalization.CultureInfo("id-ID"));
                wsSumm.Cells["A1"].Style.WrapText = true;
                wsSumm.Cells[1,1, 4, day + 3].Merge = true;
                wsSumm.Cells["A1:N4"].Style.Font.Bold = true;
                wsSumm.Cells["A1:N4"].Style.Font.Size = 14;
                wsSumm.Cells["A1:N4"].Style.HorizontalAlignment = ExcelHorizontalAlignment.Center;
                wsSumm.Cells["A1:N4"].Style.VerticalAlignment = ExcelVerticalAlignment.Center;

                // headers
                wsSumm.Cells["A5"].Value = "BULAN";
                wsSumm.Cells["B5"].Value = "NAMA";
                wsSumm.Cells["C5"].Value = "TANGGAL";
                wsSumm.Cells[5,3,5,day+3].Merge =true;
                wsSumm.Cells[5, 1, 5, 3].Style.HorizontalAlignment = ExcelHorizontalAlignment.Center;
                wsSumm.Cells[5, 1, 5, 3].Style.VerticalAlignment = ExcelVerticalAlignment.Center;
                wsSumm.Cells[5, 1, 5, 3].Style.Font.Bold = true;
                
                // Row 3:Month and Day numbers
                wsSumm.Cells["A6"].Value = report.Month;
                wsSumm.Cells["A6"].Style.HorizontalAlignment = ExcelHorizontalAlignment.Center;
                wsSumm.Cells["A6"].Style.VerticalAlignment = ExcelVerticalAlignment.Center;
                wsSumm.Cells[6, 1, 6+ category.Count(), 1].Merge = true;
                wsSumm.Cells["B6"].Value = Name;

                for (int i = 1; i <= day; i++)
                {
                    wsSumm.Cells[6, i + 2].Value = i;
                    wsSumm.Cells[6, i + 2].Style.HorizontalAlignment = ExcelHorizontalAlignment.Center;
                    wsSumm.Cells[6, i + 2].Style.Font.Bold = true;
                }
                wsSumm.Cells[6, day+3].Value = "TOTAL";
                wsSumm.Cells[6, 2, 6, day + 3].Style.Fill.PatternType = ExcelFillStyle.Solid;
                wsSumm.Cells[6,2,6, day + 3].Style.Fill.BackgroundColor.SetColor(Color.Gray);
                wsSumm.Cells[6,2,6, day + 3].Style.Font.Color.SetColor(Color.White);

                // Summary per Category
                int startRow = 6;
                int Ccount = 0;
                foreach (var item in category)
                {
                    Ccount++;
                    wsSumm.Cells[startRow + Ccount, 2].Value = item.name;
                }

                wsSumm.Cells[startRow + Ccount + 1, 1].Value = "TOTAL";
                wsSumm.Cells[startRow + Ccount + 1,1, startRow + Ccount + 1,2].Merge = true;
                wsSumm.Cells[startRow + Ccount + 1, 1].Style.HorizontalAlignment = ExcelHorizontalAlignment.Center;
                wsSumm.Cells[startRow + Ccount + 1, 1].Style.VerticalAlignment = ExcelVerticalAlignment.Center;

                int CatCount = 6;
                int TotalAll = 0;
                foreach (var itemcat in category)
                {
                    CatCount++;
                    int totalCategory = 0;
                    for (int i = 1; i <= day; i++)
                    {
                        var product = await _service.ProductivityReport(itemcat.id, report.Month, report.Year, Name);
                        int SumCount = product.Where(x => Convert.ToDateTime(x.CreatedDate).ToString("yyyy-MM-dd") == new DateTime(report.Year, report.Month, i).ToString("yyyy-MM-dd")).Count();                        
                        totalCategory = totalCategory + SumCount;
                        wsSumm.Cells[CatCount, i + 2].Value = SumCount;
                        wsSumm.Cells[CatCount, i + 2].Style.HorizontalAlignment = ExcelHorizontalAlignment.Center;
                    }
                    wsSumm.Cells[CatCount, day + 3].Value = totalCategory;
                    wsSumm.Cells[CatCount, day + 3].Style.HorizontalAlignment = ExcelHorizontalAlignment.Center;
                    TotalAll = TotalAll + totalCategory;
                }

                //// Total per date
                int startcal = 13;                
                for (int i = 1; i <= day; i++)
                {
                    int countday = 0;
                    foreach (var items in category)
                    {
                        var product = await _service.ProductivityReport(items.id, report.Month, report.Year, Name);
                        int SumCount = product.Where(x => Convert.ToDateTime(x.CreatedDate).ToString("yyyy-MM-dd") == new DateTime(report.Year, report.Month, i).ToString("yyyy-MM-dd")).Count();
                        if (SumCount > 0)
                        {
                            countday = countday + SumCount;                      
                        }
                        wsSumm.Cells[startcal, i + 2].Value = countday;
                    }
                   
                }
                wsSumm.Cells[startcal, day + 3].Value = TotalAll;
                wsSumm.Cells[13, 3 ,13, day + 3].Style.HorizontalAlignment = ExcelHorizontalAlignment.Center;
                wsSumm.Cells[13, 3, 13, day + 3].Style.Fill.PatternType = ExcelFillStyle.Solid;
                wsSumm.Cells[13, 3, 13, day + 3].Style.Fill.BackgroundColor.SetColor(Color.Yellow);
                wsSumm.Cells[13, 3, 13, day + 3].Style.Font.Color.SetColor(Color.Black);


                //// Auto column width
                wsSumm.Cells[wsSumm.Dimension.Address].AutoFitColumns();

                //// Borders
                wsSumm.Cells[5, 1, startRow + Ccount + 1, day + 3].Style.Border.Left.Style = ExcelBorderStyle.Thin;
                wsSumm.Cells[5, 1, startRow + Ccount + 1, day + 3].Style.Border.Right.Style = ExcelBorderStyle.Thin;
                wsSumm.Cells[5, 1, startRow + Ccount + 1, day + 3].Style.Border.Top.Style = ExcelBorderStyle.Thin;
                wsSumm.Cells[5, 1, startRow + Ccount + 1, day + 3].Style.Border.Bottom.Style = ExcelBorderStyle.Thin;

                #endregion

                var stream = new MemoryStream();
                package.SaveAs(stream);
                stream.Position = 0;
                string datename = new DateTime(report.Year, report.Month, 1).ToString("MMMM yyyy", new System.Globalization.CultureInfo("id-ID"));
                string fileName = $"Report Productivity {datename} - {Name}.xlsx";
                string contentType = "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet";
                return File(stream, contentType, fileName);
            }
        }


    }
}
