namespace OnlineRendelesiRendszerAPI.Models.DTOs {
    public class OrderWithDetailsDto {
        public int Id { get; set; }
        public DateTime OrderDate { get; set; }
        public string CustomerName { get; set; } = string.Empty;
        public string ProductName { get; set; } = string.Empty;
        public int Quantity { get; set; }
    }
}