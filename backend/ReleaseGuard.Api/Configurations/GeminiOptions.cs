namespace ReleaseGuard.Api.Configurations;

public class GeminiOptions
{
    public string ApiKey { get; set; } = string.Empty;

    public string BaseUrl { get; set; } =
        "https://generativelanguage.googleapis.com/v1beta";

    public string Model { get; set; } = "gemini-2.5-flash";
}