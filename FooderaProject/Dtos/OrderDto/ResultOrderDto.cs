namespace FooderaProject.Dtos.OrderDto
{
    public class ResultOrderDto
    {
        public string OrderId { get; set; }
        public string CustomerName { get; set; }
        public string Email { get; set; }
        public string Address { get; set; }
        public string ZipCode { get; set; }
        public string MobileNo { get; set; }
        public string ProductId { get; set; }
        
        public int Quantity { get; set; }
        public decimal UnitPrice { get; set; } // Sipariş anındaki fiyat
        public decimal TotalPrice { get; set; } // Hesaplanmış toplam
        
        public DateTime OrderDate { get; set; }
        public string Status { get; set; }
        public bool IsActive { get; set; }
    }
}