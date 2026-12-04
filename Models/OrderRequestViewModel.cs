using System.ComponentModel.DataAnnotations;

namespace AgriSmartAI.Models
{
    public class OrderRequestViewModel
    {
        public int CropId { get; set; }

        public Guid RequestId { get; set; } = Guid.NewGuid();

        [Range(1, int.MaxValue, ErrorMessage = "InvalidRange")]
        public int Quantity { get; set; } = 1;

        public string CropName { get; set; } = "";

        public string FarmerName { get; set; } = "";

        public int AvailableQuantity { get; set; }

        public decimal UnitPrice { get; set; }
    }
}