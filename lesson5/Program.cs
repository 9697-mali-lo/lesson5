// CvSite.Api/Program.cs
using CvSite.GitHubService; // <--- תיקון חובה! פותר CS0246/CS0103
using Microsoft.Extensions.Caching.Memory; // עבור AddMemoryCache
// *כאן מתחיל הקוד, ללא הגדרות מחלקה או namespace*

var builder = WebApplication.CreateBuilder(args);

// --- 1. הוספת שירותי Caching ---
builder.Services.AddMemoryCache();

// --- 2. רישום הגדרות ---
builder.Services.Configure<GitHubSettings>(
    builder.Configuration.GetSection(GitHubSettings.SettingName));

// --- 3. רישום השירות ב-DI (שימוש ב-Decorator) ---

// רשום את המימוש האמיתי (האיטי) כ-Transient, כי רק ה-Decorator יקרא לו
builder.Services.AddTransient<CvSite.GitHubService.GitHubService>();

// רשום את ה-Decorator כמימוש של הממשק (IGitHubService)
builder.Services.AddScoped<IGitHubService, CachingGitHubServiceDecorator>(sp =>
{
    var actualService = sp.GetRequiredService<CvSite.GitHubService.GitHubService>();
    var cache = sp.GetRequiredService<IMemoryCache>();
    return new CachingGitHubServiceDecorator(actualService, cache);
});


// Add services to the container.
builder.Services.AddControllers();
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

var app = builder.Build();
// --- הוספת השורות הללו כדי להפעיל את Swagger ---
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI(); // זה מה שמייצר את דף ה-HTML שאת מנסה לגשת אליו
}
// ----------------------------------------------
// ... (המשך הגדרות ה-app)
app.UseHttpsRedirection();
app.UseAuthorization();
app.MapControllers();

app.Run();


