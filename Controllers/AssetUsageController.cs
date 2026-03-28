using InfraManager.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Microsoft.AspNetCore.Authorization;
using System.Security.Claims;

namespace InfraManager.Controllers
{
    [Authorize]
    public class AssetUsageController : Controller
    {
        private readonly ApplicationDbContext _context;

        public AssetUsageController(ApplicationDbContext context)
        {
            _context = context;
        }

        // TÍNH NĂNG 1: QUÉT CHECK-IN / CHECK-OUT
        public IActionResult ScanQR() => View();

        [HttpPost]
        public async Task<IActionResult> ProcessScan([FromBody] ScanRequest request)
        {
            if (string.IsNullOrEmpty(request.AssetCode))
            {
                return Json(new { success = false, message = "Mã QR không hợp lệ." });
            }

            var asset = await _context.Assets.FirstOrDefaultAsync(a => a.AssetCode == request.AssetCode);
            if (asset == null)
            {
                return Json(new { success = false, message = "Không tìm thấy thiết bị." });
            }

            if (asset.Status == AssetStatus.Hong || asset.Status == AssetStatus.BaoTri)
            {
                return Json(new { success = false, message = "Thiết bị đang bảo trì/hỏng, KHÔNG ĐƯỢC MƯỢN!" });
            }

            // Lấy ID người dùng thực tế đang đăng nhập
            int userId = int.Parse(User.FindFirst(ClaimTypes.NameIdentifier).Value);

            if (asset.Status == AssetStatus.SanSang)
            {
                // Mượn thiết bị
                asset.Status = AssetStatus.DangSuDung;
                
                // Track luân chuyển location mới nếu được cấp ở client (bài toán luân chuyển thiết bị)
                if(!string.IsNullOrEmpty(request.NewLocation)) {
                    asset.Location = request.NewLocation;
                }

                _context.AssetUsageHistories.Add(new AssetUsageHistory
                {
                    AssetId = asset.Id,
                    UserId = userId,
                    StartTime = DateTime.Now
                });
                await _context.SaveChangesAsync();
                return Json(new { success = true, action = "Check-in", message = $"Đã Check-in mượn thành công: {asset.Name}" });
            }
            else if (asset.Status == AssetStatus.DangSuDung)
            {
                // Trả thiết bị
                asset.Status = AssetStatus.SanSang;
                var lastUsage = await _context.AssetUsageHistories
                    .Where(u => u.AssetId == asset.Id && u.EndTime == null)
                    .OrderByDescending(u => u.StartTime)
                    .FirstOrDefaultAsync();

                if (lastUsage != null)
                {
                    lastUsage.EndTime = DateTime.Now;
                }
                
                if(!string.IsNullOrEmpty(request.NewLocation)) {
                    asset.Location = request.NewLocation;
                }

                await _context.SaveChangesAsync();
                return Json(new { success = true, action = "Check-out", message = $"Đã Check-out hoàn trả: {asset.Name} an toàn" });
            }

            return Json(new { success = false, message = "Trạng thái thiết bị không xác định." });
        }


        // TÍNH NĂNG 2: BÁO HỎNG QUA MÃ QR KÈM GHI CHÚ
        public IActionResult ReportDamage() => View();
        
        [HttpPost]
        public async Task<IActionResult> ProcessDamageReport([FromBody] DamageRequest request)
        {
            var asset = await _context.Assets.FirstOrDefaultAsync(a => a.AssetCode == request.AssetCode);
            if (asset == null) return Json(new { success = false, message = "Không tìm thấy máy!" });

            // Lưu lịch sử bảo trì
            int userId = int.Parse(User.FindFirst(ClaimTypes.NameIdentifier).Value);
            
            var req = new MaintenanceRequest {
                AssetId = asset.Id,
                UserId = userId,
                Description = string.IsNullOrEmpty(request.Description) ? "Người dùng báo lỗi (QR Scan)" : request.Description,
                ReportTime = DateTime.Now,
                Status = "Pending"
            };
            
            _context.MaintenanceRequests.Add(req);
            
            // Cập nhật trạng thái máy
            asset.Status = AssetStatus.Hong;
            
            await _context.SaveChangesAsync();
            return Json(new { success = true, message = $"Đã BÁO HỎNG: {asset.Name}. Kĩ thuật viên sẽ tiếp nhận." });
        }

        // Lớp DTO để nhận data từ Fetch
        public class ScanRequest
        {
            public string AssetCode { get; set; }
            public string NewLocation { get; set; }
        }

        public class DamageRequest
        {
            public string AssetCode { get; set; }
            public string Description { get; set; }
        }
    }
}
