using System.Text.RegularExpressions;
using QuantumTecnology.FalconDataHub.Http;
using QuantumTecnology.FalconDataHub.Response;

namespace QuantumTecnology.FalconDataHub.Resources;

public abstract partial class ResourceBase
{
    protected IFalconHttpTransport Http { get; }
    protected FalconConfig Config { get; }

    protected ResourceBase(IFalconHttpTransport http, FalconConfig config)
    {
        Http = http;
        Config = config;
    }

    protected Task<ApiResponse> GetAsync(
        string path,
        IReadOnlyDictionary<string, string?>? query = null,
        CancellationToken cancellationToken = default)
        => Http.RequestAsync(HttpMethod.Get, path, Config.Token, query, null, cancellationToken);

    protected Task<ApiResponse> PostAsync(
        string path,
        object? body = null,
        CancellationToken cancellationToken = default)
        => Http.RequestAsync(HttpMethod.Post, path, Config.Token, null, body, cancellationToken);

    protected static string Digits(string value) => NonDigitRegex().Replace(value, string.Empty);

    protected static string Document(string value) => NonAlnumRegex().Replace(value, string.Empty).ToUpperInvariant();

    [GeneratedRegex(@"\D")]
    private static partial Regex NonDigitRegex();

    [GeneratedRegex(@"[^A-Za-z0-9]")]
    private static partial Regex NonAlnumRegex();
}
