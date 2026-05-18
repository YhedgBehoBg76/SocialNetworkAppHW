using System.Windows;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using SocialNetworkApp.Data;
using SocialNetworkApp.Models;

namespace SocialNetworkApp.ViewModels
{
    public partial class UserEditViewModel : ObservableObject
    {
        private readonly AppDbContext _context = new();

        // Редактируемый или создаваемый пользователь
        public User User { get; set; }

        // Команда сохранения
        public RelayCommand SaveCommand { get; }

        /// <summary>
        /// Конструктор принимает существующего пользователя для редактирования
        /// или null для создания нового.
        /// </summary>
        public UserEditViewModel(User? user = null)
        {
            User = user ?? new User();
            SaveCommand = new RelayCommand(Save);
        }

        private void Save()
        {
            // Простейшая валидация
            if (string.IsNullOrWhiteSpace(User.Login))
            {
                MessageBox.Show("Логин не может быть пустым.", "Ошибка",
                    MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }
            if (string.IsNullOrWhiteSpace(User.Email))
            {
                MessageBox.Show("Email не может быть пустым.", "Ошибка",
                    MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            // Добавляем или обновляем
            if (User.ID == 0)
                _context.Users.Add(User);
            else
                _context.Users.Update(User);

            _context.SaveChanges();

            // Закрываем окно
            CloseWindow();
        }

        private void CloseWindow()
        {
            foreach (Window window in Application.Current.Windows)
            {
                if (window.DataContext == this)
                {
                    window.Close();
                    break;
                }
            }
        }
    }
}