using System;
using System.Windows;
using SocialNetworkApp.Data;
using SocialNetworkApp.Views;

namespace SocialNetworkApp
{
    public partial class App : Application
    {
        protected override void OnStartup(StartupEventArgs e)
        {
            base.OnStartup(e);

            try
            {
                // Создаём базу данных и таблицы
                using (var context = new AppDbContext())
                {
                    context.Database.EnsureCreated();
                }

                // Создаём и показываем главное окно
                var mainWindow = new MainWindow();
                mainWindow.Show();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка при запуске: {ex.Message}",
                                "Ошибка",
                                MessageBoxButton.OK,
                                MessageBoxImage.Error);
                Shutdown();
            }
        }
    }
}