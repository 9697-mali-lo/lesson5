using Microsoft.AspNetCore.Mvc;
using CvSite.GitHubService;

namespace CvSite.Api.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class GitHubController : ControllerBase
    {
        private readonly IGitHubService _gitHubService;

        public GitHubController(IGitHubService gitHubService)
        {
            _gitHubService = gitHubService;
        }

        [HttpGet("portfolio")]
        public async Task<IActionResult> GetPortfolio()
        {
            try
            {
                // שינוי: הוסר ה-Async משם המתודה כדי להתאים לממשק שלך
                var result = await _gitHubService.GetPortfolio();
                return Ok(result);
            }
            catch (Exception ex)
            {
                return StatusCode(500, $"Internal server error: {ex.Message}");
            }
        }

        [HttpGet("search")]
        public async Task<IActionResult> SearchRepositories(
            [FromQuery] string? name,
            [FromQuery] string? language,
            [FromQuery] string? username)
        {
            try
            {
                // שינוי: התאמת שם המתודה ל-SearchRepositories כפי שמופיע בממשק
                var results = await _gitHubService.SearchRepositories(name, language, username);
                return Ok(results);
            }
            catch (Exception ex)
            {
                return StatusCode(500, $"Search failed: {ex.Message}");
            }
        }
    }
}
//using Microsoft.AspNetCore.Mvc;
//using CvSite.GitHubService;

//namespace CvSite.Api.Controllers
//{
//    [ApiController]
//    [Route("api/[controller]")]
//    public class GitHubController : ControllerBase
//    {
//        private readonly IGitHubService _gitHubService;

//        public GitHubController(IGitHubService gitHubService)
//        {
//            _gitHubService = gitHubService;
//        }

//        [HttpGet("portfolio")]
//        public async Task<IActionResult> GetPortfolio()
//        {
//            var result = await _gitHubService.ב();
//            return Ok(result);
//        }
//    }
//}
//using Microsoft.AspNetCore.Mvc;

//using Microsoft.AspNetCore.Mvc;
//using CvSite.GitHubService;

//namespace CvSite.Api.Controllers
//    {
//        [ApiController]
//        [Route("api/[controller]")]
//        public class GitHubController : ControllerBase
//        {
//            private readonly IGitHubService _gitHubService;

//            // הזרקת הממשק - המערכת תביא אוטומטית את ה-Decorator שרשמת ב-Program.cs
//            public GitHubController(IGitHubService gitHubService)
//            {
//                _gitHubService = gitHubService;
//            }

//            /// <summary>
//            /// שליפת תיק העבודות מהחשבון האישי (עם Caching)
//            /// </summary>
//            [HttpGet("portfolio")]
//            public async Task<IActionResult> GetPortfolio()
//            {
//                try
//                {
//                    var portfolio = await _gitHubService.GetPortfolioAsync();
//                    return Ok(portfolio);
//                }
//                catch (Exception ex)
//                {
//                    // ניתן להוסיף כאן לוגים במקרה של שגיאה מול Octokit
//                    return StatusCode(500, $"שגיאה בשליפת נתוני GitHub: {ex.Message}");
//                }
//            }

//            /// <summary>
//            /// חיפוש מאגרים ציבוריים ב-GitHub
//            /// </summary>
//            /// <param name="repoName">שם המאגר</param>
//            /// <param name="language">שפת פיתוח</param>
//            /// <param name="userName">שם משתמש</param>
//            [HttpGet("search")]
//            public async Task<IActionResult> SearchRepositories(
//                [FromQuery] string? repoName,
//                [FromQuery] string? language,
//                [FromQuery] string? userName)
//            {
//                try
//                {
//                    var results = await _gitHubService.SearchRepositoriesAsync(repoName, language, userName);
//                    return Ok(results);
//                }
//                catch (Exception ex)
//                {
//                    return StatusCode(500, $"שגיאה בביצוע חיפוש: {ex.Message}");
//                }
//            }
//        }
//    }

