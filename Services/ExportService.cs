using System.Collections.Generic;
using System.IO;                
using System.Text;
using SocialNetworkApp.ViewModels;

namespace SocialNetworkApp.Services
{
    public static class ExportService
    {
        public static void ExportToCsv(IEnumerable<ViewModels.PostViewModel> posts, string filePath)
        {
            var sb = new StringBuilder();
            sb.AppendLine("PostID,Text,Date,UserID,Login,Email");
            foreach (var p in posts)
            {
                // Экранируем кавычки в тексте поста (если есть) и обрамляем в кавычки
                string escapedText = p.PostText.Replace("\"", "\"\"");
                sb.AppendLine($"{p.PostID},\"{escapedText}\",{p.PostDate:yyyy-MM-dd HH:mm:ss},{p.UserID},{p.UserLogin},{p.UserEmail}");
            }
            File.WriteAllText(filePath, sb.ToString(), Encoding.UTF8);
        }
    }
}