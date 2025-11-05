using System.Windows;
using InterfazWPF.ViewModels;

namespace InterfazWPF
{
    public partial class MainWindow : Window
    {
        public MainWindow()
        {
            InitializeComponent();
            DataContext = new MainViewModel();
        }
    }
}
