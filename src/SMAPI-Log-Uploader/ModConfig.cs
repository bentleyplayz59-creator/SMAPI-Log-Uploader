namespace BentleyPlayz.SMAPI_Log_Uploader;
internal sealed class ModConfig
{
    public string GitHubToken { get; set; } = "";
    public string RepositoryOwner { get; set; } = "";
    public string RepositoryName { get; set; } = "";
    public string Branch { get; set; } = "main";
    public bool RedactSensitivePaths { get; set; } = true;
}