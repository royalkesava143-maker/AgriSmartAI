using System.ComponentModel.DataAnnotations;

namespace AgriSmartAI.Models
{
    public class Crop
    {
        public int Id { get; set; }

        [Required]
        [StringLength(100)]
        public string FarmerName { get; set; } = "";

        [Required]
        [StringLength(100)]
        public string CropName { get; set; } = "";

        [Range(1, int.MaxValue)]
        public int Quantity { get; set; }

        [Range(typeof(decimal), "1", "999999999")]
        public decimal Price { get; set; }

        [Required]
        [StringLength(200)]
        public string Location { get; set; } = "";

        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
    }
}