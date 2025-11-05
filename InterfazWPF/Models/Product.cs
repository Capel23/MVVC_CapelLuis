namespace InterfazWPF.Models
{
    public class Product
    {
        private static int _idCounter = 1;
        public int Id { get; private set; }
        public string Name { get; set; } = "";
        public string ShortDesc { get; set; } = "";
        public string LongDesc { get; set; } = "";
        public decimal Price { get; set; }
        public string ImagePath { get; set; } = "";

        public Product() => Id = _idCounter++;
    }
}
