using System.Net.Http.Headers;
using System.Text;
using System.Text.Json;
using System.Text.RegularExpressions;
using StardewModdingAPI;
namespace BentleyPlayz.SMAPI_Log_Uploader;
internal sealed class GitHubLogUploader
{
    private static readonly HttpClient Http = new();
    public async Task<string> UploadLatestLogAsync(ModConfig config)
    {
        if (string.IsNullOrWhiteSpace(config.GitHubToken)) throw new InvalidOperationException("Set GitHubToken in the mod's config.json first.");
        if (!Regex.IsMatch(config.RepositoryOwner ?? "", @"^[A-Za-z0-9-]+$")) throw new InvalidOperationException("RepositoryOwner is missing or invalid.");
        if (!Regex.IsMatch(config.RepositoryName ?? "", @"^[A-Za-z0-9_.-]+$")) throw new InvalidOperationException("RepositoryName is missing or invalid.");
        string logPath = Path.Combine(Constants.LogDir, "SMAPI-latest.txt");
        if (!File.Exists(logPath)) throw new FileNotFoundException("SMAPI-latest.txt wasn't found in SMAPI's log folder.", logPath);
        string logText = await File.ReadAllTextAsync(logPath, Encoding.UTF8);
        if (config.RedactSensitivePaths) logText = RedactSensitiveData(logText);
        string branch = string.IsNullOrWhiteSpace(config.Branch) ? "main" : config.Branch.Trim();
        string timestamp = DateTime.UtcNow.ToString("yyyyMMdd-HHmmss-fffffff");
        string filename = $"SMAPI-logs/SMAPI-log-{timestamp}-{Guid.NewGuid():N}.txt";
        string apiUrl = $"https://api.github.com/repos/{config.RepositoryOwner}/{config.RepositoryName}/contents/{Uri.EscapeDataString(filename).Replace("%2F", "/")}";
        using var request = new HttpRequestMessage(HttpMethod.Put, apiUrl);
        request.Headers.Authorization = new AuthenticationHeaderValue("Bearer", config.GitHubToken.Trim());
        request.Headers.UserAgent.ParseAdd("BentleyPlayz-SMAPI-Log-Uploader/1.0");
        request.Headers.Accept.Add(new MediaTypeWithQualityHeaderValue("application/vnd.github+json"));
        request.Headers.Add("X-GitHub-Api-Version", "2022-11-28");
        string encoded = Convert.ToBase64String(Encoding.UTF8.GetBytes(logText));
        request.Content = new StringContent(JsonSerializer.Serialize(new { message = $"Upload SMAPI log {timestamp}", content = encoded, branch }), Encoding.UTF8, "application/json");
        using HttpResponseMessage response = await Http.SendAsync(request);
        string responseText = await response.Content.ReadAsStringAsync();
        if (!response.IsSuccessStatusCode)
        {
            string detail = responseText.Length > 500 ? responseText.Substring(0, 500) : responseText;
            throw new HttpRequestException($"GitHub returned {(int)response.StatusCode} ({response.ReasonPhrase}). {detail}");
        }
        using JsonDocument document = JsonDocument.Parse(responseText);
        return document.RootElement.GetProperty("content").GetProperty("html_url").GetString()
            ?? $"https://github.com/{config.RepositoryOwner}/{config.RepositoryName}/tree/{Uri.EscapeDataString(branch)}/SMAPI-logs";
    }
    private static string RedactSensitiveData(string text)
    {
        text = Regex.Replace(text, @"\b(?:gh[pousr]_[A-Za-z0-9_]{20,}|github_pat_[A-Za-z0-9_]{20,})\b", "[REDACTED_GITHUB_TOKEN]");
        text = Regex.Replace(text, @"(?i)/storage/emulated/\d+", "/storage/emulated/[REDACTED]");
        text = Regex.Replace(text, @"(?i)/data/user/\d+", "/data/user/[REDACTED]");
        text = Regex.Replace(text, @"(?i)/home/[^/\s]+", "/home/[REDACTED]");
        text = Regex.Replace(text, @"(?i)([A-Z]:\\Users\\)[^\\\s]+", "$1[REDACTED]");
        text = Regex.Replace(text, @"(?i)(/Users/)[^/\s]+", "$1[REDACTED]");
        return text;
    }
}