using System.Windows;
using PhoneBookApp.ViewModels;

namespace PhoneBookApp
{
    public partial class MainWindow : Window
    {
        public MainWindow(ContactsListViewModel viewModel)
        {
            InitializeComponent();
            DataContext = viewModel;
        }
    }
}