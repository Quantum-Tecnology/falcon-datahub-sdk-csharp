namespace QuantumTecnology.FalconDataHub;

public sealed class FalconConfig
{
    public const string DefaultBaseUrl = "https://beta.falcon-server.com.br:8443/data-hub";

    public string Token { get; }
    public string BaseUrl { get; }
    public TimeSpan Timeout { get; }
    public string? UserAgent { get; }

    public FalconConfig(
        string token,
        string? baseUrl = null,
        TimeSpan? timeout = null,
        string? userAgent = null)
    {
        if (string.IsNullOrWhiteSpace(token))
        {
            throw new ArgumentException(
                "Token não informado. Passe token ou defina DATAHUB_TOKEN. Crie uma chave de API (fdx_...) no painel do DataHub.",
                nameof(token));
        }

        Token = token;
        BaseUrl = (string.IsNullOrWhiteSpace(baseUrl) ? DefaultBaseUrl : baseUrl).TrimEnd('/');
        Timeout = timeout ?? TimeSpan.FromSeconds(15);
        UserAgent = userAgent;
    }

    public static FalconConfig FromEnv(
        string? token = null,
        string? baseUrl = null,
        TimeSpan? timeout = null,
        string? userAgent = null)
    {
        var resolvedToken = !string.IsNullOrWhiteSpace(token)
            ? token
            : Environment.GetEnvironmentVariable("DATAHUB_TOKEN") ?? string.Empty;

        var resolvedBase = !string.IsNullOrWhiteSpace(baseUrl)
            ? baseUrl
            : Environment.GetEnvironmentVariable("DATAHUB_BASE_URL") ?? DefaultBaseUrl;

        return new FalconConfig(resolvedToken, resolvedBase, timeout, userAgent);
    }
}
