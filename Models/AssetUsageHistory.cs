using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace InfraManager.Models
{
    public class AssetUsageHistory
    {
        [Key]
        public int Id { get; set; }
        
        [Required]
        public int AssetId { get; set; }
        
        [Required]
        public int UserId { get; set; }
        
        [Required]
        public DateTime StartTime { get; set; }
        
        public DateTime? EndTime { get; set; }
        
        [ForeignKey("AssetId")]
        public Asset Asset { get; set; }
        
        [ForeignKey("UserId")]
        public AppUser User { get; set; }
    }
}
