using InfraManager.Models;
using Microsoft.AspNetCore.Mvc;
using System.Diagnostics;
using Microsoft.EntityFrameworkCore;
using ClosedXML.Excel;
using System.IO;

using Microsoft.AspNetCore.Authorization;

namespace InfraManager.Controllers
{
    [Authorize] // Bắt buộc đăng nhập mới được xem Dashboard/Thu thập data
    public class HomeController : Controller
    {
        private readonly ApplicationDbContext _context;

        public HomeController(ApplicationDbContext context)
        {
            _context = context;
        }

        public async Task<IActionResult> Index()
        {
            var totalObj = await _context.Assets.CountAsync();
            var inUseObj = await _context.Assets.CountAsync(a => a.Status == AssetStatus.DangSuDung);
            var brokenObj = await _context.Assets.CountAsync(a => a.Status == AssetStatus.Hong);

            ViewBag.TotalCount = totalObj;
            ViewBag.InUseCount = inUseObj;
            ViewBag.BrokenCount = brokenObj;

            return View();
        }

        public async Task<IActionResult> ExportExcel()
        {
            var assets = await _context.Assets.ToListAsync();

            using (var workbook = new XLWorkbook())
            {
                var worksheet = workbook.Worksheets.Add("Assets");
                worksheet.Cell(1, 1).Value = "ID";
                worksheet.Cell(1, 2).Value = "Asset Code";
                worksheet.Cell(1, 3).Value = "Name";
                worksheet.Cell(1, 4).Value = "Category";
                worksheet.Cell(1, 5).Value = "Status";

                int row = 2;
                foreach (var asset in assets)
                {
                    worksheet.Cell(row, 1).Value = asset.Id;
                    worksheet.Cell(row, 2).Value = asset.AssetCode;
                    worksheet.Cell(row, 3).Value = asset.Name;
                    worksheet.Cell(row, 4).Value = asset.Category;
                    worksheet.Cell(row, 5).Value = asset.Status.ToString();
                    row++;
                }

                using (var stream = new MemoryStream())
                {
                    workbook.SaveAs(stream);
                    var content = stream.ToArray();
                    return File(content, "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet", "Assets_Report.xlsx");
                }
            }
        }

        [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
        public IActionResult Error()
        {
            return View();
        }
    }
}
