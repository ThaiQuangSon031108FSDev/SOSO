using System.ComponentModel.DataAnnotations;

namespace InfraManager.Models
{
    public enum Role
    {
        Admin,
        NhanVien
    }

    public class AppUser
    {
        [Key]
        public int Id { get; set; }
        
        [Required]
        [StringLength(50)]
        public string Username { get; set; }
        
        [Required]
        public string PasswordHash { get; set; }
        
        [Required]
        public Role Role { get; set; }
        
        // Navigation properties
        public ICollection<AssetUsageHistory> UsageHistories { get; set; }
        public ICollection<MaintenanceRequest> MaintenanceRequests { get; set; }
    }
}
