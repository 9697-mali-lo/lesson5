using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

// CvSite.GitHubService/GitHubSettings.cs

namespace CvSite.GitHubService
{
    // משתנה קבוע שיגדיר את שם המפתח ב-Configuration (secrets.json)
    public class GitHubSettings
    {
        public const string SettingName = "GitHubSettings";

        // יושפע על ידי: "GitHubSettings": { "Token": "..." }
        public string? Token { get; set; }

        // יושפע על ידי: "GitHubSettings": { "Username": "..." }
        public string? Username { get; set; }
    }
}
