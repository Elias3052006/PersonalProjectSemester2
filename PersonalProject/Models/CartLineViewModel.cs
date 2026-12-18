namespace ViewLayer.Models
{
    public class CartLineViewModel
    {
        public int ProductId { get; set; }
        public string Title { get; set; } = string.Empty;
        public string PhotoUrl { get; set; } = string.Empty;
        public decimal UnitPrice { get; set; }
        public int Quantity { get; set; }
        public decimal LineTotal { get; set; }
    }
}
