using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;


    // CvSite.GitHubService/RepositoryData.cs
    namespace CvSite.GitHubService
    {
        public class RepositoryData
        {
            public string? Name { get; set; } // שם הריפו
            public string? Description { get; set; } // תיאור קצר
            public string? HtmlUrl { get; set; } // הקישור לאתר הריפו (אם יש)
            public DateTime LastCommitDate { get; set; } // תאריך הקומיט האחרון
            public int StargazersCount { get; set; } // מספר הכוכבים
            public int PullRequestCount { get; set; } // מספר ה-Pull Requests
            public List<string> Languages { get; set; } = new List<string>(); // רשימת שפות הקוד
        }
    }
