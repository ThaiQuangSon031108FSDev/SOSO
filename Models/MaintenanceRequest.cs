using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace InfraManager.Models
{
    public class MaintenanceRequest
    {
        [Key]
        public int Id { get; set; }
        
        [Required]
        public int AssetId { get; set; }
        
        [Required]
        public int UserId { get; set; }
        
        [Required]
        [StringLength(500)]
        public string Description { get; set; }
        
        [Required]
        public DateTime ReportTime { get; set; }
        
        [Required]
        [StringLength(50)]
        public string Status { get; set; } // Pending, Processing, Done
        
        [ForeignKey("AssetId")]
        public Asset Asset { get; set; }
        
        [ForeignKey("UserId")]
        public AppUser User { get; set; }
    }
}
