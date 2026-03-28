using System.ComponentModel.DataAnnotations;

namespace InfraManager.Models
{
    public enum AssetStatus
    {
        DangSuDung,
        Hong,
        BaoTri,
        SanSang
    }

    public class Asset
    {
        [Key]
        public int Id { get; set; }
        
        [Required]
        [StringLength(50)]
        public string AssetCode { get; set; }
        
        [Required]
        [StringLength(200)]
        public string Name { get; set; }
        
        [Required]
        [StringLength(100)]
        public string Category { get; set; }
        
        [Required]
        [StringLength(200)]
        public string Location { get; set; }
        
        [Required]
        public AssetStatus Status { get; set; }

        public ICollection<AssetUsageHistory> UsageHistories { get; set; }
        public ICollection<MaintenanceRequest> MaintenanceRequests { get; set; }
    }
}
