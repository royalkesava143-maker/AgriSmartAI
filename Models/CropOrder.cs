using System.ComponentModel.DataAnnotations;

namespace AgriSmartAI.Models
{
    public enum OrderStatus
    {
        Pending = 0,
        Accepted = 1,
        Rejected = 2,
        Cancelled = 3
    }

    public class CropOrder
    {
        public int Id { get; set; }

        public int CropId { get; set; }

        public Guid? RequestId { get; set; }

        public Crop Crop { get; set; } = null!;

        [Required]
        public string BuyerId { get; set; } = string.Empty;

        public ApplicationUser Buyer { get; set; } = null!;

        [Required]
        public string FarmerId { get; set; } = string.Empty;

        public ApplicationUser Farmer { get; set; } = null!;

        [Required]
        [StringLength(100)]
        public string CropName { get; set; } = string.Empty;

        [Range(1, int.MaxValue)]
        public int Quantity { get; set; }

        public decimal UnitPrice { get; set; }

        public decimal TotalAmount { get; set; }

        public OrderStatus Status { get; set; }
            = OrderStatus.Pending;

        public DateTime CreatedAt { get; set; }
            = DateTime.UtcNow;

        public DateTime? UpdatedAt { get; set; }

        [Timestamp]
        public byte[] RowVersion { get; set; } = null!;
    }
}