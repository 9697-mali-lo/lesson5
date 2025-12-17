using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Microsoft.Extensions.Caching.Memory;

namespace CvSite.GitHubService
{
    // המחלקה חייבת ליישם את אותו ממשק (IGitHubService)
    public class CachingGitHubServiceDecorator : IGitHubService
    {
        private const string PortfolioCacheKey = "GitHubPortfolioCacheKey";
        private readonly IGitHubService _decoratedService; // השירות שאנו עוטפים (המימוש האמיתי)
        private readonly IMemoryCache _cache;

        // הזרקת תלויות (DI): מקבל את השירות המקורי ואת ה-Cache
        public CachingGitHubServiceDecorator(
            IGitHubService decoratedService,
            IMemoryCache cache)
        {
            _decoratedService = decoratedService;
            _cache = cache;
        }

        // המימוש הקריטי - Caching
        public async Task<List<RepositoryData>> GetPortfolio()
        {
            // 1. נסה לשלוף מה-Cache
            if (_cache.TryGetValue(PortfolioCacheKey, out List<RepositoryData>? portfolio))
            {
                // אם המידע קיים במטמון, נחזיר אותו מיד (מהיר מאוד)
                return portfolio!;
            }

            // 2. אם לא נמצא, קרא לשירות המקורי (האיטי, פנייה ל-GitHub)
            portfolio = await _decoratedService.GetPortfolio();

            // 3. שמור את התוצאה ב-Cache
            // הגדרה: נשמור למשך 30 דקות, או כל עוד יש שימוש (SlidingExpiration)
            var cacheEntryOptions = new MemoryCacheEntryOptions()
                .SetSlidingExpiration(TimeSpan.FromMinutes(30))
                .SetAbsoluteExpiration(TimeSpan.FromHours(1)); // מקסימום שעה

            _cache.Set(PortfolioCacheKey, portfolio, cacheEntryOptions);

            return portfolio;
        }

        // מתודת החיפוש לא תשתמש ב-Cache, אלא תעביר את הקריאה ישירות לשירות המקורי
        public Task<List<RepositoryData>> SearchRepositories(string? name, string? language, string? username)
        {
            return _decoratedService.SearchRepositories(name, language, username);
        }
    }

}
