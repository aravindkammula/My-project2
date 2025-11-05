namespace OrdersRepository.Models
{
    public class OrderDetail
    {
        public int Id { get; set; }
        public int Quantity { get; set; }
        public int productId { get; set; }
        public int OrderId { get; set; }
    }
}