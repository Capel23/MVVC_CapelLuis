using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Windows.Input;
using InterfazWPF.Models;
using InterfazWPF.Data;
using Microsoft.EntityFrameworkCore;
using System.Linq;

namespace InterfazWPF.ViewModels
{
    public class ProductsViewModel : INotifyPropertyChanged
    {
        public ObservableCollection<Product> Products { get; } = new();
        public Product? SelectedProduct { get; set; }

        public ICommand AddCommand { get; }
        public ICommand UpdateCommand { get; }
        public ICommand DeleteCommand { get; }
        public ICommand LoadCommand { get; }

        public ProductsViewModel()
        {
            AddCommand = new RelayCommand(Add);
            UpdateCommand = new RelayCommand(Update);
            DeleteCommand = new RelayCommand(Delete);
            LoadCommand = new RelayCommand(Load);

            Load(null);
        }

        private void Load(object? _)
        {
            Products.Clear();
            using var db = new AppDbContext();
            var list = db.Products.ToList();
            foreach (var p in list) Products.Add(p);
        }

        private void Add(object? _)
        {
            if (SelectedProduct == null) return;
            using var db = new AppDbContext();
            db.Products.Add(SelectedProduct);
            db.SaveChanges();
            Load(null);
        }

        private void Update(object? _)
        {
            if (SelectedProduct == null) return;
            using var db = new AppDbContext();
            db.Products.Update(SelectedProduct);
            db.SaveChanges();
            Load(null);
        }

        private void Delete(object? _)
        {
            if (SelectedProduct == null) return;
            using var db = new AppDbContext();
            db.Products.Remove(SelectedProduct);
            db.SaveChanges();
            Load(null);
        }

        public event PropertyChangedEventHandler? PropertyChanged;
    }

    public class RelayCommand : ICommand
    {
        private readonly Action<object?> _execute;
        private readonly Func<object?, bool>? _canExecute;

        public RelayCommand(Action<object?> execute, Func<object?, bool>? canExecute = null)
        {
            _execute = execute;
            _canExecute = canExecute;
        }

        public event EventHandler? CanExecuteChanged;
        public bool CanExecute(object? parameter) => _canExecute?.Invoke(parameter) ?? true;
        public void Execute(object? parameter) => _execute(parameter);
    }
}
