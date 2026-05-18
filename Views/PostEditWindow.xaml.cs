using System.Windows;
using SocialNetworkApp.Models;
using SocialNetworkApp.ViewModels;

namespace SocialNetworkApp.Views
{
    public partial class PostEditWindow : Window
    {
        public PostEditWindow(Post? post)
        {
            InitializeComponent();
            DataContext = new PostEditViewModel(post);
        }

        private void CancelButton_Click(object sender, RoutedEventArgs e)
        {
            Close();
        }
    }
}