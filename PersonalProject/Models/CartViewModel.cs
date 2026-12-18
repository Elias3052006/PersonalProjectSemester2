namespace ViewLayer.Models
{
    public class CartViewModel
    {
        public List<CartLineViewModel> Lines { get; set; } = new List<CartLineViewModel>();
        public decimal Total { get; set; }
        public string ErrorMessage { get; set; } = string.Empty;
    }
}