namespace FooderaProject.Dtos.OrderDto
{
    public class GetOrderByIdDto
    {
        public string OrderId { get; set; }

        public string CustomerName { get; set; }
        public string Email { get; set; }
        public string Address { get; set; }
        public string ZipCode { get; set; }
        public string MobileNo { get; set; }

        public string ProductId { get; set; }

        public string Status { get; set; } = "Pending";
    }
}
