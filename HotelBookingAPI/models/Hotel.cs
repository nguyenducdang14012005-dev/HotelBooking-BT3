namespace HotelBookingAPI.Models
{
    public class Hotel
    {
        public int Id { get; set; }
        public int PartnerId { get; set; }
        public string Name { get; set; } = string.Empty;
        public string City { get; set; } = string.Empty;
        public string Address { get; set; } = string.Empty;
        public string? Description { get; set; }
        public string Status { get; set; } = "active";
        public decimal Price { get; set; }
        public int Stars { get; set; }
        public double Rating { get; set; }
        public string? Image { get; set; }
    }
}