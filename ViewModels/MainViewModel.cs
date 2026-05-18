using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using Microsoft.EntityFrameworkCore;
using Microsoft.Win32;                         // для SaveFileDialog
using SocialNetworkApp.Models;
using SocialNetworkApp.Data;
using SocialNetworkApp.Views;                  // доступ к окнам
using SocialNetworkApp.Services;
using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Linq;
using System.Windows;

namespace SocialNetworkApp.ViewModels
{
    public partial class MainViewModel : ObservableObject
    {
        private readonly AppDbContext _context = new();

        [ObservableProperty]
        private ObservableCollection<PostViewModel> posts;

        // Пагинация
        [ObservableProperty]
        private int currentPage = 1;
        [ObservableProperty]
        private int pageSize = 10;
        [ObservableProperty]
        private int totalPages;
        [ObservableProperty]
        private int totalItems;

        // Поиск
        [ObservableProperty]
        private string searchText = string.Empty;
        [ObservableProperty]
        private string selectedSearchField = "All";   // для привязки ComboBox

        // Списки для ComboBox поиска и сортировки
        public List<string> SearchFields { get; } = new() { "All", "Login", "Email", "Text" };
        public List<string> SortFields { get; } = new() { "Date", "Login", "Email" };

        // Сортировка
        [ObservableProperty]
        private string selectedSortField = "Date";
        [ObservableProperty]
        private bool sortAscending = false;

        // Выбранный пост в DataGrid (для контекстного меню)
        [ObservableProperty]
        private PostViewModel selectedPost;

        // Команды
        public RelayCommand LoadDataCommand { get; }
        public RelayCommand NextPageCommand { get; }
        public RelayCommand PrevPageCommand { get; }
        public RelayCommand AddPostCommand { get; }
        public RelayCommand EditPostCommand { get; }
        public RelayCommand DeletePostCommand { get; }
        public RelayCommand AddUserCommand { get; }
        public RelayCommand ExportCsvCommand { get; }

        public MainViewModel()
        {
            LoadDataCommand = new RelayCommand(LoadData);
            NextPageCommand = new RelayCommand(NextPage, () => CurrentPage < TotalPages);
            PrevPageCommand = new RelayCommand(PrevPage, () => CurrentPage > 1);
            AddPostCommand = new RelayCommand(OpenAddPost);
            EditPostCommand = new RelayCommand(OpenEditPost, () => SelectedPost != null);
            DeletePostCommand = new RelayCommand(DeletePost, () => SelectedPost != null);
            AddUserCommand = new RelayCommand(OpenAddUser);
            ExportCsvCommand = new RelayCommand(ExportToCsv);

            LoadData();
        }

        private void NextPage()
        {
            if (CurrentPage < TotalPages)
            {
                CurrentPage++;
                LoadData();
            }
        }

        private void PrevPage()
        {
            if (CurrentPage > 1)
            {
                CurrentPage--;
                LoadData();
            }
        }

        private void LoadData()
        {
            IQueryable<Post> query = _context.Posts.Include(p => p.User);

            // Поиск
            if (!string.IsNullOrWhiteSpace(SearchText))
            {
                string text = SearchText.ToLower();
                switch (SelectedSearchField)
                {
                    case "Login":
                        query = query.Where(p => p.User.Login.ToLower().Contains(text));
                        break;
                    case "Email":
                        query = query.Where(p => p.User.Email.ToLower().Contains(text));
                        break;
                    case "Text":
                        query = query.Where(p => p.Text.ToLower().Contains(text));
                        break;
                    default: // "All"
                        query = query.Where(p =>
                            p.User.Login.ToLower().Contains(text) ||
                            p.User.Email.ToLower().Contains(text) ||
                            p.Text.ToLower().Contains(text));
                        break;
                }
            }

            // Сортировка
            query = SelectedSortField switch
            {
                "Login" => SortAscending
                    ? query.OrderBy(p => p.User.Login)
                    : query.OrderByDescending(p => p.User.Login),
                "Email" => SortAscending
                    ? query.OrderBy(p => p.User.Email)
                    : query.OrderByDescending(p => p.User.Email),
                _ => SortAscending
                    ? query.OrderBy(p => p.Date)
                    : query.OrderByDescending(p => p.Date)
            };

            TotalItems = query.Count();
            TotalPages = (int)Math.Ceiling(TotalItems / (double)PageSize);

            var list = query
                .Skip((CurrentPage - 1) * PageSize)
                .Take(PageSize)
                .Select(p => new PostViewModel
                {
                    PostID = p.ID,
                    PostText = p.Text,
                    PostDate = p.Date,
                    UserID = p.UserID,
                    UserLogin = p.User.Login,
                    UserEmail = p.User.Email
                })
                .ToList();

            Posts = new ObservableCollection<PostViewModel>(list);
        }
        private void OpenAddPost()
        {
            try
            {
                var window = new PostEditWindow(null);
                window.ShowDialog();
                LoadData();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка при открытии окна:\n{ex.Message}\n\nStack Trace:\n{ex.StackTrace}",
                                "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        private void OpenEditPost()
        {
            if (SelectedPost == null) return;

            // Загружаем полный объект Post с User из БД
            var post = _context.Posts
                .Include(p => p.User)
                .FirstOrDefault(p => p.ID == SelectedPost.PostID);

            if (post == null) return;

            var window = new PostEditWindow(post);
            window.ShowDialog();
            LoadData();
        }

        private void DeletePost()
        {
            if (SelectedPost == null) return;

            var result = MessageBox.Show(
                $"Удалить пост #{SelectedPost.PostID}?",
                "Подтверждение",
                MessageBoxButton.YesNo,
                MessageBoxImage.Question);

            if (result != MessageBoxResult.Yes) return;

            var post = _context.Posts.Find(SelectedPost.PostID);
            if (post != null)
            {
                _context.Posts.Remove(post);
                _context.SaveChanges();
                LoadData();
            }
        }

        private void OpenAddUser()
        {
            var window = new UserEditWindow(null);
            window.ShowDialog();
            LoadData(); // на случай, если в посте был создан пользователь
        }

        private void ExportToCsv()
        {
            var dialog = new SaveFileDialog
            {
                Filter = "CSV files (*.csv)|*.csv|All files (*.*)|*.*",
                DefaultExt = ".csv",
                FileName = "export.csv"
            };

            if (dialog.ShowDialog() != true) return;

            // Собираем все данные с текущим фильтром поиска, но без пагинации
            IQueryable<Post> query = _context.Posts.Include(p => p.User);

            if (!string.IsNullOrWhiteSpace(SearchText))
            {
                string text = SearchText.ToLower();
                switch (SelectedSearchField)
                {
                    case "Login":
                        query = query.Where(p => p.User.Login.ToLower().Contains(text));
                        break;
                    case "Email":
                        query = query.Where(p => p.User.Email.ToLower().Contains(text));
                        break;
                    case "Text":
                        query = query.Where(p => p.Text.ToLower().Contains(text));
                        break;
                    default:
                        query = query.Where(p =>
                            p.User.Login.ToLower().Contains(text) ||
                            p.User.Email.ToLower().Contains(text) ||
                            p.Text.ToLower().Contains(text));
                        break;
                }
            }

            var allPosts = query
                .Select(p => new PostViewModel
                {
                    PostID = p.ID,
                    PostText = p.Text,
                    PostDate = p.Date,
                    UserID = p.UserID,
                    UserLogin = p.User.Login,
                    UserEmail = p.User.Email
                })
                .ToList();

            ExportService.ExportToCsv(allPosts, dialog.FileName);
            MessageBox.Show("Экспорт завершён.", "Готово", MessageBoxButton.OK, MessageBoxImage.Information);
        }
    }
}