using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

// CvSite.GitHubService/GitHubService.cs
using Octokit; // חובה כדי להשתמש במחלקות של Octokit
using Microsoft.Extensions.Options;
// ... (using's נוספים)

namespace CvSite.GitHubService
{
    // המחלקה מיישמת את ה"חוזה" שהגדרנו
    public class GitHubService : IGitHubService
    {
        private readonly GitHubClient _client; // המופע שמטפל בתקשורת מול GitHub
        private readonly string _username; // שם המשתמש האישי שנשמר בהגדרות

        // Constructor Injection: מקבל את ההגדרות דרך IOptions
        public GitHubService(IOptions<GitHubSettings> settings)
        {
            // בדיקת תקינות ושליפת הערכים מההגדרות
            var token = settings.Value.Token;

            // אנחנו משתמשים ב- ?? throw כדי לוודא ששם המשתמש קיים
            _username = settings.Value.Username ?? throw new InvalidOperationException("GitHub Username is not configured in settings.");

            // 1. הגדרת ProductHeaderValue: Octokit מחייב את זה לזיהוי האפליקציה שלך
            var productHeader = new ProductHeaderValue("CvSitePortfolioApp");

            // 2. יצירת ה-Client: אם יש טוקן, נשתמש בו להזדהות מלאה
            if (!string.IsNullOrEmpty(token))
            {
                // יצירת אישורים (Credentials) מהטוקן
                var credentials = new Credentials(token);

                _client = new GitHubClient(productHeader)
                {
                    Credentials = credentials
                };
            }
            else
            {
                // אם אין טוקן (בסביבה בה לא נדרשת גישה פרטית), ניצור Client ללא אישורים
                _client = new GitHubClient(productHeader);
            }
        }


        // ... המימוש של GetPortfolio ו-SearchRepositories יגיע כאן
        public async Task<List<RepositoryData>> GetPortfolio()
        {
            // 1. קבלת רשימת ה-Repositories של המשתמש האישי (מתוך ה-Client המורשה)
            var githubRepos = await _client.Repository.GetAllForUser(_username);

            var portfolio = new List<RepositoryData>();

            // 2. לולאה על כל ריפו כדי לאסוף את כל המידע הנדרש
            foreach (var repo in githubRepos)
            {
                // אם הריפו הוא Fork, אנחנו בדרך כלל לא רוצים להציג אותו בפורטפוליו
                if (repo.Fork)
                    continue;

                var data = new RepositoryData
                {
                    Name = repo.Name,
                    Description = repo.Description,
                    HtmlUrl = repo.HtmlUrl,
                    StargazersCount = repo.StargazersCount,
                };

                // --- קריאה אסינכרונית לאיסוף מידע נוסף ---

                // 3. שליפת שפות: זו קריאה נפרדת עבור כל ריפו
                var languages = await _client.Repository.GetAllLanguages(repo.Id);
                data.Languages.AddRange(languages.Select(l => l.Name));

                // 4. שליפת הקומיט האחרון:
                // אנו קוראים רק לקומיט אחד (שהוא האחרון)
                // 4. שליפת הקומיט האחרון:
                // אנו קוראים רק לקומיט אחד (שהוא האחרון)
                var commits = await _client.Repository.Commit.GetAll(
                    repo.Id,
                    // שינוי: PageSize מגדיר שרק 1 יישלף. StartPage=1 מבטיח שנתחיל מהדף הראשון (האחרון)
                    new ApiOptions { PageSize = 1, StartPage = 1 });
               
               

                // אם נמצא קומיט, נשמור את התאריך שלו
                if (commits.Any())
                {
                    data.LastCommitDate = commits.First().Commit.Author.Date.DateTime;
                }

                // 5. שליפת Pull Requests:
                // אנו סופרים כמה PRs אוחדו (Merged) או נסגרו (Closed)
                var prRequest = new PullRequestRequest { State = ItemStateFilter.All };
                var pullRequests = await _client.PullRequest.GetAllForRepository(repo.Id, prRequest);

                // סופרים את מספר ה-Pull Requests שנסגרו או אוחדו (Closed/Merged)
                data.PullRequestCount = pullRequests.Count;

                portfolio.Add(data);
            }

            return portfolio;
        }
        public async Task<List<RepositoryData>> SearchRepositories(
      string? name,
      string? language,
      string? username)
        {
            // ... בניית ה-termList נשארת זהה:
            var termList = new List<string>();

            if (!string.IsNullOrEmpty(name))
            {
                termList.Add($"{name} in:name");
            }

            if (!string.IsNullOrEmpty(language))
            {
                termList.Add($"language:{language}");
            }

            if (!string.IsNullOrEmpty(username))
            {
                termList.Add($"user:{username}");
            }

            // 1. חיבור כל הקריטריונים לשאילתה אחת
            var searchTerm = string.Join(" ", termList);

            // 2. יצירת אובייקט בקשת חיפוש והעברת ה-searchTerm ל-Constructor
            // במקום "request.Term = ...", אנו מעבירים את הערך בבניית המופע.
            var request = new SearchRepositoriesRequest(searchTerm);

            // 3. הגדרת פרמטרים נוספים אם נדרש (לדוגמה, מספר תוצאות)
            request.PerPage = 10;

            // 4. ביצוע החיפוש 
            var searchResult = await _client.Search.SearchRepo(request);

            // ... המשך המיפוי למחלקת RepositoryData ...
            var results = new List<RepositoryData>();
            foreach (var repo in searchResult.Items)
            {
                results.Add(new RepositoryData
                {
                    Name = repo.Name,
                    Description = repo.Description,
                    HtmlUrl = repo.HtmlUrl,
                    StargazersCount = repo.StargazersCount
                });
            }

            return results;
        }
    }
}
