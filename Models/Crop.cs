using System.ComponentModel.DataAnnotations;

namespace AgriSmartAI.Models
{
    public class Crop
    {
        public int Id { get; set; }

        [Required(ErrorMessage = "RequiredField")]
        [StringLength(100, ErrorMessage = "InvalidLength")]
        public string FarmerName { get; set; } = "";

        [Required(ErrorMessage = "RequiredField")]
        [StringLength(100, ErrorMessage = "InvalidLength")]
        public string CropName { get; set; } = "";

        [Range(1, int.MaxValue, ErrorMessage = "InvalidRange")]
        public int Quantity { get; set; }

        [Range(typeof(decimal), "1", "999999999", ErrorMessage = "InvalidRange")]
        public decimal Price { get; set; }

        [Required(ErrorMessage = "RequiredField")]
        [StringLength(200, ErrorMessage = "InvalidLength")]
        public string Location { get; set; } = "";

        public DateTime CreatedAt { get; set; }
            = DateTime.UtcNow;

        public string? FarmerId { get; set; }

        public ApplicationUser? Farmer { get; set; }

        [Microsoft.AspNetCore.Mvc.ModelBinding.Validation.ValidateNever]
        [Timestamp]
        public byte[] RowVersion { get; set; } = null!;
    }
}