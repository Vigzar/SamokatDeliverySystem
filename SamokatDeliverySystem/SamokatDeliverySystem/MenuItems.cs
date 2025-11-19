namespace SamokatDeliverySystem
{
    public class MenuItem
    {
        public int Id { get; set; }
        public int RestaurantId { get; set; }
        public required string Name { get; set; }
        public decimal Price { get; set; }
    }
}
