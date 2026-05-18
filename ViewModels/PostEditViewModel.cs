using System;
using System.Linq;
using System.Windows;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using SocialNetworkApp.Data;
using SocialNetworkApp.Models;

namespace SocialNetworkApp.ViewModels
{
    public partial class PostEditViewModel : ObservableObject
    {
        private readonly AppDbContext _context = new();
        public Post Post { get; set; }

        [ObservableProperty]
        private User selectedUser;
        [ObservableProperty]
        private string searchLogin = string.Empty;
        [ObservableProperty]
        private bool userFound;
        [ObservableProperty]
        private bool userNotFound;
        [ObservableProperty]
        private string newLogin = string.Empty;
        [ObservableProperty]
        private string newEmail = string.Empty;

        public RelayCommand SearchUserCommand { get; }
        public RelayCommand SaveCommand { get; }

        public PostEditViewModel(Post? post = null)
        {
            Post = post ?? new Post { Date = DateTime.Now };
            if (post?.User != null)
                SelectedUser = post.User;

            SearchUserCommand = new RelayCommand(SearchUser);
            SaveCommand = new RelayCommand(Save);
        }

        private void SearchUser()
        {
            var user = _context.Users.FirstOrDefault(u => u.Login == SearchLogin);
            if (user != null)
            {
                SelectedUser = user;
                UserFound = true;
                UserNotFound = false;
            }
            else
            {
                SelectedUser = null;
                UserFound = false;
                UserNotFound = true;
            }
        }

        private void Save()
        {
            // Если пользователь не выбран и не введены данные нового
            if (SelectedUser == null && string.IsNullOrWhiteSpace(NewLogin))
            {
                MessageBox.Show("Выберите существующего пользователя или введите данные нового.",
                    "Ошибка", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            // Создаём нового пользователя при необходимости
            if (SelectedUser == null && !string.IsNullOrWhiteSpace(NewLogin))
            {
                if (string.IsNullOrWhiteSpace(NewEmail))
                {
                    MessageBox.Show("Email обязателен для нового пользователя.",
                        "Ошибка", MessageBoxButton.OK, MessageBoxImage.Warning);
                    return;
                }
                SelectedUser = new User { Login = NewLogin, Email = NewEmail };
                _context.Users.Add(SelectedUser);
                _context.SaveChanges(); // сохраняем, чтобы получить ID
            }

            // Привязываем пользователя к посту
            Post.UserID = SelectedUser!.ID;
            Post.User = SelectedUser;

            if (Post.ID == 0)
                _context.Posts.Add(Post);
            else
                _context.Posts.Update(Post);

            _context.SaveChanges();
            CloseWindow();
        }

        private void CloseWindow()
        {
            foreach (Window window in Application.Current.Windows)
                if (window.DataContext == this) { window.Close(); break; }
        }
    }
}