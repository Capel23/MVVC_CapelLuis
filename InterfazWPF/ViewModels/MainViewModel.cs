using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Linq;
using System.Windows.Data;
using System.Windows.Input;
using InterfazWPF.Models;

namespace InterfazWPF.ViewModels
{
    public class MainViewModel : INotifyPropertyChanged
    {
        public ObservableCollection<Product> Products { get; set; } = new();
        public ObservableCollection<CartItem> Cart { get; set; } = new();

        private ICollectionView? _filteredView;
        public IEnumerable<Product> FilteredProducts => _filteredView == null ? Products : _filteredView.Cast<Product>();

        private Product? _mainProduct;
        public Product? MainProduct
        {
            get => _mainProduct;
            set { _mainProduct = value; Notify(nameof(MainProduct)); }
        }

        public ICommand AddToCartCommand { get; }

        public MainViewModel()
        {
            AddToCartCommand = new RelayCommand<Product>(AddToCart);
            SeedProducts();
            _filteredView = CollectionViewSource.GetDefaultView(Products);
        }

        private void SeedProducts()
        {
            MainProduct = new Product
            {
                Name = "POKEMON ZA",
                LongDesc = "Sumérgete en el mundo de Pokémon ZA y captura criaturas únicas mientras exploras nuevas regiones.",
                Price = 59.99m,
                ImagePath = "Assets/PokemonZAmain.jpg"
            };

            Products.Add(new Product
            {
                Name = "GTA San Andreas",
                ShortDesc = "Clásico juego de mundo abierto",
                LongDesc = "Explora Los Santos y completa misiones en este icónico juego.",
                Price = 19.99m,
                ImagePath = "Assets/gtaSanandreas.jpg"
            });

            Products.Add(new Product
            {
                Name = "Metal Gear Solid",
                ShortDesc = "Juego de sigilo legendario",
                LongDesc = "Embárcate en misiones de espionaje y descubre secretos militares.",
                Price = 29.99m,
                ImagePath = "Assets/MetalGearSolid.jpg"
            });

            Products.Add(new Product
            {
                Name = "Project Zomboid",
                ShortDesc = "Simulador de supervivencia zombie",
                LongDesc = "Sobrevive al apocalipsis zombie y gestiona recursos en este RPG.",
                Price = 24.99m,
                ImagePath = "Assets/PJ.jpg"
            });

            Products.Add(new Product
            {
                Name = "Star Wars 2",
                ShortDesc = "Aventura en la galaxia",
                LongDesc = "Vive épicas batallas espaciales y conviértete en un héroe galáctico.",
                Price = 39.99m,
                ImagePath = "Assets/StarWars.jpg"
            });
        }

        private void AddToCart(Product? p)
        {
            if (p == null) return;
            var existing = Cart.FirstOrDefault(c => c.Product.Id == p.Id);
            if (existing != null) existing.Quantity++;
            else Cart.Add(new CartItem(p));
            Notify(nameof(Cart));
        }

        public event PropertyChangedEventHandler? PropertyChanged;
        private void Notify(string prop) => PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(prop));
    }
}
