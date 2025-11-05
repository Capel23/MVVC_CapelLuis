namespace InterfazWPF.Models
{
    public class CartItem
    {
        public Product Product { get; set; }
        public int Quantity { get; set; } = 1;
        public decimal Total => Product.Price * Quantity;

        public CartItem(Product product)
        {
            Product = product;
        }
    }
}
