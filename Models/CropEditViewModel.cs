using System.ComponentModel.DataAnnotations;

namespace AgriSmartAI.Models
{
    public class CropEditViewModel
    {
        public int Id { get; set; }

        [Required(ErrorMessage = "RequiredField")]
        public string Version { get; set; } = "";

        [Required(ErrorMessage = "RequiredField")]
        [RegularExpression("^(Rice|Tomatoes|Potatoes|Other)$", ErrorMessage = "InvalidCrop")]
        public string CropName { get; set; } = "";

        [Range(0, int.MaxValue, ErrorMessage = "InvalidRange")]
        public int Quantity { get; set; }

        [Range(typeof(decimal), "1", "999999999", ErrorMessage = "InvalidRange")]
        public decimal Price { get; set; }

        [Required(ErrorMessage = "RequiredField")]
        [StringLength(200, ErrorMessage = "InvalidLength")]
        public string Location { get; set; } = "";
    }
}