using CommunityToolkit.Mvvm.ComponentModel;
using System;

namespace SocialNetworkApp.ViewModels
{
    public class PostViewModel : ObservableObject
    {
        public int PostID { get; set; }
        public string PostText { get; set; }
        public DateTime PostDate { get; set; }
        public int UserID { get; set; }
        public string UserLogin { get; set; }
        public string UserEmail { get; set; }
    }
}