namespace AgriSmartAI.Models
{
    public class Crop
    {
        public int Id { get; set; }

        public string FarmerName { get; set; } = "";

        public string CropName { get; set; } = "";

        public int Quantity { get; set; }

        public decimal Price { get; set; }

        public string Location { get; set; } = "";
    }
}