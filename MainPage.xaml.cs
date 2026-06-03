using System.Windows.Controls;
using ApiTesterApp.ViewModels;
using ApiTesterApp.Models; 

namespace ApiTesterApp
{
    public partial class MainPage : Page
    {
        
        public MainPage()
        {
            InitializeComponent();
            DataContext = new MainViewModel();
        }

        
        public MainPage(User user)
        {
            InitializeComponent();
            DataContext = new MainViewModel(user);
        }
    }
}