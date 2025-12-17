using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;


    // CvSite.GitHubService/IGitHubService.cs
    namespace CvSite.GitHubService
    {
        public interface IGitHubService
        {
            // 1. מחזירה את רשימת ה-repositories של המשתמש (Portfolio)
            Task<List<RepositoryData>> GetPortfolio();

            // 2. מבצעת חיפוש כללי בריפוז ציבוריים
            Task<List<RepositoryData>> SearchRepositories(
                string? name,
                string? language,
                string? username);
        }
    }
