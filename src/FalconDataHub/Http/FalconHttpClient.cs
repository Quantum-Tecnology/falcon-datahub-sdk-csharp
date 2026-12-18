using System.Net.Http.Headers;
using System.Text;
using System.Text.Json;
using QuantumTecnology.FalconDataHub.Exceptions;
using QuantumTecnology.FalconDataHub.Response;

namespace QuantumTecnology.FalconDataHub.Http;

public interface IFalconHttpTransport
{
    Task<ApiResponse> RequestAsync(
        HttpMethod method,
        string path,
        string token,
        IReadOnlyDictionary<string, string?>? query = null,
        object? body = null,
        CancellationToken cancellationToken = default);
}

public sealed class FalconHttpClient : IFalconHttpTransport
{
    private const string DefaultUserAgent = "Mozilla/5.0 (Windows NT 10.0; Win64; x64) falcon-datahub-sdk-csharp";

    private readonly HttpClient _http;
    private readonly string _baseUrl;
    private readonly TimeSpan _timeout;
    private readonly string _userAgent;

    public FalconHttpClient(FalconConfig config, HttpMessageHandler? handler = null)
    {
        _baseUrl = config.BaseUrl.TrimEnd('/');
        _timeout = config.Timeout;
        _userAgent = string.IsNullOrWhiteSpace(config.UserAgent) ? DefaultUserAgent : config.UserAgent;
        _http = handler is null ? new HttpClient() : new HttpClient(handler);
        _http.Timeout = _timeout;
    }

    public async Task<ApiResponse> RequestAsync(
        HttpMethod method,
        string path,
        string token,
        IReadOnlyDictionary<string, string?>? query = null,
        object? body = null,
        CancellationToken cancellationToken = default)
    {
        var url = $"{_baseUrl}/{path.TrimStart('/')}";
        if (query is { Count: > 0 })
        {
            var parts = query
                .Where(kv => kv.Value is not null)
                .Select(kv => $"{Uri.EscapeDataString(kv.Key)}={Uri.EscapeDataString(kv.Value!)}");
            var qs = string.Join("&", parts);
            if (!string.IsNullOrEmpty(qs))
            {
                url = $"{url}?{qs}";
            }
        }

        using var req = new HttpRequestMessage(method, url);
        req.Headers.Authorization = new AuthenticationHeaderValue("Bearer", token);
        req.Headers.Accept.Add(new MediaTypeWithQualityHeaderValue("application/json"));
        req.Headers.TryAddWithoutValidation("User-Agent", _userAgent);

        if (body is not null)
        {
            var json = JsonSerializer.Serialize(body);
            req.Content = new StringContent(json, Encoding.UTF8, "application/json");
        }

        HttpResponseMessage resp;
        try
        {
            resp = await _http.SendAsync(req, cancellationToken).ConfigureAwait(false);
        }
        catch (TaskCanceledException ex) when (!cancellationToken.IsCancellationRequested)
        {
            throw new FalconTimeoutException($"Tempo esgotado após {_timeout.TotalSeconds}s", ex);
        }
        catch (HttpRequestException ex)
        {
            throw new ServerException($"Falha de conexão: {ex.Message}", null, null, ex);
        }

        using (resp)
        {
            var raw = await resp.Content.ReadAsStringAsync(cancellationToken).ConfigureAwait(false);
            var status = (int)resp.StatusCode;
            var api = ApiResponse.FromJson(raw, status);

            if (status is >= 200 and < 300)
            {
                return api;
            }

            return ThrowForStatus(status, raw, api, resp.Headers);
        }
    }

    private static ApiResponse ThrowForStatus(int status, string rawJson, ApiResponse api, HttpResponseHeaders headers)
    {
        JsonDocument? doc = null;
        try
        {
            if (!string.IsNullOrWhiteSpace(rawJson))
            {
                try { doc = JsonDocument.Parse(rawJson); } catch { /* ignore */ }
            }

            var root = doc is not null && doc.RootElement.ValueKind == JsonValueKind.Object
                ? doc.RootElement
                : default;

            var msg = api.Message;

            switch (status)
            {
                case 401:
                    throw new AuthException(msg, status, api);
                case 403:
                    var ability = root.ValueKind == JsonValueKind.Object && root.TryGetProperty("ability", out var abProp)
                        ? abProp.GetString()
                        : null;
                    throw new ForbiddenException(msg, ability, status, api);
                case 404:
                    throw new NotFoundException(msg, status, api);
                case 422:
                    throw new ValidationException(msg, api.Errors, status, api);
                case 402:
                {
                    string? reason = null;
                    string? resetsAt = null;
                    var errMsg = msg;

                    if (root.ValueKind == JsonValueKind.Object)
                    {
                        if (root.TryGetProperty("code", out var codeProp)) reason = codeProp.GetString();
                        if (root.TryGetProperty("error", out var errObj) && errObj.ValueKind == JsonValueKind.Object)
                        {
                            if (reason is null && errObj.TryGetProperty("type", out var typeProp)) reason = typeProp.GetString();
                            if (errObj.TryGetProperty("message", out var emProp) && !string.IsNullOrEmpty(emProp.GetString()))
                                errMsg = emProp.GetString()!;
                        }
                        if (root.TryGetProperty("data", out var dataObj) && dataObj.ValueKind == JsonValueKind.Object &&
                            dataObj.TryGetProperty("resets_at", out var resetProp))
                        {
                            resetsAt = resetProp.GetString();
                        }
                    }

                    throw new QuotaExceededException(errMsg, reason, resetsAt, status, api);
                }
                case 429:
                {
                    int? retryAfter = null;
                    if (root.ValueKind == JsonValueKind.Object &&
                        root.TryGetProperty("retry_after", out var raProp) &&
                        raProp.ValueKind == JsonValueKind.Number &&
                        raProp.TryGetInt32(out var raVal))
                    {
                        retryAfter = raVal;
                    }
                    else if (headers.RetryAfter?.Delta is { } delta)
                    {
                        retryAfter = (int)Math.Ceiling(delta.TotalSeconds);
                    }
                    else if (headers.TryGetValues("Retry-After", out var vals) && int.TryParse(vals.FirstOrDefault(), out var hdrVal))
                    {
                        retryAfter = hdrVal;
                    }

                    throw new RateLimitException(msg, retryAfter, status, api);
                }
                case >= 500:
                    throw new ServerException(msg, status, api);
                default:
                    return api;
            }
        }
        finally
        {
            doc?.Dispose();
        }
    }
}
