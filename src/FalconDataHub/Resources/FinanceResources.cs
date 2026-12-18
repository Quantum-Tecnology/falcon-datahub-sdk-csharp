using System.Text.RegularExpressions;
using QuantumTecnology.FalconDataHub.Http;
using QuantumTecnology.FalconDataHub.Response;

namespace QuantumTecnology.FalconDataHub.Resources;

public sealed class BcbResource(IFalconHttpTransport http, FalconConfig config) : ResourceBase(http, config)
{
    public Task<ApiResponse> SelicAsync(CancellationToken ct = default)
        => GetAsync("private/v1/bcb/selic", cancellationToken: ct);

    public Task<ApiResponse> CdiAsync(CancellationToken ct = default)
        => GetAsync("private/v1/bcb/cdi", cancellationToken: ct);

    public Task<ApiResponse> IpcaAsync(int? year = null, CancellationToken ct = default)
    {
        var path = "private/v1/bcb/ipca";
        if (year is not null)
        {
            path += $"/{year}";
        }
        return GetAsync(path, cancellationToken: ct);
    }

    public Task<ApiResponse> CurrencyAsync(string from, string to, CancellationToken ct = default)
        => GetAsync($"private/v1/bcb/currency/{from.ToUpperInvariant()}/{to.ToUpperInvariant()}", cancellationToken: ct);
}

public sealed partial class MarketDataResource(IFalconHttpTransport http, FalconConfig config) : ResourceBase(http, config)
{
    public Task<ApiResponse> CandlesAsync(
        string pair,
        string timeframe = "1h",
        string? from = null,
        string? to = null,
        CancellationToken ct = default)
        => GetAsync(
            $"private/v1/market-data/{NormalizePair(pair)}/candles",
            new Dictionary<string, string?> { ["timeframe"] = timeframe, ["from"] = from, ["to"] = to },
            ct);

    public Task<ApiResponse> DumpAsync(
        string pair,
        string timeframe = "1h",
        string? from = null,
        string? to = null,
        CancellationToken ct = default)
        => GetAsync(
            $"private/v1/market-data/{NormalizePair(pair)}/dump",
            new Dictionary<string, string?> { ["timeframe"] = timeframe, ["from"] = from, ["to"] = to },
            ct);

    public Task<ApiResponse> PairsAsync(CancellationToken ct = default)
        => GetAsync("private/v1/market-data/pairs", cancellationToken: ct);

    private static string NormalizePair(string pair)
        => PairSepRegex().Replace(pair, string.Empty).ToUpperInvariant();

    [GeneratedRegex(@"[^A-Za-z0-9]")]
    private static partial Regex PairSepRegex();
}
