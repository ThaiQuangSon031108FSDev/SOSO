using InfraManager.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using QRCoder;
using Microsoft.AspNetCore.Authorization;

namespace InfraManager.Controllers
{
    [Authorize(Roles = "Admin")] // Chỉ tài khoản có Role = Admin mới được gọi các hàm mượn trả/xóa này
    public class AssetController : Controller
    {
        private readonly ApplicationDbContext _context;

        public AssetController(ApplicationDbContext context)
        {
            _context = context;
        }

        public async Task<IActionResult> Index(string searchString, AssetStatus? statusFilter)
        {
            var assets = from a in _context.Assets select a;

            if (!String.IsNullOrEmpty(searchString))
            {
                assets = assets.Where(s => s.Name.Contains(searchString) || s.AssetCode.Contains(searchString));
            }
            if (statusFilter != null)
            {
                assets = assets.Where(a => a.Status == statusFilter);
            }

            return View(await assets.ToListAsync());
        }

        public IActionResult Create() => View();

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create([Bind("Name,Category,Location")] Asset asset)
        {
            ModelState.Remove("AssetCode");
            ModelState.Remove("Status");
            ModelState.Remove("UsageHistories");
            ModelState.Remove("MaintenanceRequests");

            if (ModelState.IsValid)
            {
                int count = await _context.Assets.CountAsync();
                asset.AssetCode = $"FPT-DN-{(count + 1).ToString("D3")}";
                asset.Status = AssetStatus.SanSang;

                _context.Add(asset);
                await _context.SaveChangesAsync();
                return RedirectToAction(nameof(Detail), new { id = asset.Id });
            }
            return View(asset);
        }

        public async Task<IActionResult> Edit(int? id)
        {
            if (id == null) return NotFound();
            var asset = await _context.Assets.FindAsync(id);
            if (asset == null) return NotFound();
            return View(asset);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, [Bind("Id,AssetCode,Name,Category,Location,Status")] Asset asset)
        {
            if (id != asset.Id) return NotFound();
            
            ModelState.Remove("UsageHistories");
            ModelState.Remove("MaintenanceRequests");

            if (ModelState.IsValid)
            {
                try
                {
                    _context.Update(asset);
                    await _context.SaveChangesAsync();
                }
                catch (DbUpdateConcurrencyException)
                {
                    if (!AssetExists(asset.Id)) return NotFound();
                    else throw;
                }
                return RedirectToAction(nameof(Index));
            }
            return View(asset);
        }

        public async Task<IActionResult> Delete(int? id)
        {
            if (id == null) return NotFound();
            var asset = await _context.Assets.FirstOrDefaultAsync(m => m.Id == id);
            if (asset == null) return NotFound();
            return View(asset);
        }

        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var asset = await _context.Assets.FindAsync(id);
            if (asset != null)
            {
                _context.Assets.Remove(asset);
                await _context.SaveChangesAsync();
            }
            return RedirectToAction(nameof(Index));
        }

        public async Task<IActionResult> Detail(int? id)
        {
            if (id == null) return NotFound();

            var asset = await _context.Assets.FirstOrDefaultAsync(m => m.Id == id);
            if (asset == null) return NotFound();

            using (QRCodeGenerator qrGenerator = new QRCodeGenerator())
            {
                QRCodeData qrCodeData = qrGenerator.CreateQrCode(asset.AssetCode, QRCodeGenerator.ECCLevel.Q);
                using (Base64QRCode qrCode = new Base64QRCode(qrCodeData))
                {
                    string qrCodeImageAsBase64 = qrCode.GetGraphic(20);
                    ViewBag.QRCode = $"data:image/png;base64,{qrCodeImageAsBase64}";
                }
            }

            return View(asset);
        }

        private bool AssetExists(int id)
        {
            return _context.Assets.Any(e => e.Id == id);
        }
    }
}
