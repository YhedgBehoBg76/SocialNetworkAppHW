using System.Windows;
using SocialNetworkApp.Models;
using SocialNetworkApp.ViewModels;

namespace SocialNetworkApp.Views
{
    public partial class UserEditWindow : Window
    {
        public UserEditWindow(User? user)
        {
            InitializeComponent();
            DataContext = new UserEditViewModel(user);
        }
    }
}