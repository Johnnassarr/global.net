namespace GlobalNet2.Utils;

public class ApiKeySettings
{
    public const string SectionName = "ApiKey";
    public const string DefaultHeaderName = "X-API-Key";
    public string Key { get; set; } = string.Empty;
    public string HeaderName { get; set; } = DefaultHeaderName;

    public string EffectiveHeaderName =>
        string.IsNullOrWhiteSpace(HeaderName) ? DefaultHeaderName : HeaderName;
}
